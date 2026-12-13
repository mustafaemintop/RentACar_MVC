using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// Araç markası (Renault, Toyota...) Bir markanın birden çok ilanı olabilir (1-N)
public class Brand
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Brand name is required.")]
    [StringLength(50, ErrorMessage = "Brand name can be at most 50 characters.")]
    public string Name { get; set; } = string.Empty;

    public List<Car> Cars { get; set; } = new();
}
