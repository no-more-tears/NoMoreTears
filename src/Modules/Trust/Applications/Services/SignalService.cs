using System.Buffers.Binary;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Trust.Applications.Services.Abstractions;
using NoMoreTears.Modules.Trust.Applications.Services.Extensions;
using NoMoreTears.Modules.Trust.Applications.Services.Mappings;
using NoMoreTears.Modules.Trust.Applications.Services.Results;
using NoMoreTears.Modules.Trust.Domain;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.Enums;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Trust.Applications.Services;

/// <inheritdoc />
public sealed class SignalService(
    IRepository<RequestRecord, Guid> records,
    IRepository<Incident, Guid> incidents,
    IRepository<TemporaryMeasure, Guid> measures,
    TimeProvider timeProvider,
    ILogger<SignalService> logger) : ISignalService
{
    private const string AdvisoryLockSql = "SELECT pg_advisory_xact_lock({0})";

    /// <inheritdoc />
    public async Task RecordAcceptedAsync(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        DateTimeOffset acceptedAt,
        CancellationToken cancellationToken)
    {
        var isKnown = await records.ExistsAsync(
            record => record.RequestId == requestId && record.MasterId == masterId && record.AcceptedAt == acceptedAt,
            cancellationToken);

        if (isKnown)
        {
            return;
        }

        // The end of this acceptance came first and started the record at the end: it gets the real acceptance moment
        // instead of a second record that would stay open forever.
        var startedByFinish = await records
            .AsQueryable()
            .Where(record => record.RequestId == requestId
                && record.MasterId == masterId
                && record.Outcome != null
                && record.AcceptedAt == record.FinishedAt
                && record.AcceptedAt >= acceptedAt)
            .OrderBy(record => record.AcceptedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (startedByFinish is not null)
        {
            startedByFinish.CorrectAcceptance(acceptedAt, timeProvider.GetUtcNow());
            await records.UpdateAsync(startedByFinish, cancellationToken);
            return;
        }

        await records.CreateAsync(RequestRecord.Accept(requestId, clientId, masterId, acceptedAt), cancellationToken);
    }

    /// <inheritdoc />
    public async Task RecordCompletedAsync(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        DateTimeOffset completedAt,
        CancellationToken cancellationToken)
    {
        await FinishAsync(requestId, clientId, masterId, completedAt, record => record.Complete(completedAt), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SignalResult> RecordFailedAsync(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        string outcome,
        DateTimeOffset failedAt,
        CancellationToken cancellationToken)
    {
        var failure = Enum.Parse<RequestOutcome>(outcome, ignoreCase: true);
        var isRecorded = await FinishAsync(
            requestId,
            clientId,
            masterId,
            failedAt,
            record => record.Fail(failure, failedAt),
            cancellationToken);

        if (!isRecorded)
        {
            return SignalResult.None;
        }

        var now = timeProvider.GetUtcNow();
        var master = Party.Of(PartyRole.Master, masterId);

        if (failure is RequestOutcome.NoShow)
        {
            var noShows = await records.CountOutcomesAsync(
                RequestOutcome.NoShow,
                masterId,
                null,
                now - SignalRules.RepeatedNoShowsPeriod,
                cancellationToken);

            return SignalRules.IsRepeatedNoShows(noShows)
                ? await ApplyRuleAsync(
                    AutomaticRule.RepeatedNoShows,
                    master,
                    requestId,
                    IncidentKind.RepeatedNoShows,
                    string.Create(CultureInfo.InvariantCulture, $"{noShows} confirmed no-shows of the master within 30 days."),
                    "Access to the feed is suspended after repeated no-shows until an arbiter reviews the case, for at most 7 days. You can contest the measure.",
                    now,
                    cancellationToken)
                : SignalResult.None;
        }

        var refusals = await records.CountOutcomesAsync(
            RequestOutcome.RefusedByMaster,
            masterId,
            null,
            now - SignalRules.MasterCancellationSeriesPeriod,
            cancellationToken);

        return SignalRules.IsMasterCancellationSeries(refusals)
            ? await ApplyRuleAsync(
                AutomaticRule.MasterCancellationSeries,
                master,
                requestId,
                IncidentKind.MasterCancellationSeries,
                string.Create(CultureInfo.InvariantCulture, $"{refusals} refusals of accepted requests by the master within 7 days."),
                "After a series of refusals of accepted requests you have a 24-hour cooldown and are excluded from the first wave for 7 days. You can contest the measure.",
                now,
                cancellationToken)
            : SignalResult.None;
    }

    /// <inheritdoc />
    public async Task<SignalResult> RecordCancelledAsync(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        DateTimeOffset cancelledAt,
        CancellationToken cancellationToken)
    {
        var isRecorded = await FinishAsync(
            requestId,
            clientId,
            masterId,
            cancelledAt,
            record => record.CancelByClient(cancelledAt),
            cancellationToken);

        if (!isRecorded)
        {
            return SignalResult.None;
        }

        var now = timeProvider.GetUtcNow();
        var cancellations = await records.CountOutcomesAsync(
            RequestOutcome.CancelledByClient,
            null,
            clientId,
            now - SignalRules.ClientAbusePeriod,
            cancellationToken);

        return SignalRules.IsClientAbuse(cancellations)
            ? await ApplyRuleAsync(
                AutomaticRule.ClientAbuse,
                Party.Of(PartyRole.Client, clientId),
                requestId,
                null,
                null,
                "After repeated cancellations of accepted requests you can have only 1 published request for 30 days and must confirm your phone. You can contest the measure.",
                now,
                cancellationToken)
            : SignalResult.None;
    }

    /// <inheritdoc />
    public Task<SignalResult> RecordAutomationSuspectedAsync(
        Guid masterId,
        Guid requestId,
        DateTimeOffset suspectedAt,
        CancellationToken cancellationToken)
    {
        return ApplyRuleAsync(
            AutomaticRule.SuspectedAutomation,
            Party.Of(PartyRole.Master, masterId),
            requestId,
            null,
            null,
            "Your acceptances are unusually fast and look automated: an additional MFA verification and at most 1 acceptance per 10 minutes apply until a human review. You can contest the measure.",
            timeProvider.GetUtcNow(),
            cancellationToken);
    }

    // Ends the open acceptance of the master. An end without a known acceptance (the events came out of order)
    // starts the record at the end; a repeated event is ignored.
    private async Task<bool> FinishAsync(
        Guid requestId,
        Guid clientId,
        Guid masterId,
        DateTimeOffset finishedAt,
        Func<RequestRecord, bool> finish,
        CancellationToken cancellationToken)
    {
        var record = await records.FindOpenAsync(requestId, masterId, cancellationToken);

        if (record is not null)
        {
            if (!finish(record))
            {
                return false;
            }

            await records.UpdateAsync(record, cancellationToken);
            return true;
        }

        var isRepeated = await records.ExistsAsync(
            found => found.RequestId == requestId && found.MasterId == masterId && found.FinishedAt == finishedAt,
            cancellationToken);

        if (isRepeated)
        {
            return false;
        }

        record = RequestRecord.Accept(requestId, clientId, masterId, finishedAt);
        finish(record);
        await records.CreateAsync(record, cancellationToken);

        return true;
    }

    private async Task<SignalResult> ApplyRuleAsync(
        AutomaticRule rule,
        Party subject,
        Guid requestId,
        IncidentKind? incidentKind,
        string? summary,
        string explanation,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        // Concurrent signals about one subject wait for each other, so the check below sees a measure applied meanwhile
        // and a rule is never applied twice.
        await measures.ExecuteRawSqlAsync(AdvisoryLockSql, cancellationToken, RuleLockKey(rule, subject));

        if (await measures.HasOpenAsync(rule, subject, now, cancellationToken))
        {
            logger.LogInformation("Rule {Rule} already applies to {Role} {UserId}", rule, subject.Role, subject.UserId);
            return SignalResult.None;
        }

        Incident? incident = null;

        // The incident is about a pattern of behavior, not about one request, so it does not dispute the request.
        if (incidentKind is { } kind && summary is not null)
        {
            incident = Incident.Create(kind, subject, null, Statement.Of(summary), now);
            await incidents.CreateAsync(incident, cancellationToken);
        }

        var measure = TemporaryMeasure.Create(rule, subject, requestId, incident?.Id, Explanation.Of(explanation), now);
        await measures.CreateAsync(measure, cancellationToken);

        logger.LogInformation(
            "Rule {Rule} applied to {Role} {UserId}: measure {MeasureId}",
            rule,
            subject.Role,
            subject.UserId,
            measure.Id);

        return new SignalResult(incident is null ? [] : [incident.ToResponse(now)], [measure.ToResponse(now)]);
    }

    // Key of the transaction lock of a rule and a subject. A collision only makes unrelated signals wait.
    private static long RuleLockKey(AutomaticRule rule, Party subject)
    {
        Span<byte> bytes = stackalloc byte[16];
        subject.UserId.TryWriteBytes(bytes);

        var userKey = BinaryPrimitives.ReadInt64LittleEndian(bytes) ^ BinaryPrimitives.ReadInt64LittleEndian(bytes[8..]);

        return userKey ^ ((long)rule << 48) ^ ((long)subject.Role << 56);
    }
}