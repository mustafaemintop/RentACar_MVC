using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// Aracın teslim alınacağı şube Bir şubenin birden çok kiralaması olabilir (1-N)
public class Location
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Branch name is required.")]
    [StringLength(100, ErrorMessage = "Branch name can be at most 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(50, ErrorMessage = "City can be at most 50 characters.")]
    public string City { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Address can be at most 200 characters.")]
    public string? Address { get; set; }

    public List<Rental> Rentals { get; set; } = new();
}
