using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace veterinerklinik.Models;

public class Owner
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey("UserId")]
    public ApplicationUser? User { get; set; }

    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
