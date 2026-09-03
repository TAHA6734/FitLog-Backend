using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLog.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tags_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags_kayra", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ProfilePhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrentStreak = table.Column<int>(type: "int", nullable: false),
                    LongestStreak = table.Column<int>(type: "int", nullable: false),
                    LastWorkoutDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users_kayra", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Follows_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FollowerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FollowingId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Follows_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Follows_kayra_Users_kayra_FollowerId",
                        column: x => x.FollowerId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Follows_kayra_Users_kayra_FollowingId",
                        column: x => x.FollowingId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Workouts_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Duration = table.Column<TimeSpan>(type: "time", nullable: true),
                    Distance = table.Column<double>(type: "float", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workouts_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Workouts_kayra_Users_kayra_UserId",
                        column: x => x.UserId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkoutId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_kayra_Users_kayra_UserId",
                        column: x => x.UserId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comments_kayra_Workouts_kayra_WorkoutId",
                        column: x => x.WorkoutId,
                        principalTable: "Workouts_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Likes_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkoutId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Likes_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Likes_kayra_Users_kayra_UserId",
                        column: x => x.UserId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Likes_kayra_Workouts_kayra_WorkoutId",
                        column: x => x.WorkoutId,
                        principalTable: "Workouts_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonelRecords_kayra",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkoutId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<double>(type: "float", nullable: false),
                    AchievedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonelRecords_kayra", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonelRecords_kayra_Users_kayra_UserId",
                        column: x => x.UserId,
                        principalTable: "Users_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonelRecords_kayra_Workouts_kayra_WorkoutId",
                        column: x => x.WorkoutId,
                        principalTable: "Workouts_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkoutTags_kayra",
                columns: table => new
                {
                    WorkoutId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TagId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkoutTags_kayra", x => new { x.WorkoutId, x.TagId });
                    table.ForeignKey(
                        name: "FK_WorkoutTags_kayra_Tags_kayra_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkoutTags_kayra_Workouts_kayra_WorkoutId",
                        column: x => x.WorkoutId,
                        principalTable: "Workouts_kayra",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_kayra_UserId",
                table: "Comments_kayra",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_kayra_WorkoutId",
                table: "Comments_kayra",
                column: "WorkoutId");

            migrationBuilder.CreateIndex(
                name: "IX_Follows_kayra_FollowerId_FollowingId",
                table: "Follows_kayra",
                columns: new[] { "FollowerId", "FollowingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Follows_kayra_FollowingId",
                table: "Follows_kayra",
                column: "FollowingId");

            migrationBuilder.CreateIndex(
                name: "IX_Likes_kayra_UserId_WorkoutId",
                table: "Likes_kayra",
                columns: new[] { "UserId", "WorkoutId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Likes_kayra_WorkoutId",
                table: "Likes_kayra",
                column: "WorkoutId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelRecords_kayra_UserId",
                table: "PersonelRecords_kayra",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelRecords_kayra_WorkoutId",
                table: "PersonelRecords_kayra",
                column: "WorkoutId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_kayra_Email",
                table: "Users_kayra",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_kayra_Username",
                table: "Users_kayra",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Workouts_kayra_UserId",
                table: "Workouts_kayra",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutTags_kayra_TagId",
                table: "WorkoutTags_kayra",
                column: "TagId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments_kayra");

            migrationBuilder.DropTable(
                name: "Follows_kayra");

            migrationBuilder.DropTable(
                name: "Likes_kayra");

            migrationBuilder.DropTable(
                name: "PersonelRecords_kayra");

            migrationBuilder.DropTable(
                name: "WorkoutTags_kayra");

            migrationBuilder.DropTable(
                name: "Tags_kayra");

            migrationBuilder.DropTable(
                name: "Workouts_kayra");

            migrationBuilder.DropTable(
                name: "Users_kayra");
        }
    }
}
