using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Models;

namespace HotelBookingSystem.Controllers;

public class HotelsController : Controller
{
    private readonly HotelBookingContext _context;

    public HotelsController(HotelBookingContext context)
    {
        _context = context;
    }

    // GET: Hotels
    public async Task<IActionResult> Index()
    {
        var hotels = await _context.Hotels.OrderBy(h => h.Name).ToListAsync();
        return View(hotels);
    }

    // GET: Hotels/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hotel = await _context.Hotels
            .Include(h => h.Rooms)
            .ThenInclude(r => r.RoomType)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hotel == null)
        {
            return NotFound();
        }

        return View(hotel);
    }

    // GET: Hotels/Rooms/5?checkIn=2024-01-01&checkOut=2024-01-03&guests=2
    public async Task<IActionResult> Rooms(int? id, DateTime? checkIn, DateTime? checkOut, int guests = 1)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hotel = await _context.Hotels
            .Include(h => h.Rooms)
            .ThenInclude(r => r.RoomType)
            .Include(h => h.Rooms)
            .ThenInclude(r => r.Bookings)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hotel == null)
        {
            return NotFound();
        }

        // Set default dates if not provided
        if (!checkIn.HasValue || !checkOut.HasValue)
        {
            checkIn = DateTime.Today.AddDays(1);
            checkOut = DateTime.Today.AddDays(2);
        }

        var availableRooms = GetAvailableRooms(hotel, checkIn.Value, checkOut.Value, guests);
        var durationDays = (checkOut.Value - checkIn.Value).Days;

        var model = new HotelRoomsViewModel
        {
            Hotel = hotel,
            CheckInDate = checkIn.Value,
            CheckOutDate = checkOut.Value,
            NumberOfGuests = guests,
            DurationDays = durationDays,
            AvailableRooms = availableRooms.Select(r => new AvailableRoomViewModel
            {
                RoomId = r.Id,
                RoomNumber = r.RoomNumber,
                RoomTypeName = r.RoomType.Name,
                RoomTypeDescription = r.RoomType.Description,
                MaxOccupancy = r.RoomType.MaxOccupancy,
                PricePerNight = r.RoomType.BasePricePerNight,
                TotalPrice = r.RoomType.BasePricePerNight * durationDays,
                DurationDays = durationDays
            }).OrderBy(r => r.PricePerNight).ToList()
        };

        return View(model);
    }

    private List<Room> GetAvailableRooms(Hotel hotel, DateTime checkIn, DateTime checkOut, int numberOfGuests)
    {
        var availableRooms = hotel.Rooms.Where(r => 
            r.IsAvailable &&
            r.RoomType.MaxOccupancy >= numberOfGuests &&
            !r.Bookings.Any(b => 
                b.Status != BookingStatus.Cancelled &&
                ((b.CheckInDate <= checkIn && b.CheckOutDate > checkIn) ||
                 (b.CheckInDate < checkOut && b.CheckOutDate >= checkOut) ||
                 (b.CheckInDate >= checkIn && b.CheckOutDate <= checkOut))
            )
        ).ToList();

        return availableRooms;
    }
}