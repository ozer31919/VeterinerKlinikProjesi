using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace veterinerklinik.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Randevu Tarihi")]
    public DateTime AppointmentDate { get; set; }

    [Display(Name = "Notlar")]
    public string? Notes { get; set; }

    [Required]
    public int PetId { get; set; }

    [ForeignKey("PetId")]
    public Pet? Pet { get; set; }

    [Required]
    public int ClinicId { get; set; }

    [ForeignKey("ClinicId")]
    public Clinic? Clinic { get; set; }

    [Display(Name = "Durum")]
    public string Status { get; set; } = "Beklemede"; // Beklemede, Onaylandı, İptal, Tamamlandı
}
