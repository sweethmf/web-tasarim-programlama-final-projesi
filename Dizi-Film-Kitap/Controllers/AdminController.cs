using Dizi_Film_Kitap.Data;
using Dizi_Film_Kitap.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Dizi_Film_Kitap.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private const long EnBuyukFotograf = 5 * 1024 * 1024; // 5 MB

        private readonly UygulamaDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(UygulamaDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ---------- İçerikler ----------

        // /Admin yeni ekleme, /Admin/Index/5 ise 5 numarayı düzenleme
        public IActionResult Index(int? id)
        {
            if (id == null)
            {
                return IcerikSayfasi(new Icerik { Kategori = "dizi" });
            }

            var icerik = _context.Icerikler.Find(id.Value);
            if (icerik == null)
            {
                return NotFound();
            }
            return IcerikSayfasi(icerik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Kaydet(int id, string? kategori, string? isim, string? aciklama, IFormFile? fotograf)
        {
            kategori = kategori?.Trim() ?? "";
            isim = isim?.Trim() ?? "";
            aciklama = aciklama?.Trim().Replace("\r\n", "\n") ?? "";

            var icerik = id == 0 ? new Icerik() : _context.Icerikler.Find(id);
            if (icerik == null)
            {
                return NotFound();
            }

            var uzanti = fotograf == null ? null : FotografUzantisi(fotograf);

            string? hata = null;
            if (kategori != "dizi" && kategori != "film" && kategori != "kitap")
                hata = "Tür seç.";
            else if (isim == "" || isim.Length > 120)
                hata = "İsim boş olamaz, en fazla 120 karakter olabilir.";
            else if (aciklama == "" || aciklama.Length > 1000)
                hata = "Açıklama boş olamaz, en fazla 1000 karakter olabilir.";
            else if (id == 0 && fotograf == null)
                hata = "Bir fotoğraf seç.";
            else if (fotograf != null && fotograf.Length > EnBuyukFotograf)
                hata = "Fotoğraf en fazla 5 MB olabilir.";
            else if (fotograf != null && uzanti == null)
                hata = "Fotoğraf JPG, PNG, WEBP veya GIF olmalı.";

            if (hata != null)
            {
                // Yazılanlar kaybolmasın diye form aynı bilgilerle geri açılır
                ViewData["Hata"] = hata;
                return IcerikSayfasi(new Icerik
                {
                    Id = id,
                    Kategori = kategori,
                    Isim = isim,
                    Aciklama = aciklama,
                    GorselYolu = icerik.GorselYolu
                });
            }

            var eskiGorsel = icerik.GorselYolu;

            icerik.Kategori = kategori;
            icerik.Isim = isim;
            icerik.Aciklama = aciklama;
            if (fotograf != null)
            {
                icerik.GorselYolu = FotografKaydet(fotograf, uzanti!);
            }

            if (id == 0)
            {
                _context.Icerikler.Add(icerik);
            }
            _context.SaveChanges();

            if (fotograf != null)
            {
                FotografSil(eskiGorsel);
            }

            TempData["Durum"] = id == 0 ? $"{isim} eklendi." : $"{isim} güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            var icerik = _context.Icerikler.Find(id);
            if (icerik != null)
            {
                _context.Icerikler.Remove(icerik);
                _context.SaveChanges();
                FotografSil(icerik.GorselYolu);
                TempData["Durum"] = $"{icerik.Isim} silindi.";
            }
            return RedirectToAction("Index");
        }

        // ---------- Mesajlar ----------

        public IActionResult Mesajlar()
        {
            var mesajlar = _context.Mesajlar
                .OrderByDescending(m => m.Tarih)
                .ToList();
            return View(mesajlar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MesajOkundu(int id)
        {
            var mesaj = _context.Mesajlar.Find(id);
            if (mesaj != null)
            {
                mesaj.Okundu = !mesaj.Okundu;
                _context.SaveChanges();
            }
            return RedirectToAction("Mesajlar");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MesajSil(int id)
        {
            var mesaj = _context.Mesajlar.Find(id);
            if (mesaj != null)
            {
                _context.Mesajlar.Remove(mesaj);
                _context.SaveChanges();
            }
            return RedirectToAction("Mesajlar");
        }

        // ---------- Yardımcılar ----------

        private IActionResult IcerikSayfasi(Icerik form)
        {
            ViewData["Form"] = form;
            return View("Index", _context.Icerikler.OrderBy(i => i.Id).ToList());
        }

        // Dosyanın adına değil, ilk baytlarına bakar
        private static string? FotografUzantisi(IFormFile dosya)
        {
            var bas = new byte[12];
            using var akis = dosya.OpenReadStream();
            akis.ReadAtLeast(bas, bas.Length, throwOnEndOfStream: false);

            if (bas[0] == 0xFF && bas[1] == 0xD8 && bas[2] == 0xFF) return ".jpg";
            if (bas[0] == 0x89 && bas[1] == 0x50 && bas[2] == 0x4E && bas[3] == 0x47) return ".png";

            var yazi = Encoding.ASCII.GetString(bas);
            if (yazi.StartsWith("GIF8", StringComparison.Ordinal)) return ".gif";
            if (yazi.StartsWith("RIFF", StringComparison.Ordinal)
                && yazi.EndsWith("WEBP", StringComparison.Ordinal)) return ".webp";

            return null;
        }

        private string FotografKaydet(IFormFile dosya, string uzanti)
        {
            var klasor = Path.Combine(_env.WebRootPath, "yuklemeler");
            Directory.CreateDirectory(klasor);

            var ad = Guid.NewGuid().ToString("N") + uzanti;
            using var hedef = System.IO.File.Create(Path.Combine(klasor, ad));
            dosya.CopyTo(hedef);

            return "/yuklemeler/" + ad;
        }

        // Sadece panelden yüklenenleri siler, hazır 9 kapağa dokunmaz
        private void FotografSil(string yol)
        {
            if (!yol.StartsWith("/yuklemeler/", StringComparison.Ordinal))
            {
                return;
            }

            var dosya = Path.Combine(_env.WebRootPath, "yuklemeler", Path.GetFileName(yol));
            if (System.IO.File.Exists(dosya))
            {
                System.IO.File.Delete(dosya);
            }
        }
    }
}