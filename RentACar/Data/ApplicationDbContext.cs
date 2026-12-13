using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentACar.Models;

namespace RentACar.Data;

// 1. VERİTABANI (CustomerAuth.db): Kullanıcı ve rol tabloları (AspNetUsers, AspNetRoles...)
// ve müşteriyle ilgili tablolar (profil, iletişim mesajları).
// Müşteri bilgileri iş verisinden (araç, kiralama) tamamen ayrı tutulur.
public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity tablolarının (AspNetUsers vb.) oluşması için bu satır şart.
        base.OnModelCreating(modelBuilder);

        // Her kullanıcının tek bir profili olabilir.
        modelBuilder.Entity<UserProfile>().HasIndex(p => p.UserId).IsUnique();
    }
}
