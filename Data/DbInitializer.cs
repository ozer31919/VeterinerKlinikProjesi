using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using veterinerklinik.Models;
using veterinerklinik.Data;

namespace veterinerklinik.Data;

public static class DbInitializer
{
    public static async Task Initialize(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        context.Database.EnsureCreated();

        // Seed Roles
        string[] roleNames = { "Admin", "User" };
        foreach (var roleName in roleNames)
        {
            var roleExist = await roleManager.RoleExistsAsync(roleName);
            if (!roleExist)
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Seed Admin User
        var adminEmail = "admin@veteriner.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Sistem Yöneticisi",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // Seed Clinic
        if (!context.Clinics.Any())
        {
            context.Clinics.Add(new Clinic
            {
                Name = "Merkez Veteriner Kliniği",
                Address = "İstanbul, Türkiye",
                Phone = "0212 123 45 67"
            });
            await context.SaveChangesAsync();
        }

        // Seed Owner for Admin (to see data immediately)
        var adminOwner = await context.Owners.FirstOrDefaultAsync(o => o.UserId == adminUser.Id);
        if (adminOwner == null)
        {
            adminOwner = new Owner
            {
                UserId = adminUser.Id,
                FullName = adminUser.FullName,
                Address = "İstanbul",
                Phone = "555 000 00 00"
            };
            context.Owners.Add(adminOwner);
            await context.SaveChangesAsync();
        }

        // Seed Pets (If less than 5, add more)
        if (await context.Pets.CountAsync() < 5)
        {
            var pets = new List<Pet>
            {
                new Pet { Name = "Pamuk", Species = "Kedi", Breed = "Van Kedisi", BirthDate = new DateTime(2022, 5, 10), OwnerId = adminOwner.Id },
                new Pet { Name = "Baron", Species = "Köpek", Breed = "Golden Retriever", BirthDate = new DateTime(2021, 3, 15), OwnerId = adminOwner.Id },
                new Pet { Name = "Maviş", Species = "Kuş", Breed = "Muhabbet Kuşu", BirthDate = new DateTime(2023, 1, 20), OwnerId = adminOwner.Id },
                new Pet { Name = "Gece", Species = "Kedi", Breed = "Tekir", BirthDate = new DateTime(2023, 8, 5), OwnerId = adminOwner.Id },
                new Pet { Name = "Zeytin", Species = "Köpek", Breed = "Pug", BirthDate = new DateTime(2020, 11, 12), OwnerId = adminOwner.Id }
            };
            
            foreach(var pet in pets)
            {
                if (!await context.Pets.AnyAsync(p => p.Name == pet.Name && p.OwnerId == adminOwner.Id))
                {
                    context.Pets.Add(pet);
                }
            }
            await context.SaveChangesAsync();
        }

        var allPets = await context.Pets.Where(p => p.OwnerId == adminOwner.Id).ToListAsync();
        if (allPets.Count >= 5)
        {
            var clinic = await context.Clinics.FirstAsync();
            
            // Seed Appointments
            if (await context.Appointments.CountAsync() < 5)
            {
                var appointments = new List<Appointment>
                {
                    new Appointment { PetId = allPets[0].Id, ClinicId = clinic.Id, AppointmentDate = new DateTime(2026, 6, 1, 10, 30, 0), Notes = "Yıllık rutin kontrol", Status = "Beklemede" },
                    new Appointment { PetId = allPets[1].Id, ClinicId = clinic.Id, AppointmentDate = new DateTime(2026, 6, 5, 14, 0, 0), Notes = "Tırnak kesimi ve banyo", Status = "Onaylandı" },
                    new Appointment { PetId = allPets[2].Id, ClinicId = clinic.Id, AppointmentDate = new DateTime(2026, 6, 10, 11, 0, 0), Notes = "Gaga bakımı", Status = "Beklemede" },
                    new Appointment { PetId = allPets[3].Id, ClinicId = clinic.Id, AppointmentDate = new DateTime(2026, 6, 15, 16, 30, 0), Notes = "Kısırlaştırma danışmanlığı", Status = "Beklemede" },
                    new Appointment { PetId = allPets[4].Id, ClinicId = clinic.Id, AppointmentDate = new DateTime(2026, 6, 20, 09, 0, 0), Notes = "Diş temizliği", Status = "Beklemede" }
                };

                foreach(var appt in appointments)
                {
                    if (!await context.Appointments.AnyAsync(a => a.PetId == appt.PetId && a.AppointmentDate == appt.AppointmentDate))
                    {
                        context.Appointments.Add(appt);
                    }
                }
            }

            // Seed Treatments (Vaccinations - Aşı)
            if (await context.Treatments.CountAsync(t => t.Type == "Aşı") < 5)
            {
                var vaccs = new List<Treatment>
                {
                    new Treatment { PetId = allPets[0].Id, Name = "Karma Aşı", Type = "Aşı", AppliedDate = DateTime.Now.AddMonths(-1), NextDoseDate = DateTime.Now.AddMonths(11), Description = "Yıllık karma aşı yapıldı." },
                    new Treatment { PetId = allPets[1].Id, Name = "Kuduz Aşısı", Type = "Aşı", AppliedDate = DateTime.Now.AddMonths(-2), NextDoseDate = DateTime.Now.AddMonths(10), Description = "Kuduz aşısı tekrarı." },
                    new Treatment { PetId = allPets[4].Id, Name = "Parazit Uygulaması", Type = "Aşı", AppliedDate = DateTime.Now.AddDays(-15), NextDoseDate = DateTime.Now.AddDays(45), Description = "İç-dış parazit damlası." },
                    new Treatment { PetId = allPets[0].Id, Name = "Lösemi Aşısı", Type = "Aşı", AppliedDate = DateTime.Now.AddMonths(-3), NextDoseDate = DateTime.Now.AddMonths(9), Description = "Kedi lösemi aşısı." },
                    new Treatment { PetId = allPets[3].Id, Name = "Karma Aşı", Type = "Aşı", AppliedDate = DateTime.Now.AddDays(-10), NextDoseDate = DateTime.Now.AddMonths(12), Description = "İlk karma aşı dozu." }
                };

                foreach(var v in vaccs)
                {
                    if (!await context.Treatments.AnyAsync(t => t.PetId == v.PetId && t.Name == v.Name && t.Type == "Aşı"))
                    {
                        context.Treatments.Add(v);
                    }
                }
            }

            // Seed Treatments (History - Tedavi)
            if (await context.Treatments.CountAsync(t => t.Type == "Tedavi") < 5)
            {
                var history = new List<Treatment>
                {
                    new Treatment { PetId = allPets[0].Id, Name = "Genel Muayene", Type = "Tedavi", AppliedDate = DateTime.Now.AddMonths(-4), Description = "Kilo takibi ve kulak temizliği yapıldı." },
                    new Treatment { PetId = allPets[1].Id, Name = "Pansuman", Type = "Tedavi", AppliedDate = DateTime.Now.AddDays(-20), Description = "Sol ön patideki küçük çizik için pansuman yapıldı." },
                    new Treatment { PetId = allPets[2].Id, Name = "Rutin Kontrol", Type = "Tedavi", AppliedDate = DateTime.Now.AddMonths(-1), Description = "Kanat ve tüy sağlığı kontrol edildi." },
                    new Treatment { PetId = allPets[4].Id, Name = "Diş Taşı Temizliği", Type = "Tedavi", AppliedDate = DateTime.Now.AddMonths(-6), Description = "Hafif tartar temizliği yapıldı." },
                    new Treatment { PetId = allPets[3].Id, Name = "Göz Akıntısı Tedavisi", Type = "Tedavi", AppliedDate = DateTime.Now.AddDays(-5), Description = "Göz damlası reçete edildi." }
                };

                foreach(var h in history)
                {
                    if (!await context.Treatments.AnyAsync(t => t.PetId == h.PetId && t.Name == h.Name && t.Type == "Tedavi"))
                    {
                        context.Treatments.Add(h);
                    }
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
