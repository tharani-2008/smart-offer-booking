using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingController : ControllerBase
{
    private readonly AppDbContext _db;

    public BookingController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [Authorize]
    public IActionResult GetAll() =>
        Ok(_db.Bookings.Include(b => b.Offer).Include(b => b.Slot).ToList());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var booking = _db.Bookings.Include(b => b.Offer).Include(b => b.Slot).FirstOrDefault(b => b.Id == id);
        if (booking == null) return NotFound();
        return Ok(booking);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Booking booking)
    {
        var slot = _db.OfferSlots.Find(booking.SlotId);
        if (slot == null) return BadRequest(new { message = "Slot not found" });
        if (slot.Status != "Available") return BadRequest(new { message = "Slot is not available" });
        if (slot.BookedCount + booking.PeopleCount > slot.Capacity)
            return BadRequest(new { message = "Not enough capacity" });

        var existingBookings = _db.Bookings
            .Where(b => b.SlotId == booking.SlotId && b.CustomerPhone == booking.CustomerPhone)
            .Sum(b => b.PeopleCount);
        if (existingBookings >= 1)
            return BadRequest(new { message = "Booking limit exceeded for this phone number" });

        var offer = _db.Offers.Find(booking.OfferId);
        if (offer == null || offer.Status != "Active" || offer.EndDate < DateTime.UtcNow)
            return BadRequest(new { message = "Offer is not active or expired" });

        booking.BookingReference = "BK" + DateTime.UtcNow.Ticks.ToString().Substring(10);
        booking.Status = "Pending";
        booking.CreatedAt = DateTime.UtcNow;

        slot.BookedCount += booking.PeopleCount;
        if (slot.BookedCount >= slot.Capacity)
            slot.Status = "Full";

        _db.Bookings.Add(booking);
        _db.SaveChanges();
        return Ok(booking);
    }

    [HttpPut("{id}/status")]
    [Authorize]
    public IActionResult UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var booking = _db.Bookings.Find(id);
        if (booking == null) return NotFound();
        booking.Status = request.Status;
        _db.SaveChanges();
        return Ok(booking);
    }
}

public record UpdateStatusRequest(string Status);