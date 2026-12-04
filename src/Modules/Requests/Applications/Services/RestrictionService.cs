using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Requests.Applications.Services.Abstractions;
using NoMoreTears.Modules.Requests.Domain.Aggregates;
using NoMoreTears.Modules.Requests.Domain.Enums;
using NoMoreTears.Shared.Common.Exceptions.Client;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Requests.Applications.Services;

/// <summary>
///     Applies publication restrictions of Trust to clients.
/// </summary>
public sealed class RestrictionService(
    IRepository<ClientRestriction, Guid> restrictions,
    TimeProvider timeProvider,
    ILogger<RestrictionService> logger) : IRestrictionService
{
    /// <inheritdoc />
    public async Task<bool> ApplyAsync(
        Guid restrictionId,
        Guid clientId,
        string kind,
        DateTimeOffset imposedAt,
        DateTimeOffset? expiresAt,
        CancellationToken cancellationToken)
    {
        var restrictionKind = ParseKind(kind);

        // Redelivered message, or the restriction was lifted before its imposition arrived.
        if (await restrictions.ExistsAsync(restriction => restriction.Id == restrictionId, cancellationToken))
        {
            return false;
        }

        var restriction = ClientRestriction.Create(
            restrictionId,
            clientId,
            restrictionKind,
            imposedAt,
            expiresAt,
            timeProvider.GetUtcNow());

        await restrictions.CreateAsync(restriction, cancellationToken);

        logger.LogInformation("Restriction {RestrictionId} of client {ClientId} applied", restrictionId, clientId);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> LiftAsync(
        Guid restrictionId,
        Guid clientId,
        string kind,
        DateTimeOffset liftedAt,
        CancellationToken cancellationToken)
    {
        var restriction = await restrictions
            .AsQueryable()
            .FirstOrDefaultAsync(found => found.Id == restrictionId, cancellationToken);

        // Trust events are consumed from separate queues, so the lifting can arrive first. The lifted restriction
        // is recorded now; the imposition that arrives later finds it and is ignored.
        if (restriction is null)
        {
            var lifted = ClientRestriction.Create(restrictionId, clientId, ParseKind(kind), liftedAt, null, timeProvider.GetUtcNow());
            lifted.Lift(liftedAt);
            await restrictions.CreateAsync(lifted, cancellationToken);

            logger.LogInformation("Restriction {RestrictionId} of client {ClientId} lifted before it was imposed", restrictionId, clientId);
            return true;
        }

        if (restriction.IsLifted)
        {
            return false;
        }

        restriction.Lift(liftedAt);
        await restrictions.UpdateAsync(restriction, cancellationToken);

        logger.LogInformation("Restriction {RestrictionId} of client {ClientId} lifted", restrictionId, restriction.ClientId);
        return true;
    }

    private static RestrictionKind ParseKind(string kind)
    {
        if (!Enum.TryParse<RestrictionKind>(kind, ignoreCase: true, out var restrictionKind) || !Enum.IsDefined(restrictionKind))
        {
            throw new BadRequestException($"Restriction kind '{kind}' is unknown.");
        }

        return restrictionKind;
    }
}