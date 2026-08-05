using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EtkinlikYonetim.Business.Services;
using EtkinlikYonetim.Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EtkinlikYonetim.UI.Controllers
{
    public class YonetimController : Controller
    {
        private readonly IEtkinlikServisi _etkinlikServisi;
        private readonly KullaniciServisi _kullaniciServisi;

        public YonetimController(IEtkinlikServisi etkinlikServisi, KullaniciServisi kullaniciServisi)
        {
            _etkinlikServisi = etkinlikServisi;
            _kullaniciServisi = kullaniciServisi;
        }

        public IActionResult Index()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("GirisYap", "Hesap");

            var etkinlikler = _etkinlikServisi.TumunuGetir();
            return View(etkinlikler);
        }

        [HttpGet]
        public IActionResult Profil()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("GirisYap", "Hesap");

            var kullanici = _kullaniciServisi.IdyeGoreGetir(kullaniciId.Value);
            if (kullanici == null)
                return RedirectToAction("GirisYap", "Hesap");

            return View(kullanici);
        }

        [HttpPost]
        public IActionResult Profil(Kullanici model, string eskiParola, string yeniParola)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("GirisYap", "Hesap");

            // Güncelleme ve kontrol mantığı doğrudan KullaniciServisi katmanında yürütülüyor
            string sonuc = _kullaniciServisi.ProfilGuncelle(kullaniciId.Value, model, eskiParola, yeniParola);

            if (sonuc == "BAŞARILI")
            {
                TempData["Basari"] = "Profil bilgileriniz başarıyla güncellendi.";
                // Güncel verileri tekrar veritabanından çekerek sayfaya gönderiyoruz
                var guncelKullanici = _kullaniciServisi.IdyeGoreGetir(kullaniciId.Value);
                return View(guncelKullanici);
            }

            // Servisten dönen hata mesajını View'a aktarıyoruz
            ViewBag.Hata = sonuc;
            return View(model);
        }

        [HttpGet]
        public IActionResult Form(int? id)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("GirisYap", "Hesap");

            var model = new Etkinlik
            {
                BaslangicTarihi = DateTime.Now.AddDays(1),
                BitisTarihi = DateTime.Now.AddDays(1).AddHours(2),
                Durum = true
            };

            if (id.HasValue && id.Value > 0)
            {
                var mevcutEtkinlik = _etkinlikServisi.IdyeGoreGetir(id.Value);
                if (mevcutEtkinlik != null)
                {
                    model = mevcutEtkinlik;
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Form(Etkinlik model, IFormFile? resimDosyasi)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("GirisYap", "Hesap");

            // Görsel Yükleme Kontrolleri
            if (resimDosyasi != null && resimDosyasi.Length > 0)
            {
                if (resimDosyasi.Length > 2 * 1024 * 1024)
                {
                    ViewBag.Hata = "Yüklenen görsel boyutu maksimum 2 MB olabilir.";
                    return View(model);
                }

                var uzanti = Path.GetExtension(resimDosyasi.FileName).ToLowerInvariant();
                var izinVerilenUzantilar = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                if (!izinVerilenUzantilar.Contains(uzanti))
                {
                    ViewBag.Hata = "Lütfen sadece .jpg, .jpeg, .png veya .webp formatında görsel yükleyin.";
                    return View(model);
                }

                var klasorYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(klasorYolu))
                {
                    Directory.CreateDirectory(klasorYolu);
                }

                var benzersizDosyaAdi = $"{Guid.NewGuid()}{uzanti}";
                var tamYol = Path.Combine(klasorYolu, benzersizDosyaAdi);

                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await resimDosyasi.CopyToAsync(stream);
                }

                model.ResimYolu = $"/uploads/{benzersizDosyaAdi}";
            }

            // Kaydetme / Güncelleme İşlemleri
            if (model.Id > 0)
            {
                _etkinlikServisi.Guncelle(model);
                TempData["Basari"] = "Etkinlik başarıyla güncellendi.";
            }
            else
            {
                _etkinlikServisi.Ekle(model);
                TempData["Basari"] = "Yeni etkinlik başarıyla eklendi.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Sil(int id)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("GirisYap", "Hesap");

            _etkinlikServisi.Sil(id);
            TempData["Basari"] = "Etkinlik başarıyla silindi.";

            return RedirectToAction("Index");
        }
    }
}