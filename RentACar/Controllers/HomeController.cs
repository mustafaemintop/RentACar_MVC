using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Models;

namespace RentACar.Controllers;

// Ana sayfa, iletişim formu ve (admin için) iletişim mesajları.
public class HomeController : Controller
{
    private readonly CarRentalDbContext _carContext;   // araç verisi (CarRental.db)
    private readonly ApplicationDbContext _context;    // iletişim mesajları (CustomerAuth.db)

    public HomeController(CarRentalDbContext carContext, ApplicationDbContext context)
    {
        _carContext = carContext;
        _context = context;
    }

    // GET: /
    // Stoğu 0 olmayan araçlardan stoğu en az olan 3 tanesi gösterilir.
    // Sıra: filtrele (Where) -> sırala (OrderBy) -> ilk 3'ü al (Take).
    public async Task<IActionResult> Index()
    {
        var cars = await _carContext.Cars
            .Include(c => c.Brand)
            .Include(c => c.FuelType)
            .Where(c => c.StockCount > 0)
            .OrderBy(c => c.StockCount)
            .ThenBy(c => c.Id)
            .Take(3)
            .AsNoTracking()
            .ToListAsync();
        return View(cars);
    }

    // GET: /Home/Contact
    public IActionResult Contact()
    {
        return View();
    }

    // POST: /Home/Contact
    // Herkes (giriş yapmadan da) mesaj gönderebilir.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactMessage contactMessage)
    {
        if (!ModelState.IsValid)
        {
            return View(contactMessage);
        }

        contactMessage.CreatedAt = DateTime.Now;
        _context.ContactMessages.Add(contactMessage);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Mesajınız gönderildi, teşekkür ederiz.";
        return RedirectToAction(nameof(Contact));
    }

    // GET: /Home/Messages
    // Sadece Admin: gelen mesajlar yeniden eskiye listelenir.
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Messages()
    {
        var messages = await _context.ContactMessages
            .OrderByDescending(m => m.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
        return View(messages);
    }

    // POST: /Home/DeleteMessage/5
    // Sadece Admin: mesajı siler.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteMessage(int id)
    {
        var message = await _context.ContactMessages.FindAsync(id);
        if (message == null)
        {
            return NotFound();
        }

        _context.ContactMessages.Remove(message);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Mesaj silindi.";
        return RedirectToAction(nameof(Messages));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
