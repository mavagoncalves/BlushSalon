using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlushSalon.Data;

public class SalonDb(DbContextOptions<SalonDb> options) : IdentityDbContext(options)
{
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Stylist> Stylists => Set<Stylist>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Appointment>().HasIndex(a => new { a.StylistId, a.AppointmentDate });
        builder.Entity<Appointment>().HasOne(a => a.Service).WithMany()
            .HasForeignKey(a => a.ServiceId).OnDelete(DeleteBehavior.Restrict);
    }
}
