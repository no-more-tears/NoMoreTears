using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace NoMoreTears.Shared.Postgres.Conventions;

/// <summary>
///     Converts every <see cref="DateTimeOffset"/> property to UTC before it is written or used as a query parameter.
/// </summary>
/// <remarks>
///     Npgsql maps <see cref="DateTimeOffset"/> to <c>timestamp with time zone</c> and rejects values with a non-zero offset,
///     so a value such as <c>2026-12-10T10:00:00+02:00</c> from a client would fail the request. The instant is kept,
///     only the offset is normalized. Properties that already have a value converter are left as they are.
///     The provider type does not change, so the model snapshot of migrations is not affected.
/// </remarks>
internal sealed class UtcDateTimeOffsetConvention : IModelFinalizingConvention
{
    private static readonly ValueConverter<DateTimeOffset, DateTimeOffset> Converter = new(
        value => value.ToUniversalTime(),
        value => value);

    /// <inheritdoc />
    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entityType in modelBuilder.Metadata.GetEntityTypes())
        {
            Apply(entityType);
        }
    }

    private static void Apply(IConventionTypeBase type)
    {
        foreach (var property in type.GetDeclaredProperties())
        {
            if (IsDateTimeOffset(property.ClrType)
                && property.GetValueConverter() is null
                && property.GetProviderClrType() is null)
            {
                property.Builder.HasConversion(Converter);
            }
        }

        foreach (var complexProperty in type.GetDeclaredComplexProperties())
        {
            Apply(complexProperty.ComplexType);
        }
    }

    private static bool IsDateTimeOffset(Type type) =>
        type == typeof(DateTimeOffset) || type == typeof(DateTimeOffset?);
}
