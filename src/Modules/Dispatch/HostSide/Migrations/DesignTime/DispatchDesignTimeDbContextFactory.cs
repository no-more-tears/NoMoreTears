using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Migrations;
using NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts;

namespace NoMoreTears.Modules.Dispatch.HostSide.Migrations.DesignTime;

/// <summary>
///     Creates <see cref="DispatchDbContext"/> for <c>dotnet ef</c>, so that migrations can be added
///     without a running database or host configuration.
/// </summary>
internal sealed class DispatchDesignTimeDbContextFactory : IDesignTimeDbContextFactory<DispatchDbContext>
{
    private const string DesignTimeConnectionString = "Host=localhost;Database=nomoretears";

    public DispatchDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DispatchDbContext>()
            .UseNpgsql(DesignTimeConnectionString, npgsql => npgsql
                .MigrationsAssembly(typeof(AssemblyReference).Assembly.FullName)
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, DispatchDbContext.Schema))
            .Options;

        return new DispatchDbContext(options);
    }
}