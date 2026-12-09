using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BlushSalon.Api;

[Route("account"), AutoValidateAntiforgeryToken]
public class Accounts(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : Controller
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromForm] string email, [FromForm] string password, [FromForm] string? returnUrl)
    {
        email = email?.Trim() ?? "";
        if (!new EmailAddressAttribute().IsValid(email) || string.IsNullOrWhiteSpace(password))
            return Error("register", "Enter an email address and password.");
        var user = new IdentityUser { UserName = email, Email = email };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            return Error("register", string.Join(" ", result.Errors.Select(e => e.Description)));
        var role = await users.AddToRoleAsync(user, "Customer");
        if (!role.Succeeded)
        {
            await users.DeleteAsync(user);
            return Error("register", "Your account could not be created. Please try again.");
        }
        await signIn.SignInAsync(user, false);
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/book");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] string email, [FromForm] string password, [FromForm] string? returnUrl)
    {
        var result = await signIn.PasswordSignInAsync(email?.Trim() ?? "", password ?? "", false, true);
        if (!result.Succeeded)
            return Error("login", result.IsLockedOut ? "Too many attempts. Try again later." : "Check your email and password.");
        var user = await users.FindByEmailAsync(email!.Trim());
        if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl!);
        return LocalRedirect(await users.IsInRoleAsync(user!, "Admin") ? "/admin" : "/bookings");
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return LocalRedirect("/");
    }

    private IActionResult Error(string page, string message)
    {
        var target = $"/{page}?error={Uri.EscapeDataString(message)}";
        string? returnUrl = Request.Form["returnUrl"];
        if (Url.IsLocalUrl(returnUrl)) target += "&returnUrl=" + Uri.EscapeDataString(returnUrl!);
        return LocalRedirect(target);
    }
}
