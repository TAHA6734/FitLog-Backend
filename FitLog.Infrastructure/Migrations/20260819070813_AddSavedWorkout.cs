using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSavedWorkout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SavedWorkouts_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkoutId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedWorkouts_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SavedWorkouts_kayra_Users_kayra_UserId",
                        column: x => x.UserId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SavedWorkouts_kayra_Workouts_kayra_WorkoutId",
                        column: x => x.WorkoutId,
                        principalTable: "Workouts_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SavedWorkouts_kayra_UserId_WorkoutId",
                table: "SavedWorkouts_kayra",
                columns: new[] { "UserId", "WorkoutId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SavedWorkouts_kayra_WorkoutId",
                table: "SavedWorkouts_kayra",
                column: "WorkoutId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavedWorkouts_kayra");
        }
    }
}
