using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NoMoreTears.Modules.Trust.Applications.Services;
using NoMoreTears.Modules.Trust.Applications.Services.Abstractions;
using NoMoreTears.Modules.Trust.Applications.Services.Configuration;
using NoMoreTears.Modules.Trust.Applications.Services.Messaging;
using NoMoreTears.Modules.Trust.Domain.Aggregates;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.Configurators;
using NoMoreTears.Modules.Trust.Infrastructures.DataAccess.DbContexts;
using NoMoreTears.Shared.CQS.Registration;
using NoMoreTears.Shared.FileStorage.Registration;
using NoMoreTears.Shared.HostSide.Endpoints.Registration;
using NoMoreTears.Shared.Postgres.Configurations;
using NoMoreTears.Shared.Postgres.Extensions;
using NoMoreTears.Shared.Postgres.Registration;
using NoMoreTears.Shared.RabbitMq.Registration;
using NoMoreTears.Shared.RabbitMq.Registration.Configuration;
using HandlersAssembly = NoMoreTears.Modules.Trust.Applications.Handlers.AssemblyReference;

namespace NoMoreTears.Modules.Trust.Providers;

/// <summary>
///     Registration of the layers of the Trust module.
/// </summary>
public static class TrustRegistrar
{
    public const string SectionName = "Trust";

    public const string EndpointPrefix = "trust";

    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Registers the database context, repositories and the transactional scope.
        /// </summary>
        public IServiceCollection AddTrustDataAccess(Action<DbContextBlueprint> draft)
        {
            ArgumentNullException.ThrowIfNull(draft);

            services
                .AddSingleton(new TrustDbContextDraft(draft))
                .AddModulePostgres<TrustDbContext, TrustDbContextForge>(postgres => postgres
                    .AddRepository<Review, Guid>()
                    .AddRepository<Reputation, Guid>()
                    .AddRepository<RequestRecord, Guid>()
                    .AddRepository<Incident, Guid>()
                    .AddRepository<Sanction, Guid>()
                    .AddRepository<TemporaryMeasure, Guid>()
                    .AddRepository<EvidenceUpload, Guid>()
                    .AddTransactionalScope(HandlersAssembly.Assembly));

            return services;
        }

        /// <summary>
        ///     Registers application services and the object storage of evidence.
        /// </summary>
        public IServiceCollection AddTrustServices(IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);

            services
                .AddOptions<TrustStorageOptions>()
                .Bind(configuration.GetSection(SectionName).GetSection(TrustStorageOptions.SectionName));

            services.TryAddSingleton(TimeProvider.System);

            services
                .AddFileStorage(configuration)
                .AddScoped<IReviewService, ReviewService>()
                .AddScoped<IReputationService, ReputationService>()
                .AddScoped<IIncidentService, IncidentService>()
                .AddScoped<ISanctionService, SanctionService>()
                .AddScoped<IMeasureService, MeasureService>()
                .AddScoped<ISignalService, SignalService>()
                .AddScoped<IEvidenceUploadService, EvidenceUploadService>();

            return services;
        }

        /// <summary>
        ///     Registers handlers with authorization, validation, performance tracking and transactions.
        /// </summary>
        public IServiceCollection AddTrustHandlers()
        {
            return services.AddCqs(options => options
                .FromAssembly(HandlersAssembly.Assembly)
                .UseAuthorization()
                .UseValidation()
                .UsePerformanceTracking()
                .UseTransactions());
        }

        /// <summary>
        ///     Registers application services and handlers.
        /// </summary>
        public IServiceCollection AddTrustApplications(IConfiguration configuration)
        {
            return services
                .AddTrustServices(configuration)
                .AddTrustHandlers();
        }

        /// <summary>
        ///     Registers the Minimal API endpoints of the module.
        /// </summary>
        public IServiceCollection AddTrustEndpoints()
        {
            return services.AddEndpoints(HostSide.Endpoints.AssemblyReference.Assembly);
        }

        /// <summary>
        ///     Registers the bus of the module with the outbox and, in consumer hosts, the consumers.
        /// </summary>
        public IServiceCollection AddTrustMessaging(Action<RabbitMqModuleBuilder<ITrustOutbox>>? consumers = null)
        {
            return services.AddRabbitMqModule<ITrustOutbox>(EndpointPrefix, module =>
            {
                module.UsePostgresOutbox<ITrustOutbox, TrustDbContext>();
                consumers?.Invoke(module);
            });
        }
    }
}