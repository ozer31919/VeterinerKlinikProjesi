using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace veterinerklinik.Models;

public class Pet
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Adı")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Tür")]
    public string? Species { get; set; } // Kedi, Köpek, vb.

    [Display(Name = "Cins")]
    public string? Breed { get; set; }

    [Display(Name = "Doğum Tarihi")]
    public DateTime BirthDate { get; set; }

    [Display(Name = "Profil Resmi URL")]
    public string? ImageUrl { get; set; }

    public int OwnerId { get; set; }
    
    [ForeignKey("OwnerId")]
    public Owner? Owner { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();
}
