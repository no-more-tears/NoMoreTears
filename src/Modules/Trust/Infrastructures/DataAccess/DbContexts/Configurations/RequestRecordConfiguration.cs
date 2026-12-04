using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Conversions;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;

public sealed class RequestRecordConfiguration : IEntityTypeConfiguration<RequestRecord>
{
    public void Configure(EntityTypeBuilder<RequestRecord> builder)
    {
        builder.ToTable("RequestRecords");

        builder.ConfigureAuditableEntity<RequestRecord, Guid>();

        builder.UseOptimisticConcurrency();

        builder.Property(record => record.RequestId).IsRequired();
        builder.Property(record => record.ClientId).IsRequired();
        builder.Property(record => record.MasterId).IsRequired();
        builder.Property(record => record.AcceptedAt).IsRequired();
        builder.Property(record => record.State).IsEnumText().IsRequired();
        builder.Property(record => record.Outcome).HasConversion<string>().HasMaxLength(ColumnLengths.Enum);
        builder.Property(record => record.FinishedAt);

        builder.Ignore(record => record.IsFinished);
        builder.Ignore(record => record.IsStartedByFinish);

        builder.HasIndex(record => new { record.RequestId, record.AcceptedAt });

        // Counters of the automatic rules and of the reliability indicators.
        builder.HasIndex(record => new { record.MasterId, record.Outcome, record.FinishedAt });
        builder.HasIndex(record => new { record.ClientId, record.Outcome, record.FinishedAt });
        builder.HasIndex(record => new { record.MasterId, record.AcceptedAt });
    }
}