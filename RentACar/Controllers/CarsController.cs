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

    // GET: /Cars/Create
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        return View(); // TODO Kişi 2
    }

    // POST: /Cars/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Car car)
    {
        return View(car); // TODO Kişi 2
    }

    // GET: /Cars/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        return View(); // TODO Kişi 2
    }

    // POST: /Cars/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Car car)
    {
        return View(car); // TODO Kişi 2
    }

    // GET: /Cars/Delete/5 (silme onay sayfası)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        return View(); // TODO Kişi 2
    }

    // POST: /Cars/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        return RedirectToAction(nameof(Index)); // TODO Kişi 2
    }

    #endregion
}
