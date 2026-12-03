using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Migrations;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts;

namespace NoMoreTears.Modules.Trust.HostSide.Migrations.DesignTime;

/// <summary>
///     Creates <see cref="TrustDbContext"/> for <c>dotnet ef</c>, so that migrations can be added
///     without a running database or host configuration.
/// </summary>
internal sealed class TrustDesignTimeDbContextFactory : IDesignTimeDbContextFactory<TrustDbContext>
{
    private const string DesignTimeConnectionString = "Host=localhost;Database=nomoretears";

    public TrustDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TrustDbContext>()
            .UseNpgsql(DesignTimeConnectionString, npgsql => npgsql
                .MigrationsAssembly(typeof(AssemblyReference).Assembly.FullName)
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, TrustDbContext.Schema))
            .Options;

        return new TrustDbContext(options);
    }
}