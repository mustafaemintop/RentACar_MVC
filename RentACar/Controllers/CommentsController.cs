using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Models;
using RentACar.ViewModels;

namespace RentACar.Controllers;

// Yorum ekleme düzenleme ve silme [Authorize] sınıfın üstünde: giriş yapmadan hiçbiri çalışmaz
[Authorize]
public class CommentsController : Controller
{
    private readonly CarRentalDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public CommentsController(CarRentalDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // POST: /Comments/Create
    // Yorum sahibi bilgisi formdan değil giriş yapan kullanıcıdan alınır
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CommentFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Comment must be between 2 and 500 characters.";
            return RedirectToAction("Details", "Cars", new { id = vm.CarId });
        }

        var car = await _context.Cars.FindAsync(vm.CarId);
        if (car == null)
        {
            return NotFound();
        }

        var comment = new Comment
        {
            CarId = car.Id,
            UserId = _userManager.GetUserId(User)!,
            UserEmail = User.Identity!.Name!,
            Content = vm.Content,
            CreatedAt = DateTime.Now
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Your comment has been added.";
        return RedirectToAction("Details", "Cars", new { id = car.Id });
    }

    // GET: /Comments/Edit/5
    // Sadece yorumun sahibi düzenleyebilir (Admin bile başkasının yorumunu değiştiremez)
    public async Task<IActionResult> Edit(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
        {
            return NotFound();
        }

        if (comment.UserId != _userManager.GetUserId(User))
        {
            return Forbid();
        }

        var vm = new CommentFormViewModel
        {
            Id = comment.Id,
            CarId = comment.CarId,
            Content = comment.Content
        };
        return View(vm);
    }

    // POST: /Comments/Edit/5
    // Sahiplik tekrar kontrol edilir çünkü URLden başka bir yorumun Idsi gönderilebilir
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CommentFormViewModel vm)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
        {
            return NotFound();
        }

        if (comment.UserId != _userManager.GetUserId(User))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        // Güvenli güncelleme: sadece içerik ve düzenlenme tarihi değişir
        comment.Content = vm.Content;
        comment.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Your comment has been updated.";
        return RedirectToAction("Details", "Cars", new { id = comment.CarId });
    }

    // GET: /Comments/Delete/5 (silme onay sayfası)
    // Yorumun sahibi veya Admin silebilir
    public async Task<IActionResult> Delete(int id)
    {
        var comment = await _context.Comments
            .Include(c => c.Car!.Brand)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (comment == null)
        {
            return NotFound();
        }

        if (comment.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        return View(comment);
    }

    // POST: /Comments/Delete/5
    // Aynı yetki kontrolü tekrar yapılır, sonra yorum silinip ilan detayına dönülür
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
        {
            return NotFound();
        }

        if (comment.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        int carId = comment.CarId;
        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Comment deleted.";
        return RedirectToAction("Details", "Cars", new { id = carId });
    }
}
