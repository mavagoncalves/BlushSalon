using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlushSalon.Data;

public static class Seed
{
    public static async Task Initialize(IServiceProvider services, IConfiguration config)
    {
        var db = services.GetRequiredService<SalonDb>();
        await db.Database.EnsureCreatedAsync();
        if (!await db.Stylists.AnyAsync())
        {
            db.Stylists.AddRange(
                new Stylist { FirstName = "Alma", LastName = "Lind", Specialization = "Cuts & styling", Bio = "Soft layers and bouncy blowouts are my favourites.", YearsOfExperience = 6, Email = "alma@blush.example" },
                new Stylist { FirstName = "Mira", LastName = "Dahl", Specialization = "Colour & care", Bio = "I love lived-in colour and glossy finishes.", YearsOfExperience = 8, Email = "mira@blush.example" });
            db.Services.AddRange(
                new Service { Name = "Signature cut", Category = "Cuts", Description = "A wash, a cut shaped around you, and a soft blow-dry.", DurationMinutes = 60, Price = 650 },
                new Service { Name = "Ribbon highlights", Category = "Colour", Description = "Hand-placed highlights for a sunlit, blended finish.", DurationMinutes = 120, Price = 1450 },
                new Service { Name = "Bouncy blowout", Category = "Styling", Description = "Round-brush volume with a smooth, glossy finish.", DurationMinutes = 45, Price = 450 },
                new Service { Name = "Gloss treatment", Category = "Care", Description = "A conditioning gloss to refresh shine and soften ends.", DurationMinutes = 30, Price = 350 });
            await db.SaveChangesAsync();
        }
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Customer" })
            if (!await roles.RoleExistsAsync(role))
                Check(await roles.CreateAsync(new IdentityRole(role)));

        var email = config["AdminEmail"];
        var password = config["AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await users.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new IdentityUser { Email = email, UserName = email };
            Check(await users.CreateAsync(admin, password));
            Check(await users.AddToRoleAsync(admin, "Admin"));
        }
        else if (!await users.IsInRoleAsync(admin, "Admin"))
            throw new InvalidOperationException("Choose an unused email for the admin account.");
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
