using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using veterinerklinik.Models;

namespace veterinerklinik.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Owner> Owners { get; set; }
    public DbSet<Pet> Pets { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Treatment> Treatments { get; set; }
    public DbSet<Clinic> Clinics { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // --- SQL Server İndeks Hatası Çözümü (Fotoğraftaki Kısıtlamalar) ---
        builder.Entity<ApplicationUser>(entity => { entity.Property(m => m.Id).HasMaxLength(128); });
        builder.Entity<IdentityRole>(entity => { entity.Property(m => m.Id).HasMaxLength(128); });
        builder.Entity<IdentityUserLogin<string>>(entity => 
        { 
            entity.Property(m => m.LoginProvider).HasMaxLength(128); 
            entity.Property(m => m.ProviderKey).HasMaxLength(128); 
        });
        builder.Entity<IdentityUserRole<string>>(entity => 
        { 
            entity.Property(m => m.UserId).HasMaxLength(128); 
            entity.Property(m => m.RoleId).HasMaxLength(128); 
        });
        builder.Entity<IdentityUserToken<string>>(entity => 
        { 
            entity.Property(m => m.LoginProvider).HasMaxLength(128); 
            entity.Property(m => m.Name).HasMaxLength(128); 
        });
        // ----------------------------------------------------------------

        // İlişki Yapılandırmaları
        builder.Entity<Owner>()
            .HasOne(o => o.User)
            .WithOne()
            .HasForeignKey<Owner>(o => o.UserId);

        builder.Entity<Pet>()
            .HasOne(p => p.Owner)
            .WithMany(o => o.Pets)
            .HasForeignKey(p => p.OwnerId);

        builder.Entity<Appointment>()
            .HasOne(a => a.Pet)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PetId);

        builder.Entity<Appointment>()
            .HasOne(a => a.Clinic)
            .WithMany()
            .HasForeignKey(a => a.ClinicId);

        builder.Entity<Treatment>()
            .HasOne(t => t.Pet)
            .WithMany(p => p.Treatments)
            .HasForeignKey(t => t.PetId);
    }
}