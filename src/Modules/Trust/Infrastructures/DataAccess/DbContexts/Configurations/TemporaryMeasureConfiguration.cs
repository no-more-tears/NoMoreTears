using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Domain.ValueObjects;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Conversions;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;

public sealed class TemporaryMeasureConfiguration : IEntityTypeConfiguration<TemporaryMeasure>
{
    public void Configure(EntityTypeBuilder<TemporaryMeasure> builder)
    {
        builder.ToTable("TemporaryMeasures");

        builder.HasKey(measure => measure.Id);
        builder.Property(measure => measure.Id).ValueGeneratedNever();

        builder.UseOptimisticConcurrency();

        builder.Property(measure => measure.Rule).IsEnumText().IsRequired();
        builder.Property(measure => measure.RequestId);
        builder.Property(measure => measure.IncidentId);
        builder.Property(measure => measure.Explanation)
            .HasConversion(explanation => explanation.Value, value => Explanation.Of(value))
            .HasMaxLength(ColumnLengths.Explanation)
            .IsRequired();
        builder.Property(measure => measure.StartsAt).IsRequired();
        builder.Property(measure => measure.ExpiresAt);
        builder.Property(measure => measure.ReviewDue).IsRequired();
        builder.Property(measure => measure.Status).IsEnumText().IsRequired();
        builder.Property(measure => measure.ReviewJustification).IsOptionalJustification();
        builder.Property(measure => measure.EndedAt);

        builder.OwnsOne(measure => measure.Subject, subject =>
        {
            subject.MapParty("Subject");
            subject.HasIndex(party => new { party.UserId, party.Role });
        });

        builder.Navigation(measure => measure.Subject).IsRequired();

        builder.OwnsOne(measure => measure.Contest, contest =>
        {
            contest.Property(value => value.Statement).HasColumnName("ContestStatement").IsStatement();
            contest.Property(value => value.SubmittedAt).HasColumnName("ContestSubmittedAt");
        });

        builder.OwnsOne(measure => measure.Reviewer, reviewer => reviewer.MapActor("Reviewer"));

        builder.OwnsMany(measure => measure.AuditTrail, trail => trail.MapAuditTrail("MeasureAuditTrail", "MeasureId"));
        builder.Navigation(measure => measure.AuditTrail).UsePropertyAccessMode(PropertyAccessMode.Field);

        // Effects and the reason code follow from the rule.
        builder.Ignore(measure => measure.ReasonCode);
        builder.Ignore(measure => measure.Effects);

        builder.HasIndex(measure => new { measure.Status, measure.ReviewDue });
        builder.HasIndex(measure => new { measure.Status, measure.ExpiresAt });
    }
}