using System;

namespace EtkinlikYonetim.Core.Entities
{
    public class Etkinlik
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty; // Max 255 karakter olacak
        public string KisaAciklama { get; set; } = string.Empty; // Max 512 karakter olacak
        public string UzunAciklama { get; set; } = string.Empty; // HTML formatında tutulacak
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public string ResimYolu { get; set; } = string.Empty; // Max 2 MB görsel kontrolü yapılacak
        public bool Durum { get; set; } = true; // Aktif-Pasif kontrolü
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Foreign Key: Etkinliği ekleyen kullanıcı ilişkisi
        public int OlusturanKullaniciId { get; set; }
        public Kullanici OlusturanKullanici { get; set; } = null!;
    }
}