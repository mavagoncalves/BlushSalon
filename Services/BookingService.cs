using BlushSalon.Data;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BlushSalon.Services;

public record BookingRequest(int ServiceId, int StylistId, DateOnly Date, TimeOnly Start, [StringLength(400)] string? Notes);
public record BookingRow(int Id, DateOnly Date, TimeOnly Start, TimeOnly End, string Service, string Stylist,
    string Customer, string Notes, BookingStatus Status, int Price);

public class BookingService(SalonDb db)
{
    public static DateTime Now => TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Europe/Stockholm");

    public IQueryable<BookingRow> List(string? customerId) => db.Appointments.AsNoTracking()
        .Where(a => customerId == null || a.CustomerId == customerId)
        .OrderByDescending(a => a.AppointmentDate).ThenBy(a => a.StartTime)
        .Select(a => new BookingRow(a.AppointmentId, a.AppointmentDate, a.StartTime, a.EndTime,
            a.Service.Name, a.Stylist.FirstName + " " + a.Stylist.LastName, a.Customer.Email!,
            a.Notes, a.Status, a.BookedPrice));

    public async Task<List<TimeOnly>> Slots(int serviceId, int stylistId, DateOnly date, int? except = null)
    {
        var now = Now;
        var today = DateOnly.FromDateTime(now);
        if (date < today || date > today.AddMonths(3)) return [];
        var service = await db.Services.FirstOrDefaultAsync(s => s.ServiceId == serviceId && s.IsActive);
        if (service == null || !await db.Stylists.AnyAsync(s => s.StylistId == stylistId && s.IsAvailable))
            return [];
        var busy = await db.Appointments.Where(a => a.StylistId == stylistId && a.AppointmentDate == date
            && a.Status != BookingStatus.Cancelled && (!except.HasValue || a.AppointmentId != except))
            .Select(a => new { a.StartTime, a.EndTime }).ToListAsync();
        var result = new List<TimeOnly>();
        for (int minute = 9 * 60; minute + service.DurationMinutes <= 18 * 60; minute += 15)
        {
            var start = TimeOnly.MinValue.AddMinutes(minute);
            var end = start.AddMinutes(service.DurationMinutes);
            if (date.ToDateTime(start) > now && !busy.Any(b => start < b.EndTime && end > b.StartTime))
                result.Add(start);
        }
        return result;
    }

    public async Task<string?> Book(BookingRequest request, string customer)
    {
        // Keep the slot check and insert in the same SQLite write transaction.
        await using var transaction = await db.Database.BeginTransactionAsync();
        var slots = await Slots(request.ServiceId, request.StylistId, request.Date);
        if (!slots.Contains(request.Start)) return "That time is unavailable. Please choose another.";
        var service = await db.Services.FindAsync(request.ServiceId);
        db.Appointments.Add(new Appointment
        {
            CustomerId = customer, ServiceId = request.ServiceId, StylistId = request.StylistId,
            AppointmentDate = request.Date, StartTime = request.Start,
            EndTime = request.Start.AddMinutes(service!.DurationMinutes), BookedPrice = service.Price,
            Notes = request.Notes?.Trim() ?? ""
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return null;
    }
}
