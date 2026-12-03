using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Modules.Dispatch.Domain.Entities;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Entity type configuration for the <see cref="Distribution"/> aggregate.
/// </summary>
public sealed class DistributionConfiguration : IEntityTypeConfiguration<Distribution>
{
    private const string DistributionIdColumn = "DistributionId";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Distribution> builder)
    {
        builder.ToTable("Distributions");

        builder.ConfigureAuditableEntity<Distribution, Guid>();

        builder.UseOptimisticConcurrency();

        builder.Property(distribution => distribution.RequestId).IsRequired();
        builder.Property(distribution => distribution.PublicationNumber).IsRequired();
        builder.Property(distribution => distribution.CategoryId).IsRequired();
        builder.Property(distribution => distribution.PolicyId).IsRequired();
        builder.Property(distribution => distribution.AcceptanceDeadline).IsRequired();

        builder.OwnsOne(distribution => distribution.Location, location =>
        {
            location.Property(point => point.Latitude)
                .HasColumnName("Latitude")
                .IsRequired();

            location.Property(point => point.Longitude)
                .HasColumnName("Longitude")
                .IsRequired();
        });

        builder.Navigation(distribution => distribution.Location).IsRequired();

        ConfigureLifecycle(builder);
        ConfigureCandidates(builder);

        builder.Ignore(distribution => distribution.IsRepublication);

        builder.HasIndex(distribution => distribution.RequestId);

        // At most one open distribution per request: a new publication withdraws or follows the previous one.
        builder.HasIndex(distribution => distribution.RequestId, "IX_Distributions_RequestId_Open")
            .IsUnique()
            .HasFilter("\"Status\" = 'Open'");

        builder.HasIndex(distribution => new { distribution.Status, distribution.NextWaveAt });
    }

    private static void ConfigureLifecycle(EntityTypeBuilder<Distribution> builder)
    {
        builder.Property(distribution => distribution.Status)
            .HasConversion<string>()
            .HasMaxLength(ColumnLengths.Enum)
            .IsRequired();

        builder.Property(distribution => distribution.CurrentWave).IsRequired();
        builder.Property(distribution => distribution.WaveOpenedAt).IsRequired();
        builder.Property(distribution => distribution.NextWaveAt);
        builder.Property(distribution => distribution.AcceptedMasterId);
        builder.Property(distribution => distribution.AcceptedAt);
        builder.Property(distribution => distribution.ExpectedArrivalAt);
        builder.Property(distribution => distribution.WithdrawnAt);
    }

    private static void ConfigureCandidates(EntityTypeBuilder<Distribution> builder)
    {
        builder.OwnsMany(distribution => distribution.Candidates, candidates =>
        {
            candidates.ToTable("DistributionCandidates");

            candidates.WithOwner().HasForeignKey(DistributionIdColumn);
            candidates.HasKey(DistributionIdColumn, nameof(Candidate.MasterId));

            candidates.Property(candidate => candidate.MasterId).ValueGeneratedNever();
            candidates.Property(candidate => candidate.Wave).IsRequired();
            candidates.Property(candidate => candidate.IsNewcomer).IsRequired();
            candidates.Property(candidate => candidate.OfferedAt);

            candidates.Ignore(candidate => candidate.IsOffered);

            candidates.OwnsOne(candidate => candidate.Score, score =>
            {
                score.Property(value => value.Total)
                    .HasColumnName("ScoreTotal")
                    .IsRequired();

                score.Property(value => value.IsPenalized)
                    .HasColumnName("ScoreIsPenalized")
                    .IsRequired();

                score.Property(value => value.Bonus)
                    .HasColumnName("ScoreBonus")
                    .IsRequired();

                score.OwnsOne(value => value.Factors, factors =>
                {
                    factors.Property(factor => factor.Reputation)
                        .HasColumnName("Reputation")
                        .IsRequired();

                    factors.Property(factor => factor.Proximity)
                        .HasColumnName("Proximity")
                        .IsRequired();

                    factors.Property(factor => factor.Reliability)
                        .HasColumnName("Reliability")
                        .IsRequired();

                    factors.Property(factor => factor.Fairness)
                        .HasColumnName("Fairness")
                        .IsRequired();
                });

                score.Navigation(value => value.Factors).IsRequired();
            });

            candidates.Navigation(candidate => candidate.Score).IsRequired();

            // The feed of a master is looked up by the master.
            candidates.HasIndex(candidate => candidate.MasterId);
        });

        builder.Navigation(distribution => distribution.Candidates).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}