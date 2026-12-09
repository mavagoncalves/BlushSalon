using BlushSalon.Data;
using BlushSalon.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlushSalon.Api;

[ApiController, Route("api/services"), AutoValidateAntiforgeryToken]
public class Catalog(SalonDb db) : ControllerBase
{
    [HttpGet]
    public Task<List<Service>> List([FromQuery] bool all = false) => db.Services.AsNoTracking()
        .Where(s => s.IsActive || (all && User.IsInRole("Admin"))).OrderBy(s => s.ServiceId).ToListAsync();

    [HttpGet("/api/stylists")]
    public Task<List<Stylist>> Stylists() => db.Stylists.AsNoTracking()
        .Where(s => s.IsAvailable).OrderBy(s => s.FirstName).ToListAsync();

    [Authorize(Roles = "Admin"), HttpPost]
    public async Task<IActionResult> Create(Service service)
    {
        service.ServiceId = 0;
        db.Add(service);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin"), HttpPost("/api/stylists")]
    public async Task<IActionResult> AddStylist(NewStylist input)
    {
        db.Stylists.Add(new Stylist
        {
            FirstName = input.FirstName.Trim(),
            LastName = input.LastName.Trim(),
            Specialization = input.Specialization.Trim(),
            Bio = input.Bio?.Trim() ?? ""
        });
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin"), HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Service service)
    {
        var existing = await db.Services.FindAsync(id);
        if (existing == null) return NotFound();
        service.ServiceId = id;
        db.Entry(existing).CurrentValues.SetValues(service);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin"), HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var service = await db.Services.FindAsync(id);
        if (service == null) return NotFound();
        if (await db.Appointments.AnyAsync(a => a.ServiceId == id))
            return Conflict("This service has bookings. Hide it by turning off Available instead.");
        db.Remove(service);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }
}
