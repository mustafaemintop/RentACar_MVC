using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace RentACar.Data;

// Uygulama her açıldığında çalışır (eksik olanları ekler, var olanlara dokunmaz):
// 1) "Admin" ve "User" rollerini oluşturur.
// 2) Test için bir Admin ve bir User hesabı oluşturur (ad soyad Claim olarak saklanır).
// Not: Tabloların önceden oluşturulmuş olması gerekir:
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
        await CreateUserAsync(userManager, "admin@rentacar.com", "Admin123!", "Sistem Yöneticisi", "Admin");
        await CreateUserAsync(userManager, "user@rentacar.com", "User123!", "Deneme Kullanıcısı", "User");
    }

    // Kullanıcı yoksa oluşturur, rolünü atar ve ad soyadını "FullName" claim'i olarak ekler.
    // UserName = Email yapılır, böylece User.Identity.Name her zaman e-postayı verir.
    // Claim'ler girişte cookie'ye yazılır; ekranda User.FindFirstValue("FullName") ile okunur.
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
