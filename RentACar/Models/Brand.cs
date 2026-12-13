using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// Araç markası (Renault, Toyota...). Bir markanın birden çok ilanı olabilir (1-N).
public class Brand
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Marka adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Marka adı en fazla 50 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    public List<Car> Cars { get; set; } = new();
}
