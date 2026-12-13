using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// İletişim formundan gönderilen mesaj. Admin panelinde listelenir ve silinebilir.
public class ContactMessage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesaj boş olamaz.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Mesaj 10-1000 karakter olmalı.")]
    public string Message { get; set; } = string.Empty;

    // Formdan değil, kaydedilirken DateTime.Now ile doldurulur.
    public DateTime CreatedAt { get; set; }
}
