using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace NoMoreTears.Shared.Postgres.Conventions;

/// <summary>
///     Adds <see cref="UtcDateTimeOffsetConvention"/> to the model of every context configured by <c>DbContextForge</c>,
///     so module contexts do not have to repeat it in <c>ConfigureConventions</c>.
/// </summary>
internal sealed class UtcDateTimeOffsetOptionsExtension : IDbContextOptionsExtension
{
    /// <inheritdoc />
    public DbContextOptionsExtensionInfo Info => field ??= new ExtensionInfo(this);

    /// <inheritdoc />
    public void ApplyServices(IServiceCollection services) =>
        new EntityFrameworkServicesBuilder(services)
            .TryAdd<IConventionSetPlugin, UtcDateTimeOffsetConventionSetPlugin>();

    /// <inheritdoc />
    public void Validate(IDbContextOptions options)
    {
    }

    private sealed class ExtensionInfo(IDbContextOptionsExtension extension)
        : DbContextOptionsExtensionInfo(extension)
    {
        public override bool IsDatabaseProvider => false;

        public override string LogFragment => "UtcDateTimeOffset ";

        public override int GetServiceProviderHashCode() => 0;

        public override bool ShouldUseSameServiceProvider(DbContextOptionsExtensionInfo other) =>
            other is ExtensionInfo;

        public override void PopulateDebugInfo(IDictionary<string, string> debugInfo) =>
            debugInfo["NoMoreTears:UtcDateTimeOffset"] = "1";
    }
}

/// <summary>
///     Registers <see cref="UtcDateTimeOffsetConvention"/> in the convention set of the context.
/// </summary>
internal sealed class UtcDateTimeOffsetConventionSetPlugin : IConventionSetPlugin
{
    /// <inheritdoc />
    public ConventionSet ModifyConventions(ConventionSet conventionSet)
    {
        conventionSet.ModelFinalizingConventions.Add(new UtcDateTimeOffsetConvention());
        return conventionSet;
    }
}
