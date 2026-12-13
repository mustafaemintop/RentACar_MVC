using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Models;

namespace RentACar.Controllers;

// Yakıt türü yönetimi. [Authorize] sınıfın üstünde olduğu için tüm action'lar sadece Admin'e açıktır.
[Authorize(Roles = "Admin")]
public class FuelTypesController : Controller
{
    private readonly CarRentalDbContext _context;

    public FuelTypesController(CarRentalDbContext context)
    {
        _context = context;
    }

    // GET: /FuelTypes
    // Ada göre sıralı liste. Include ile ilanlar da yüklenir ki ilan sayısı gösterilebilsin.
    public async Task<IActionResult> Index()
    {
        var fuelTypes = await _context.FuelTypes
            .Include(x => x.Cars)
            .OrderBy(x => x.Name)
            .AsNoTracking()
            .ToListAsync();
        return View(fuelTypes);
    }

    // GET: /FuelTypes/Create
    // Boş ekleme formunu gösterir.
    public IActionResult Create()
    {
        return View();
    }

    // POST: /FuelTypes/Create
    // Aynı isimde kayıt yoksa ekler, sonra listeye yönlendirir (PRG).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FuelType fuelType)
    {
        if (await _context.FuelTypes.AnyAsync(x => x.Name == fuelType.Name))
        {
            ModelState.AddModelError("Name", "Bu yakıt türü zaten kayıtlı.");
        }

        if (!ModelState.IsValid)
        {
            return View(fuelType);
        }

        _context.FuelTypes.Add(fuelType);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yakıt türü eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /FuelTypes/Edit/5
    // Kaydı bulur ve formda gösterir.
    public async Task<IActionResult> Edit(int id)
    {
        var fuelType = await _context.FuelTypes.FindAsync(id);
        if (fuelType == null)
        {
            return NotFound();
        }

        return View(fuelType);
    }

    // POST: /FuelTypes/Edit/5
    // Tekrar kontrolünde kaydın kendisi hariç tutulur. Güvenli güncelleme: Find + alan kopyalama.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FuelType fuelType)
    {
        if (id != fuelType.Id)
        {
            return NotFound();
        }

        if (await _context.FuelTypes.AnyAsync(x => x.Name == fuelType.Name && x.Id != fuelType.Id))
        {
            ModelState.AddModelError("Name", "Bu yakıt türü zaten kayıtlı.");
        }

        if (!ModelState.IsValid)
        {
            return View(fuelType);
        }

        var existing = await _context.FuelTypes.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = fuelType.Name;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yakıt türü güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /FuelTypes/Delete/5
    // Silme onay sayfası. İlan sayısı gösterilir; ilan varsa Sil butonu çıkmaz.
    public async Task<IActionResult> Delete(int id)
    {
        var fuelType = await _context.FuelTypes
            .Include(x => x.Cars)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (fuelType == null)
        {
            return NotFound();
        }

        return View(fuelType);
    }

    // POST: /FuelTypes/Delete/5
    // İlişki Restrict olduğu için silmeden önce ilan var mı diye bakılır (yoksa veritabanı hata fırlatır).
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var fuelType = await _context.FuelTypes.FindAsync(id);
        if (fuelType == null)
        {
            return NotFound();
        }

        if (await _context.Cars.AnyAsync(c => c.FuelTypeId == id))
        {
            TempData["Error"] = "Bu yakıt türüne ait ilanlar var, önce onları silin.";
            return RedirectToAction(nameof(Index));
        }

        _context.FuelTypes.Remove(fuelType);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yakıt türü silindi.";
        return RedirectToAction(nameof(Index));
    }
}
