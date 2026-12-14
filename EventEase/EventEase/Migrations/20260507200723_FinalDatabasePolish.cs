using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventEase.Migrations
{
    /// <inheritdoc />
    public partial class FinalDatabasePolish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Events_EventId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Venues_VenueId",
                table: "Bookings");

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "Description", "EndDate", "ImageUrl", "Name", "StartDate" },
                values: new object[,]
                {
                    { 1, "Annual corporate strategy and shareholder meeting.", new DateTime(2026, 5, 13, 22, 7, 18, 104, DateTimeKind.Local).AddTicks(1538), null, "Business Meeting", new DateTime(2026, 5, 12, 22, 7, 18, 103, DateTimeKind.Local).AddTicks(679) },
                    { 2, "End of year high school formal celebration.", new DateTime(2026, 5, 22, 22, 7, 18, 104, DateTimeKind.Local).AddTicks(2204), null, "Matric Dance", new DateTime(2026, 5, 21, 22, 7, 18, 104, DateTimeKind.Local).AddTicks(2199) }
                });

            migrationBuilder.InsertData(
                table: "Venues",
                columns: new[] { "VenueId", "Capacity", "Description", "ImageUrl", "IsAvailable", "Location", "Name" },
                values: new object[,]
                {
                    { 1, 2000, "Premier convention center for international exhibitions.", "https://images.unsplash.com/photo-1519167758481-83f550bb49b3?w=800", true, "Johannesburg, South Africa", "Sandton ICC" },
                    { 2, 1500, "World-class event space with coastal views.", "https://images.unsplash.com/photo-1533174072545-7a4b6ad7a6c3?w=800", true, "Durban, KwaZulu-Natal", "Durban ICC Centre" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Events_EventId",
                table: "Bookings",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "EventId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Venues_VenueId",
                table: "Bookings",
                column: "VenueId",
                principalTable: "Venues",
                principalColumn: "VenueId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Events_EventId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Venues_VenueId",
                table: "Bookings");

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Venues",
                keyColumn: "VenueId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Venues",
                keyColumn: "VenueId",
                keyValue: 2);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Events_EventId",
                table: "Bookings",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "EventId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Venues_VenueId",
                table: "Bookings",
                column: "VenueId",
                principalTable: "Venues",
                principalColumn: "VenueId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
