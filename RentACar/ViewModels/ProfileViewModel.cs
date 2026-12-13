using System.ComponentModel.DataAnnotations;

namespace RentACar.ViewModels;

// Profil formunun modeli UserProfile entitysi doğrudan bağlanmaz
// çünkü UserId formdan gelmemeli (giriş yapan kullanıcıdan alınır)
public class ProfileViewModel
{
    [RegularExpression(@"^\d{11}$", ErrorMessage = "Phone number must be 11 digits.")]
    public string? Phone { get; set; }

    [StringLength(50, ErrorMessage = "City can be at most 50 characters.")]
    public string? City { get; set; }

    [Range(1950, 2026, ErrorMessage = "License year must be between 1950 and 2026.")]
    public int? LicenseYear { get; set; }
}
