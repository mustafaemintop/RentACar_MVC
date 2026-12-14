using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentACar.Models;

namespace RentACar.Data;

// 1.veritabanı CustomerAuth.db kullanıcı ve rol tabloları (AspNetUsers AspNetRoles vs)
// bir de müşteriyle ilgili tablolar profil ve iletişim mesajları
// müşteri bilgileri iş verisinden (araç kiralama) tamamen ayrı tutuluyor
public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity tablolarının (AspNetUsers vb) oluşması için bu satır şart
        base.OnModelCreating(modelBuilder);

        // Her kullanıcının tek bir profili olabilir
        modelBuilder.Entity<UserProfile>().HasIndex(p => p.UserId).IsUnique();
    }
}
