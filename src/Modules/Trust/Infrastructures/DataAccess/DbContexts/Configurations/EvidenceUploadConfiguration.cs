using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;

public sealed class EvidenceUploadConfiguration : IEntityTypeConfiguration<EvidenceUpload>
{
    public void Configure(EntityTypeBuilder<EvidenceUpload> builder)
    {
        builder.ToTable("EvidenceUploads");

        builder.ConfigureAuditableEntity<EvidenceUpload, Guid>();

        builder.UseOptimisticConcurrency();

        builder.Property(upload => upload.OwnerId).IsRequired();

        builder.OwnsOne(upload => upload.File, file =>
        {
            file.Property(value => value.StorageKey)
                .HasColumnName("StorageKey")
                .HasMaxLength(ColumnLengths.StorageKey)
                .IsRequired();

            file.Property(value => value.ContentType)
                .HasColumnName("ContentType")
                .HasMaxLength(ColumnLengths.ContentType)
                .IsRequired();

            file.Property(value => value.SizeInBytes)
                .HasColumnName("SizeInBytes")
                .IsRequired();
        });

        builder.Navigation(upload => upload.File).IsRequired();

        builder.Property(upload => upload.IncidentId);
        builder.Property(upload => upload.AttachedAt);

        builder.Ignore(upload => upload.IsAttached);

        // The limit of unattached uploads of a user and the cleanup of uploads that were never attached.
        builder.HasIndex(upload => new { upload.OwnerId, upload.CreatedAt }, "IX_EvidenceUploads_OwnerId_CreatedAt_Unattached")
            .HasFilter("\"IncidentId\" IS NULL");

        builder.HasIndex(upload => upload.CreatedAt, "IX_EvidenceUploads_CreatedAt_Unattached")
            .HasFilter("\"IncidentId\" IS NULL");
    }
}