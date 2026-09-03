using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkoutTypeSpecificFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomStat",
                table: "WorkoutTemplates_kayra",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DistanceMeters",
                table: "WorkoutTemplates_kayra",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FocusArea",
                table: "WorkoutTemplates_kayra",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Reps",
                table: "WorkoutTemplates_kayra",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sets",
                table: "WorkoutTemplates_kayra",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WeightKg",
                table: "WorkoutTemplates_kayra",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomStat",
                table: "Workouts_kayra",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DistanceMeters",
                table: "Workouts_kayra",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FocusArea",
                table: "Workouts_kayra",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Reps",
                table: "Workouts_kayra",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sets",
                table: "Workouts_kayra",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WeightKg",
                table: "Workouts_kayra",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomStat",
                table: "WorkoutTemplates_kayra");

            migrationBuilder.DropColumn(
                name: "DistanceMeters",
                table: "WorkoutTemplates_kayra");

            migrationBuilder.DropColumn(
                name: "FocusArea",
                table: "WorkoutTemplates_kayra");

            migrationBuilder.DropColumn(
                name: "Reps",
                table: "WorkoutTemplates_kayra");

            migrationBuilder.DropColumn(
                name: "Sets",
                table: "WorkoutTemplates_kayra");

            migrationBuilder.DropColumn(
                name: "WeightKg",
                table: "WorkoutTemplates_kayra");

            migrationBuilder.DropColumn(
                name: "CustomStat",
                table: "Workouts_kayra");

            migrationBuilder.DropColumn(
                name: "DistanceMeters",
                table: "Workouts_kayra");

            migrationBuilder.DropColumn(
                name: "FocusArea",
                table: "Workouts_kayra");

            migrationBuilder.DropColumn(
                name: "Reps",
                table: "Workouts_kayra");

            migrationBuilder.DropColumn(
                name: "Sets",
                table: "Workouts_kayra");

            migrationBuilder.DropColumn(
                name: "WeightKg",
                table: "Workouts_kayra");
        }
    }
}
