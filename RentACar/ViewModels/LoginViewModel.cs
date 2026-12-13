using System.ComponentModel.DataAnnotations;

namespace RentACar.ViewModels;

// Giriş formunun modeli (View ile Controller arasındaki aracı sınıf)
public class LoginViewModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}
