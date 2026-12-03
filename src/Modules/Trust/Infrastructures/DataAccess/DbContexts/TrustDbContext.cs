using Microsoft.EntityFrameworkCore;
using NoMoreTears.Modules.Trust.Domain.Aggregates;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     Database context of the Trust module, schema <c>trust</c>.
/// </summary>
public sealed class TrustDbContext(
    DbContextOptions<TrustDbContext> options)
    : DbContext(options)
{
    public const string Schema = "trust";

    public DbSet<Review> Reviews => Set<Review>();

    public DbSet<Reputation> Reputations => Set<Reputation>();

    public DbSet<RequestRecord> RequestRecords => Set<RequestRecord>();

    public DbSet<Incident> Incidents => Set<Incident>();

    public DbSet<Sanction> Sanctions => Set<Sanction>();

    public DbSet<TemporaryMeasure> TemporaryMeasures => Set<TemporaryMeasure>();

    public DbSet<EvidenceUpload> EvidenceUploads => Set<EvidenceUpload>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CustomModelBuilder.Configure(modelBuilder);
    }
}