using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace veterinerklinik.Models;

public class Treatment
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Tedavi/Aşı Adı")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Uygulama Tarihi")]
    public DateTime AppliedDate { get; set; }

    [Display(Name = "Gelecek Doz/Aşı Tarihi")]
    public DateTime? NextDoseDate { get; set; }

    [Required]
    public int PetId { get; set; }

    [ForeignKey("PetId")]
    public Pet? Pet { get; set; }

    [Display(Name = "Tür")]
    public string Type { get; set; } = "Tedavi"; // Tedavi, Aşı
}
