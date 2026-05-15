using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using veterinerklinik.Data;
using veterinerklinik.Models;

namespace veterinerklinik.Controllers;

[Authorize]
public class TreatmentController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TreatmentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Tedavi Geçmişi
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.FirstOrDefaultAsync(o => o.UserId == user!.Id);

        if (owner == null) return View(new List<Treatment>());

        var treatments = await _context.Treatments
            .Include(t => t.Pet)
            .Where(t => t.Pet!.OwnerId == owner.Id && t.Type == "Tedavi")
            .OrderByDescending(t => t.AppliedDate)
            .ToListAsync();

        return View(treatments);
    }

    // Aşı Takibi
    public async Task<IActionResult> Vaccinations()
    {
        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.FirstOrDefaultAsync(o => o.UserId == user!.Id);

        if (owner == null) return View(new List<Treatment>());

        var vaccinations = await _context.Treatments
            .Include(t => t.Pet)
            .Where(t => t.Pet!.OwnerId == owner.Id && t.Type == "Aşı")
            .OrderByDescending(t => t.AppliedDate)
            .ToListAsync();

        return View(vaccinations);
    }

    [HttpGet]
    public async Task<IActionResult> Create(string type = "Tedavi")
    {
        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners
            .Include(o => o.Pets)
            .FirstOrDefaultAsync(o => o.UserId == user!.Id);

        if (owner == null || !owner.Pets.Any())
        {
            TempData["Error"] = "Lütfen önce bir evcil hayvan kaydedin.";
            return RedirectToAction("Index", "Pet");
        }

        ViewBag.Pets = owner.Pets;
        ViewBag.Type = type;
        return View(new Treatment { Type = type, AppliedDate = DateTime.Now });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Treatment treatment)
    {
        if (ModelState.IsValid)
        {
            _context.Add(treatment);
            await _context.SaveChangesAsync();
            
            if (treatment.Type == "Aşı")
                return RedirectToAction(nameof(Vaccinations));
            
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners
            .Include(o => o.Pets)
            .FirstOrDefaultAsync(o => o.UserId == user!.Id);
        
        ViewBag.Pets = owner?.Pets ?? new List<Pet>();
        ViewBag.Type = treatment.Type;
        return View(treatment);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var treatment = await _context.Treatments.FindAsync(id);
        if (treatment == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.UserId == user!.Id);

        ViewBag.Pets = owner?.Pets ?? new List<Pet>();
        ViewBag.Type = treatment.Type;
        return View(treatment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Treatment treatment)
    {
        if (id != treatment.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(treatment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TreatmentExists(treatment.Id)) return NotFound();
                else throw;
            }
            
            if (treatment.Type == "Aşı") return RedirectToAction(nameof(Vaccinations));
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.UserId == user!.Id);
        ViewBag.Pets = owner?.Pets ?? new List<Pet>();
        ViewBag.Type = treatment.Type;
        return View(treatment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var treatment = await _context.Treatments.FindAsync(id);
        if (treatment != null)
        {
            var type = treatment.Type;
            _context.Treatments.Remove(treatment);
            await _context.SaveChangesAsync();
            
            if (type == "Aşı") return RedirectToAction(nameof(Vaccinations));
        }
        return RedirectToAction(nameof(Index));
    }

    private bool TreatmentExists(int id)
    {
        return _context.Treatments.Any(e => e.Id == id);
    }
}
