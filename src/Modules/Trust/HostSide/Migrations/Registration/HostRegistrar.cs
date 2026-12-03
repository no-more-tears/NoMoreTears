using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts;
using NoMoreTears.Shared.Postgres.Migrations.Registration;

namespace NoMoreTears.Modules.Trust.HostSide.Migrations.Registration;

public static class HostRegistrar
{
    public const string LoggerCategory = "Trust.Migrations";

    private const string ConnectionStringName = "Postgres";

    public static IServiceCollection AddMigrationHost(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMigrationManager<TrustDbContext, AssemblyReference>(
            configuration,
            ConnectionStringName,
            TrustDbContext.Schema);

        return services;
    }
}