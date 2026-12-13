using System.ComponentModel.DataAnnotations;

namespace RentACar.ViewModels;

// Profil formunun modeli. UserProfile entity'si doğrudan bağlanmaz,
// çünkü UserId formdan gelmemeli (giriş yapan kullanıcıdan alınır).
public class ProfileViewModel
{
    [RegularExpression(@"^\d{11}$", ErrorMessage = "Telefon 11 haneli olmalı.")]
    public string? Phone { get; set; }

    [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir.")]
    public string? City { get; set; }

    [Range(1950, 2026, ErrorMessage = "Ehliyet yılı 1950-2026 arasında olmalı.")]
    public int? LicenseYear { get; set; }
}
