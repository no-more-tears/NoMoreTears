using Microsoft.EntityFrameworkCore;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;

namespace NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     EF Core database context for the Dispatch.
/// </summary>
public sealed class DispatchDbContext(
    DbContextOptions<DispatchDbContext> options)
    : DbContext(options)
{
    /// <summary>
    ///     Database schema.
    /// </summary>
    public const string Schema = "dispatch";

    /// <summary>
    ///     Distributions of request publications with their candidates.
    /// </summary>
    public DbSet<Distribution> Distributions => Set<Distribution>();

    /// <summary>
    ///     Masters as seen by Dispatch: feed access, load, indicators and measures.
    /// </summary>
    public DbSet<Master> Masters => Set<Master>();

    /// <summary>
    ///     Versions of the dispatch parameters.
    /// </summary>
    public DbSet<DispatchPolicy> Policies => Set<DispatchPolicy>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CustomModelBuilder.Configure(modelBuilder);
    }
}