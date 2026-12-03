using Microsoft.EntityFrameworkCore;
using NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts.Configurations;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     Centralizes model-building for <see cref="DispatchDbContext"/>.
/// </summary>
public static class CustomModelBuilder
{
    /// <summary>
    ///     Applies all entity type configurations and shared model conventions.
    /// </summary>
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema(DispatchDbContext.Schema)
            .ApplyConfiguration(new DistributionConfiguration())
            .ApplyConfiguration(new MasterConfiguration())
            .ApplyConfiguration(new DispatchPolicyConfiguration())
            .AddTransactionalOutbox()
            .ApplySoftDeleteQueryFilter();
    }
}