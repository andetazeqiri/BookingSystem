using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Models;
using System.Diagnostics;

namespace HotelBookingSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly HotelBookingContext _context;

    public HomeController(ILogger<HomeController> logger, HotelBookingContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var searchModel = new SearchHotelsViewModel
        {
            CheckInDate = DateTime.Today.AddDays(1),
            CheckOutDate = DateTime.Today.AddDays(2),
            NumberOfGuests = 1
        };

        await PopulateDropdownsAsync(searchModel);
        
        // Get featured hotels for display
        var featuredHotels = await _context.Hotels
            .OrderByDescending(h => h.StarRating)
            .Take(4)
            .ToListAsync();
        
        ViewBag.FeaturedHotels = featuredHotels;
        
        return View(searchModel);
    }

    [HttpPost]
    public async Task<IActionResult> Search(SearchHotelsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model);
            return View("Index", model);
        }

        // Validate dates
        if (model.CheckOutDate <= model.CheckInDate)
        {
            ModelState.AddModelError("CheckOutDate", "Check-out date must be after check-in date");
            await PopulateDropdownsAsync(model);
            return View("Index", model);
        }

        if (model.CheckInDate < DateTime.Today)
        {
            ModelState.AddModelError("CheckInDate", "Check-in date cannot be in the past");
            await PopulateDropdownsAsync(model);
            return View("Index", model);
        }

        var searchResults = await SearchHotelsAsync(model);
        model.SearchResults = searchResults;
        await PopulateDropdownsAsync(model);

        return View("SearchResults", model);
    }

    private async Task<List<HotelSearchResultViewModel>> SearchHotelsAsync(SearchHotelsViewModel searchModel)
    {
        var query = _context.Hotels
            .Include(h => h.Rooms)
            .ThenInclude(r => r.RoomType)
            .Include(h => h.Rooms)
            .ThenInclude(r => r.Bookings)
            .AsQueryable();

        // Filter by city if specified
        if (!string.IsNullOrEmpty(searchModel.City))
        {
            query = query.Where(h => h.City.ToLower().Contains(searchModel.City.ToLower()));
        }

        // Filter by star rating if specified
        if (searchModel.MinStarRating.HasValue)
        {
            query = query.Where(h => h.StarRating >= searchModel.MinStarRating.Value);
        }

        var hotels = await query.ToListAsync();
        var results = new List<HotelSearchResultViewModel>();

        foreach (var hotel in hotels)
        {
            var availableRooms = GetAvailableRooms(hotel, searchModel.CheckInDate, searchModel.CheckOutDate, 
                searchModel.NumberOfGuests, searchModel.RoomTypeId);

            if (availableRooms.Any())
            {
                var durationDays = (searchModel.CheckOutDate - searchModel.CheckInDate).Days;
                
                results.Add(new HotelSearchResultViewModel
                {
                    HotelId = hotel.Id,
                    HotelName = hotel.Name,
                    Address = hotel.Address,
                    City = hotel.City,
                    Country = hotel.Country,
                    StarRating = hotel.StarRating,
                    Description = hotel.Description,
                    ImageUrl = hotel.ImageUrl,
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
                    }).ToList(),
                    MinPrice = availableRooms.Min(r => r.RoomType.BasePricePerNight),
                    HasAvailability = true
                });
            }
        }

        return results.OrderBy(r => r.MinPrice).ToList();
    }

    private List<Room> GetAvailableRooms(Hotel hotel, DateTime checkIn, DateTime checkOut, 
        int numberOfGuests, int? roomTypeId)
    {
        var availableRooms = hotel.Rooms.Where(r => 
            r.IsAvailable &&
            r.RoomType.MaxOccupancy >= numberOfGuests &&
            (!roomTypeId.HasValue || r.RoomTypeId == roomTypeId.Value) &&
            !r.Bookings.Any(b => 
                b.Status != BookingStatus.Cancelled &&
                ((b.CheckInDate <= checkIn && b.CheckOutDate > checkIn) ||
                 (b.CheckInDate < checkOut && b.CheckOutDate >= checkOut) ||
                 (b.CheckInDate >= checkIn && b.CheckOutDate <= checkOut))
            )
        ).ToList();

        return availableRooms;
    }

    private async Task PopulateDropdownsAsync(SearchHotelsViewModel model)
    {
        var roomTypes = await _context.RoomTypes.OrderBy(rt => rt.Name).ToListAsync();
        model.RoomTypes = roomTypes.Select(rt => new SelectListItem
        {
            Value = rt.Id.ToString(),
            Text = rt.Name
        }).Prepend(new SelectListItem { Value = "", Text = "Any Room Type" });

        model.StarRatings = Enumerable.Range(1, 5).Select(i => new SelectListItem
        {
            Value = i.ToString(),
            Text = new string('⭐', i)
        }).Prepend(new SelectListItem { Value = "", Text = "Any Rating" });
    }

    [HttpGet]
    public async Task<IActionResult> GetCitySuggestions(string term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
        {
            return Json(new List<string>());
        }

        var cities = await _context.Hotels
            .Where(h => h.City.ToLower().Contains(term.ToLower()))
            .Select(h => h.City)
            .Distinct()
            .OrderBy(c => c)
            .Take(10)
            .ToListAsync();

        return Json(cities);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
