using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts;
using NoMoreTears.Shared.Postgres.Configurations;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Postgres module configurator for <see cref="TrustDbContext"/>.
/// </summary>
public sealed class TrustDbContextForge(
    IConfiguration configuration,
    ILoggerFactory loggerFactory,
    TrustDbContextDraft draft)
    : DbContextForge<TrustDbContext>(configuration, loggerFactory)
{
    /// <inheritdoc />
    protected override DbContextBlueprint Draft(DbContextBlueprint blueprint)
    {
        draft.Apply(blueprint);
        return blueprint;
    }
}