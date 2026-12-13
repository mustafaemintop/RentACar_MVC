using Microsoft.EntityFrameworkCore;
using RentACar.Models;

namespace RentACar.Data;

// 2. VERİTABANI (CarRental.db): İlan, marka, yakıt türü, şube, kiralama ve yorum tabloları.
public class CarRentalDbContext : DbContext
{
    public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options) : base(options) { }

    public DbSet<Car> Cars { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<FuelType> FuelTypes { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Rental> Rentals { get; set; }
    public DbSet<Comment> Comments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- İlişkiler ve silme davranışları (Fluent API) ---

        // Araç silinince yorumları da otomatik silinir.
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Car).WithMany(car => car.Comments)
            .HasForeignKey(c => c.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        // Kiralama geçmişi olan araç silinemez (ciro bilgisi kaybolmasın).
        modelBuilder.Entity<Rental>()
            .HasOne(r => r.Car).WithMany(c => c.Rentals)
            .HasForeignKey(r => r.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        // Kiralaması olan şube silinemez.
        modelBuilder.Entity<Rental>()
            .HasOne(r => r.Location).WithMany(l => l.Rentals)
            .HasForeignKey(r => r.LocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // İlanı olan marka silinemez.
        modelBuilder.Entity<Car>()
            .HasOne(c => c.Brand).WithMany(b => b.Cars)
            .HasForeignKey(c => c.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        // İlanı olan yakıt türü silinemez.
        modelBuilder.Entity<Car>()
            .HasOne(c => c.FuelType).WithMany(f => f.Cars)
            .HasForeignKey(c => c.FuelTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Aynı isimde iki marka / yakıt türü olamaz.
        modelBuilder.Entity<Brand>().HasIndex(b => b.Name).IsUnique();
        modelBuilder.Entity<FuelType>().HasIndex(f => f.Name).IsUnique();

        // --- Başlangıç verileri (Seed Data) ---

        modelBuilder.Entity<Brand>().HasData(
            new Brand { Id = 1, Name = "Renault" },
            new Brand { Id = 2, Name = "Fiat" },
            new Brand { Id = 3, Name = "Toyota" },
            new Brand { Id = 4, Name = "Volkswagen" },
            new Brand { Id = 5, Name = "Hyundai" },
            new Brand { Id = 6, Name = "Honda" },
            new Brand { Id = 7, Name = "Ford" },
            new Brand { Id = 8, Name = "Dacia" },
            new Brand { Id = 9, Name = "Peugeot" }
        );

        modelBuilder.Entity<FuelType>().HasData(
            new FuelType { Id = 1, Name = "Benzin" },
            new FuelType { Id = 2, Name = "Dizel" },
            new FuelType { Id = 3, Name = "Hibrit" },
            new FuelType { Id = 4, Name = "Elektrik" }
        );

        modelBuilder.Entity<Location>().HasData(
            new Location { Id = 1, Name = "Adapazarı Şubesi", City = "Sakarya" },
            new Location { Id = 2, Name = "Kadıköy Şubesi", City = "İstanbul" },
            new Location { Id = 3, Name = "Çankaya Şubesi", City = "Ankara" }
        );

        // 12 araç: 10'arlı sayfalamada 2. sayfa görünsün diye.
        // Id 10'un stoğu 0 (Stokta Yok testi), bazılarının motor gücü boş (Belirtilmedi testi).
        modelBuilder.Entity<Car>().HasData(
            new Car { Id = 1, BrandId = 1, ModelName = "Clio", Year = 2021, Mileage = 38200, DailyPrice = 1250, FuelTypeId = 1, EnginePower = "1.0 TCe 100 HP", StockCount = 4 },
            new Car { Id = 2, BrandId = 2, ModelName = "Egea", Year = 2022, Mileage = 21700, DailyPrice = 1400, FuelTypeId = 2, EnginePower = "1.6 MultiJet 130 HP", StockCount = 3 },
            new Car { Id = 3, BrandId = 3, ModelName = "Corolla", Year = 2020, Mileage = 62300, DailyPrice = 1650, FuelTypeId = 3, EnginePower = "1.8 Hybrid 122 HP", StockCount = 2 },
            new Car { Id = 4, BrandId = 4, ModelName = "Passat", Year = 2019, Mileage = 84000, DailyPrice = 2100, FuelTypeId = 2, EnginePower = null, StockCount = 1 },
            new Car { Id = 5, BrandId = 5, ModelName = "i20", Year = 2023, Mileage = 9800, DailyPrice = 1300, FuelTypeId = 1, EnginePower = "1.0 T-GDI 100 HP", StockCount = 5 },
            new Car { Id = 6, BrandId = 6, ModelName = "Civic", Year = 2021, Mileage = 41500, DailyPrice = 1850, FuelTypeId = 1, EnginePower = "1.5 VTEC 129 HP", StockCount = 1 },
            new Car { Id = 7, BrandId = 7, ModelName = "Focus", Year = 2018, Mileage = 97400, DailyPrice = 1150, FuelTypeId = 2, EnginePower = null, StockCount = 2 },
            new Car { Id = 8, BrandId = 8, ModelName = "Duster", Year = 2022, Mileage = 27600, DailyPrice = 1700, FuelTypeId = 2, EnginePower = "1.5 dCi 115 HP", StockCount = 3 },
            new Car { Id = 9, BrandId = 9, ModelName = "3008", Year = 2020, Mileage = 55100, DailyPrice = 2250, FuelTypeId = 2, EnginePower = "1.5 BlueHDi 130 HP", StockCount = 2 },
            new Car { Id = 10, BrandId = 3, ModelName = "C-HR", Year = 2022, Mileage = 30500, DailyPrice = 1900, FuelTypeId = 3, EnginePower = "1.8 Hybrid 122 HP", StockCount = 0 },
            new Car { Id = 11, BrandId = 1, ModelName = "Megane", Year = 2021, Mileage = 45000, DailyPrice = 1450, FuelTypeId = 2, EnginePower = "1.5 dCi 115 HP", StockCount = 6 },
            new Car { Id = 12, BrandId = 4, ModelName = "Golf", Year = 2020, Mileage = 58000, DailyPrice = 1600, FuelTypeId = 1, EnginePower = null, StockCount = 3 }
        );
    }
}
