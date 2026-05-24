using Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("summary")]
    public IActionResult GetSummary()
    {
        var today = DateTime.UtcNow.Date;

        var totalOffers = _db.Offers.Count();
        var activeOffers = _db.Offers.Count(o => o.Status == "Active");
        var totalBookings = _db.Bookings.Count();
        var todayBookings = _db.Bookings.Count(b => b.CreatedAt.Date == today);

        var totalCapacity = _db.OfferSlots.Sum(s => s.Capacity);
        var bookedSeats = _db.OfferSlots.Sum(s => s.BookedCount);
        var availableSeats = totalCapacity - bookedSeats;

        var conversionRate = totalCapacity > 0
            ? Math.Round((double)bookedSeats / totalCapacity * 100, 2)
            : 0;

        var recentBookings = _db.Bookings
            .Include(b => b.Offer)
            .Include(b => b.Slot)
            .OrderByDescending(b => b.CreatedAt)
            .Take(10)
            .Select(b => new
            {
                b.Id,
                b.CustomerName,
                OfferName = b.Offer.Title,
                SlotTime = b.Slot.StartTime + " - " + b.Slot.EndTime,
                b.PeopleCount,
                b.Status
            })
            .ToList();

        return Ok(new
        {
            totalOffers,
            activeOffers,
            totalBookings,
            todayBookings,
            totalCapacity,
            bookedSeats,
            availableSeats,
            conversionRate,
            recentBookings
        });
    }
}