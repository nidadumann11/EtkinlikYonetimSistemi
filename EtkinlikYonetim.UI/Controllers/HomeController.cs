using Microsoft.AspNetCore.Mvc;
using EtkinlikYonetim.Business.Services;
using EtkinlikYonetim.Core.Entities;

namespace EtkinlikYonetim.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEtkinlikServisi _etkinlikServisi;

        public HomeController(IEtkinlikServisi etkinlikServisi)
        {
            _etkinlikServisi = etkinlikServisi;
        }

        public IActionResult Index()
        {
            var tumEtkinlikler = _etkinlikServisi.TumunuGetir();

            var gelecekEtkinlikler = tumEtkinlikler
                .Where(e => e.Durum && e.BaslangicTarihi >= DateTime.Now)
                .OrderBy(e => e.BaslangicTarihi)
                .ToList();

            return View(gelecekEtkinlikler);
        }

        public IActionResult Detay(int id)
        {
            var etkinlik = _etkinlikServisi.IdyeGoreGetir(id);
            if (etkinlik == null || !etkinlik.Durum)
            {
                return RedirectToAction("Index");
            }

            var sonEtkinlikler = _etkinlikServisi.TumunuGetir()
                .Where(e => e.Durum && e.Id != id && e.BaslangicTarihi >= DateTime.Now)
                .OrderByDescending(e => e.BaslangicTarihi)
                .Take(5)
                .ToList();

            ViewBag.SonEtkinlikler = sonEtkinlikler;

            return View(etkinlik);
        }

        // 1.3 Takvim Görünümü
        public IActionResult Takvim()
        {
            return View();
        }

        // FullCalendar için JSON veri sağlayan API ucu
        [HttpGet]
        public IActionResult EtkinlikleriGetir()
        {
            var etkinlikler = _etkinlikServisi.TumunuGetir()
                .Where(e => e.Durum)
                .Select(e => new
                {
                    id = e.Id,
                    title = e.Baslik,
                    start = e.BaslangicTarihi.ToString("yyyy-MM-ddTHH:mm:ss"),
                    end = e.BitisTarihi.HasValue ? e.BitisTarihi.Value.ToString("yyyy-MM-ddTHH:mm:ss") : null,
                    url = "/Home/Detay/" + e.Id
                })
                .ToList();

            return Json(etkinlikler);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}