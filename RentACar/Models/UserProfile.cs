using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// Kullanıcının profil bilgileri telefon şehir ehliyet yılı
// Identity tablolarıyla aynı veritabanında tutulur (CustomerAuth.db)
// hangi kullanıcıya ait olduğu UserId ile bulunur (AspNetUsers.Id)
public class UserProfile
{
    public int Id { get; set; }

    // Formdan değil giriş yapan kullanıcıdan alınır
    public string UserId { get; set; } = string.Empty;

    [RegularExpression(@"^\d{11}$", ErrorMessage = "Phone number must be 11 digits.")]
    public string? Phone { get; set; }

    [StringLength(50, ErrorMessage = "City can be at most 50 characters.")]
    public string? City { get; set; }

    [Range(1950, 2026, ErrorMessage = "License year must be between 1950 and 2026.")]
    public int? LicenseYear { get; set; }
}
