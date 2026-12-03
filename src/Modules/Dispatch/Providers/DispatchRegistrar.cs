using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NoMoreTears.Modules.Dispatch.Applications.Services;
using NoMoreTears.Modules.Dispatch.Applications.Services.Abstractions;
using NoMoreTears.Modules.Dispatch.Applications.Services.Messaging;
using NoMoreTears.Modules.Dispatch.Domain.Aggregates;
using NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.Configurators;
using NoMoreTears.Modules.Dispatch.Infrastructures.DataAccess.DbContexts;
using NoMoreTears.Shared.CQS.Registration;
using NoMoreTears.Shared.HostSide.Endpoints.Registration;
using NoMoreTears.Shared.Postgres.Configurations;
using NoMoreTears.Shared.Postgres.Extensions;
using NoMoreTears.Shared.Postgres.Registration;
using NoMoreTears.Shared.RabbitMq.Registration;
using NoMoreTears.Shared.RabbitMq.Registration.Configuration;
using HandlersAssembly = NoMoreTears.Modules.Dispatch.Applications.Handlers.AssemblyReference;

namespace NoMoreTears.Modules.Dispatch.Providers;

/// <summary>
///     Registrar for the Dispatch module: every layer can be registered separately or all together.
/// </summary>
public static class DispatchRegistrar
{
    /// <summary>
    ///     Root configuration section of the module.
    /// </summary>
    public const string SectionName = "Dispatch";

    /// <summary>
    ///     Prefix of the RabbitMQ queues of the module.
    /// </summary>
    public const string EndpointPrefix = "dispatch";

    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Registers data access <see cref="DispatchDbContext"/>.
        /// </summary>
        public IServiceCollection AddDispatchDataAccess(Action<DbContextBlueprint> draft)
        {
            ArgumentNullException.ThrowIfNull(draft);

            services
                .AddSingleton(new DispatchDbContextDraft(draft))
                .AddModulePostgres<DispatchDbContext, DispatchDbContextForge>(postgres => postgres
                    .AddRepository<Distribution, Guid>()
                    .AddRepository<Master, Guid>()
                    .AddRepository<DispatchPolicy, Guid>()
                    .AddTransactionalScope(HandlersAssembly.Assembly));

            return services;
        }

        /// <summary>
        ///     Registers application services.
        /// </summary>
        public IServiceCollection AddDispatchServices()
        {
            services.TryAddSingleton(TimeProvider.System);

            services
                .AddScoped<IDistributionService, DistributionService>()
                .AddScoped<IFeedService, FeedService>()
                .AddScoped<IMasterService, MasterService>()
                .AddScoped<IPolicyService, PolicyService>();

            return services;
        }

        /// <summary>
        ///     Registers handlers with authorization, validation, performance tracking and transactions.
        /// </summary>
        public IServiceCollection AddDispatchHandlers()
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
        public IServiceCollection AddDispatchApplications()
        {
            return services
                .AddDispatchServices()
                .AddDispatchHandlers();
        }

        /// <summary>
        ///     Registers HTTP endpoints of the module.
        /// </summary>
        public IServiceCollection AddDispatchEndpoints()
        {
            return services.AddEndpoints(HostSide.Endpoints.AssemblyReference.Assembly);
        }

        /// <summary>
        ///     Describes the messaging of the module on the shared bus of the host.
        /// </summary>
        public IServiceCollection AddDispatchMessaging(Action<RabbitMqModuleBuilder<IDispatchOutbox>>? consumers = null)
        {
            return services.AddRabbitMqModule<IDispatchOutbox>(EndpointPrefix, module =>
            {
                module.UsePostgresOutbox<IDispatchOutbox, DispatchDbContext>();
                consumers?.Invoke(module);
            });
        }
    }
}