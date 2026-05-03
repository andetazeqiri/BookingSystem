using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Models
{
    public class HotelBookingContext : DbContext
    {
        public HotelBookingContext(DbContextOptions<HotelBookingContext> options) : base(options)
        {
        }

        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Room>()
                .HasOne(r => r.Hotel)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure indexes
            modelBuilder.Entity<Hotel>()
                .HasIndex(h => h.City);

            modelBuilder.Entity<Room>()
                .HasIndex(r => new { r.HotelId, r.RoomNumber })
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.RoomId, b.CheckInDate, b.CheckOutDate });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Room Types
            modelBuilder.Entity<RoomType>().HasData(
                new RoomType { Id = 1, Name = "Standard Single", Description = "Comfortable single room with basic amenities", MaxOccupancy = 1, BasePricePerNight = 80 },
                new RoomType { Id = 2, Name = "Standard Double", Description = "Spacious double room with modern amenities", MaxOccupancy = 2, BasePricePerNight = 120 },
                new RoomType { Id = 3, Name = "Deluxe Suite", Description = "Luxury suite with separate living area", MaxOccupancy = 4, BasePricePerNight = 250 },
                new RoomType { Id = 4, Name = "Executive Suite", Description = "Premium suite with executive amenities", MaxOccupancy = 4, BasePricePerNight = 350 },
                new RoomType { Id = 5, Name = "Family Room", Description = "Large room perfect for families", MaxOccupancy = 6, BasePricePerNight = 200 }
            );

            // Seed Hotels
            modelBuilder.Entity<Hotel>().HasData(
                new Hotel
                {
                    Id = 1,
                    Name = "Grand Plaza Hotel",
                    Address = "123 Main Street",
                    City = "New York",
                    Country = "USA",
                    Description = "Luxury hotel in the heart of Manhattan with world-class amenities and service.",
                    StarRating = 5,
                    PhoneNumber = "+1-212-555-0100",
                    Email = "info@grandplaza.com",
                    ImageUrl = "https://images.unsplash.com/photo-1564501049412-61c2a3083791?w=800&h=600&fit=crop&crop=center"
                },
                new Hotel
                {
                    Id = 2,
                    Name = "Seaside Resort & Spa",
                    Address = "456 Ocean Drive",
                    City = "Miami",
                    Country = "USA",
                    Description = "Beautiful beachfront resort with spa facilities and ocean views.",
                    StarRating = 4,
                    PhoneNumber = "+1-305-555-0200",
                    Email = "reservations@seasideresort.com",
                    ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=800&h=600&fit=crop&crop=center"
                },
                new Hotel
                {
                    Id = 3,
                    Name = "City Business Hotel",
                    Address = "789 Business Boulevard",
                    City = "Chicago",
                    Country = "USA",
                    Description = "Modern business hotel with conference facilities and downtown location.",
                    StarRating = 4,
                    PhoneNumber = "+1-312-555-0300",
                    Email = "bookings@citybusiness.com",
                    ImageUrl = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=800&h=600&fit=crop&crop=center"
                },
                new Hotel
                {
                    Id = 4,
                    Name = "Mountain View Lodge",
                    Address = "321 Alpine Way",
                    City = "Denver",
                    Country = "USA",
                    Description = "Cozy mountain lodge with stunning views and outdoor activities.",
                    StarRating = 3,
                    PhoneNumber = "+1-303-555-0400",
                    Email = "stay@mountainview.com",
                    ImageUrl = "https://images.unsplash.com/photo-1549294413-26f195200c16?w=800&h=600&fit=crop&crop=center"
                }
            );

            // Seed Rooms
            var rooms = new List<Room>();
            int roomId = 1;

            // Grand Plaza Hotel rooms
            for (int floor = 1; floor <= 10; floor++)
            {
                for (int roomNum = 1; roomNum <= 8; roomNum++)
                {
                    var roomNumber = $"{floor:D2}{roomNum:D2}";
                    var roomTypeId = floor <= 3 ? (roomNum <= 4 ? 1 : 2) : 
                                   floor <= 7 ? (roomNum <= 6 ? 2 : 3) : 4;
                    
                    rooms.Add(new Room
                    {
                        Id = roomId++,
                        RoomNumber = roomNumber,
                        HotelId = 1,
                        RoomTypeId = roomTypeId,
                        IsAvailable = true
                    });
                }
            }

            // Seaside Resort rooms
            for (int floor = 1; floor <= 6; floor++)
            {
                for (int roomNum = 1; roomNum <= 10; roomNum++)
                {
                    var roomNumber = $"{floor:D2}{roomNum:D2}";
                    var roomTypeId = roomNum <= 3 ? 2 : roomNum <= 7 ? 3 : 5;
                    
                    rooms.Add(new Room
                    {
                        Id = roomId++,
                        RoomNumber = roomNumber,
                        HotelId = 2,
                        RoomTypeId = roomTypeId,
                        IsAvailable = true
                    });
                }
            }

            // City Business Hotel rooms
            for (int floor = 1; floor <= 8; floor++)
            {
                for (int roomNum = 1; roomNum <= 6; roomNum++)
                {
                    var roomNumber = $"{floor:D2}{roomNum:D2}";
                    var roomTypeId = roomNum <= 2 ? 1 : roomNum <= 4 ? 2 : 3;
                    
                    rooms.Add(new Room
                    {
                        Id = roomId++,
                        RoomNumber = roomNumber,
                        HotelId = 3,
                        RoomTypeId = roomTypeId,
                        IsAvailable = true
                    });
                }
            }

            // Mountain View Lodge rooms
            for (int floor = 1; floor <= 4; floor++)
            {
                for (int roomNum = 1; roomNum <= 8; roomNum++)
                {
                    var roomNumber = $"{floor:D2}{roomNum:D2}";
                    var roomTypeId = roomNum <= 4 ? 2 : 5;
                    
                    rooms.Add(new Room
                    {
                        Id = roomId++,
                        RoomNumber = roomNumber,
                        HotelId = 4,
                        RoomTypeId = roomTypeId,
                        IsAvailable = true
                    });
                }
            }

            modelBuilder.Entity<Room>().HasData(rooms);

            // Seed Sample Customers
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Smith",
                    Email = "john.smith@email.com",
                    PhoneNumber = "+1-555-0101",
                    Address = "123 Customer Street, Customer City, CC 12345"
                },
                new Customer
                {
                    Id = 2,
                    FirstName = "Sarah",
                    LastName = "Johnson",
                    Email = "sarah.johnson@email.com",
                    PhoneNumber = "+1-555-0102",
                    Address = "456 Guest Avenue, Guest Town, GT 67890"
                }
            );

            // Seed sample bookings
            modelBuilder.Entity<Booking>().HasData(
                new Booking
                {
                    Id = 1,
                    RoomId = 1,
                    CustomerId = 1,
                    CheckInDate = new DateTime(2024, 12, 15),
                    CheckOutDate = new DateTime(2024, 12, 18),
                    NumberOfGuests = 2,
                    TotalAmount = 599.97m,
                    Status = BookingStatus.Confirmed,
                    BookingDate = new DateTime(2024, 11, 20),
                    SpecialRequests = "Late check-in requested"
                },
                new Booking
                {
                    Id = 2,
                    RoomId = 55,
                    CustomerId = 2,
                    CheckInDate = new DateTime(2024, 12, 20),
                    CheckOutDate = new DateTime(2024, 12, 23),
                    NumberOfGuests = 1,
                    TotalAmount = 359.97m,
                    Status = BookingStatus.Confirmed,
                    BookingDate = new DateTime(2024, 11, 18),
                    SpecialRequests = "High floor room preferred"
                }
            );
        }
    }
}