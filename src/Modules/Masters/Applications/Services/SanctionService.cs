using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Masters.Applications.Services.Abstractions;
using NoMoreTears.Modules.Masters.Applications.Services.Extensions;
using NoMoreTears.Modules.Masters.Applications.Services.Mappings;
using NoMoreTears.Modules.Masters.Applications.Services.Results;
using NoMoreTears.Modules.Masters.Domain;
using NoMoreTears.Modules.Masters.Domain.Aggregates;
using NoMoreTears.Modules.Masters.Domain.Enums;
using NoMoreTears.Modules.Masters.Domain.ValueObjects;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Masters.Applications.Services;

/// <summary>
///     Applies sanctions and temporary measures of Trust to master profiles.
///     The moments of Trust are kept on the sanctions and holds; the profile is stamped with the moment
///     of processing, so that its change time never moves backwards when a message arrives late.
/// </summary>
public sealed class SanctionService(
    IRepository<Master, Guid> masters,
    TimeProvider timeProvider,
    ILogger<SanctionService> logger) : ISanctionService
{
    /// <inheritdoc />
    public async Task<SanctionOutcome?> ApplySanctionAsync(
        Guid masterId,
        Guid sanctionId,
        string kind,
        DateTimeOffset imposedAt,
        DateTimeOffset? expiresAt,
        CancellationToken cancellationToken)
    {
        if (!EnumNames.TryParse<SanctionKind>(kind, out var sanctionKind))
        {
            logger.LogWarning("Sanction {SanctionId} of kind {Kind} does not apply to masters and is skipped", sanctionId, kind);
            return null;
        }

        var master = await masters.FindTrackedAsync(masterId, cancellationToken);

        if (master is null || master.HasSanction(sanctionId))
        {
            return null;
        }

        var now = timeProvider.GetUtcNow();
        var verificationChanged = false;

        switch (sanctionKind)
        {
            case SanctionKind.Warning:
                master.Warn(sanctionId, imposedAt, now);
                break;
            case SanctionKind.Restriction:
                master.Restrict(sanctionId, imposedAt, expiresAt ?? imposedAt.AddDays(MasterRules.DefaultRestrictionDurationInDays), now);
                break;
            case SanctionKind.Suspension:
                master.Suspend(sanctionId, imposedAt, expiresAt, now);
                break;
            case SanctionKind.Deverification when master.Verification is VerificationStatus.Verified:
                master.RevokeVerification(sanctionId, imposedAt, now);
                verificationChanged = true;
                break;
            default:
                logger.LogWarning(
                    "Sanction {SanctionId} skipped: master {MasterId} with status {Verification} cannot be deverified",
                    sanctionId, masterId, master.Verification);
                return null;
        }

        await masters.UpdateAsync(master, cancellationToken);

        logger.LogInformation("Sanction {SanctionId} ({Kind}) applied to master {MasterId}", sanctionId, sanctionKind, masterId);
        return ToOutcome(master, sanctionId, verificationChanged, now);
    }

    /// <inheritdoc />
    public async Task<SanctionOutcome?> LiftSanctionAsync(
        Guid masterId,
        Guid sanctionId,
        DateTimeOffset liftedAt,
        CancellationToken cancellationToken)
    {
        var master = await masters.FindTrackedAsync(masterId, cancellationToken);
        var sanction = master?.Sanctions.FirstOrDefault(applied => applied.Id == sanctionId);

        if (master is null || sanction is null || sanction.LiftedAt is not null)
        {
            return null;
        }

        var now = timeProvider.GetUtcNow();
        var wasRevoked = master.Verification is VerificationStatus.Revoked;

        master.LiftSanction(sanctionId, liftedAt, now);
        await masters.UpdateAsync(master, cancellationToken);

        logger.LogInformation("Sanction {SanctionId} of master {MasterId} lifted", sanctionId, masterId);
        return ToOutcome(master, sanctionId, wasRevoked && master.Verification is VerificationStatus.Verified, now);
    }

    /// <inheritdoc />
    public async Task<MeasureOutcome?> ApplyMeasureAsync(
        Guid masterId,
        Guid measureId,
        string rule,
        bool suspendsFeed,
        bool holdsVerification,
        DateTimeOffset appliedAt,
        DateTimeOffset? expiresAt,
        CancellationToken cancellationToken)
    {
        var master = await masters.FindTrackedAsync(masterId, cancellationToken);

        if (master is null)
        {
            return null;
        }

        var suspended = suspendsFeed && !master.HasSanction(measureId);
        var held = holdsVerification && !master.HasVerificationHoldOf(measureId);

        if (!suspended && !held)
        {
            return null;
        }

        var now = timeProvider.GetUtcNow();
        var wasOnHold = master.IsOnVerificationHold;

        if (suspended)
        {
            master.Suspend(measureId, appliedAt, expiresAt, now);
        }

        if (held)
        {
            master.HoldVerificationFor(measureId, Reason.Of($"Automatic rule '{rule}' requires a human check."), appliedAt, now);
        }

        await masters.UpdateAsync(master, cancellationToken);

        logger.LogInformation("Temporary measure {MeasureId} ({Rule}) applied to master {MasterId}", measureId, rule, masterId);

        // The hold is reported only when verification becomes blocked, not for every additional source.
        return ToMeasureOutcome(master, suspended ? measureId : null, held && !wasOnHold, now);
    }

    /// <inheritdoc />
    public async Task<MeasureOutcome?> LiftMeasureAsync(
        Guid masterId,
        Guid measureId,
        bool suspendsFeed,
        bool holdsVerification,
        DateTimeOffset liftedAt,
        CancellationToken cancellationToken)
    {
        var master = await masters.FindTrackedAsync(masterId, cancellationToken);

        if (master is null)
        {
            return null;
        }

        var suspension = master.Sanctions.FirstOrDefault(applied => applied.Id == measureId);
        var liftSuspension = suspendsFeed && suspension is { LiftedAt: null };

        // Only the hold of this measure is released; a manual hold or holds of other measures stay.
        var releaseHold = master.HasVerificationHoldOf(measureId);

        if (!liftSuspension && !releaseHold)
        {
            return null;
        }

        var now = timeProvider.GetUtcNow();

        if (liftSuspension)
        {
            master.LiftSanction(measureId, liftedAt, now);
        }

        if (releaseHold)
        {
            master.ReleaseVerificationHoldOf(measureId, now);
        }

        await masters.UpdateAsync(master, cancellationToken);

        logger.LogInformation(
            "Temporary measure {MeasureId} of master {MasterId} lifted (verification hold requested: {HoldsVerification})",
            measureId, masterId, holdsVerification);

        // The release is reported only when no source holds verification any more.
        return ToMeasureOutcome(master, liftSuspension ? measureId : null, releaseHold && !master.IsOnVerificationHold, now);
    }

    private static SanctionOutcome ToOutcome(
        Master master,
        Guid sanctionId,
        bool verificationChanged,
        DateTimeOffset now)
    {
        var sanction = master.Sanctions.First(applied => applied.Id == sanctionId);

        return new SanctionOutcome(master.ToResponse(now), sanction.ToResponse(now), verificationChanged);
    }

    private static MeasureOutcome ToMeasureOutcome(
        Master master,
        Guid? suspensionId,
        bool holdChanged,
        DateTimeOffset now)
    {
        var suspension = suspensionId is null
            ? null
            : master.Sanctions.First(applied => applied.Id == suspensionId).ToResponse(now);

        return new MeasureOutcome(master.ToResponse(now), suspension, holdChanged);
    }
}
