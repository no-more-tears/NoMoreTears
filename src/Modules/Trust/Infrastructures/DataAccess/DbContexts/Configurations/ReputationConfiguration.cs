using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;

public sealed class ReputationConfiguration : IEntityTypeConfiguration<Reputation>
{
    public void Configure(EntityTypeBuilder<Reputation> builder)
    {
        builder.ToTable("Reputations");

        // The identifier is the identifier of the master.
        builder.ConfigureAuditableEntity<Reputation, Guid>();

        builder.UseOptimisticConcurrency();

        builder.Property(reputation => reputation.Score).IsRequired();
        builder.Property(reputation => reputation.ReviewCount).IsRequired();
        builder.Property(reputation => reputation.AverageRating);
        builder.Property(reputation => reputation.CompletionRate).IsRequired();
        builder.Property(reputation => reputation.NoShowRate).IsRequired();
        builder.Property(reputation => reputation.CompletedRequests).IsRequired();
        builder.Property(reputation => reputation.CalculatedAt);

        builder.HasIndex(reputation => reputation.CalculatedAt);
    }
}