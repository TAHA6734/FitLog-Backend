using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReposts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reposts_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkoutId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reposts_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reposts_kayra_Users_kayra_UserId",
                        column: x => x.UserId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reposts_kayra_Workouts_kayra_WorkoutId",
                        column: x => x.WorkoutId,
                        principalTable: "Workouts_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reposts_kayra_UserId_WorkoutId",
                table: "Reposts_kayra",
                columns: new[] { "UserId", "WorkoutId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reposts_kayra_WorkoutId",
                table: "Reposts_kayra",
                column: "WorkoutId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reposts_kayra");
        }
    }
}
