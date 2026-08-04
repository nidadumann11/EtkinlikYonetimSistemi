using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EtkinlikYonetim.Core.Entities
{
    public class Etkinlik
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string? KisaAciklama { get; set; }
        public string? UzunAciklama { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public string? Konum { get; set; }
        public string? Kategori { get; set; }
        public string? ResimYolu { get; set; }
        public bool Durum { get; set; } = true;
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        // İlişki Tanımları
        public int? OlusturanKullaniciId { get; set; }
        public virtual Kullanici? OlusturanKullanici { get; set; }

        [NotMapped]
        public string GosterilecekAciklama
        {
            get
            {
                var kisa = KisaAciklama;
                if (!string.IsNullOrWhiteSpace(kisa)) return kisa;

                var detay = UzunAciklama;
                if (!string.IsNullOrWhiteSpace(detay))
                {
                    return detay.Length > 90 
                        ? string.Concat(detay.AsSpan(0, 90), "...") 
                        : detay;
                }

                return string.Empty;
            }
        }
    }
}