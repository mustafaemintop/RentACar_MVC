using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// İletişim formundan gönderilen mesaj Admin panelinde listelenir ve silinebilir
public class ContactMessage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, ErrorMessage = "Full name can be at most 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message cannot be empty.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 1000 characters.")]
    public string Message { get; set; } = string.Empty;

    // Formdan değil kaydedilirken DateTime.Now ile doldurulur
    public DateTime CreatedAt { get; set; }
}
