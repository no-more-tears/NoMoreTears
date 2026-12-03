using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts;
using NoMoreTears.Shared.Postgres.Configurations;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Carries the host-supplied blueprint delegate to <see cref="TrustDbContextForge"/>.
/// </summary>
public sealed class TrustDbContextDraft(Action<DbContextBlueprint> draft)
{
    public void Apply(DbContextBlueprint blueprint)
    {
        ArgumentNullException.ThrowIfNull(blueprint);

        blueprint
            .WithSchema(TrustDbContext.Schema)
            .EnableVerboseDiagnostics(false);

        draft(blueprint);
    }
}