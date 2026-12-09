using BlushSalon.Components;
using BlushSalon.Data;
using BlushSalon.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var keyFolder = Directory.CreateDirectory(Path.Combine("App_Data", "Keys"));
var protection = builder.Services.AddDataProtection().PersistKeysToFileSystem(keyFolder);
if (OperatingSystem.IsWindows()) protection.ProtectKeysWithDpapi();
builder.Services.AddDbContext<SalonDb>(o => o.UseSqlite("Data Source=salon.db;Foreign Keys=True"));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
}).AddEntityFrameworkStores<SalonDb>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o => o.LoginPath = "/login");
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAntiforgery(o => o.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddScoped<SalonClient>();
builder.Services.AddScoped<BookingService>();
var app = builder.Build();
app.MapStaticAssets();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapControllers();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
using (var scope = app.Services.CreateScope())
    await Seed.Initialize(scope.ServiceProvider, app.Configuration);
app.Run();
