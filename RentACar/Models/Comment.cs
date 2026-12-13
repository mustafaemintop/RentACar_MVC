using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// İlana yazılan yorum.
// Kullanıcılar ayrı veritabanında (CustomerAuth.db) olduğu için FK kurulamaz;
// yorum sahibi UserId ve UserEmail ile (kod tarafında) eşleştirilir.
public class Comment
{
    public int Id { get; set; }

    public int CarId { get; set; }
    public Car? Car { get; set; }

    // UserId ve UserEmail formdan değil, giriş yapan kullanıcıdan alınır.
    public string UserId { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yorum boş olamaz.")]
    [StringLength(500, MinimumLength = 2, ErrorMessage = "Yorum 2-500 karakter olmalı.")]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    // Yorum düzenlenmişse dolu olur.
    public DateTime? UpdatedAt { get; set; }
}
