using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStoryTextAndMusic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DurationSeconds",
                table: "Story_kayra",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "MusicStartSeconds",
                table: "Story_kayra",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MusicUrl",
                table: "Story_kayra",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TextColor",
                table: "Story_kayra",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TextContent",
                table: "Story_kayra",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TextFontFamily",
                table: "Story_kayra",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TextFontSize",
                table: "Story_kayra",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TextPositionXPercent",
                table: "Story_kayra",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "TextPositionYPercent",
                table: "Story_kayra",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationSeconds",
                table: "Story_kayra");

            migrationBuilder.DropColumn(
                name: "MusicStartSeconds",
                table: "Story_kayra");

            migrationBuilder.DropColumn(
                name: "MusicUrl",
                table: "Story_kayra");

            migrationBuilder.DropColumn(
                name: "TextColor",
                table: "Story_kayra");

            migrationBuilder.DropColumn(
                name: "TextContent",
                table: "Story_kayra");

            migrationBuilder.DropColumn(
                name: "TextFontFamily",
                table: "Story_kayra");

            migrationBuilder.DropColumn(
                name: "TextFontSize",
                table: "Story_kayra");

            migrationBuilder.DropColumn(
                name: "TextPositionXPercent",
                table: "Story_kayra");

            migrationBuilder.DropColumn(
                name: "TextPositionYPercent",
                table: "Story_kayra");
        }
    }
}
