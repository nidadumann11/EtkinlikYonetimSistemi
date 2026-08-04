using System;
using System.Linq;
using System.Text.RegularExpressions;
using EtkinlikYonetim.DataAccess.Context;
using EtkinlikYonetim.Core.Entities;

namespace EtkinlikYonetim.Business.Services
{
    public class KullaniciServisi
    {
        private readonly EtkinlikDbContext _context;

        public KullaniciServisi(EtkinlikDbContext context)
        {
            _context = context;
        }

        // 1. Kural: Kayıt Olma İşlemi ve Doğrulamalar
        public string KayitOl(Kullanici yeniKullanici, string parolaTekrar)
        {
            // Alanların boş olup olmadığının kontrolü
            if (string.IsNullOrWhiteSpace(yeniKullanici.AdSoyad) ||
                string.IsNullOrWhiteSpace(yeniKullanici.Eposta) ||
                string.IsNullOrWhiteSpace(yeniKullanici.Parola))
            {
                return "Lütfen tüm alanları doldurunuz.";
            }

            // Mail formatı kontrolü (Regex)
            var mailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(yeniKullanici.Eposta, mailRegex))
            {
                return "Geçersiz bir e-posta adresi girdiniz.";
            }

            // Aynı mail adresiyle başka kullanıcı var mı kontrolü
            var varMi = _context.Kullanicilar.Any(k => k.Eposta == yeniKullanici.Eposta);
            if (varMi)
            {
                return "Bu e-posta adresi zaten sisteme kayıtlı.";
            }

            // Parola tekrar kontrolü
            if (yeniKullanici.Parola != parolaTekrar)
            {
                return "Girdiğiniz parolalar birbiriyle eşleşmiyor.";
            }

            // Parola kriter kontrolü: En az 8 karakter, büyük/küçük harf ve rakam
            if (yeniKullanici.Parola.Length < 8 ||
                !yeniKullanici.Parola.Any(char.IsUpper) ||
                !yeniKullanici.Parola.Any(char.IsLower) ||
                !yeniKullanici.Parola.Any(char.IsDigit))
            {
                return "Parolanız en az 8 karakter uzunluğunda olmalı, büyük-küçük harf ve rakam içermelidir.";
            }

            // Şifreleme adımını uyguluyoruz
            yeniKullanici.Parola = SifrelemeServisi.Sifrele(yeniKullanici.Parola);

            _context.Kullanicilar.Add(yeniKullanici);
            _context.SaveChanges();

            return "BAŞARILI";
        }

        // 2. Kural: Giriş Yapma İşlemi
        public Kullanici? GirişYap(string eposta, string parola, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (string.IsNullOrWhiteSpace(eposta) || string.IsNullOrWhiteSpace(parola))
            {
                hataMesaji = "E-posta veya parola alanı boş bırakılamaz.";
            }

            // Veri tabanında kullanıcıyı ara
            var kullanıcı = _context.Kullanicilar.FirstOrDefault(k => k.Eposta == eposta);
            if (kullanıcı == null)
            {
                hataMesaji = "Bu e-posta adresine ait bir kullanıcı bulunamadı.";
                return null;
            }

            // Veri tabanındaki şifreyi çöz ve kontrol et
            string cozulenParola = SifrelemeServisi.SifreCoz(kullanıcı.Parola);
            if (cozulenParola != parola)
            {
                hataMesaji = "Girdiğiniz parola hatalıdır.";
                return null;
            }

            return kullanıcı;
        }
    }
}