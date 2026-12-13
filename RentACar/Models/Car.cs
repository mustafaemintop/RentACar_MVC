using System.ComponentModel.DataAnnotations;

namespace RentACar.Models;

// İlan (araç) tablosu. Marka ve yakıt türü ayrı tablolara FK ile bağlıdır.
public class Car
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir marka seçin.")]
    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    [Required(ErrorMessage = "Model zorunludur.")]
    [StringLength(50, ErrorMessage = "Model en fazla 50 karakter olabilir.")]
    public string ModelName { get; set; } = string.Empty;

    [Range(1990, 2026, ErrorMessage = "Yıl 1990-2026 arasında olmalı.")]
    public int Year { get; set; }

    [Range(0, 1000000, ErrorMessage = "Kilometre 0-1.000.000 arasında olmalı.")]
    public int Mileage { get; set; }

    // Fiyatlar tam lira olarak tutulur (int): kuruş gerekmez, ondalık ayıracı (virgül/nokta) sorunu da çıkmaz.
    [Range(1, 100000, ErrorMessage = "Fiyat 1-100.000 ₺ arasında olmalı.")]
    public int DailyPrice { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir yakıt türü seçin.")]
    public int FuelTypeId { get; set; }
    public FuelType? FuelType { get; set; }

    // Opsiyonel alan: [Required] yok. Boş bırakılırsa ekranda "Belirtilmedi" yazılır.
    [StringLength(50, ErrorMessage = "Motor gücü en fazla 50 karakter olabilir.")]
    public string? EnginePower { get; set; }

    [Range(0, 1000, ErrorMessage = "Stok 0-1000 arasında olmalı.")]
    public int StockCount { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    // Navigation property'ler (veritabanında sütun değildir).
    public List<Comment> Comments { get; set; } = new();
    public List<Rental> Rentals { get; set; } = new();
}
