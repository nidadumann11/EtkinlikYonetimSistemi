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

        [HttpGet]
        public IActionResult Index(string? arama, bool? durum)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("GirisYap", "Hesap");

            
            var etkinlikler = _etkinlikServisi.AraVeFiltrele(arama, durum);

            
            ViewBag.Arama = arama;
            ViewBag.Durum = durum;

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

            
            string sonuc = _kullaniciServisi.ProfilGuncelle(kullaniciId.Value, model, eskiParola, yeniParola);

            if (sonuc == "BAŞARILI")
            {
                TempData["MesajTur"] = "success";
                TempData["Mesaj"] = "Profil bilgileriniz başarıyla güncellendi.";
                
                var guncelKullanici = _kullaniciServisi.IdyeGoreGetir(kullaniciId.Value);
                return View(guncelKullanici);
            }

            
            TempData["MesajTur"] = "error";
            TempData["Mesaj"] = sonuc;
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

            
            if (_etkinlikServisi.AyniBaslikliEtkinlikVarMi(model.Baslik, model.Id))
            {
                TempData["MesajTur"] = "error";
                TempData["Mesaj"] = "Bu başlıkla kayıtlı başka bir etkinlik zaten mevcut. Lütfen farklı bir başlık giriniz.";
                ViewBag.Hata = "Bu başlıkla kayıtlı başka bir etkinlik zaten mevcut.";
                return View(model);
            }

            
            if (resimDosyasi != null && resimDosyasi.Length > 0)
            {
                if (resimDosyasi.Length > 2 * 1024 * 1024)
                {
                    TempData["MesajTur"] = "error";
                    TempData["Mesaj"] = "Yüklenen görsel boyutu maksimum 2 MB olabilir.";
                    ViewBag.Hata = "Yüklenen görsel boyutu maksimum 2 MB olabilir.";
                    return View(model);
                }

                var uzanti = Path.GetExtension(resimDosyasi.FileName).ToLowerInvariant();
                var izinVerilenUzantilar = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                if (!izinVerilenUzantilar.Contains(uzanti))
                {
                    TempData["MesajTur"] = "error";
                    TempData["Mesaj"] = "Lütfen sadece .jpg, .jpeg, .png veya .webp formatında görsel yükleyin.";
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

            
            try
            {
                if (model.Id > 0)
                {
                    _etkinlikServisi.Guncelle(model);
                    TempData["MesajTur"] = "success";
                    TempData["Mesaj"] = "Etkinlik başarıyla güncellendi.";
                }
                else
                {
                    _etkinlikServisi.Ekle(model);
                    TempData["MesajTur"] = "success";
                    TempData["Mesaj"] = "Yeni etkinlik başarıyla eklendi.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["MesajTur"] = "error";
                TempData["Mesaj"] = "İşlem kaydedilirken bir hata oluştu: " + ex.Message;
                ViewBag.Hata = ex.Message;
                return View(model);
            }
        }

        
        [HttpGet]
        public IActionResult Sil(int id)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("GirisYap", "Hesap");

            var etkinlik = _etkinlikServisi.IdyeGoreGetir(id);
            if (etkinlik != null)
            {
                _etkinlikServisi.Sil(id);
                TempData["MesajTur"] = "success";
                TempData["Mesaj"] = $"\"{etkinlik.Baslik}\" etkinliği başarıyla silindi.";
            }
            else
            {
                TempData["MesajTur"] = "error";
                TempData["Mesaj"] = "Silinmek istenen etkinlik bulunamadı.";
            }

            return RedirectToAction("Index");
        }
    }
}