using System.ComponentModel.DataAnnotations;

namespace RentACar.ViewModels;

// Giriş formunun modeli (View ile Controller arasındaki aracı sınıf).
public class LoginViewModel
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}
