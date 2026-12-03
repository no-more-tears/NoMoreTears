using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Conversions;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;

public sealed class SanctionConfiguration : IEntityTypeConfiguration<Sanction>
{
    public void Configure(EntityTypeBuilder<Sanction> builder)
    {
        builder.ToTable("Sanctions");

        builder.HasKey(sanction => sanction.Id);
        builder.Property(sanction => sanction.Id).ValueGeneratedNever();

        builder.UseOptimisticConcurrency();

        builder.Property(sanction => sanction.IncidentId).IsRequired();
        builder.Property(sanction => sanction.Step).IsSanctionStep().IsRequired();
        builder.Property(sanction => sanction.LadderStep).IsSanctionStep().IsRequired();
        builder.Property(sanction => sanction.Kind).IsEnumText().IsRequired();
        builder.Property(sanction => sanction.Justification).IsJustification().IsRequired();
        builder.Property(sanction => sanction.ArbiterId).IsRequired();
        builder.Property(sanction => sanction.ImposedAt).IsRequired();
        builder.Property(sanction => sanction.ExpiresAt);
        builder.Property(sanction => sanction.LiftedAt);

        builder.OwnsOne(sanction => sanction.Subject, subject =>
        {
            subject.MapParty("Subject");
            subject.HasIndex(party => new { party.UserId, party.Role });
        });

        builder.Navigation(sanction => sanction.Subject).IsRequired();

        builder.OwnsMany(sanction => sanction.AuditTrail, trail => trail.MapAuditTrail("SanctionAuditTrail", "SanctionId"));
        builder.Navigation(sanction => sanction.AuditTrail).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(sanction => sanction.IsStepSkipped);

        builder.HasIndex(sanction => sanction.IncidentId);
    }
}