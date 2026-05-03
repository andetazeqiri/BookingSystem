using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelBookingSystem.Models
{
    public class SearchHotelsViewModel
    {
        [Display(Name = "Destination (City)")]
        public string? City { get; set; }

        [Required(ErrorMessage = "Check-in date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-in Date")]
        public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Check-out date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-out Date")]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(2);

        [Range(1, 10, ErrorMessage = "Number of guests must be between 1 and 10")]
        [Display(Name = "Number of Guests")]
        public int NumberOfGuests { get; set; } = 1;

        [Display(Name = "Room Type")]
        public int? RoomTypeId { get; set; }

        [Display(Name = "Minimum Star Rating")]
        public int? MinStarRating { get; set; }

        // Results
        public List<HotelSearchResultViewModel> SearchResults { get; set; } = new List<HotelSearchResultViewModel>();

        // For dropdowns
        public IEnumerable<SelectListItem> RoomTypes { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> StarRatings { get; set; } = new List<SelectListItem>();
    }

    public class HotelSearchResultViewModel
    {
        public int HotelId { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public int StarRating { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public List<AvailableRoomViewModel> AvailableRooms { get; set; } = new List<AvailableRoomViewModel>();
        public decimal MinPrice { get; set; }
        public bool HasAvailability { get; set; }
    }

    public class AvailableRoomViewModel
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public string? RoomTypeDescription { get; set; }
        public int MaxOccupancy { get; set; }
        public decimal PricePerNight { get; set; }
        public decimal TotalPrice { get; set; }
        public int DurationDays { get; set; }
    }

    public class HotelRoomsViewModel
    {
        public Hotel Hotel { get; set; } = new();
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public int DurationDays { get; set; }
        public List<AvailableRoomViewModel> AvailableRooms { get; set; } = new();
    }

    public class CreateBookingViewModel
    {
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Check-in date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-in Date")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Check-out date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-out Date")]
        public DateTime CheckOutDate { get; set; }

        [Range(1, 10, ErrorMessage = "Number of guests must be between 1 and 10")]
        [Display(Name = "Number of Guests")]
        public int NumberOfGuests { get; set; }

        [StringLength(1000, ErrorMessage = "Special requests cannot exceed 1000 characters")]
        [Display(Name = "Special Requests")]
        public string? SpecialRequests { get; set; }

        // Customer Information
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        public string? Address { get; set; }

        // Room and Hotel details (read-only for display)
        public string HotelName { get; set; } = string.Empty;
        public string? HotelImageUrl { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public decimal TotalAmount { get; set; }
        public int DurationDays { get; set; }
    }

    public class BookingDetailsViewModel
    {
        public int BookingId { get; set; }
        public string BookingReference { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public BookingStatus Status { get; set; }

        // Customer Information
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }

        // Booking Details
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public int DurationDays { get; set; }
        public decimal TotalAmount { get; set; }
        public string? SpecialRequests { get; set; }

        // Hotel and Room Information
        public string HotelName { get; set; } = string.Empty;
        public string HotelAddress { get; set; } = string.Empty;
        public string HotelCity { get; set; } = string.Empty;
        public int HotelStarRating { get; set; }
        public string? HotelPhone { get; set; }
        public string? HotelEmail { get; set; }
        public string? HotelImageUrl { get; set; }

        public string RoomNumber { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public string? RoomTypeDescription { get; set; }
        public int MaxOccupancy { get; set; }
        
        // Calculated properties
        public bool CanCancel => Status != BookingStatus.Cancelled && CheckInDate > DateTime.Today;
    }

    public class ManageBookingsViewModel
    {
        [Display(Name = "Search by Email")]
        public string? SearchEmail { get; set; }

        [Display(Name = "Booking Status")]
        public BookingStatus? StatusFilter { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "From Date")]
        public DateTime? FromDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "To Date")]
        public DateTime? ToDate { get; set; }

        public List<BookingDetailsViewModel> Bookings { get; set; } = new List<BookingDetailsViewModel>();

        // For dropdowns
        public IEnumerable<SelectListItem> StatusOptions { get; set; } = new List<SelectListItem>();
    }
}