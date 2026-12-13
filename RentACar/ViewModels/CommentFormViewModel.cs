using System.ComponentModel.DataAnnotations;

namespace RentACar.ViewModels;

// Yorum ekleme/düzenleme formunun modeli. Comment entity'si doğrudan bağlanmaz,
// çünkü UserId gibi alanlar formdan gelmemeli (güvenlik ve ModelState).
public class CommentFormViewModel
{
    public int Id { get; set; }
    public int CarId { get; set; }

    [Required(ErrorMessage = "Yorum boş olamaz.")]
    [StringLength(500, MinimumLength = 2, ErrorMessage = "Yorum 2-500 karakter olmalı.")]
    public string Content { get; set; } = string.Empty;
}
