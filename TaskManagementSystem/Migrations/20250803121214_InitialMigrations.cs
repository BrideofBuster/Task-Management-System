using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Priority = table.Column<string>(type: "TEXT", nullable: false),
                    AssigneeId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatorId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", nullable: false),
                    Password = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssigneeId", "CreatedAt", "CreatorId", "Description", "Priority", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 8, 2, 12, 0, 0, 0, DateTimeKind.Utc), 1, "Initialize backend and frontend", "HIGH", "DONE", "Setup project", new DateTime(2025, 8, 2, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 2, new DateTime(2025, 8, 2, 12, 0, 0, 0, DateTimeKind.Utc), 1, "Create dashboard layout", "MEDIUM", "IN_PROGRESS", "Design UI", new DateTime(2025, 8, 2, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, 1, new DateTime(2025, 8, 2, 12, 0, 0, 0, DateTimeKind.Utc), 1, "Setup JWT authentication", "HIGH", "TODO", "Implement authentication", new DateTime(2025, 8, 2, 12, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 2, 12, 0, 0, 0, DateTimeKind.Utc), "admin@example.com", "$2a$11$q998zSoKJBJT8kt19upiIOrs0htviEl2oy1un5of6fNktOzpbC.TS", "ADMIN", "admin" },
                    { 2, new DateTime(2025, 8, 2, 12, 0, 0, 0, DateTimeKind.Utc), "user@example.com", "$2a$11$de3biCuZudCvynHfkDlXf.8S2CccxLHRcT9e447aLyMF1eUTfKFUm", "USER", "user" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
