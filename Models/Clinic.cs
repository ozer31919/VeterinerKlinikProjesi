using System.ComponentModel.DataAnnotations;

namespace veterinerklinik.Models;

public class Clinic
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Klinik Adı")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Adres")]
    public string? Address { get; set; }

    [Display(Name = "Telefon")]
    public string? Phone { get; set; }
}
