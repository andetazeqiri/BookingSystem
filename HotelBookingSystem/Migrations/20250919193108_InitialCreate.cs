using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelBookingSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hotels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Country = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    StarRating = table.Column<int>(type: "INTEGER", nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    MaxOccupancy = table.Column<int>(type: "INTEGER", nullable: false),
                    BasePricePerNight = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoomNumber = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    HotelId = table.Column<int>(type: "INTEGER", nullable: false),
                    RoomTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_Hotels_HotelId",
                        column: x => x.HotelId,
                        principalTable: "Hotels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rooms_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoomId = table.Column<int>(type: "INTEGER", nullable: false),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SpecialRequests = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "Email", "FirstName", "LastName", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "123 Customer Street, Customer City, CC 12345", "john.smith@email.com", "John", "Smith", "+1-555-0101" },
                    { 2, "456 Guest Avenue, Guest Town, GT 67890", "sarah.johnson@email.com", "Sarah", "Johnson", "+1-555-0102" }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Address", "City", "Country", "Description", "Email", "Name", "PhoneNumber", "StarRating" },
                values: new object[,]
                {
                    { 1, "123 Main Street", "New York", "USA", "Luxury hotel in the heart of Manhattan with world-class amenities and service.", "info@grandplaza.com", "Grand Plaza Hotel", "+1-212-555-0100", 5 },
                    { 2, "456 Ocean Drive", "Miami", "USA", "Beautiful beachfront resort with spa facilities and ocean views.", "reservations@seasideresort.com", "Seaside Resort & Spa", "+1-305-555-0200", 4 },
                    { 3, "789 Business Boulevard", "Chicago", "USA", "Modern business hotel with conference facilities and downtown location.", "bookings@citybusiness.com", "City Business Hotel", "+1-312-555-0300", 4 },
                    { 4, "321 Alpine Way", "Denver", "USA", "Cozy mountain lodge with stunning views and outdoor activities.", "stay@mountainview.com", "Mountain View Lodge", "+1-303-555-0400", 3 }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "BasePricePerNight", "Description", "MaxOccupancy", "Name" },
                values: new object[,]
                {
                    { 1, 80m, "Comfortable single room with basic amenities", 1, "Standard Single" },
                    { 2, 120m, "Spacious double room with modern amenities", 2, "Standard Double" },
                    { 3, 250m, "Luxury suite with separate living area", 4, "Deluxe Suite" },
                    { 4, 350m, "Premium suite with executive amenities", 4, "Executive Suite" },
                    { 5, 200m, "Large room perfect for families", 6, "Family Room" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "HotelId", "IsAvailable", "Notes", "RoomNumber", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, null, "0101", 1 },
                    { 2, 1, true, null, "0102", 1 },
                    { 3, 1, true, null, "0103", 1 },
                    { 4, 1, true, null, "0104", 1 },
                    { 5, 1, true, null, "0105", 2 },
                    { 6, 1, true, null, "0106", 2 },
                    { 7, 1, true, null, "0107", 2 },
                    { 8, 1, true, null, "0108", 2 },
                    { 9, 1, true, null, "0201", 1 },
                    { 10, 1, true, null, "0202", 1 },
                    { 11, 1, true, null, "0203", 1 },
                    { 12, 1, true, null, "0204", 1 },
                    { 13, 1, true, null, "0205", 2 },
                    { 14, 1, true, null, "0206", 2 },
                    { 15, 1, true, null, "0207", 2 },
                    { 16, 1, true, null, "0208", 2 },
                    { 17, 1, true, null, "0301", 1 },
                    { 18, 1, true, null, "0302", 1 },
                    { 19, 1, true, null, "0303", 1 },
                    { 20, 1, true, null, "0304", 1 },
                    { 21, 1, true, null, "0305", 2 },
                    { 22, 1, true, null, "0306", 2 },
                    { 23, 1, true, null, "0307", 2 },
                    { 24, 1, true, null, "0308", 2 },
                    { 25, 1, true, null, "0401", 2 },
                    { 26, 1, true, null, "0402", 2 },
                    { 27, 1, true, null, "0403", 2 },
                    { 28, 1, true, null, "0404", 2 },
                    { 29, 1, true, null, "0405", 2 },
                    { 30, 1, true, null, "0406", 2 },
                    { 31, 1, true, null, "0407", 3 },
                    { 32, 1, true, null, "0408", 3 },
                    { 33, 1, true, null, "0501", 2 },
                    { 34, 1, true, null, "0502", 2 },
                    { 35, 1, true, null, "0503", 2 },
                    { 36, 1, true, null, "0504", 2 },
                    { 37, 1, true, null, "0505", 2 },
                    { 38, 1, true, null, "0506", 2 },
                    { 39, 1, true, null, "0507", 3 },
                    { 40, 1, true, null, "0508", 3 },
                    { 41, 1, true, null, "0601", 2 },
                    { 42, 1, true, null, "0602", 2 },
                    { 43, 1, true, null, "0603", 2 },
                    { 44, 1, true, null, "0604", 2 },
                    { 45, 1, true, null, "0605", 2 },
                    { 46, 1, true, null, "0606", 2 },
                    { 47, 1, true, null, "0607", 3 },
                    { 48, 1, true, null, "0608", 3 },
                    { 49, 1, true, null, "0701", 2 },
                    { 50, 1, true, null, "0702", 2 },
                    { 51, 1, true, null, "0703", 2 },
                    { 52, 1, true, null, "0704", 2 },
                    { 53, 1, true, null, "0705", 2 },
                    { 54, 1, true, null, "0706", 2 },
                    { 55, 1, true, null, "0707", 3 },
                    { 56, 1, true, null, "0708", 3 },
                    { 57, 1, true, null, "0801", 4 },
                    { 58, 1, true, null, "0802", 4 },
                    { 59, 1, true, null, "0803", 4 },
                    { 60, 1, true, null, "0804", 4 },
                    { 61, 1, true, null, "0805", 4 },
                    { 62, 1, true, null, "0806", 4 },
                    { 63, 1, true, null, "0807", 4 },
                    { 64, 1, true, null, "0808", 4 },
                    { 65, 1, true, null, "0901", 4 },
                    { 66, 1, true, null, "0902", 4 },
                    { 67, 1, true, null, "0903", 4 },
                    { 68, 1, true, null, "0904", 4 },
                    { 69, 1, true, null, "0905", 4 },
                    { 70, 1, true, null, "0906", 4 },
                    { 71, 1, true, null, "0907", 4 },
                    { 72, 1, true, null, "0908", 4 },
                    { 73, 1, true, null, "1001", 4 },
                    { 74, 1, true, null, "1002", 4 },
                    { 75, 1, true, null, "1003", 4 },
                    { 76, 1, true, null, "1004", 4 },
                    { 77, 1, true, null, "1005", 4 },
                    { 78, 1, true, null, "1006", 4 },
                    { 79, 1, true, null, "1007", 4 },
                    { 80, 1, true, null, "1008", 4 },
                    { 81, 2, true, null, "0101", 2 },
                    { 82, 2, true, null, "0102", 2 },
                    { 83, 2, true, null, "0103", 2 },
                    { 84, 2, true, null, "0104", 3 },
                    { 85, 2, true, null, "0105", 3 },
                    { 86, 2, true, null, "0106", 3 },
                    { 87, 2, true, null, "0107", 3 },
                    { 88, 2, true, null, "0108", 5 },
                    { 89, 2, true, null, "0109", 5 },
                    { 90, 2, true, null, "0110", 5 },
                    { 91, 2, true, null, "0201", 2 },
                    { 92, 2, true, null, "0202", 2 },
                    { 93, 2, true, null, "0203", 2 },
                    { 94, 2, true, null, "0204", 3 },
                    { 95, 2, true, null, "0205", 3 },
                    { 96, 2, true, null, "0206", 3 },
                    { 97, 2, true, null, "0207", 3 },
                    { 98, 2, true, null, "0208", 5 },
                    { 99, 2, true, null, "0209", 5 },
                    { 100, 2, true, null, "0210", 5 },
                    { 101, 2, true, null, "0301", 2 },
                    { 102, 2, true, null, "0302", 2 },
                    { 103, 2, true, null, "0303", 2 },
                    { 104, 2, true, null, "0304", 3 },
                    { 105, 2, true, null, "0305", 3 },
                    { 106, 2, true, null, "0306", 3 },
                    { 107, 2, true, null, "0307", 3 },
                    { 108, 2, true, null, "0308", 5 },
                    { 109, 2, true, null, "0309", 5 },
                    { 110, 2, true, null, "0310", 5 },
                    { 111, 2, true, null, "0401", 2 },
                    { 112, 2, true, null, "0402", 2 },
                    { 113, 2, true, null, "0403", 2 },
                    { 114, 2, true, null, "0404", 3 },
                    { 115, 2, true, null, "0405", 3 },
                    { 116, 2, true, null, "0406", 3 },
                    { 117, 2, true, null, "0407", 3 },
                    { 118, 2, true, null, "0408", 5 },
                    { 119, 2, true, null, "0409", 5 },
                    { 120, 2, true, null, "0410", 5 },
                    { 121, 2, true, null, "0501", 2 },
                    { 122, 2, true, null, "0502", 2 },
                    { 123, 2, true, null, "0503", 2 },
                    { 124, 2, true, null, "0504", 3 },
                    { 125, 2, true, null, "0505", 3 },
                    { 126, 2, true, null, "0506", 3 },
                    { 127, 2, true, null, "0507", 3 },
                    { 128, 2, true, null, "0508", 5 },
                    { 129, 2, true, null, "0509", 5 },
                    { 130, 2, true, null, "0510", 5 },
                    { 131, 2, true, null, "0601", 2 },
                    { 132, 2, true, null, "0602", 2 },
                    { 133, 2, true, null, "0603", 2 },
                    { 134, 2, true, null, "0604", 3 },
                    { 135, 2, true, null, "0605", 3 },
                    { 136, 2, true, null, "0606", 3 },
                    { 137, 2, true, null, "0607", 3 },
                    { 138, 2, true, null, "0608", 5 },
                    { 139, 2, true, null, "0609", 5 },
                    { 140, 2, true, null, "0610", 5 },
                    { 141, 3, true, null, "0101", 1 },
                    { 142, 3, true, null, "0102", 1 },
                    { 143, 3, true, null, "0103", 2 },
                    { 144, 3, true, null, "0104", 2 },
                    { 145, 3, true, null, "0105", 3 },
                    { 146, 3, true, null, "0106", 3 },
                    { 147, 3, true, null, "0201", 1 },
                    { 148, 3, true, null, "0202", 1 },
                    { 149, 3, true, null, "0203", 2 },
                    { 150, 3, true, null, "0204", 2 },
                    { 151, 3, true, null, "0205", 3 },
                    { 152, 3, true, null, "0206", 3 },
                    { 153, 3, true, null, "0301", 1 },
                    { 154, 3, true, null, "0302", 1 },
                    { 155, 3, true, null, "0303", 2 },
                    { 156, 3, true, null, "0304", 2 },
                    { 157, 3, true, null, "0305", 3 },
                    { 158, 3, true, null, "0306", 3 },
                    { 159, 3, true, null, "0401", 1 },
                    { 160, 3, true, null, "0402", 1 },
                    { 161, 3, true, null, "0403", 2 },
                    { 162, 3, true, null, "0404", 2 },
                    { 163, 3, true, null, "0405", 3 },
                    { 164, 3, true, null, "0406", 3 },
                    { 165, 3, true, null, "0501", 1 },
                    { 166, 3, true, null, "0502", 1 },
                    { 167, 3, true, null, "0503", 2 },
                    { 168, 3, true, null, "0504", 2 },
                    { 169, 3, true, null, "0505", 3 },
                    { 170, 3, true, null, "0506", 3 },
                    { 171, 3, true, null, "0601", 1 },
                    { 172, 3, true, null, "0602", 1 },
                    { 173, 3, true, null, "0603", 2 },
                    { 174, 3, true, null, "0604", 2 },
                    { 175, 3, true, null, "0605", 3 },
                    { 176, 3, true, null, "0606", 3 },
                    { 177, 3, true, null, "0701", 1 },
                    { 178, 3, true, null, "0702", 1 },
                    { 179, 3, true, null, "0703", 2 },
                    { 180, 3, true, null, "0704", 2 },
                    { 181, 3, true, null, "0705", 3 },
                    { 182, 3, true, null, "0706", 3 },
                    { 183, 3, true, null, "0801", 1 },
                    { 184, 3, true, null, "0802", 1 },
                    { 185, 3, true, null, "0803", 2 },
                    { 186, 3, true, null, "0804", 2 },
                    { 187, 3, true, null, "0805", 3 },
                    { 188, 3, true, null, "0806", 3 },
                    { 189, 4, true, null, "0101", 2 },
                    { 190, 4, true, null, "0102", 2 },
                    { 191, 4, true, null, "0103", 2 },
                    { 192, 4, true, null, "0104", 2 },
                    { 193, 4, true, null, "0105", 5 },
                    { 194, 4, true, null, "0106", 5 },
                    { 195, 4, true, null, "0107", 5 },
                    { 196, 4, true, null, "0108", 5 },
                    { 197, 4, true, null, "0201", 2 },
                    { 198, 4, true, null, "0202", 2 },
                    { 199, 4, true, null, "0203", 2 },
                    { 200, 4, true, null, "0204", 2 },
                    { 201, 4, true, null, "0205", 5 },
                    { 202, 4, true, null, "0206", 5 },
                    { 203, 4, true, null, "0207", 5 },
                    { 204, 4, true, null, "0208", 5 },
                    { 205, 4, true, null, "0301", 2 },
                    { 206, 4, true, null, "0302", 2 },
                    { 207, 4, true, null, "0303", 2 },
                    { 208, 4, true, null, "0304", 2 },
                    { 209, 4, true, null, "0305", 5 },
                    { 210, 4, true, null, "0306", 5 },
                    { 211, 4, true, null, "0307", 5 },
                    { 212, 4, true, null, "0308", 5 },
                    { 213, 4, true, null, "0401", 2 },
                    { 214, 4, true, null, "0402", 2 },
                    { 215, 4, true, null, "0403", 2 },
                    { 216, 4, true, null, "0404", 2 },
                    { 217, 4, true, null, "0405", 5 },
                    { 218, 4, true, null, "0406", 5 },
                    { 219, 4, true, null, "0407", 5 },
                    { 220, 4, true, null, "0408", 5 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "BookingDate", "CheckInDate", "CheckOutDate", "CustomerId", "NumberOfGuests", "RoomId", "SpecialRequests", "Status", "TotalAmount" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 17, 21, 31, 8, 611, DateTimeKind.Local).AddTicks(6210), new DateTime(2025, 9, 26, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 9, 29, 0, 0, 0, 0, DateTimeKind.Local), 1, 1, 1, "Late check-in requested", 1, 240m },
                    { 2, new DateTime(2025, 9, 14, 21, 31, 8, 611, DateTimeKind.Local).AddTicks(6390), new DateTime(2025, 10, 3, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Local), 2, 2, 61, "Ocean view room preferred", 1, 480m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CustomerId",
                table: "Bookings",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId_CheckInDate_CheckOutDate",
                table: "Bookings",
                columns: new[] { "RoomId", "CheckInDate", "CheckOutDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Hotels_City",
                table: "Hotels",
                column: "City");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_HotelId_RoomNumber",
                table: "Rooms",
                columns: new[] { "HotelId", "RoomNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Hotels");

            migrationBuilder.DropTable(
                name: "RoomTypes");
        }
    }
}
