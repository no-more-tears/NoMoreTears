using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Conversions;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");

        builder.ConfigureAuditableEntity<Review, Guid>();

        builder.UseOptimisticConcurrency();

        builder.Property(review => review.RequestId).IsRequired();
        builder.Property(review => review.ClientId).IsRequired();
        builder.Property(review => review.MasterId).IsRequired();

        // An owned value, so that queries can filter and average the rating.
        builder.OwnsOne(review => review.Rating, rating =>
        {
            rating.Property(value => value.Value)
                .HasColumnName("Rating")
                .IsRequired();

            rating.Ignore(value => value.IsHighest);
        });

        builder.Navigation(review => review.Rating).IsRequired();

        builder.Property(review => review.Comment)
            .HasConversion(comment => comment!.Value, value => ReviewComment.Of(value))
            .HasMaxLength(ColumnLengths.ReviewComment);

        builder.Property(review => review.Status).IsEnumText().IsRequired();
        builder.Property(review => review.Weight).IsRequired();
        builder.Property(review => review.IncidentId);

        builder.Ignore(review => review.CountsTowardReputation);

        // FR-TRS-01: one review per request.
        builder.HasIndex(review => review.RequestId).IsUnique();

        builder.HasIndex(review => new { review.MasterId, review.Status });
        builder.HasIndex(review => new { review.ClientId, review.MasterId });
        builder.HasIndex(review => review.IncidentId);

        // The platform average rating C over the reliability period.
        builder.HasIndex(review => new { review.Status, review.CreatedAt });
    }
}