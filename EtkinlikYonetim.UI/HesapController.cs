using Microsoft.AspNetCore.Mvc;
using EtkinlikYonetim.Business.Services;
using EtkinlikYonetim.Core.Entities;
using Microsoft.AspNetCore.Http;

namespace EtkinlikYonetim.UI.Controllers
{
    public class HesapController : Controller
    {
        private readonly KullaniciServisi _kullaniciServisi;

        public HesapController(KullaniciServisi kullaniciServisi)
        {
            _kullaniciServisi = kullaniciServisi;
        }

        [HttpGet]
        public IActionResult KayitOl()
        {
            return View();
        }

        [HttpPost]
        public IActionResult KayitOl(Kullanici kullanici, string parolaTekrar)
        {
            var sonuc = _kullaniciServisi.KayitOl(kullanici, parolaTekrar);

            if (sonuc == "BAŞARILI")
            {
                TempData["BasariMesaji"] = "Kaydınız başarıyla oluşturuldu! Giriş yapabilirsiniz.";
                return RedirectToAction("GirisYap");
            }

            ViewBag.Hata = sonuc;
            return View(kullanici);
        }

        [HttpGet]
        public IActionResult GirisYap()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GirisYap(string eposta, string parola)
        {
            string hataMesaji;
            var kullanici = _kullaniciServisi.GirişYap(eposta, parola, out hataMesaji);

            if (kullanici != null)
            {
                HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
                
                // Razor sayfalarındaki Session.GetString("KullaniciAdi") ile eşleşmesi için key "KullaniciAdi" olarak güncellendi.
                HttpContext.Session.SetString("KullaniciAdi", kullanici.AdSoyad);

                return RedirectToAction("Index", "Yonetim");
            }

            ViewBag.Hata = hataMesaji;
            return View();
        }

        public IActionResult CikisYap()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("GirisYap");
        }
    }
}