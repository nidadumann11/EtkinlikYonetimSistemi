using System;
using System.Collections.Generic;

namespace EtkinlikYonetim.Core.Entities
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        
        // Şifrelenmiş olarak tutulacak
        public string Parola { get; set; } = string.Empty; 
        public DateTime DogumTarihi { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // İlişki: Bir kullanıcının birden fazla etkinliği olabilir (1-to-Many)
        public ICollection<Etkinlik> Etkinlikler { get; set; } = new List<Etkinlik>();
    }
}