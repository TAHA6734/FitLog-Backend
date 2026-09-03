using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPersonalRecordUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PersonelRecords_kayra_UserId",
                table: "PersonelRecords_kayra");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelRecords_kayra_UserId_Type",
                table: "PersonelRecords_kayra",
                columns: new[] { "UserId", "Type" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PersonelRecords_kayra_UserId_Type",
                table: "PersonelRecords_kayra");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelRecords_kayra_UserId",
                table: "PersonelRecords_kayra",
                column: "UserId");
        }
    }
}
