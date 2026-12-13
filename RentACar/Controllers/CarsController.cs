using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Models;
using RentACar.ViewModels;

namespace RentACar.Controllers;

// İlan (Car) controller'ı.
// Vitrin kısmı (listeleme, filtre, detay) Kişi 3'e, admin yönetimi (ekle, düzenle, sil) Kişi 2'ye aittir.
// Herkes SADECE kendi #region bloğunun içini doldurur.
public class CarsController : Controller
{
    private readonly CarRentalDbContext _context;

    public CarsController(CarRentalDbContext context)
    {
        _context = context;
    }

    #region KİŞİ 3 — Vitrin: listeleme, filtreleme, sayfalama, detay

    // GET: /Cars?page=1&minPrice=&maxPrice=&brandId=&fuelTypeId=
    public async Task<IActionResult> Index(int page = 1, int? minPrice = null,
        int? maxPrice = null, int? brandId = null, int? fuelTypeId = null)
    {
        return View(); // TODO Kişi 3
    }

    // GET: /Cars/Details/5
    public async Task<IActionResult> Details(int id)
    {
        return View(); // TODO Kişi 3
    }

    #endregion

    #region KİŞİ 2 — Admin ilan yönetimi: ekleme, düzenleme, silme

    // Create/Edit formlarındaki marka ve yakıt türü dropdown'larını doldurur (ViewBag + SelectList).
    // car verilirse onun markası ve yakıt türü seçili gelir.
    private async Task LoadDropdownsAsync(Car? car = null)
    {
        ViewBag.Brands = new SelectList(
            await _context.Brands.OrderBy(b => b.Name).ToListAsync(), "Id", "Name", car?.BrandId);
        ViewBag.FuelTypes = new SelectList(
            await _context.FuelTypes.OrderBy(f => f.Name).ToListAsync(), "Id", "Name", car?.FuelTypeId);
    }

    // GET: /Cars/Create
    // Boş ilan formunu dropdown'ları doldurulmuş olarak gösterir.
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View();
    }

    // POST: /Cars/Create
    // Form geçerliyse ilanı kaydeder ve yönlendirir (PRG: F5 ile aynı ilan iki kez eklenmez).
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Car car)
    {
        if (!ModelState.IsValid)
        {
            // Dropdown'lar formla birlikte geri gelmez, yeniden doldurulmalı.
            await LoadDropdownsAsync(car);
            return View(car);
        }

        _context.Cars.Add(car);
        await _context.SaveChangesAsync();

        TempData["Success"] = "İlan eklendi.";
        return RedirectToAction(nameof(Details), new { id = car.Id });
    }

    // GET: /Cars/Edit/5
    // İlanı bulur ve formu mevcut değerleriyle gösterir.
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null)
        {
            return NotFound();
        }

        await LoadDropdownsAsync(car);
        return View(car);
    }

    // POST: /Cars/Edit/5
    // Güvenli güncelleme: Update() yerine kayıt veritabanından çekilip alanlar tek tek kopyalanır.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Car car)
    {
        if (id != car.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(car);
            return View(car);
        }

        var existing = await _context.Cars.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.BrandId = car.BrandId;
        existing.ModelName = car.ModelName;
        existing.Year = car.Year;
        existing.Mileage = car.Mileage;
        existing.DailyPrice = car.DailyPrice;
        existing.FuelTypeId = car.FuelTypeId;
        existing.EnginePower = car.EnginePower;
        existing.StockCount = car.StockCount;
        existing.ImageUrl = car.ImageUrl;
        await _context.SaveChangesAsync();

        TempData["Success"] = "İlan güncellendi.";
        return RedirectToAction(nameof(Details), new { id = existing.Id });
    }

    // GET: /Cars/Delete/5 (silme onay sayfası)
    // Kaç yorumun silineceğini ve kiralama geçmişi olup olmadığını da gösterir.
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var car = await _context.Cars
            .Include(c => c.Brand)
            .Include(c => c.FuelType)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (car == null)
        {
            return NotFound();
        }

        ViewBag.CommentCount = await _context.Comments.CountAsync(c => c.CarId == id);
        ViewBag.HasRentals = await _context.Rentals.AnyAsync(r => r.CarId == id);
        return View(car);
    }

    // POST: /Cars/Delete/5
    // Kiralaması olan ilan silinmez (Restrict). Yorumlar Cascade sayesinde otomatik silinir.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car == null)
        {
            return NotFound();
        }

        // Sil butonu gizli olsa da URL'ye doğrudan POST atılabilir, bu yüzden tekrar kontrol edilir.
        if (await _context.Rentals.AnyAsync(r => r.CarId == id))
        {
            TempData["Error"] = "Bu ilanın kiralama geçmişi var, silinemez. Yayından kaldırmak için stoğu 0 yapın.";
            return RedirectToAction(nameof(Details), new { id });
        }

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();

        TempData["Success"] = "İlan silindi.";
        return RedirectToAction(nameof(Index));
    }

    #endregion
}
