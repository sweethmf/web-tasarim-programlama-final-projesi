using Dizi_Film_Kitap.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Dizi_Film_Kitap.Controllers
{
    public class AccountController : Controller
    {
        private readonly UygulamaDbContext _context;

        public AccountController(UygulamaDbContext context)
        {
            _context = context;
        }

        public IActionResult Giris()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return Redirect("/Admin");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(string? kullaniciAdi, string? sifre)
        {
            var ad = kullaniciAdi?.Trim() ?? "";
            var yonetici = _context.Yoneticiler.FirstOrDefault(y => y.KullaniciAdi == ad);

            if (yonetici == null || string.IsNullOrEmpty(sifre) || yonetici.Sifre != sifre)
            {
                ViewData["Hata"] = "Kullanıcı adı ya da şifre yanlış.";
                ViewData["KullaniciAdi"] = ad;
                return View();
            }

            var bilgiler = new List<Claim> { new(ClaimTypes.Name, yonetici.KullaniciAdi) };
            var kimlik = new ClaimsIdentity(bilgiler, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(kimlik));

            return Redirect("/Admin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/Account/Giris");
        }
    }
}