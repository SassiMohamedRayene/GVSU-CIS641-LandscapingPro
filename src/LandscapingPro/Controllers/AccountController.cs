using System.Security.Claims;
using LandscapingPro.Data;
using LandscapingPro.Entities;
using LandscapingPro.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LandscapingPro.Controllers;

public class AccountController(AppDbContext db) : Controller
{
    private readonly PasswordHasher<Customer> hasher = new();

    public IActionResult Login() => View("Form");
    public IActionResult Register() => View("Form");

    [HttpPost]
    public async Task<IActionResult> Register(AccountForm form, string? returnUrl)
    {
        if (!ModelState.IsValid) return View("Form", form);
        var customer = new Customer { Email = form.Email.Trim().ToLowerInvariant() };
        customer.PasswordHash = hasher.HashPassword(customer, form.Password);
        db.Customers.Add(customer);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.Sqlite.SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            ModelState.AddModelError(nameof(form.Email), "An account already uses this email.");
            return View("Form", form);
        }
        return await SignInCustomer(customer, returnUrl);
    }

    [HttpPost]
    public async Task<IActionResult> Login(AccountForm form, string? returnUrl)
    {
        if (!ModelState.IsValid) return View("Form", form);
        var email = form.Email.Trim().ToLowerInvariant();
        var customer = await db.Customers.SingleOrDefaultAsync(c => c.Email == email);
        if (customer == null || hasher.VerifyHashedPassword(customer, customer.PasswordHash, form.Password)
            == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Check your email and password.");
            return View("Form", form);
        }
        return await SignInCustomer(customer, returnUrl);
    }

    private async Task<IActionResult> SignInCustomer(Customer customer, string? returnUrl)
    {
        var identity = new ClaimsIdentity(new[] {
            new Claim(ClaimTypes.NameIdentifier, customer.Id.ToString()),
            new Claim(ClaimTypes.Name, customer.Email),
            new Claim(ClaimTypes.Role, customer.IsAdmin ? "Admin" : "Customer")
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl!);
        return RedirectToAction("Index", customer.IsAdmin ? "Admin" : "Requests");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => StatusCode(403, "This page requires a different account role.");
}
