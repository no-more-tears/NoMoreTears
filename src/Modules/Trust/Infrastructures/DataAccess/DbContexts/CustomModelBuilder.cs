using Microsoft.EntityFrameworkCore;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts.Configurations;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts;

public static class CustomModelBuilder
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema(TrustDbContext.Schema)
            .ApplyConfiguration(new ReviewConfiguration())
            .ApplyConfiguration(new ReputationConfiguration())
            .ApplyConfiguration(new RequestRecordConfiguration())
            .ApplyConfiguration(new IncidentConfiguration())
            .ApplyConfiguration(new SanctionConfiguration())
            .ApplyConfiguration(new TemporaryMeasureConfiguration())
            .ApplyConfiguration(new EvidenceUploadConfiguration())
            .AddTransactionalOutbox()
            .ApplySoftDeleteQueryFilter();
    }
}