using System.Collections.Generic;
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
        List<Etkinlik> AraVeFiltrele(string? aramaKelimesi, bool? durum);
        
        // Şartname Madde 2.6: Aynı başlıkla başka etkinlik var mı kontrolü
        bool AyniBaslikliEtkinlikVarMi(string baslik, int mevcutId = 0);
    }
}