using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// Aracın teslim alınacağı şube. Bir şubenin birden çok kiralaması olabilir (1-N).
public class Location
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Şube adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Şube adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şehir zorunludur.")]
    [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir.")]
    public string City { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Adres en fazla 200 karakter olabilir.")]
    public string? Address { get; set; }

    public List<Rental> Rentals { get; set; } = new();
}
