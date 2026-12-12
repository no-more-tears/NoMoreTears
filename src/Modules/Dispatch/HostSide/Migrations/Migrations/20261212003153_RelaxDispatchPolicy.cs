using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoMoreTears.Modules.Dispatch.HostSide.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class RelaxDispatchPolicy : Migration
    {
        private static readonly Guid PolicyId = new("01937a4e-6c00-7b1a-9d2e-3f4a5b6c7d8e");

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // New version of the dispatch parameters (DispatchPolicy.CreateDefault) that is more lenient to masters,
            // newcomers above all. The previous version stays in the table as the audit trail.
            var effectiveFrom = new DateTimeOffset(2026, 12, 12, 0, 0, 0, TimeSpan.Zero);

            migrationBuilder.InsertData(
                schema: "dispatch",
                table: "Policies",
                columns: new[]
                {
                    "Id", "ReputationWeight", "ProximityWeight", "ReliabilityWeight", "FairnessWeight",
                    "RepublicationBonus", "RestrictionPenalty", "Waves", "NewcomerShare", "NewcomerCompletedRequestsThreshold",
                    "ActiveRequestsLimit", "CooldownAfterRefusal", "AcceptanceAttemptsPerMinute", "ThrottledAcceptanceInterval",
                    "EffectiveFrom", "CreatedAt", "LastUpdatedAt", "IsDeleted", "DeletedAt"
                },
                columnTypes: new[]
                {
                    "uuid", "double precision", "double precision", "double precision", "double precision",
                    "double precision", "double precision", "jsonb", "double precision", "integer",
                    "integer", "interval", "integer", "interval",
                    "timestamp with time zone", "timestamp with time zone", "timestamp with time zone", "boolean", "timestamp with time zone"
                },
                values: new object[]
                {
                    PolicyId, 0.35, 0.25, 0.25, 0.15,
                    0.10, 0.20,
                    "[{\"number\":1,\"topShare\":0.3,\"minimumCandidates\":5,\"window\":\"00:05:00\"},"
                        + "{\"number\":2,\"topShare\":0.6,\"minimumCandidates\":0,\"window\":\"00:10:00\"},"
                        + "{\"number\":3,\"topShare\":1,\"minimumCandidates\":0,\"window\":null}]",
                    0.30, 10,
                    5, TimeSpan.FromMinutes(10), 20, TimeSpan.FromMinutes(5),
                    effectiveFrom, effectiveFrom, null, false, null
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dispatch",
                table: "Policies",
                keyColumn: "Id",
                keyColumnType: "uuid",
                keyValue: PolicyId);
        }
    }
}
