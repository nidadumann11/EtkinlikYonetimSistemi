using Microsoft.AspNetCore.Mvc;
using EtkinlikYonetim.Core.Entities;
using EtkinlikYonetim.Business.Services; 

namespace EtkinlikYonetim.UI.Controllers
{
    public class YonetimController : Controller
    {
        private readonly EtkinlikServisi _etkinlikServisi;
        private readonly IWebHostEnvironment _environment;

        public YonetimController(EtkinlikServisi etkinlikServisi, IWebHostEnvironment environment)
        {
            _etkinlikServisi = etkinlikServisi;
            _environment = environment;
        }

        private bool OturumVarMi()
        {
            return HttpContext.Session.GetInt32("KullaniciId") != null; 
        }

        public IActionResult Index()
        {
            if (!OturumVarMi()) return RedirectToAction("GirisYap", "Hesap");

            
            var liste = _etkinlikServisi.TumunuGetir();
            return View(liste);
        }

        
        [HttpGet]
        public IActionResult Form(int? id)
        {
            if (!OturumVarMi()) return RedirectToAction("GirisYap", "Hesap");

            if (id == null || id == 0)
            {
                
                return View(new Etkinlik { BaslangicTarihi = DateTime.Now });
            }

            
            var etkinlik = _etkinlikServisi.IdyeGoreGetir(id.Value);
            if (etkinlik == null)
            {
                return NotFound();
            }

            return View(etkinlik);
        }

        
        [HttpPost]
        public IActionResult Kaydet(Etkinlik etkinlik, IFormFile? resimDosyasi)
        {
            if (!OturumVarMi()) return RedirectToAction("GirisYap", "Hesap");

            
            if (resimDosyasi != null && resimDosyasi.Length > 0)
            {
                if (resimDosyasi.Length > 2 * 1024 * 1024)
                {
                    ViewBag.Hata = "Resim boyutu en fazla 2 MB olabilir.";
                    return View("Form", etkinlik);
                }

                var uzanti = Path.GetExtension(resimDosyasi.FileName).ToLower();
                if (uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".png")
                {
                    ViewBag.Hata = "Sadece .jpg, .jpeg ve .png formatında resim yükleyebilirsiniz.";
                    return View("Form", etkinlik);
                }

                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var benzersizDosyaAdi = Guid.NewGuid().ToString() + uzanti;
                var filePath = Path.Combine(uploadsFolder, benzersizDosyaAdi);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    resimDosyasi.CopyTo(stream);
                }

                
                etkinlik.ResimYolu = "/uploads/" + benzersizDosyaAdi;
            }
           
            else if (string.IsNullOrEmpty(etkinlik.ResimYolu))
            {
                etkinlik.ResimYolu = "/uploads/default.jpg";
            }

            
            if (etkinlik.Id == 0)
            {
                _etkinlikServisi.Ekle(etkinlik);
            }
            else
            {
                _etkinlikServisi.Guncelle(etkinlik);
            }

            return RedirectToAction("Index");
        }

        
        [HttpGet]
        public IActionResult Sil(int id)
        {
            if (!OturumVarMi()) return RedirectToAction("GirisYap", "Hesap");

            var etkinlik = _etkinlikServisi.IdyeGoreGetir(id);
            if (etkinlik == null)
            {
                return NotFound();
            }

            
            _etkinlikServisi.Sil(id); 

            TempData["Basari"] = "Etkinlik başarıyla silindi.";
            return RedirectToAction("Index");
        }
    }
}