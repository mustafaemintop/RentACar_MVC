using RentACar.Models;

namespace RentACar.ViewModels;

// Tüm İlanlar sayfasının taşıyıcı modeli: o sayfanın araçları ve sayfalama bilgisi.
public class CarListViewModel
{
    public List<Car> Cars { get; set; } = new();
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}
