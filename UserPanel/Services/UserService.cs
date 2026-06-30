using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserPanel.Data;
using UserPanel.Models;
using UserPanel.ViewModels;

namespace UserPanel.Services;

public class UserService
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task RegisterAsync(RegisterViewModel model)
    {
        if (await _context.AppUsers.AnyAsync(u => u.Email == model.Email))
            throw new ArgumentException("Registration failed.");

        var user = new AppUser
        {
            Email = model.Email,
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> SignInAsync(LoginViewModel model, HttpContext httpContext)
    {
        var user = await _context.AppUsers.FirstOrDefaultAsync(u => u.Email == model.Email);
        if (user == null)
            return false;

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (result == PasswordVerificationResult.Failed)
            return false;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Email),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return true;
    }

    public async Task SignOutAsync(HttpContext httpContext)
    {
        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    public async Task EnsureAdminExistsAsync()
    {
        const string adminEmail = "admin@example.com";
        const string adminPassword = "Admin123!";

        if (await _context.AppUsers.AnyAsync(u => u.Email == adminEmail))
            return;

        var admin = new AppUser
        {
            Email = adminEmail,
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        admin.PasswordHash = _passwordHasher.HashPassword(admin, adminPassword);
        _context.AppUsers.Add(admin);
        await _context.SaveChangesAsync();
    }
}
