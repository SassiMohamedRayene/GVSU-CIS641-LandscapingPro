using System.Security.Claims;
using LandscapingPro.Data;
using LandscapingPro.Entities;
using LandscapingPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LandscapingPro.Controllers;

[Authorize(Roles = "Customer")]
public class RequestsController(AppDbContext db) : Controller
{
    private int CustomerId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index() => View(await db.Requests.Include(r => r.Service)
        .Where(r => r.CustomerId == CustomerId).OrderByDescending(r => r.Id).ToListAsync());

    public async Task<IActionResult> Create(int serviceId)
    {
        var service = await db.Services.SingleOrDefaultAsync(s => s.Id == serviceId && s.Active);
        if (service == null) return NotFound();
        ViewBag.ServiceName = service.Name;
        return View(new RequestForm { ServiceId = service.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Create(RequestForm form)
    {
        var service = await db.Services.SingleOrDefaultAsync(s => s.Id == form.ServiceId && s.Active);
        if (service == null) return NotFound();
        if (form.PreferredAt <= DateTime.Now)
            ModelState.AddModelError(nameof(form.PreferredAt), "Choose a future date and time.");
        if (!ModelState.IsValid)
        {
            ViewBag.ServiceName = service.Name;
            return View(form);
        }
        db.Requests.Add(new ServiceRequest { ServiceId = service.Id, CustomerId = CustomerId,
            Address = form.Address.Trim(), Details = form.Details.Trim(), PreferredAt = form.PreferredAt!.Value });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Respond(int id, string decision)
    {
        if (decision != "accept" && decision != "decline") return BadRequest();
        var next = decision == "accept" ? RequestStatus.Accepted : RequestStatus.Declined;
        var updated = await db.Requests.Where(r => r.Id == id && r.CustomerId == CustomerId
            && r.Status == RequestStatus.Quoted).ExecuteUpdateAsync(s => s.SetProperty(r => r.Status, next));
        if (updated == 0) TempData["Notice"] = "This quote is no longer awaiting a response.";
        return RedirectToAction(nameof(Index));
    }
}
