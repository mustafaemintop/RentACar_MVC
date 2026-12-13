using System.ComponentModel.DataAnnotations;

namespace RentACar.ViewModels;

// Yorum ekleme/düzenleme formunun modeli Comment entitysi doğrudan bağlanmaz
// çünkü UserId gibi alanlar formdan gelmemeli (güvenlik ve ModelState)
public class CommentFormViewModel
{
    public int Id { get; set; }
    public int CarId { get; set; }

    [Required(ErrorMessage = "Comment cannot be empty.")]
    [StringLength(500, MinimumLength = 2, ErrorMessage = "Comment must be between 2 and 500 characters.")]
    public string Content { get; set; } = string.Empty;
}
