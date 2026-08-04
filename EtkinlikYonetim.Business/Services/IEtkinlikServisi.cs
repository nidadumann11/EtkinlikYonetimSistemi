using EtkinlikYonetim.Core.Entities;

namespace EtkinlikYonetim.Business.Services
{
    public interface IEtkinlikServisi
    {
        List<Etkinlik> TumunuGetir();
        Etkinlik? IdyeGoreGetir(int id);
        void Ekle(Etkinlik etkinlik);
        void Guncelle(Etkinlik etkinlik);
        void Sil(int id);
    }
}