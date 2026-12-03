using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoMoreTears.Shared.Providers.Hosting;

namespace NoMoreTears.Modules.Dispatch.Providers;

/// <summary>
///     Dispatch module of the WebApi host.
/// </summary>
public sealed class DispatchModule : IModule
{
    private const string ConnectionStringName = "Postgres";

    public string Name => nameof(DispatchModule);

    public void Register(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDispatchDataAccess(blueprint => blueprint.UseConnectionString(ConnectionStringName))
            .AddDispatchApplications()
            .AddDispatchEndpoints()
            .AddDispatchMessaging();
    }
}