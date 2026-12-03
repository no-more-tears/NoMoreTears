using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts;
using NoMoreTears.Shared.Postgres.Configurations;

namespace NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Postgres module configurator for <see cref="DispatchDbContext"/>.
/// </summary>
public sealed class DispatchDbContextForge(
    IConfiguration configuration,
    ILoggerFactory loggerFactory,
    DispatchDbContextDraft draft)
    : DbContextForge<DispatchDbContext>(configuration, loggerFactory)
{
    /// <inheritdoc />
    protected override DbContextBlueprint Draft(DbContextBlueprint blueprint)
    {
        draft.Apply(blueprint);
        return blueprint;
    }
}