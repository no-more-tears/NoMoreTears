using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts.Conversions;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Entity type configuration for the <see cref="DispatchPolicy"/> aggregate.
///     Versions are immutable, so the table is the audit trail of parameter changes.
/// </summary>
public sealed class DispatchPolicyConfiguration : IEntityTypeConfiguration<DispatchPolicy>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<DispatchPolicy> builder)
    {
        builder.ToTable("Policies");

        builder.ConfigureAuditableEntity<DispatchPolicy, Guid>();

        builder.OwnsOne(policy => policy.Weights, weights =>
        {
            weights.Property(value => value.Reputation)
                .HasColumnName("ReputationWeight")
                .IsRequired();

            weights.Property(value => value.Proximity)
                .HasColumnName("ProximityWeight")
                .IsRequired();

            weights.Property(value => value.Reliability)
                .HasColumnName("ReliabilityWeight")
                .IsRequired();

            weights.Property(value => value.Fairness)
                .HasColumnName("FairnessWeight")
                .IsRequired();
        });

        builder.Navigation(policy => policy.Weights).IsRequired();

        builder.Property(policy => policy.RepublicationBonus).IsRequired();
        builder.Property(policy => policy.RestrictionPenalty).IsRequired();

        builder.Property(policy => policy.Waves)
            .HasConversion(
                waves => ValueObjectJson.SerializeWavePlan(waves),
                json => ValueObjectJson.DeserializeWavePlan(json),
                ValueObjectJson.WavePlanComparer)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.OwnsOne(policy => policy.NewcomerQuota, quota =>
        {
            quota.Property(value => value.Share)
                .HasColumnName("NewcomerShare")
                .IsRequired();

            quota.Property(value => value.CompletedRequestsThreshold)
                .HasColumnName("NewcomerCompletedRequestsThreshold")
                .IsRequired();
        });

        builder.Navigation(policy => policy.NewcomerQuota).IsRequired();

        builder.OwnsOne(policy => policy.Limits, limits =>
        {
            limits.Property(value => value.ActiveRequestsLimit)
                .HasColumnName("ActiveRequestsLimit")
                .IsRequired();

            limits.Property(value => value.CooldownAfterRefusal)
                .HasColumnName("CooldownAfterRefusal")
                .IsRequired();

            limits.Property(value => value.AcceptanceAttemptsPerMinute)
                .HasColumnName("AcceptanceAttemptsPerMinute")
                .IsRequired();

            limits.Property(value => value.ThrottledAcceptanceInterval)
                .HasColumnName("ThrottledAcceptanceInterval")
                .IsRequired();
        });

        builder.Navigation(policy => policy.Limits).IsRequired();

        builder.Property(policy => policy.EffectiveFrom).IsRequired();

        builder.HasIndex(policy => policy.EffectiveFrom);
    }
}