using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Models;

namespace RentACar.Controllers;

// Marka yönetimi [Authorize] sınıfın üstünde olduğu için tüm actionlar sadece Admine açıktır
[Authorize(Roles = "Admin")]
public class BrandsController : Controller
{
    private readonly CarRentalDbContext _context;

    public BrandsController(CarRentalDbContext context)
    {
        _context = context;
    }

    // GET: /Brands
    // Ada göre sıralı liste Include ile ilanlar da yüklenir ki ilan sayısı gösterilebilsin
    public async Task<IActionResult> Index()
    {
        var brands = await _context.Brands
            .Include(x => x.Cars)
            .OrderBy(x => x.Name)
            .AsNoTracking()
            .ToListAsync();
        return View(brands);
    }

    // GET: /Brands/Create
    // Boş ekleme formunu gösterir
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Brands/Create
    // Aynı isimde kayıt yoksa ekler sonra listeye yönlendirir (PRG)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Brand brand)
    {
        if (await _context.Brands.AnyAsync(x => x.Name == brand.Name))
        {
            ModelState.AddModelError("Name", "This brand already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(brand);
        }

        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Brand added.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Brands/Edit/5
    // Kaydı bulur ve formda gösterir
    public async Task<IActionResult> Edit(int id)
    {
        var brand = await _context.Brands.FindAsync(id);
        if (brand == null)
        {
            return NotFound();
        }

        return View(brand);
    }

    // POST: /Brands/Edit/5
    // Tekrar kontrolünde kaydın kendisi hariç tutulur Güvenli güncelleme: Find + alan kopyalama
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Brand brand)
    {
        if (id != brand.Id)
        {
            return NotFound();
        }

        if (await _context.Brands.AnyAsync(x => x.Name == brand.Name && x.Id != brand.Id))
        {
            ModelState.AddModelError("Name", "This brand already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(brand);
        }

        var existing = await _context.Brands.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = brand.Name;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Brand updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Brands/Delete/5
    // Silme onay sayfası İlan sayısı gösterilir ilan varsa Sil butonu çıkmaz
    public async Task<IActionResult> Delete(int id)
    {
        var brand = await _context.Brands
            .Include(x => x.Cars)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (brand == null)
        {
            return NotFound();
        }

        return View(brand);
    }

    // POST: /Brands/Delete/5
    // İlişki Restrict olduğu için silmeden önce ilan var mı diye bakılır (yoksa veritabanı hata fırlatır)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var brand = await _context.Brands.FindAsync(id);
        if (brand == null)
        {
            return NotFound();
        }

        if (await _context.Cars.AnyAsync(c => c.BrandId == id))
        {
            TempData["Error"] = "There are listings for this brand, delete them first.";
            return RedirectToAction(nameof(Index));
        }

        _context.Brands.Remove(brand);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Brand deleted.";
        return RedirectToAction(nameof(Index));
    }
}
