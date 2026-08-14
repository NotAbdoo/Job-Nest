using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobNest.DAL.Migrations
{
    /// <inheritdoc />
    public partial class INtialCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 12, 5, 46, 16, 326, DateTimeKind.Utc).AddTicks(6596));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 12, 5, 46, 16, 326, DateTimeKind.Utc).AddTicks(7289));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 12, 5, 46, 16, 326, DateTimeKind.Utc).AddTicks(7291));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 12, 5, 46, 16, 326, DateTimeKind.Utc).AddTicks(7292));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 12, 5, 46, 16, 326, DateTimeKind.Utc).AddTicks(7293));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 12, 5, 46, 16, 326, DateTimeKind.Utc).AddTicks(7294));

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "IconName", "Name" },
                values: new object[] { 7, new DateTime(2026, 8, 12, 5, 46, 16, 326, DateTimeKind.Utc).AddTicks(7304), "Other categories not listed above", "others", "Others" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 6, 7, 6, 39, 343, DateTimeKind.Utc).AddTicks(1505));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 6, 7, 6, 39, 343, DateTimeKind.Utc).AddTicks(2208));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 6, 7, 6, 39, 343, DateTimeKind.Utc).AddTicks(2211));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 6, 7, 6, 39, 343, DateTimeKind.Utc).AddTicks(2212));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 6, 7, 6, 39, 343, DateTimeKind.Utc).AddTicks(2213));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 8, 6, 7, 6, 39, 343, DateTimeKind.Utc).AddTicks(2214));
        }
    }
}
