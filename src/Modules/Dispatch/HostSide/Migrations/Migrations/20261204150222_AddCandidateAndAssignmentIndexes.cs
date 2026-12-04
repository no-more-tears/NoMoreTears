using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoMoreTears.Modules.Dispatch.HostSide.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddCandidateAndAssignmentIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Masters_IsAvailable",
                schema: "dispatch",
                table: "Masters");

            migrationBuilder.CreateIndex(
                name: "IX_Masters_CategoryIds",
                schema: "dispatch",
                table: "Masters",
                column: "CategoryIds")
                .Annotation("Npgsql:IndexMethod", "gin");

            migrationBuilder.CreateIndex(
                name: "IX_MasterFinishedAssignments_RequestId",
                schema: "dispatch",
                table: "MasterFinishedAssignments",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterActiveAssignments_RequestId",
                schema: "dispatch",
                table: "MasterActiveAssignments",
                column: "RequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Masters_CategoryIds",
                schema: "dispatch",
                table: "Masters");

            migrationBuilder.DropIndex(
                name: "IX_MasterFinishedAssignments_RequestId",
                schema: "dispatch",
                table: "MasterFinishedAssignments");

            migrationBuilder.DropIndex(
                name: "IX_MasterActiveAssignments_RequestId",
                schema: "dispatch",
                table: "MasterActiveAssignments");

            migrationBuilder.CreateIndex(
                name: "IX_Masters_IsAvailable",
                schema: "dispatch",
                table: "Masters",
                column: "IsAvailable");
        }
    }
}
