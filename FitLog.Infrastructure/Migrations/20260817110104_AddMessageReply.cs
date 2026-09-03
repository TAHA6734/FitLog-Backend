using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageReply : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReplyToMessageId",
                table: "Messages_kayra",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_kayra_ReplyToMessageId",
                table: "Messages_kayra",
                column: "ReplyToMessageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_kayra_Messages_kayra_ReplyToMessageId",
                table: "Messages_kayra",
                column: "ReplyToMessageId",
                principalTable: "Messages_kayra",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_kayra_Messages_kayra_ReplyToMessageId",
                table: "Messages_kayra");

            migrationBuilder.DropIndex(
                name: "IX_Messages_kayra_ReplyToMessageId",
                table: "Messages_kayra");

            migrationBuilder.DropColumn(
                name: "ReplyToMessageId",
                table: "Messages_kayra");
        }
    }
}
