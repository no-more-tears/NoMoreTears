using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoMoreTears.Modules.Trust.HostSide.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddEvidenceCleanupAndReviewIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EvidenceUploads_OwnerId",
                schema: "trust",
                table: "EvidenceUploads");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_Status_CreatedAt",
                schema: "trust",
                table: "Reviews",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EvidenceUploads_CreatedAt_Unattached",
                schema: "trust",
                table: "EvidenceUploads",
                column: "CreatedAt",
                filter: "\"IncidentId\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EvidenceUploads_OwnerId_CreatedAt_Unattached",
                schema: "trust",
                table: "EvidenceUploads",
                columns: new[] { "OwnerId", "CreatedAt" },
                filter: "\"IncidentId\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reviews_Status_CreatedAt",
                schema: "trust",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_EvidenceUploads_CreatedAt_Unattached",
                schema: "trust",
                table: "EvidenceUploads");

            migrationBuilder.DropIndex(
                name: "IX_EvidenceUploads_OwnerId_CreatedAt_Unattached",
                schema: "trust",
                table: "EvidenceUploads");

            migrationBuilder.CreateIndex(
                name: "IX_EvidenceUploads_OwnerId",
                schema: "trust",
                table: "EvidenceUploads",
                column: "OwnerId");
        }
    }
}
