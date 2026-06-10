using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SpendGuard.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Activities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Limits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    LimitAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Period = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Limits", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Activities",
                columns: new[] { "Id", "Amount", "Category", "Date", "Description" },
                values: new object[,]
                {
                    { 1, 4500m, "Food & Dining", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chicken Republic" },
                    { 2, 3200m, "Food & Dining", new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Cold Stone" },
                    { 3, 8500m, "Food & Dining", new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Domino's Pizza" },
                    { 4, 12000m, "Food & Dining", new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Shoprite Groceries" },
                    { 5, 1800m, "Food & Dining", new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Mama Put" },
                    { 6, 9000m, "Food & Dining", new DateTime(2026, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc), "KFC" },
                    { 7, 5500m, "Transport", new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Bolt rides" },
                    { 8, 8000m, "Transport", new DateTime(2026, 6, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Fuel" },
                    { 9, 4700m, "Transport", new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Bus fares" },
                    { 10, 5500m, "Entertainment", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Netflix & Showmax" },
                    { 11, 6000m, "Entertainment", new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Cinema tickets" },
                    { 12, 3500m, "Entertainment", new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Spotify" },
                    { 13, 3000m, "Entertainment", new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Gaming credits" },
                    { 14, 7500m, "Shopping", new DateTime(2026, 6, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Jumia order" },
                    { 15, 6000m, "Shopping", new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Balogun market" }
                });

            migrationBuilder.InsertData(
                table: "Limits",
                columns: new[] { "Id", "Category", "CreatedAt", "LimitAmount", "Period" },
                values: new object[,]
                {
                    { 1, "Food & Dining", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), 50000m, "monthly" },
                    { 2, "Transport", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), 20000m, "monthly" },
                    { 3, "Entertainment", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), 15000m, "monthly" },
                    { 4, "Shopping", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), 30000m, "monthly" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Limits_Category",
                table: "Limits",
                column: "Category",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Activities");

            migrationBuilder.DropTable(
                name: "Limits");
        }
    }
}
