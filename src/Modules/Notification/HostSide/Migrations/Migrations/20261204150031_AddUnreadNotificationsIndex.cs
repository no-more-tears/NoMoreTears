using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoMoreTears.Modules.Notification.HostSide.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddUnreadNotificationsIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Notifications_RecipientId_Unread",
                schema: "notification",
                table: "Notifications",
                column: "RecipientId",
                filter: "\"ReadAt\" IS NULL AND \"IsDeleted\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Notifications_RecipientId_Unread",
                schema: "notification",
                table: "Notifications");
        }
    }
}
