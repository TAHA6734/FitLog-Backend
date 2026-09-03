using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMessaging : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Conversations_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserOneId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserTwoId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastMessageAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conversations_kayra_Users_kayra_UserOneId",
                        column: x => x.UserOneId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversations_kayra_Users_kayra_UserTwoId",
                        column: x => x.UserTwoId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Messages_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ConversationId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SenderId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MediaUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_kayra_Conversations_kayra_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Messages_kayra_Users_kayra_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_kayra_UserOneId",
                table: "Conversations_kayra",
                column: "UserOneId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_kayra_UserTwoId",
                table: "Conversations_kayra",
                column: "UserTwoId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_kayra_ConversationId",
                table: "Messages_kayra",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_kayra_SenderId",
                table: "Messages_kayra",
                column: "SenderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Messages_kayra");

            migrationBuilder.DropTable(
                name: "Conversations_kayra");
        }
    }
}
