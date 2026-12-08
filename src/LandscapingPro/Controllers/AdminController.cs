using LandscapingPro.Data;
using LandscapingPro.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LandscapingPro.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Requests.Include(r => r.Customer)
        .Include(r => r.Service).OrderByDescending(r => r.Id).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Quote(int id, decimal price, string? notes)
    {
        if (!ModelState.IsValid || price < 0.01m || price > 1000000 || notes?.Length > 1000)
            return Notice("Enter a price between $0.01 and $1,000,000 and up to 1,000 characters of notes.");
        var updated = await db.Requests.Where(r => r.Id == id && r.Status == RequestStatus.Pending)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.QuotePrice, decimal.Round(price, 2))
                .SetProperty(r => r.QuoteNotes, notes).SetProperty(r => r.Status, RequestStatus.Quoted));
        return Result(updated);
    }

    [HttpPost]
    public async Task<IActionResult> Schedule(int id, DateTime appointmentAt, int durationMinutes)
    {
        if (!ModelState.IsValid || appointmentAt <= DateTime.Now || durationMinutes < 1 || durationMinutes > 1440)
            return Notice("Choose a future appointment and a duration between 1 and 1,440 minutes.");
        var updated = await db.Requests.Where(r => r.Id == id && r.Status == RequestStatus.Accepted)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.AppointmentAt, appointmentAt)
                .SetProperty(r => r.DurationMinutes, durationMinutes).SetProperty(r => r.Status, RequestStatus.Scheduled));
        return Result(updated);
    }

    [HttpPost]
    public async Task<IActionResult> Complete(int id)
    {
        var updated = await db.Requests.Where(r => r.Id == id && r.Status == RequestStatus.Scheduled)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Status, RequestStatus.Completed));
        return Result(updated);
    }

    private IActionResult Result(int updated) => updated == 1 ? RedirectToAction(nameof(Index))
        : Notice("The request has changed. Review its current status below.");

    private IActionResult Notice(string message)
    {
        TempData["Notice"] = message;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Services() => View(await db.Services.OrderBy(s => s.Id).ToListAsync());

    public async Task<IActionResult> EditService(int? id)
    {
        if (id == null) return View(new Service());
        var service = await db.Services.FindAsync(id);
        return service == null ? NotFound() : View(service);
    }

    [HttpPost]
    public async Task<IActionResult> EditService(Service form)
    {
        if (!ModelState.IsValid) return View(form);
        if (form.Id == 0) db.Services.Add(form);
        else
        {
            var service = await db.Services.FindAsync(form.Id);
            if (service == null) return NotFound();
            service.Name = form.Name;
            service.Description = form.Description;
            service.StartingPrice = form.StartingPrice;
            service.Active = form.Active;
        }
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Services));
    }
}
