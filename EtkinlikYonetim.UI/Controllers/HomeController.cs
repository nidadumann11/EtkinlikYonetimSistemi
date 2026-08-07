using System;
using System.Linq;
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

        [HttpGet]
        public IActionResult Index(string? arama, string? kategori)
        {
            var tumEtkinlikler = _etkinlikServisi.TumunuGetir();

            // Sadece aktif ve tarihi geçmemiş etkinlikleri süzüyoruz
            var gelecekEtkinlikler = tumEtkinlikler
                .Where(e => e.Durum && e.BaslangicTarihi >= DateTime.Now)
                .AsEnumerable();

           
            if (!string.IsNullOrWhiteSpace(arama))
            {
                gelecekEtkinlikler = gelecekEtkinlikler.Where(e =>
                    e.Baslik.Contains(arama, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty(e.Konum) && e.Konum.Contains(arama, StringComparison.OrdinalIgnoreCase)));
            }

            
            if (!string.IsNullOrWhiteSpace(kategori))
            {
                gelecekEtkinlikler = gelecekEtkinlikler.Where(e => e.Kategori == kategori);
            }

            
            ViewBag.Arama = arama;
            ViewBag.Kategori = kategori;
            
            
            ViewBag.Kategoriler = tumEtkinlikler
                .Where(e => e.Durum && !string.IsNullOrEmpty(e.Kategori))
                .Select(e => e.Kategori)
                .Distinct()
                .ToList();

            var sonuc = gelecekEtkinlikler.OrderBy(e => e.BaslangicTarihi).ToList();
            return View(sonuc);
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

        public IActionResult Takvim()
        {
            return View();
        }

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