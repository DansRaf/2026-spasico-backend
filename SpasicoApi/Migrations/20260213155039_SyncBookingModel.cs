using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpasicoApi.Migrations
{
    /// <inheritdoc />
    public partial class SyncBookingModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                column: "BookingDate",
                value: new DateTime(2026, 2, 13, 22, 50, 37, 958, DateTimeKind.Local).AddTicks(217));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                column: "BookingDate",
                value: new DateTime(2026, 2, 14, 22, 50, 37, 964, DateTimeKind.Local).AddTicks(5116));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                column: "BookingDate",
                value: new DateTime(2026, 2, 13, 22, 45, 57, 777, DateTimeKind.Local).AddTicks(5476));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                column: "BookingDate",
                value: new DateTime(2026, 2, 14, 22, 45, 57, 782, DateTimeKind.Local).AddTicks(5693));
        }
    }
}
