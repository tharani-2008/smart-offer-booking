using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/slots")]
public class SlotController : ControllerBase
{
    private readonly AppDbContext _db;

    public SlotController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll() =>
        Ok(_db.OfferSlots.Include(s => s.Offer).ToList());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var slot = _db.OfferSlots.Include(s => s.Offer).FirstOrDefault(s => s.Id == id);
        if (slot == null) return NotFound();
        return Ok(slot);
    }

    [HttpGet("offer/{offerId}")]
    public IActionResult GetByOffer(int offerId) =>
        Ok(_db.OfferSlots.Where(s => s.OfferId == offerId).ToList());

    [HttpPost]
    [Authorize]
    public IActionResult Create([FromBody] OfferSlot slot)
    {
        slot.CreatedAt = DateTime.UtcNow;
        slot.BookedCount = 0;
        slot.Status = "Available";
        _db.OfferSlots.Add(slot);
        _db.SaveChanges();
        return Ok(slot);
    }

    [HttpPut("{id}")]
    [Authorize]
    public IActionResult Update(int id, [FromBody] OfferSlot updated)
    {
        var slot = _db.OfferSlots.Find(id);
        if (slot == null) return NotFound();
        slot.SlotDate = updated.SlotDate;
        slot.StartTime = updated.StartTime;
        slot.EndTime = updated.EndTime;
        slot.Capacity = updated.Capacity;
        slot.Status = updated.Status;
        _db.SaveChanges();
        return Ok(slot);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public IActionResult Delete(int id)
    {
        var slot = _db.OfferSlots.Find(id);
        if (slot == null) return NotFound();
        _db.OfferSlots.Remove(slot);
        _db.SaveChanges();
        return Ok(new { message = "Deleted successfully" });
    }
}