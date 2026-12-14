using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventEase.Migrations
{
    /// <inheritdoc />
    public partial class FixDynamicSeedDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2026, 6, 11, 17, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2026, 11, 21, 2, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 18, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 1,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2026, 5, 13, 22, 7, 18, 104, DateTimeKind.Local).AddTicks(1538), new DateTime(2026, 5, 12, 22, 7, 18, 103, DateTimeKind.Local).AddTicks(679) });

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 2,
                columns: new[] { "EndDate", "StartDate" },
                values: new object[] { new DateTime(2026, 5, 22, 22, 7, 18, 104, DateTimeKind.Local).AddTicks(2204), new DateTime(2026, 5, 21, 22, 7, 18, 104, DateTimeKind.Local).AddTicks(2199) });
        }
    }
}
