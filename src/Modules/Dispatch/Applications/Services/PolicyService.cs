using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Dispatch.Applications.Services.Abstractions;
using NoMoreTears.Modules.Dispatch.Applications.Services.Extensions;
using NoMoreTears.Modules.Dispatch.Applications.Services.Mappings;
using NoMoreTears.Modules.Dispatch.Contracts.Requests;
using NoMoreTears.Modules.Dispatch.Contracts.Responses;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Shared.Common.Pagination;
using NoMoreTears.Shared.Postgres.Abstractions.Repositories;

namespace NoMoreTears.Modules.Dispatch.Applications.Services;

/// <summary>
///     Versions of the dispatch parameters. A version is never changed: a change creates a new version with
///     the moment it takes effect, so the versions are the audit trail (section 4.4).
/// </summary>
public sealed class PolicyService(
    IRepository<DispatchPolicy, Guid> policies,
    TimeProvider timeProvider,
    ILogger<PolicyService> logger) : IPolicyService
{
    /// <inheritdoc />
    public async Task<DispatchPolicyResponse> GetCurrentAsync(CancellationToken cancellationToken)
    {
        var policy = await policies.GetEffectiveAsync(timeProvider.GetUtcNow(), cancellationToken);

        return policy.ToResponse();
    }

    /// <inheritdoc />
    public async Task<DispatchPolicyResponse> GetAsync(
        Guid policyId,
        CancellationToken cancellationToken)
    {
        var policy = await policies.GetForReadingAsync(policyId, cancellationToken);

        return policy.ToResponse();
    }

    /// <inheritdoc />
    public async Task<PagedResponse<DispatchPolicyResponse>> GetPageAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = policies.AsQueryable().AsNoTracking();
        var totalCount = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(policy => policy.EffectiveFrom)
            .ThenByDescending(policy => policy.Id)
            .Skip(PagedResponse<DispatchPolicyResponse>.Offset(pageNumber, pageSize))
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<DispatchPolicyResponse>(
            [.. items.Select(policy => policy.ToResponse())],
            pageNumber,
            pageSize,
            totalCount);
    }

    /// <inheritdoc />
    public async Task<DispatchPolicyResponse> CreateAsync(
        CreatePolicyRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var now = timeProvider.GetUtcNow();

        var policy = DispatchPolicy.Create(
            request.Weights.ToWeights(),
            request.RepublicationBonus,
            request.RestrictionPenalty,
            [.. request.Waves.Select(wave => wave.ToWave())],
            request.NewcomerQuota.ToQuota(),
            request.Limits.ToLimits(),
            request.EffectiveFrom ?? now,
            now);

        await policies.CreateAsync(policy, cancellationToken);

        logger.LogInformation("Dispatch policy {PolicyId} created, effective from {EffectiveFrom}", policy.Id, policy.EffectiveFrom);
        return policy.ToResponse();
    }
}