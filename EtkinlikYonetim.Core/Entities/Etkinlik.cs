using System;

namespace EtkinlikYonetim.Core.Entities
{
    public class Etkinlik
    {
        public bool Durum { get; set; } = true;
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string? KisaAciklama { get; set; }
        public string? UzunAciklama { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public string? Konum { get; set; }
        public string? Kategori { get; set; }
        public string? ResimYolu { get; set; }

        
        public int? OlusturanKullaniciId { get; set; } 
        public Kullanici? OlusturanKullanici { get; set; } 
    }
}