using LandscapingPro.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LandscapingPro.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Services.Where(s => s.Active).OrderBy(s => s.Id).ToListAsync());

    [HttpGet("/api/services")]
    public async Task<IActionResult> Services() =>
        Ok(await db.Services.Where(s => s.Active).OrderBy(s => s.Id)
            .Select(s => new { s.Id, s.Name, s.Description, s.StartingPrice }).ToListAsync());
}
