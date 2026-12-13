using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Models;
using RentACar.ViewModels;

namespace RentACar.Controllers;

// Kayıt, giriş, çıkış, profil ve yetkisiz erişim sayfası.
public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public AccountController(SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager, ApplicationDbContext context)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _context = context;
    }

    // GET: /Account/Register
    public IActionResult Register()
    {
        return View();
    }

    // POST: /Account/Register
    // Yeni kullanıcı "User" rolüyle oluşturulur ad soyad Claim olarak eklenir
    // boş bir profil kaydı açılır ve kullanıcı otomatik giriş yapar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        // İki şifre aynı olmalı
        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
        }
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Bu eposta ile kayıtlı kullanıcı var mı (UserName = Email olarak kaydediliyor)
        if (await _userManager.FindByNameAsync(model.Email) != null)
        {
            ModelState.AddModelError("Email", "This email is already registered.");
            return View(model);
        }

        var user = new IdentityUser { UserName = model.Email, Email = model.Email };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            // Identitynin şifre kuralları sağlanmadıysa kayıt oluşmaz
            ModelState.AddModelError("Password", "Password must be at least 6 characters and contain an uppercase letter, a lowercase letter, a digit and a symbol.");
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, "User");
        await _userManager.AddClaimAsync(user, new Claim("FullName", model.FullName));

        // Kullanıcının boş profilini oluştur (Profilim sayfasından doldurulur)
        _context.UserProfiles.Add(new UserProfile { UserId = user.Id });
        await _context.SaveChangesAsync();

        // Kayıttan sonra otomatik giriş
        await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, lockoutOnFailure: false);
        TempData["Success"] = "Registration successful, welcome!";
        return RedirectToAction("Index", "Home");
    }

    // GET: /Account/Login
    // returnUrl: kullanıcı giriş gerektiren bir sayfaya gitmek isterken buraya yönlendirildiyse o sayfanın adresi
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // UserName = Email olarak kaydedildiği için eposta ile giriş yapılır
        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        // Sadece kendi sitemizdeki adreslere geri dön (dış siteye yönlendirme saldırısını önler)
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // GET: /Account/Profile
    // Giriş yapan kullanıcının profilini gösterir
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var userId = _userManager.GetUserId(User);
        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

        var model = new ProfileViewModel();
        // Seed ile oluşan test hesaplarının profili olmayabilir o zaman form boş gelir
        if (profile != null)
        {
            model.Phone = profile.Phone;
            model.City = profile.City;
            model.LicenseYear = profile.LicenseYear;
        }
        return View(model);
    }

    // POST: /Account/Profile
    // Profil güncellenir kullanıcı sadece kendi profilini değiştirebilir (UserId formdan alınmaz)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = _userManager.GetUserId(User);
        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null)
        {
            profile = new UserProfile { UserId = userId! };
            _context.UserProfiles.Add(profile);
        }

        // Kayıt veritabanından çekilip alanlar tek tek güncellenir
        profile.Phone = model.Phone;
        profile.City = model.City;
        profile.LicenseYear = model.LicenseYear;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Your profile has been updated.";
        return RedirectToAction(nameof(Profile));
    }

    // GET: /Account/AccessDenied
    // Giriş yapmış ama yetkisi olmayan kullanıcı (403) buraya yönlendirilir
    public IActionResult AccessDenied()
    {
        return View();
    }
}
