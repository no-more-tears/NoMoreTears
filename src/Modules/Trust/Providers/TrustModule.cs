using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoMoreTears.Shared.Providers.Hosting;

namespace NoMoreTears.Modules.Trust.Providers;

/// <summary>
///     Registers the Trust module in the Web API host.
/// </summary>
public sealed class TrustModule : IModule
{
    private const string ConnectionStringName = "Postgres";

    public string Name => nameof(TrustModule);

    public void Register(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddTrustDataAccess(blueprint => blueprint.UseConnectionString(ConnectionStringName))
            .AddTrustApplications(configuration)
            .AddTrustEndpoints()
            .AddTrustMessaging();
    }
}