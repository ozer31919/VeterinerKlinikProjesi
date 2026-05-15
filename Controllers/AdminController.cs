using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using veterinerklinik.Data;
using veterinerklinik.Models;

namespace veterinerklinik.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Dashboard()
    {
        var appointments = await _context.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Clinic)
            .OrderByDescending(a => a.AppointmentDate)
            .Take(10)
            .ToListAsync();

        var upcomingVaccinations = await _context.Treatments
            .Include(t => t.Pet)
            .Where(t => t.Type == "Aşı" && t.NextDoseDate.HasValue && t.NextDoseDate >= DateTime.Now && t.NextDoseDate <= DateTime.Now.AddDays(30))
            .OrderBy(t => t.NextDoseDate)
            .Take(5)
            .ToListAsync();

        var stats = new {
            PetCount = await _context.Pets.CountAsync(),
            UserCount = await _context.Owners.CountAsync(),
            AppointmentCount = await _context.Appointments.CountAsync()
        };

        // Mock data for Monthly Chart
        var monthlyIncome = new[] { 15000, 18000, 16500, 22000, 24500, 21000 };
        var monthlyExpense = new[] { 5000, 6000, 5500, 7000, 8000, 6500 };
        var months = new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran" };

        ViewBag.Stats = stats;
        ViewBag.UpcomingVaccinations = upcomingVaccinations;
        ViewBag.MonthlyIncome = monthlyIncome;
        ViewBag.MonthlyExpense = monthlyExpense;
        ViewBag.Months = months;

        return View(appointments);
    }

    public async Task<IActionResult> ManagePets()
    {
        var pets = await _context.Pets.Include(p => p.Owner).ToListAsync();
        return View(pets);
    }

    [HttpPost]
    public async Task<IActionResult> ApproveAppointment(int id)
    {
        var app = await _context.Appointments.FindAsync(id);
        if (app != null)
        {
            app.Status = "Onaylandı";
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    public async Task<IActionResult> CancelAppointment(int id)
    {
        var app = await _context.Appointments.FindAsync(id);
        if (app != null)
        {
            app.Status = "İptal Edildi";
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    public async Task<IActionResult> CompleteAppointment(int id)
    {
        var app = await _context.Appointments.FindAsync(id);
        if (app != null)
        {
            app.Status = "Tamamlandı";
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard));
    }
}
