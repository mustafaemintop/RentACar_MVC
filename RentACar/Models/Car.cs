using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// İlan (araç) tablosu marka ve yakıt türü ayrı tablolara FK ile bağlıdır
public class Car
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a brand.")]
    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    [Required(ErrorMessage = "Model is required.")]
    [StringLength(50, ErrorMessage = "Model can be at most 50 characters.")]
    public string ModelName { get; set; } = string.Empty;

    [Range(1990, 2026, ErrorMessage = "Year must be between 1990 and 2026.")]
    public int Year { get; set; }

    [Range(0, 1000000, ErrorMessage = "Mileage must be between 0 and 1,000,000.")]
    public int Mileage { get; set; }

    // Fiyatlar tam lira olarak tutulur (int) kuruş gerekmez ondalık ayıracı (virgül/nokta) sorunu da çıkmaz
    [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100,000 ₺.")]
    public int DailyPrice { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a fuel type.")]
    public int FuelTypeId { get; set; }
    public FuelType? FuelType { get; set; }

    // Opsiyonel alan [Required] yok Boş bırakılırsa ekranda "Belirtilmedi" yazılır
    [StringLength(50, ErrorMessage = "Engine power can be at most 50 characters.")]
    public string? EnginePower { get; set; }

    [Range(0, 1000, ErrorMessage = "Stock must be between 0 and 1000.")]
    public int StockCount { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    // Navigation propertyler (veritabanında sütun değildir)
    public List<Comment> Comments { get; set; } = new();
    public List<Rental> Rentals { get; set; } = new();
}
