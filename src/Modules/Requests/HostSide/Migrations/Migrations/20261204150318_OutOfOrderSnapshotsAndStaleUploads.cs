using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoMoreTears.Modules.Requests.HostSide.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class OutOfOrderSnapshotsAndStaleUploads : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "NameChangedAt",
                schema: "requests",
                table: "ServiceCategories",
                type: "timestamp with time zone",
                nullable: true);

            // Existing names are as recent as their snapshot, so an older out-of-order rename cannot overwrite them.
            migrationBuilder.Sql("UPDATE requests.\"ServiceCategories\" SET \"NameChangedAt\" = \"SnapshotAt\";");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                schema: "requests",
                table: "ServiceCategories",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                schema: "requests",
                table: "MasterAccesses",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                schema: "requests",
                table: "ClientRestrictions",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.CreateTable(
                name: "ClosedIncidents",
                schema: "requests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClosedIncidents", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MediaUploads_Status_CreatedAt",
                schema: "requests",
                table: "MediaUploads",
                columns: new[] { "Status", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClosedIncidents",
                schema: "requests");

            migrationBuilder.DropIndex(
                name: "IX_MediaUploads_Status_CreatedAt",
                schema: "requests",
                table: "MediaUploads");

            migrationBuilder.DropColumn(
                name: "NameChangedAt",
                schema: "requests",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "xmin",
                schema: "requests",
                table: "ServiceCategories");

            migrationBuilder.DropColumn(
                name: "xmin",
                schema: "requests",
                table: "MasterAccesses");

            migrationBuilder.DropColumn(
                name: "xmin",
                schema: "requests",
                table: "ClientRestrictions");
        }
    }
}
