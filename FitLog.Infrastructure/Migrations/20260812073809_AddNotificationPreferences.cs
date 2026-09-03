using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationPreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NotificationPreferences_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NotifyOnLike = table.Column<bool>(type: "bit", nullable: false),
                    NotifyOnComment = table.Column<bool>(type: "bit", nullable: false),
                    NotifyOnFollow = table.Column<bool>(type: "bit", nullable: false),
                    NotifyOnMention = table.Column<bool>(type: "bit", nullable: false),
                    NotifyOnMessage = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationPreferences_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotificationPreferences_kayra_Users_kayra_UserId",
                        column: x => x.UserId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationPreferences_kayra_UserId",
                table: "NotificationPreferences_kayra",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotificationPreferences_kayra");
        }
    }
}
