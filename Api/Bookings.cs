using System.Security.Claims;
using BlushSalon.Data;
using BlushSalon.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlushSalon.Api;

[ApiController, Authorize, Route("api/appointments"), AutoValidateAntiforgeryToken]
public class Bookings(SalonDb db, BookingService bookings) : ControllerBase
{
    private string CustomerId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public Task<List<BookingRow>> Mine() => bookings.List(CustomerId).ToListAsync();

    [HttpGet("all"), Authorize(Roles = "Admin")]
    public Task<List<BookingRow>> All() => bookings.List(null).ToListAsync();

    [HttpGet("slots")]
    public Task<List<TimeOnly>> Slots(int serviceId, int stylistId, DateOnly date) =>
        bookings.Slots(serviceId, stylistId, date);

    [HttpPost]
    public async Task<IActionResult> Create(BookingRequest request)
    {
        var error = await bookings.Book(request, CustomerId);
        return error == null ? NoContent() : Conflict(error);
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> Status(int id, [FromBody] BookingStatus status)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var booking = await db.Appointments.FindAsync(id);
        if (booking == null || (!User.IsInRole("Admin") && booking.CustomerId != CustomerId)) return NotFound();
        bool admin = User.IsInRole("Admin");
        var now = BookingService.Now;
        bool allowed = status switch
        {
            BookingStatus.Cancelled => (admin || booking.AppointmentDate.ToDateTime(booking.StartTime) > now)
                && booking.Status is BookingStatus.Pending or BookingStatus.Confirmed,
            BookingStatus.Confirmed => admin && booking.Status == BookingStatus.Pending,
            BookingStatus.Completed => admin && booking.Status == BookingStatus.Confirmed
                && booking.AppointmentDate.ToDateTime(booking.EndTime) <= now,
            _ => false
        };
        if (!allowed) return Conflict("This status change is unavailable.");
        booking.Status = status;
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return NoContent();
    }
}
