using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/offers")]
public class OfferController : ControllerBase
{
    private readonly AppDbContext _db;

    public OfferController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] string? businessType, [FromQuery] string? category, [FromQuery] bool? availableOnly)
    {
        var query = _db.Offers.Include(o => o.Business).Include(o => o.Slots).AsQueryable();
        query = query.Where(o => o.Status == "Active" && o.EndDate >= DateTime.UtcNow);
        if (!string.IsNullOrEmpty(businessType))
            query = query.Where(o => o.Business.BusinessType == businessType);
        if (!string.IsNullOrEmpty(category))
            query = query.Where(o => o.Category == category);
        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var offer = _db.Offers.Include(o => o.Business).Include(o => o.Slots).FirstOrDefault(o => o.Id == id);
        if (offer == null) return NotFound();
        return Ok(offer);
    }

    [HttpPost]
    [Authorize]
    public IActionResult Create([FromBody] Offer offer)
    {
        offer.CreatedAt = DateTime.UtcNow;
        offer.UpdatedAt = DateTime.UtcNow;
        offer.DiscountPercentage = Math.Round((offer.OriginalPrice - offer.OfferPrice) / offer.OriginalPrice * 100, 2);
        _db.Offers.Add(offer);
        _db.SaveChanges();
        return Ok(offer);
    }

    [HttpPut("{id}")]
    [Authorize]
    public IActionResult Update(int id, [FromBody] Offer updated)
    {
        var offer = _db.Offers.Find(id);
        if (offer == null) return NotFound();
        offer.Title = updated.Title;
        offer.Description = updated.Description;
        offer.Category = updated.Category;
        offer.OriginalPrice = updated.OriginalPrice;
        offer.OfferPrice = updated.OfferPrice;
        offer.DiscountPercentage = Math.Round((updated.OriginalPrice - updated.OfferPrice) / updated.OriginalPrice * 100, 2);
        offer.StartDate = updated.StartDate;
        offer.EndDate = updated.EndDate;
        offer.TermsAndConditions = updated.TermsAndConditions;
        offer.Status = updated.Status;
        offer.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();
        return Ok(offer);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public IActionResult Delete(int id)
    {
        var offer = _db.Offers.Find(id);
        if (offer == null) return NotFound();
        _db.Offers.Remove(offer);
        _db.SaveChanges();
        return Ok(new { message = "Deleted successfully" });
    }
}