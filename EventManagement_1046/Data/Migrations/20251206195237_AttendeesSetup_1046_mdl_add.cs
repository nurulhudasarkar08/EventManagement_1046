using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventManagement_1046.Data.Migrations
{
    /// <inheritdoc />
    public partial class AttendeesSetup_1046_mdl_add : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 1,
                column: "Date",
                value: new DateTime(2025, 12, 13, 19, 52, 36, 271, DateTimeKind.Utc).AddTicks(626));

            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 2,
                column: "Date",
                value: new DateTime(2025, 12, 16, 19, 52, 36, 271, DateTimeKind.Utc).AddTicks(1284));

            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 3,
                column: "Date",
                value: new DateTime(2025, 12, 21, 19, 52, 36, 271, DateTimeKind.Utc).AddTicks(1288));

            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 4,
                column: "Date",
                value: new DateTime(2025, 12, 26, 19, 52, 36, 271, DateTimeKind.Utc).AddTicks(1290));

            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 5,
                column: "Date",
                value: new DateTime(2025, 12, 31, 19, 52, 36, 271, DateTimeKind.Utc).AddTicks(1291));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 1,
                column: "Date",
                value: new DateTime(2025, 12, 13, 19, 51, 59, 827, DateTimeKind.Utc).AddTicks(5384));

            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 2,
                column: "Date",
                value: new DateTime(2025, 12, 16, 19, 51, 59, 827, DateTimeKind.Utc).AddTicks(6028));

            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 3,
                column: "Date",
                value: new DateTime(2025, 12, 21, 19, 51, 59, 827, DateTimeKind.Utc).AddTicks(6032));

            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 4,
                column: "Date",
                value: new DateTime(2025, 12, 26, 19, 51, 59, 827, DateTimeKind.Utc).AddTicks(6033));

            migrationBuilder.UpdateData(
                table: "Events_1046",
                keyColumn: "Id",
                keyValue: 5,
                column: "Date",
                value: new DateTime(2025, 12, 31, 19, 51, 59, 827, DateTimeKind.Utc).AddTicks(6035));
        }
    }
}
