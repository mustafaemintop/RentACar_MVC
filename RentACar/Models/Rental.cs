using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// Kiralama kaydı kayıt silinmez teslim alınınca IsReturned = true olur
// Kullanıcı ayrı veritabanında olduğu için UserId ve UserEmail ile eşleştirilir
public class Rental
{
    public int Id { get; set; }

    public int CarId { get; set; }
    public Car? Car { get; set; }

    // Aracın teslim alınacağı şube
    public int LocationId { get; set; }
    public Location? Location { get; set; }

    // UserId ve UserEmail formdan değil giriş yapan kullanıcıdan alınır
    public string UserId { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;

    [Range(1, 30, ErrorMessage = "Must be between 1 and 30 days.")]
    public int Days { get; set; }

    // Formdan alınmaz backend'de Days * DailyPrice olarak hesaplanır
    public int TotalPrice { get; set; }

    public DateTime RentalDate { get; set; }

    public bool IsReturned { get; set; }

    public DateTime? ReturnDate { get; set; }
}
