using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// Kullanıcının profil bilgileri (telefon, şehir, ehliyet yılı).
// Identity tablolarıyla aynı veritabanında (CustomerAuth.db) tutulur.
// Hangi kullanıcıya ait olduğu UserId (AspNetUsers.Id) ile belirlenir.
public class UserProfile
{
    public int Id { get; set; }

    // Formdan değil, giriş yapan kullanıcıdan alınır.
    public string UserId { get; set; } = string.Empty;

    [RegularExpression(@"^\d{11}$", ErrorMessage = "Telefon 11 haneli olmalı.")]
    public string? Phone { get; set; }

    [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir.")]
    public string? City { get; set; }

    [Range(1950, 2026, ErrorMessage = "Ehliyet yılı 1950-2026 arasında olmalı.")]
    public int? LicenseYear { get; set; }
}
