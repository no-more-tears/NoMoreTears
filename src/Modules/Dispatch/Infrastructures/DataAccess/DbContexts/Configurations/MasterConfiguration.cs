using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Modules.Dispatch.Domain.Entities;
using NoMoreTears.Modules.Dispatch.Domain.ValueObjects;
using NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts.Conversions;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Entity type configuration for the <see cref="Master"/> aggregate of Dispatch.
/// </summary>
public sealed class MasterConfiguration : IEntityTypeConfiguration<Master>
{
    /// <summary>
    ///     Backing field of <see cref="Master.CategoryIds"/>, used to filter candidates in the database.
    /// </summary>
    public const string CategoryIdsField = "_categoryIds";

    private const string MasterIdColumn = "MasterId";
    private const string IdColumn = "Id";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Master> builder)
    {
        builder.ToTable("Masters");

        builder.ConfigureAuditableEntity<Master, Guid>();

        builder.UseOptimisticConcurrency();

        ConfigureFeedAccess(builder);
        ConfigureIndicators(builder);
        ConfigureAssignments(builder);
        ConfigureAcceptanceAttempts(builder);
        ConfigureMeasures(builder);

        // Candidates are looked up by category with "@categories <@ CategoryIds" (see GetPossibleCandidatesAsync).
        builder.HasIndex(CategoryIdsField)
            .HasDatabaseName("IX_Masters_CategoryIds")
            .HasMethod("gin");
    }

    private static void ConfigureFeedAccess(EntityTypeBuilder<Master> builder)
    {
        builder.Ignore(master => master.CategoryIds);

        builder.PrimitiveCollection<List<Guid>>(CategoryIdsField)
            .HasColumnName("CategoryIds")
            .IsRequired();

        builder.Property(master => master.ServiceArea)
            .HasConversion(
                area => ValueObjectJson.SerializeServiceArea(area!),
                json => ValueObjectJson.DeserializeServiceArea(json))
            .HasColumnType("jsonb");

        builder.Property(master => master.WorkSchedule)
            .HasConversion(
                schedule => ValueObjectJson.SerializeWorkSchedule(schedule!),
                json => ValueObjectJson.DeserializeWorkSchedule(json))
            .HasColumnType("jsonb");

        builder.Property(master => master.IsAvailable).IsRequired();
        builder.Property(master => master.SuspendedUntil);
        builder.Property(master => master.AccessSnapshotAt);
    }

    private static void ConfigureIndicators(EntityTypeBuilder<Master> builder)
    {
        builder.Property(master => master.Reputation).IsRequired();
        builder.Property(master => master.ReputationCalculatedAt);
        builder.Property(master => master.CompletedRequests).IsRequired();
        builder.Property(master => master.CooldownUntil);
        builder.Property(master => master.LastAcceptedAt);
        builder.Property(master => master.IsStepUpRequired).IsRequired();
        builder.Property(master => master.AutomationSuspectedAt);
    }

    private static void ConfigureAssignments(EntityTypeBuilder<Master> builder)
    {
        builder.OwnsMany(master => master.ActiveAssignments, assignments =>
        {
            assignments.ToTable("MasterActiveAssignments");

            assignments.WithOwner().HasForeignKey(MasterIdColumn);
            assignments.HasKey(MasterIdColumn, nameof(ActiveAssignment.RequestId));

            assignments.Property(assignment => assignment.RequestId).ValueGeneratedNever();
            assignments.Property(assignment => assignment.AcceptedAt).IsRequired();

            // Whether a publication is already accepted is looked up by the request.
            assignments.HasIndex(assignment => assignment.RequestId);
        });

        builder.Navigation(master => master.ActiveAssignments).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(master => master.FinishedAssignments, assignments =>
        {
            assignments.ToTable("MasterFinishedAssignments");

            assignments.WithOwner().HasForeignKey(MasterIdColumn);
            assignments.Property<long>(IdColumn).ValueGeneratedOnAdd();
            assignments.HasKey(IdColumn);

            assignments.Property(assignment => assignment.RequestId).IsRequired();
            assignments.Property(assignment => assignment.AcceptedAt).IsRequired();

            assignments.Property(assignment => assignment.Outcome)
                .HasConversion<string>()
                .HasMaxLength(ColumnLengths.Enum)
                .IsRequired();

            assignments.Property(assignment => assignment.FinishedAt).IsRequired();

            assignments.Ignore(assignment => assignment.CountsForReliability);

            assignments.HasIndex(MasterIdColumn);
            assignments.HasIndex(assignment => assignment.RequestId);
        });

        builder.Navigation(master => master.FinishedAssignments).UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigureAcceptanceAttempts(EntityTypeBuilder<Master> builder)
    {
        builder.OwnsMany(master => master.AcceptanceAttempts, attempts =>
        {
            attempts.ToTable("MasterAcceptanceAttempts");

            attempts.WithOwner().HasForeignKey(MasterIdColumn);
            attempts.Property<long>(IdColumn).ValueGeneratedOnAdd();
            attempts.HasKey(IdColumn);

            attempts.Property(attempt => attempt.AttemptedAt).IsRequired();
            attempts.Property(attempt => attempt.ReactionTime).IsRequired();

            attempts.HasIndex(MasterIdColumn);
        });

        builder.Navigation(master => master.AcceptanceAttempts).UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigureMeasures(EntityTypeBuilder<Master> builder)
    {
        builder.OwnsMany(master => master.Measures, measures =>
        {
            measures.ToTable("MasterMeasures");

            measures.WithOwner().HasForeignKey(MasterIdColumn);
            measures.HasKey(MasterIdColumn, nameof(Measure.Id), nameof(Measure.Kind));

            measures.Property(measure => measure.Id).ValueGeneratedNever();

            measures.Property(measure => measure.Kind)
                .HasConversion<string>()
                .HasMaxLength(ColumnLengths.Enum)
                .IsRequired();

            measures.Property(measure => measure.StartsAt).IsRequired();
            measures.Property(measure => measure.EndsAt);
            measures.Property(measure => measure.LiftedAt);
        });

        builder.Navigation(master => master.Measures).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}