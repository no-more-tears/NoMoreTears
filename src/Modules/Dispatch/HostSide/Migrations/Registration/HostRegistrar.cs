using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts;
using NoMoreTears.Shared.Postgres.Migrations.Registration;

namespace NoMoreTears.Modules.Dispatch.HostSide.Migrations.Registration;

public static class HostRegistrar
{
    public const string LoggerCategory = "Dispatch.Migrations";

    private const string ConnectionStringName = "Postgres";

    public static IServiceCollection AddMigrationHost(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMigrationManager<DispatchDbContext, AssemblyReference>(
            configuration,
            ConnectionStringName,
            DispatchDbContext.Schema);

        return services;
    }
}