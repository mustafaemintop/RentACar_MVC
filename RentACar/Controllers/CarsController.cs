using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Models;
using RentACar.ViewModels;

namespace RentACar.Controllers;


public class CarsController : Controller
{
    private readonly CarRentalDbContext _context;

    public CarsController(CarRentalDbContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Index(int page = 1, int? minPrice = null,
        int? maxPrice = null, int? brandId = null, int? fuelTypeId = null)
    {
        const int pageSize = 10;

        IQueryable<Car> query = _context.Cars
            .Include(c => c.Brand)
            .Include(c => c.FuelType)
            .AsNoTracking();

        if (minPrice.HasValue)
        {
            query = query.Where(c => c.DailyPrice >= minPrice.Value);
        }
        if (maxPrice.HasValue)
        {
            query = query.Where(c => c.DailyPrice <= maxPrice.Value);
        }
        if (brandId.HasValue)
        {
            query = query.Where(c => c.BrandId == brandId.Value);
        }
        if (fuelTypeId.HasValue)
        {
            query = query.Where(c => c.FuelTypeId == fuelTypeId.Value);
        }

        int totalCount = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        // Hiç ilan yoksa da "Sayfa 1 / 1" görünsün; ?page=0 veya ?page=99 hata vermesin
        if (totalPages == 0) totalPages = 1;
        if (page < 1) page = 1;
        if (page > totalPages) page = totalPages;

        var cars = await query
            .OrderBy(c => c.DailyPrice).ThenBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Filtre değerleri viewa geri gönderilir sayfa linklerinde kaybolmasın diye
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.BrandId = brandId;
        ViewBag.FuelTypeId = fuelTypeId;
        ViewBag.Brands = new SelectList(
            await _context.Brands.OrderBy(b => b.Name).ToListAsync(), "Id", "Name", brandId);
        ViewBag.FuelTypes = new SelectList(
            await _context.FuelTypes.OrderBy(f => f.Name).ToListAsync(), "Id", "Name", fuelTypeId);

        return View(new CarListViewModel
        {
            Cars = cars,
            CurrentPage = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        });
    }

    // GET: /Cars/Details/5
    // İlan detayı: marka yakıt türü ve yorumlar tek sorguda (Eager Loading) yüklenir
    public async Task<IActionResult> Details(int id)
    {
        var car = await _context.Cars
            .Include(c => c.Brand)
            .Include(c => c.FuelType)
            .Include(c => c.Comments)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
        if (car == null)
        {
            return NotFound();
        }

        return View(car);
    }


    // Create/Edit formlarındaki marka ve yakıt türü dropdownlarını doldurur (ViewBag + SelectList)
    // car verilirse onun markası ve yakıt türü seçili gelir
    private async Task LoadDropdownsAsync(Car? car = null)
    {
        ViewBag.Brands = new SelectList(
            await _context.Brands.OrderBy(b => b.Name).ToListAsync(), "Id", "Name", car?.BrandId);
        ViewBag.FuelTypes = new SelectList(
            await _context.FuelTypes.OrderBy(f => f.Name).ToListAsync(), "Id", "Name", car?.FuelTypeId);
    }

    // GET: /Cars/Create
    // Boş ilan formunu dropdownları doldurulmuş olarak gösterir
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View();
    }

    // POST: /Cars/Create
    // Form geçerliyse ilanı kaydeder ve yönlendirir (PRG: F5 ile aynı ilan iki kez eklenmez)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Car car)
    {
        if (!ModelState.IsValid)
        {
            // Dropdownlar formla birlikte geri gelmez yeniden doldurulmalı
            await LoadDropdownsAsync(car);
            return View(car);
        }

        _context.Cars.Add(car);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Listing added.";
        return RedirectToAction(nameof(Details), new { id = car.Id });
    }

    // GET: /Cars/Edit/5
    // İlanı bulur ve formu mevcut değerleriyle gösterir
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
    // Güvenli güncelleme: Update() yerine kayıt veritabanından çekilip alanlar tek tek kopyalanır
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

        TempData["Success"] = "Listing updated.";
        return RedirectToAction(nameof(Details), new { id = existing.Id });
    }

    // GET: /Cars/Delete/5 (silme onay sayfası)
    // Kaç yorumun silineceğini ve kiralama geçmişi olup olmadığını da gösterir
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
    // Kiralaması olan ilan silinmez (Restrict). Yorumlar Cascade sayesinde otomatik silinir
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

        // Sil butonu gizli olsa da URLye doğrudan POST atılabilir bu yüzden tekrar kontrol edilir
        if (await _context.Rentals.AnyAsync(r => r.CarId == id))
        {
            TempData["Error"] = "This listing has rental history and cannot be deleted. Set the stock to 0 to take it off the market.";
            return RedirectToAction(nameof(Details), new { id });
        }

        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Listing deleted.";
        return RedirectToAction(nameof(Index));
    }


}

