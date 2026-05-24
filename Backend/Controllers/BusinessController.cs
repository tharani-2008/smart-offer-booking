using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/business")]
public class BusinessController : ControllerBase
{
    private readonly AppDbContext _db;

    public BusinessController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll() =>
        Ok(_db.Businesses.ToList());

    [HttpPost]
    [Authorize]
    public IActionResult Create([FromBody] Business business)
    {
        business.CreatedAt = DateTime.UtcNow;
        _db.Businesses.Add(business);
        _db.SaveChanges();
        return Ok(business);
    }

    [HttpPut("{id}")]
    [Authorize]
    public IActionResult Update(int id, [FromBody] Business updated)
    {
        var business = _db.Businesses.Find(id);
        if (business == null) return NotFound();
        business.Name = updated.Name;
        business.BusinessType = updated.BusinessType;
        business.OwnerName = updated.OwnerName;
        business.Phone = updated.Phone;
        business.Email = updated.Email;
        business.Address = updated.Address;
        business.City = updated.City;
        business.LogoUrl = updated.LogoUrl;
        business.OpeningTime = updated.OpeningTime;
        business.ClosingTime = updated.ClosingTime;
        _db.SaveChanges();
        return Ok(business);
    }
}