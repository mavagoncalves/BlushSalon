using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BlushSalon.Data;

public class Service
{
    public int ServiceId { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [Required, StringLength(240)] public string Description { get; set; } = "";
    [Range(1, 20000)] public int Price { get; set; }
    [Range(15, 240)] public int DurationMinutes { get; set; } = 45;
    [Required, StringLength(40)] public string Category { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public class Stylist
{
    public int StylistId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Specialization { get; set; } = "";
    public string Bio { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public int YearsOfExperience { get; set; }
    public bool IsAvailable { get; set; } = true;
}

public enum BookingStatus { Pending, Confirmed, Completed, Cancelled }

public class Appointment
{
    public int AppointmentId { get; set; }
    public string CustomerId { get; set; } = "";
    public IdentityUser Customer { get; set; } = null!;
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
    public int StylistId { get; set; }
    public Stylist Stylist { get; set; } = null!;
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int BookedPrice { get; set; }
    public string Notes { get; set; } = "";
    public BookingStatus Status { get; set; }
}
