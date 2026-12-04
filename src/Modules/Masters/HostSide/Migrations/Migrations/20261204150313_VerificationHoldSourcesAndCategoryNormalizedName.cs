using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoMoreTears.Modules.Masters.HostSide.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class VerificationHoldSourcesAndCategoryNormalizedName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Masters_IsAvailable",
                schema: "masters",
                table: "Masters");

            migrationBuilder.DropIndex(
                name: "IX_Masters_Verification",
                schema: "masters",
                table: "Masters");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Name",
                schema: "masters",
                table: "Categories");

            migrationBuilder.AddColumn<string>(
                name: "NormalizedName",
                schema: "masters",
                table: "Categories",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            // Backfill before the unique index is created; names that differ only in case must be renamed first.
            migrationBuilder.Sql("UPDATE masters.\"Categories\" SET \"NormalizedName\" = upper(\"Name\");");

            migrationBuilder.CreateTable(
                name: "MasterVerificationHolds",
                schema: "masters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MeasureId = table.Column<Guid>(type: "uuid", nullable: true),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    PlacedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    MasterId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterVerificationHolds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterVerificationHolds_Masters_MasterId",
                        column: x => x.MasterId,
                        principalSchema: "masters",
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Existing holds become manual holds before the old columns are dropped.
            migrationBuilder.Sql(
                "INSERT INTO masters.\"MasterVerificationHolds\" (\"Id\", \"MeasureId\", \"Reason\", \"PlacedAt\", \"MasterId\") " +
                "SELECT gen_random_uuid(), NULL, \"VerificationHoldReason\", COALESCE(\"VerificationHoldPlacedAt\", now()), \"Id\" " +
                "FROM masters.\"Masters\" WHERE \"VerificationHoldReason\" IS NOT NULL;");

            migrationBuilder.DropColumn(
                name: "VerificationHoldPlacedAt",
                schema: "masters",
                table: "Masters");

            migrationBuilder.DropColumn(
                name: "VerificationHoldReason",
                schema: "masters",
                table: "Masters");

            migrationBuilder.CreateIndex(
                name: "IX_Masters_Verification_SubmittedAt_CreatedAt_Id",
                schema: "masters",
                table: "Masters",
                columns: new[] { "Verification", "SubmittedAt", "CreatedAt", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_NormalizedName",
                schema: "masters",
                table: "Categories",
                column: "NormalizedName",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MasterVerificationHolds_MasterId_MeasureId",
                schema: "masters",
                table: "MasterVerificationHolds",
                columns: new[] { "MasterId", "MeasureId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MasterVerificationHolds",
                schema: "masters");

            migrationBuilder.DropIndex(
                name: "IX_Masters_Verification_SubmittedAt_CreatedAt_Id",
                schema: "masters",
                table: "Masters");

            migrationBuilder.DropIndex(
                name: "IX_Categories_NormalizedName",
                schema: "masters",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "NormalizedName",
                schema: "masters",
                table: "Categories");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "VerificationHoldPlacedAt",
                schema: "masters",
                table: "Masters",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificationHoldReason",
                schema: "masters",
                table: "Masters",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Masters_IsAvailable",
                schema: "masters",
                table: "Masters",
                column: "IsAvailable");

            migrationBuilder.CreateIndex(
                name: "IX_Masters_Verification",
                schema: "masters",
                table: "Masters",
                column: "Verification");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                schema: "masters",
                table: "Categories",
                column: "Name",
                unique: true,
                filter: "\"IsDeleted\" = false");
        }
    }
}
