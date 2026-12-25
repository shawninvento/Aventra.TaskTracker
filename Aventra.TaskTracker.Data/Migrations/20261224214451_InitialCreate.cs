using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Aventra.TaskTracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "t_project",
                columns: table => new
                {
                    project_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime", nullable: false),
                    status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_project", x => x.project_id);
                });

            migrationBuilder.CreateTable(
                name: "t_user",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    created_date = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_user", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "t_project_task",
                columns: table => new
                {
                    project_task_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    project_id = table.Column<int>(type: "int", nullable: false),
                    title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime", nullable: false),
                    status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_project_task", x => x.project_task_id);
                    table.ForeignKey(
                        name: "FK_t_project_task_t_project_project_id",
                        column: x => x.project_id,
                        principalTable: "t_project",
                        principalColumn: "project_id");
                });

            migrationBuilder.CreateTable(
                name: "t_user_password",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "int", nullable: false),
                    password_salt = table.Column<byte[]>(type: "varbinary(64)", maxLength: 64, nullable: false),
                    password_hash = table.Column<byte[]>(type: "varbinary(64)", maxLength: 64, nullable: false),
                    iterations = table.Column<int>(type: "int", nullable: false),
                    hash_algorithm = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_t_user_password", x => x.user_id);
                    table.ForeignKey(
                        name: "FK_t_user_password_t_user_user_id",
                        column: x => x.user_id,
                        principalTable: "t_user",
                        principalColumn: "user_id");
                });

            migrationBuilder.InsertData(
                table: "t_project",
                columns: new[] { "project_id", "created_date", "description", "status", "title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Description of project 1", 0, "Example project 1" },
                    { 2, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Description of project 2", 0, "Example project 2" },
                    { 3, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Description of project 3", 0, "Example project 3" },
                    { 4, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Description of project 4", 0, "Example project 4" },
                    { 5, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Description of project 5", 0, "Example project 5" }
                });

            migrationBuilder.InsertData(
                table: "t_project_task",
                columns: new[] { "project_task_id", "created_date", "description", "project_id", "status", "title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, 0, "Example project 1 - Task 1" },
                    { 2, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, 0, "Example project 1 - Task 2" },
                    { 3, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, 0, "Example project 1 - Task 3" },
                    { 4, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, 0, "Example project 1 - Task 4" },
                    { 5, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 1, 0, "Example project 1 - Task 5" },
                    { 6, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 2, 0, "Example project 2 - Task 1" },
                    { 7, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 2, 0, "Example project 2 - Task 2" },
                    { 8, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 2, 0, "Example project 2 - Task 3" },
                    { 9, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 2, 0, "Example project 2 - Task 4" },
                    { 10, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 2, 0, "Example project 2 - Task 5" },
                    { 11, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, 0, "Example project 3 - Task 1" },
                    { 12, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, 0, "Example project 3 - Task 2" },
                    { 13, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, 0, "Example project 3 - Task 3" },
                    { 14, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, 0, "Example project 3 - Task 4" },
                    { 15, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 3, 0, "Example project 3 - Task 5" },
                    { 16, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 4, 0, "Example project 4 - Task 1" },
                    { 17, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 4, 0, "Example project 4 - Task 2" },
                    { 18, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 4, 0, "Example project 4 - Task 3" },
                    { 19, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 4, 0, "Example project 4 - Task 4" },
                    { 20, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 4, 0, "Example project 4 - Task 5" },
                    { 21, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 5, 0, "Example project 5 - Task 1" },
                    { 22, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 5, 0, "Example project 5 - Task 2" },
                    { 23, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 5, 0, "Example project 5 - Task 3" },
                    { 24, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 5, 0, "Example project 5 - Task 4" },
                    { 25, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, 5, 0, "Example project 5 - Task 5" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_t_project_task_project_id",
                table: "t_project_task",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "IX_t_user_user_name",
                table: "t_user",
                column: "user_name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "t_project_task");

            migrationBuilder.DropTable(
                name: "t_user_password");

            migrationBuilder.DropTable(
                name: "t_project");

            migrationBuilder.DropTable(
                name: "t_user");
        }
    }
}
