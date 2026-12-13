using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RentACar.ViewModels;

namespace RentACar.Controllers;

// Giriş, çıkış ve yetkisiz erişim sayfası. (Kayıt ol: Kişi 1, Aşama B'de eklenecek.)
public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;

    public AccountController(SignInManager<IdentityUser> signInManager)
    {
        _signInManager = signInManager;
    }

    // GET: /Account/Login
    // returnUrl: kullanıcı giriş gerektiren bir sayfaya gitmek isterken buraya yönlendirildiyse o sayfanın adresi.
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

        // UserName = Email olarak kaydedildiği için e-posta ile giriş yapılır.
        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        // Sadece kendi sitemizdeki adreslere geri dön (dış siteye yönlendirme saldırısını önler).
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

    // GET: /Account/AccessDenied
    // Giriş yapmış ama yetkisi olmayan kullanıcı (403) buraya yönlendirilir.
    public IActionResult AccessDenied()
    {
        return View();
    }
}
