using System;
using System.Collections.Generic;

namespace EtkinlikYonetim.Core.Entities
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Parola { get; set; } = string.Empty;
        public DateTime DogumTarihi { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Lazy Loading ve EF Core ilişkisi için 'virtual' eklendi
        public virtual ICollection<Etkinlik> Etkinlikler { get; set; } = new List<Etkinlik>();
    }
}