using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Conversions;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;

public sealed class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    private const string IncidentIdColumn = "IncidentId";

    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.ToTable("Incidents");

        builder.HasKey(incident => incident.Id);
        builder.Property(incident => incident.Id).ValueGeneratedNever();

        builder.UseOptimisticConcurrency();

        builder.Property(incident => incident.Kind).IsEnumText().IsRequired();
        builder.Property(incident => incident.RequestId);
        builder.Property(incident => incident.Priority).IsEnumText().IsRequired();
        builder.Property(incident => incident.Summary).IsStatement().IsRequired();
        builder.Property(incident => incident.Status).IsEnumText().IsRequired();
        builder.Property(incident => incident.OpenedAt).IsRequired();
        builder.Property(incident => incident.EvidenceDeadline).IsRequired();
        builder.Property(incident => incident.FirstReactionDue).IsRequired();
        builder.Property(incident => incident.DecisionDue).IsRequired();
        builder.Property(incident => incident.ArbiterId);
        builder.Property(incident => incident.TakenIntoReviewAt);
        builder.Property(incident => incident.AppealDeadline);
        builder.Property(incident => incident.ClosedAt);

        builder.OwnsOne(incident => incident.Subject, subject =>
        {
            subject.MapParty("Subject");
            subject.HasIndex(party => party.UserId);
        });

        builder.Navigation(incident => incident.Subject).IsRequired();

        builder.OwnsOne(incident => incident.Complainant, complainant =>
        {
            complainant.MapParty("Complainant");
            complainant.HasIndex(party => party.UserId);
        });

        ConfigureDecisions(builder);
        ConfigureEvidence(builder);

        builder.OwnsMany(incident => incident.AuditTrail, trail => trail.MapAuditTrail("IncidentAuditTrail", IncidentIdColumn));
        builder.Navigation(incident => incident.AuditTrail).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(incident => incident.FinalOutcome);
        builder.Ignore(incident => incident.IsViolationConfirmed);
        builder.Ignore(incident => incident.IsComplaintRejected);

        // FR-TRS-03: at most one open incident per request.
        builder.HasIndex(incident => incident.RequestId, "IX_Incidents_RequestId_Open")
            .IsUnique()
            .HasFilter("\"RequestId\" IS NOT NULL AND \"Status\" <> 'Closed'");

        builder.HasIndex(incident => new { incident.Status, incident.DecisionDue });
        builder.HasIndex(incident => new { incident.Status, incident.AppealDeadline });
    }

    private static void ConfigureDecisions(EntityTypeBuilder<Incident> builder)
    {
        builder.OwnsOne(incident => incident.Decision, decision =>
        {
            decision.Property(value => value.ArbiterId).HasColumnName("DecisionArbiterId");
            decision.Property(value => value.Outcome).HasColumnName("DecisionOutcome").IsEnumText();
            decision.Property(value => value.Justification).HasColumnName("DecisionJustification").IsJustification();
            decision.Property(value => value.DecidedAt).HasColumnName("DecidedAt");
        });

        builder.OwnsOne(incident => incident.Appeal, appeal =>
        {
            appeal.OwnsOne(value => value.Appellant, appellant => appellant.MapParty("Appellant"));
            appeal.Navigation(value => value.Appellant).IsRequired();
            appeal.Property(value => value.Statement).HasColumnName("AppealStatement").IsStatement();
            appeal.Property(value => value.SubmittedAt).HasColumnName("AppealSubmittedAt");
        });

        builder.OwnsOne(incident => incident.AppealDecision, decision =>
        {
            decision.Property(value => value.AdministratorId).HasColumnName("AppealAdministratorId");
            decision.Property(value => value.Outcome).HasColumnName("AppealOutcome").IsEnumText();
            decision.Property(value => value.Justification).HasColumnName("AppealJustification").IsJustification();
            decision.Property(value => value.DecidedAt).HasColumnName("AppealDecidedAt");
        });
    }

    private static void ConfigureEvidence(EntityTypeBuilder<Incident> builder)
    {
        builder.OwnsMany(incident => incident.Evidence, evidence =>
        {
            evidence.ToTable("IncidentEvidence");

            evidence.WithOwner().HasForeignKey(IncidentIdColumn);
            evidence.HasKey(value => value.Id);

            evidence.Property(value => value.Id).ValueGeneratedNever();
            evidence.Property(value => value.Statement).IsStatement().IsRequired();
            evidence.Property(value => value.Files).IsEvidenceFiles().IsRequired();
            evidence.Property(value => value.SubmittedAt).IsRequired();

            evidence.OwnsOne(value => value.SubmittedBy, party => party.MapParty("SubmittedBy"));
            evidence.Navigation(value => value.SubmittedBy).IsRequired();

            evidence.Ignore(value => value.HasMedia);
        });

        builder.Navigation(incident => incident.Evidence).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}