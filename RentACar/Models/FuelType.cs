using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// Yakıt türü (Benzin, Dizel...) Bir yakıt türünün birden çok ilanı olabilir (1-N)
public class FuelType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Fuel type name is required.")]
    [StringLength(30, ErrorMessage = "Fuel type can be at most 30 characters.")]
    public string Name { get; set; } = string.Empty;

    public List<Car> Cars { get; set; } = new();
}
