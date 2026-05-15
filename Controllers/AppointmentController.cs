using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using veterinerklinik.Data;
using veterinerklinik.Models;

namespace veterinerklinik.Controllers;

[Authorize]
public class AppointmentController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AppointmentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.FirstOrDefaultAsync(o => o.UserId == user!.Id);

        if (owner == null) return View(new List<Appointment>());

        var appointments = await _context.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Clinic)
            .Where(a => a.Pet!.OwnerId == owner.Id)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();

        return View(appointments);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.UserId == user!.Id);

        if (owner == null || !owner.Pets.Any())
        {
            TempData["Error"] = "Randevu almadan önce en az bir hayvan kaydetmelisiniz.";
            return RedirectToAction("Index", "Pet");
        }

        ViewBag.PetId = new SelectList(owner.Pets, "Id", "Name");
        ViewBag.ClinicId = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name");
        
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Appointment appointment)
    {
        if (ModelState.IsValid)
        {
            appointment.Status = "Beklemede";
            _context.Add(appointment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.UserId == user!.Id);
        ViewBag.PetId = new SelectList(owner!.Pets, "Id", "Name", appointment.PetId);
        ViewBag.ClinicId = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name", appointment.ClinicId);
        return View(appointment);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.UserId == user!.Id);

        ViewBag.PetId = new SelectList(owner!.Pets, "Id", "Name", appointment.PetId);
        ViewBag.ClinicId = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name", appointment.ClinicId);

        return View(appointment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Appointment appointment)
    {
        if (id != appointment.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(appointment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AppointmentExists(appointment.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.UserId == user!.Id);
        ViewBag.PetId = new SelectList(owner!.Pets, "Id", "Name", appointment.PetId);
        ViewBag.ClinicId = new SelectList(await _context.Clinics.ToListAsync(), "Id", "Name", appointment.ClinicId);
        return View(appointment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment != null)
        {
            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool AppointmentExists(int id)
    {
        return _context.Appointments.Any(e => e.Id == id);
    }
}
