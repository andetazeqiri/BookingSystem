using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelBookingSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixedSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookingDate", "CheckInDate", "CheckOutDate", "NumberOfGuests", "TotalAmount" },
                values: new object[] { new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 599.97m });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookingDate", "CheckInDate", "CheckOutDate", "NumberOfGuests", "RoomId", "SpecialRequests", "TotalAmount" },
                values: new object[] { new DateTime(2024, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 55, "High floor room preferred", 359.97m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookingDate", "CheckInDate", "CheckOutDate", "NumberOfGuests", "TotalAmount" },
                values: new object[] { new DateTime(2025, 9, 17, 21, 31, 8, 611, DateTimeKind.Local).AddTicks(6210), new DateTime(2025, 9, 26, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 9, 29, 0, 0, 0, 0, DateTimeKind.Local), 1, 240m });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookingDate", "CheckInDate", "CheckOutDate", "NumberOfGuests", "RoomId", "SpecialRequests", "TotalAmount" },
                values: new object[] { new DateTime(2025, 9, 14, 21, 31, 8, 611, DateTimeKind.Local).AddTicks(6390), new DateTime(2025, 10, 3, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Local), 2, 61, "Ocean view room preferred", 480m });
        }
    }
}
