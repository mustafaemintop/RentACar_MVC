using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// Yakıt türü (Benzin, Dizel...). Bir yakıt türünün birden çok ilanı olabilir (1-N).
public class FuelType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Yakıt türü adı zorunludur.")]
    [StringLength(30, ErrorMessage = "Yakıt türü en fazla 30 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    public List<Car> Cars { get; set; } = new();
}
