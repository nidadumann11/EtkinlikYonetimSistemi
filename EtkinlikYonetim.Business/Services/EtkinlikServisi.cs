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

        public List<Etkinlik> TumunuGetir()
        {
            return _context.Etkinlikler.ToList();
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