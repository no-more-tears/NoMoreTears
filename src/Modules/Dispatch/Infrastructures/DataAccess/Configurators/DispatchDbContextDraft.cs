using NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts;
using NoMoreTears.Shared.Postgres.Configurations;

namespace NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Carries the host-supplied blueprint delegate to <see cref="DispatchDbContextForge"/>.
/// </summary>
public sealed class DispatchDbContextDraft(Action<DbContextBlueprint> draft)
{
    public void Apply(DbContextBlueprint blueprint)
    {
        ArgumentNullException.ThrowIfNull(blueprint);

        blueprint
            .WithSchema(DispatchDbContext.Schema)
            .EnableVerboseDiagnostics(false);

        draft(blueprint);
    }
}