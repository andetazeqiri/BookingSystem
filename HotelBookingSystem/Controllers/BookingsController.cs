using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Models;

namespace HotelBookingSystem.Controllers;

public class BookingsController : Controller
{
    private readonly HotelBookingContext _context;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(HotelBookingContext context, ILogger<BookingsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: Bookings/Create?roomId=1&checkIn=2024-01-01&checkOut=2024-01-03&guests=2
    public async Task<IActionResult> Create(int roomId, DateTime checkIn, DateTime checkOut, int guests)
    {
        var room = await _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Hotel)
            .FirstOrDefaultAsync(r => r.Id == roomId);

        if (room == null)
        {
            return NotFound("Room not found.");
        }

        // Verify room is still available
        var isAvailable = IsRoomAvailable(room, checkIn, checkOut);
        if (!isAvailable)
        {
            TempData["Error"] = "Sorry, this room is no longer available for the selected dates.";
            return RedirectToAction("Index", "Home");
        }

        var durationDays = (checkOut - checkIn).Days;
        var totalPrice = room.RoomType.BasePricePerNight * durationDays;

        var model = new CreateBookingViewModel
        {
            RoomId = roomId,
            RoomNumber = room.RoomNumber,
            RoomTypeName = room.RoomType.Name,
            HotelName = room.Hotel.Name,
            HotelImageUrl = room.Hotel.ImageUrl,
            CheckInDate = checkIn,
            CheckOutDate = checkOut,
            NumberOfGuests = guests,
            DurationDays = durationDays,
            PricePerNight = room.RoomType.BasePricePerNight,
            TotalAmount = totalPrice
        };

        return View(model);
    }

    // POST: Bookings/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            // Reload room details for the view
            await PopulateRoomDetailsAsync(model);
            return View(model);
        }

        var room = await _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Hotel)
            .FirstOrDefaultAsync(r => r.Id == model.RoomId);

        if (room == null)
        {
            ModelState.AddModelError("", "Room not found.");
            return View(model);
        }

        // Double-check availability
        var isAvailable = IsRoomAvailable(room, model.CheckInDate, model.CheckOutDate);
        if (!isAvailable)
        {
            ModelState.AddModelError("", "Sorry, this room is no longer available for the selected dates.");
            await PopulateRoomDetailsAsync(model);
            return View(model);
        }

        // Check if customer exists or create new one
        var existingCustomer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Email.ToLower() == model.Email.ToLower());

        Customer customer;
        if (existingCustomer != null)
        {
            // Update existing customer details
            existingCustomer.FirstName = model.FirstName;
            existingCustomer.LastName = model.LastName;
            existingCustomer.PhoneNumber = model.PhoneNumber;
            customer = existingCustomer;
        }
        else
        {
            // Create new customer
            customer = new Customer
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };
            _context.Customers.Add(customer);
        }

        // Create booking
        var booking = new Booking
        {
            Room = room,
            Customer = customer,
            CheckInDate = model.CheckInDate,
            CheckOutDate = model.CheckOutDate,
            NumberOfGuests = model.NumberOfGuests,
            TotalAmount = model.TotalAmount,
            Status = BookingStatus.Confirmed,
            BookingDate = DateTime.Now
        };

        _context.Bookings.Add(booking);

        try
        {
            await _context.SaveChangesAsync();
            TempData["Success"] = "Your booking has been confirmed successfully!";
            return RedirectToAction("Details", new { id = booking.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking");
            ModelState.AddModelError("", "An error occurred while processing your booking. Please try again.");
            await PopulateRoomDetailsAsync(model);
            return View(model);
        }
    }

    // GET: Bookings/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings
            .Include(b => b.Room)
            .ThenInclude(r => r.RoomType)
            .Include(b => b.Room)
            .ThenInclude(r => r.Hotel)
            .Include(b => b.Customer)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound();
        }

        var model = new BookingDetailsViewModel
        {
            BookingId = booking.Id,
            BookingReference = $"BK{booking.Id:D6}",
            Status = booking.Status,
            BookingDate = booking.BookingDate,
            CheckInDate = booking.CheckInDate,
            CheckOutDate = booking.CheckOutDate,
            NumberOfGuests = booking.NumberOfGuests,
            TotalAmount = booking.TotalAmount,
            RoomNumber = booking.Room.RoomNumber,
            RoomTypeName = booking.Room.RoomType.Name,
            HotelName = booking.Room.Hotel.Name,
            HotelAddress = $"{booking.Room.Hotel.Address}, {booking.Room.Hotel.City}, {booking.Room.Hotel.Country}",
            HotelImageUrl = booking.Room.Hotel.ImageUrl,
            CustomerName = booking.Customer.FullName,
            CustomerEmail = booking.Customer.Email,
            CustomerPhone = booking.Customer.PhoneNumber
        };

        return View(model);
    }

    // GET: Bookings/Manage?email=customer@email.com
    public async Task<IActionResult> Manage(string? searchEmail)
    {
        var model = new ManageBookingsViewModel
        {
            SearchEmail = searchEmail
        };

        if (!string.IsNullOrEmpty(searchEmail))
        {
            var customer = await _context.Customers
                .Include(c => c.Bookings)
                .ThenInclude(b => b.Room)
                .ThenInclude(r => r.RoomType)
                .Include(c => c.Bookings)
                .ThenInclude(b => b.Room)
                .ThenInclude(r => r.Hotel)
                .FirstOrDefaultAsync(c => c.Email.ToLower() == searchEmail.ToLower());

            if (customer != null)
            {
                model.Bookings = customer.Bookings.OrderByDescending(b => b.BookingDate).Select(b => new BookingDetailsViewModel
                {
                    BookingId = b.Id,
                    BookingReference = $"BK{b.Id:D6}",
                    Status = b.Status,
                    BookingDate = b.BookingDate,
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    NumberOfGuests = b.NumberOfGuests,
                    DurationDays = (b.CheckOutDate - b.CheckInDate).Days,
                    TotalAmount = b.TotalAmount,
                    RoomNumber = b.Room.RoomNumber,
                    RoomTypeName = b.Room.RoomType.Name,
                    HotelName = b.Room.Hotel.Name,
                    HotelAddress = $"{b.Room.Hotel.Address}, {b.Room.Hotel.City}, {b.Room.Hotel.Country}",
                    HotelImageUrl = b.Room.Hotel.ImageUrl,
                    CustomerName = customer.FullName,
                    CustomerEmail = customer.Email,
                    CustomerPhone = customer.PhoneNumber
                }).ToList();
            }
        }

        return View(model);
    }

    // POST: Bookings/Cancel/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            TempData["Warning"] = "This booking is already cancelled.";
            return RedirectToAction("Details", new { id });
        }

        if (booking.CheckInDate <= DateTime.Today)
        {
            TempData["Error"] = "Cannot cancel bookings for today or past dates.";
            return RedirectToAction("Details", new { id });
        }

        booking.Status = BookingStatus.Cancelled;

        try
        {
            await _context.SaveChangesAsync();
            TempData["Success"] = "Booking has been cancelled successfully.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling booking {BookingId}", id);
            TempData["Error"] = "An error occurred while cancelling the booking. Please try again.";
        }

        return RedirectToAction("Details", new { id });
    }

    private bool IsRoomAvailable(Room room, DateTime checkIn, DateTime checkOut)
    {
        if (!room.IsAvailable)
            return false;

        var conflictingBookings = _context.Bookings
            .Where(b => b.RoomId == room.Id &&
                       b.Status != BookingStatus.Cancelled &&
                       ((b.CheckInDate <= checkIn && b.CheckOutDate > checkIn) ||
                        (b.CheckInDate < checkOut && b.CheckOutDate >= checkOut) ||
                        (b.CheckInDate >= checkIn && b.CheckOutDate <= checkOut)))
            .Any();

        return !conflictingBookings;
    }

    private async Task PopulateRoomDetailsAsync(CreateBookingViewModel model)
    {
        var room = await _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Hotel)
            .FirstOrDefaultAsync(r => r.Id == model.RoomId);

        if (room != null)
        {
            model.RoomNumber = room.RoomNumber;
            model.RoomTypeName = room.RoomType.Name;
            model.HotelName = room.Hotel.Name;
            model.HotelImageUrl = room.Hotel.ImageUrl;
            model.PricePerNight = room.RoomType.BasePricePerNight;
            model.DurationDays = (model.CheckOutDate - model.CheckInDate).Days;
            model.TotalAmount = room.RoomType.BasePricePerNight * model.DurationDays;
        }
    }
}