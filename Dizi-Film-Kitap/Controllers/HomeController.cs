using Dizi_Film_Kitap.Data;
using Dizi_Film_Kitap.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Dizi_Film_Kitap.Controllers
{
    public class HomeController : Controller
    {
        private readonly UygulamaDbContext _context;

        public HomeController(UygulamaDbContext context)
        {
            _context = context;
        }

        // Ana sayfa: /
        public IActionResult Index()
        {
            var icerikler = _context.Icerikler.OrderBy(i => i.Id).ToList();
            return View(icerikler);
        }

        // Tür sayfası: /Home/Tur/dizi
        public IActionResult Tur(string id)
        {
            if (id != "dizi" && id != "film" && id != "kitap")
            {
                return NotFound();
            }

            var icerikler = _context.Icerikler
                .Where(i => i.Kategori == id)
                .OrderBy(i => i.Id)
                .ToList();

            ViewData["Tur"] = id;
            return View(icerikler);
        }

        // Mesaj formu buraya gönderir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MesajGonder(string? ad, string? metin)
        {
            ad = ad?.Trim();
            metin = metin?.Trim().Replace("\r\n", "\n");

            if (string.IsNullOrEmpty(metin))
            {
                TempData["MesajHata"] = "Göndermeden önce mesajını yaz.";
            }
            else if (metin.Length > 2000 || ad?.Length > 80)
            {
                TempData["MesajHata"] = "Mesajın ya da adın çok uzun.";
            }
            else
            {
                _context.Mesajlar.Add(new Mesaj
                {
                    Ad = string.IsNullOrEmpty(ad) ? null : ad,
                    Metin = metin,
                    Tarih = DateTime.Now,
                    Okundu = false
                });
                _context.SaveChanges();

                TempData["MesajTamam"] = "Mesajın gönderildi, teşekkürler.";
            }

            return RedirectToAction("Index", "Home", null, "mesaj-formu");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}