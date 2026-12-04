using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NoMoreTears.Modules.Requests.Domain.Aggregates;
using NoMoreTears.Shared.Postgres.Extensions;

namespace NoMoreTears.Modules.Requests.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Entity type configuration for <see cref="ClosedIncident"/>.
/// </summary>
public sealed class ClosedIncidentConfiguration : IEntityTypeConfiguration<ClosedIncident>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ClosedIncident> builder)
    {
        builder.ToTable("ClosedIncidents");

        builder.ConfigureAuditableEntity<ClosedIncident, Guid>();

        builder.Property(incident => incident.RequestId).IsRequired();
        builder.Property(incident => incident.ClosedAt).IsRequired();
    }
}
