using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPinnedConversations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PinnedConversations_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ConversationId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PinnedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PinnedConversations_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PinnedConversations_kayra_Conversations_kayra_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PinnedConversations_kayra_Users_kayra_UserId",
                        column: x => x.UserId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PinnedConversations_kayra_ConversationId",
                table: "PinnedConversations_kayra",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_PinnedConversations_kayra_UserId_ConversationId",
                table: "PinnedConversations_kayra",
                columns: new[] { "UserId", "ConversationId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PinnedConversations_kayra");
        }
    }
}
