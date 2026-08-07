using EtkinlikYonetim.Core.Entities;
using EtkinlikYonetim.DataAccess.Context;

namespace EtkinlikYonetim.Business.Services
{
    public class EtkinlikServisi : IEtkinlikServisi
    {
        private readonly EtkinlikDbContext _context;

        public EtkinlikServisi(EtkinlikDbContext context)
        {
            _context = context;
        }
        public List<Etkinlik> AraVeFiltrele(string? aramaKelimesi, bool? durum)
        {
            var query = _context.Etkinlikler.AsQueryable();

            
            if (!string.IsNullOrWhiteSpace(aramaKelimesi))
            {
                var kelime = aramaKelimesi.Trim().ToLower();
                query = query.Where(e => e.Baslik.ToLower().Contains(kelime) || 
                                        (e.Konum != null && e.Konum.ToLower().Contains(kelime)));
            }

            
            if (durum.HasValue)
            {
                query = query.Where(e => e.Durum == durum.Value);
            }

            
            return query.OrderByDescending(e => e.OlusturulmaTarihi).ToList();
        }

        public List<Etkinlik> TumunuGetir()
        {
            return _context.Etkinlikler.ToList();
        }
        public bool AyniBaslikliEtkinlikVarMi(string baslik, int mevcutId = 0)
        {
            var baslikTemiz = baslik.Trim().ToLower();
            return _context.Etkinlikler.Any(e => e.Id != mevcutId && e.Baslik.ToLower() == baslikTemiz);
        }

        public Etkinlik? IdyeGoreGetir(int id)
        {
            return _context.Etkinlikler.Find(id);
        }

        public void Ekle(Etkinlik etkinlik)
        {
            _context.Etkinlikler.Add(etkinlik);
            _context.SaveChanges();
        }

        public void Guncelle(Etkinlik etkinlik)
        {
            _context.Etkinlikler.Update(etkinlik);
            _context.SaveChanges();
        }

        public void Sil(int id)
        {
            var entity = _context.Etkinlikler.Find(id);
            if (entity != null)
            {
                _context.Etkinlikler.Remove(entity);
                _context.SaveChanges();
            }
        }
    }
}