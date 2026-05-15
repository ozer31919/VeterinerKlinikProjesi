using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using veterinerklinik.Data;
using veterinerklinik.Models;

namespace veterinerklinik.Controllers;

[Authorize]
public class PetController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _hostEnvironment;

    public PetController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment hostEnvironment)
    {
        _context = context;
        _userManager = userManager;
        _hostEnvironment = hostEnvironment;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var owner = await _context.Owners
            .Include(o => o.Pets)
            .FirstOrDefaultAsync(o => o.UserId == user.Id);

        if (owner == null)
        {
            // Create owner profile if not exists
            owner = new Owner { UserId = user.Id, FullName = user.FullName };
            _context.Owners.Add(owner);
            await _context.SaveChangesAsync();
        }

        return View(owner.Pets);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Pet pet, IFormFile? profileImage)
    {
        var user = await _userManager.GetUserAsync(User);
        var owner = await _context.Owners.FirstOrDefaultAsync(o => o.UserId == user!.Id);
        
        if (profileImage != null && profileImage.Length > 0)
        {
            var uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "images", "pets");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(profileImage.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await profileImage.CopyToAsync(fileStream);
            }
            pet.ImageUrl = "/images/pets/" + uniqueFileName;
        }

        pet.OwnerId = owner!.Id;
        _context.Add(pet);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var pet = await _context.Pets
            .Include(p => p.Treatments)
            .Include(p => p.Appointments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pet == null) return NotFound();

        return View(pet);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _context.Pets.FindAsync(id);
        if (pet == null) return NotFound();
        return View(pet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Pet pet, IFormFile? profileImage)
    {
        if (id != pet.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var existingPet = await _context.Pets.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
                if (existingPet == null) return NotFound();

                if (profileImage != null && profileImage.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "images", "pets");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(profileImage.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await profileImage.CopyToAsync(fileStream);
                    }
                    pet.ImageUrl = "/images/pets/" + uniqueFileName;
                }
                else
                {
                    // Resim yüklenmemişse eskisini koru
                    pet.ImageUrl = existingPet.ImageUrl;
                }

                _context.Update(pet);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PetExists(pet.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(pet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _context.Pets.FindAsync(id);
        if (pet != null)
        {
            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool PetExists(int id)
    {
        return _context.Pets.Any(e => e.Id == id);
    }
}
