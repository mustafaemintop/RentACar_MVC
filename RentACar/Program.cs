using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// İki ayrı veritabanı: kullanıcılar (Identity) ve iş verisi (araç, kiralama, yorum...).
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("IdentityConnection")));
builder.Services.AddDbContext<CarRentalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CarRentalConnection")));

// Identity: kullanıcı ve rol yönetimi, kullanıcılar ApplicationDbContext'te tutulur.
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Giriş yapılmamışsa (401) Login'e, yetki yoksa (403) AccessDenied'a yönlendir.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // Önce kimlik doğrulama (bu kişi kim?)
app.UseAuthorization();  // Sonra yetkilendirme (bu kişi ne yapabilir?)

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Rolleri ve test kullanıcılarını ekle (tablolar dotnet ef database update ile oluşturulmuş olmalı).
await DbSeeder.SeedAsync(app);

app.Run();
