using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RentACar.Models;

namespace RentACar.Data;

// Uygulama her açıldığında çalışır (eksik olanları ekler, var olanlara dokunmaz):
// 1) "Admin" ve "User" rollerini oluşturur
// 2) Test için bir Admin ve bir User hesabı oluşturur (ad soyad Claim olarak saklanır)
// 3) Görseli boş olan araçlara modeline uygun fotoğrafı atar (wwwroot/images)
// Not: Tabloların önceden oluşturulmuş olması gerekir
//   dotnet ef database update -c ApplicationDbContext
//   dotnet ef database update -c CarRentalDbContext
public static class DbSeeder
{
    public static async Task SeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var roleName in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        await CreateUserAsync(userManager, "admin@rentacar.com", "Admin123!", "System Administrator", "Admin");
        await CreateUserAsync(userManager, "user@rentacar.com", "User123!", "Test User", "User");

        var carDb = scope.ServiceProvider.GetRequiredService<CarRentalDbContext>();
        await BackfillCarImagesAsync(carDb);
        await SeedCommentsAsync(carDb, userManager);
    }

    // Hiç yorum yoksa örnek yorumlar ekler. UserId ancak hesaplar oluştuktan sonra bilindiği için
    // HasData yerine burada eklenir
    private static async Task SeedCommentsAsync(CarRentalDbContext carDb, UserManager<IdentityUser> userManager)
    {
        if (await carDb.Comments.AnyAsync())
        {
            return;
        }

        var user = await userManager.FindByNameAsync("user@rentacar.com");
        var admin = await userManager.FindByNameAsync("admin@rentacar.com");
        if (user == null || admin == null)
        {
            return;
        }

        var samples = new (string Model, IdentityUser Author, int DaysAgo, string Content)[]
        {
            ("Clio", user, 9, "Very economical in city traffic and easy to park."),
            ("Clio", admin, 8, "Thank you for your feedback. We are glad you enjoyed the car."),
            ("Egea", user, 7, "Spacious trunk, perfect for a weekend trip."),
            ("Corolla", user, 5, "The hybrid engine is quiet and fuel consumption is low."),
            ("Passat", user, 4, "Comfortable on long drives. The pick-up process was quick."),
            ("Civic", user, 2, "Clean car and fun to drive. I would rent it again.")
        };

        foreach (var sample in samples)
        {
            var car = await carDb.Cars.FirstOrDefaultAsync(c => c.ModelName == sample.Model);
            if (car == null)
            {
                continue;
            }

            carDb.Comments.Add(new Comment
            {
                CarId = car.Id,
                UserId = sample.Author.Id,
                UserEmail = sample.Author.Email!,
                Content = sample.Content,
                CreatedAt = DateTime.Now.AddDays(-sample.DaysAgo)
            });
        }

        await carDb.SaveChangesAsync();
    }

    // ImageUrl alanı boş olan araçlara model adına göre wwwroot/images altındaki fotoğraf atanır
    // Admin tarafından girilmiş bir görsel varsa ona dokunulmaz
    private static async Task BackfillCarImagesAsync(CarRentalDbContext carDb)
    {
        var imageMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Passat"] = "/images/car-vw-passat.jpg",
            ["Golf"] = "/images/car-vw-golf.jpg",
            ["Clio"] = "/images/car-renault-clio.jpg",
            ["Megane"] = "/images/car-renault-megane.jpg",
            ["C-HR"] = "/images/car-toyota-chr.jpg",
            ["Corolla"] = "/images/car-toyota-corolla.jpg",
            ["Egea"] = "/images/car-fiat-egea.jpg",
            ["i20"] = "/images/car-hyundai-i20.jpg",
            ["Civic"] = "/images/car-honda-civic.jpg",
            ["Focus"] = "/images/car-ford-focus.jpg",
            ["Duster"] = "/images/car-dacia-duster.jpg",
            ["3008"] = "/images/car-peugeot-3008.jpg"
        };

        var cars = await carDb.Cars.Where(c => c.ImageUrl == null || c.ImageUrl == "").ToListAsync();

        var updated = false;
        foreach (var car in cars)
        {
            if (imageMap.TryGetValue(car.ModelName, out var imageUrl))
            {
                car.ImageUrl = imageUrl;
                updated = true;
            }
        }

        if (updated)
        {
            await carDb.SaveChangesAsync();
        }
    }

    // Kullanıcı yoksa oluşturur rolünü atar ve ad soyadını "FullName" claimi olarak ekler
    // UserName = Email yapılır,böylece User.Identity.Name her zaman epostayı verir
    // Claimler girişte cookieye yazılır ekranda User.FindFirstValue("FullName") ile okunur
    private static async Task CreateUserAsync(UserManager<IdentityUser> userManager,
        string email, string password, string fullName, string role)
    {
        if (await userManager.FindByNameAsync(email) != null)
        {
            return;
        }

        var user = new IdentityUser { UserName = email, Email = email };
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
            await userManager.AddClaimAsync(user, new Claim("FullName", fullName));
        }
    }
}
