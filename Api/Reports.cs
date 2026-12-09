using BlushSalon.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlushSalon.Api;

public record RevenueLine(string Service, int Visits, int Revenue);
public record MonthlyReport(int Total, int Completed, int Cancelled, List<RevenueLine> Lines);

[ApiController, Authorize(Roles = "Admin"), Route("api/reports")]
public class Reports(SalonDb db) : ControllerBase
{
    [HttpGet("monthly")]
    public async Task<ActionResult<MonthlyReport>> Monthly(int year, int month)
    {
        if (month is < 1 or > 12 || year is < 1 or > 9998) return BadRequest("Choose a valid month.");
        var start = new DateOnly(year, month, 1);
        var end = start.AddMonths(1);
        var period = db.Appointments.Where(a => a.AppointmentDate >= start && a.AppointmentDate < end);
        var lines = await period.Where(a => a.Status == BookingStatus.Completed)
            .GroupBy(a => new { a.ServiceId, a.Service.Name })
            .Select(g => new { g.Key.Name, Visits = g.Count(), Revenue = g.Sum(a => a.BookedPrice) })
            .OrderByDescending(x => x.Revenue).ThenBy(x => x.Name)
            .Select(x => new RevenueLine(x.Name, x.Visits, x.Revenue)).ToListAsync();
        return new MonthlyReport(await period.CountAsync(), lines.Sum(x => x.Visits),
            await period.CountAsync(a => a.Status == BookingStatus.Cancelled), lines);
    }
}
