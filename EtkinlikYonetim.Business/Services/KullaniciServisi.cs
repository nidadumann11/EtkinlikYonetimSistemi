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
        public Kullanici IdyeGoreGetir(int id)
        {
            return _context.Kullanicilar.FirstOrDefault(k => k.Id == id);
        }

        public string KayitOl(Kullanici yeniKullanici, string parolaTekrar)
        {

            if (string.IsNullOrWhiteSpace(yeniKullanici.AdSoyad) ||
                string.IsNullOrWhiteSpace(yeniKullanici.Eposta) ||
                string.IsNullOrWhiteSpace(yeniKullanici.Parola))
            {
                return "Lütfen tüm alanları doldurunuz.";
            }


            var mailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(yeniKullanici.Eposta, mailRegex))
            {
                return "Geçersiz bir e-posta adresi girdiniz.";
            }


            var varMi = _context.Kullanicilar.Any(k => k.Eposta == yeniKullanici.Eposta);
            if (varMi)
            {
                return "Bu e-posta adresi zaten sisteme kayıtlı.";
            }


            if (yeniKullanici.Parola != parolaTekrar)
            {
                return "Girdiğiniz parolalar birbiriyle eşleşmiyor.";
            }


            if (yeniKullanici.Parola.Length < 8 ||
                !yeniKullanici.Parola.Any(char.IsUpper) ||
                !yeniKullanici.Parola.Any(char.IsLower) ||
                !yeniKullanici.Parola.Any(char.IsDigit))
            {
                return "Parolanız en az 8 karakter uzunluğunda olmalı, büyük-küçük harf ve rakam içermelidir.";
            }


            yeniKullanici.Parola = SifrelemeServisi.Sifrele(yeniKullanici.Parola);

            _context.Kullanicilar.Add(yeniKullanici);
            _context.SaveChanges();

            return "BAŞARILI";
        }
        public string ProfilGuncelle(int kullaniciId, Kullanici guncelKullanici, string eskiParola, string yeniParola)
        {
            var kullanici = _context.Kullanicilar.FirstOrDefault(k => k.Id == kullaniciId);
            if (kullanici == null)
                return "Kullanıcı bulunamadı.";

            // 1. Zorunlu alanların kontrolü
            if (string.IsNullOrWhiteSpace(guncelKullanici.AdSoyad) ||
                string.IsNullOrWhiteSpace(guncelKullanici.Eposta) ||
                guncelKullanici.DogumTarihi == default)
            {
                return "Lütfen ad-soyad, e-posta ve doğum tarihi alanlarını doldurunuz.";
            }

            // 2. Mail formatı kontrolü
            var mailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(guncelKullanici.Eposta, mailRegex))
            {
                return "Geçersiz bir e-posta adresi girdiniz.";
            }

            // 3. E-posta başka bir kullanıcıya ait mi kontrolü
            var epostaVarMi = _context.Kullanicilar.Any(k => k.Eposta == guncelKullanici.Eposta && k.Id != kullaniciId);
            if (epostaVarMi)
            {
                return "Bu e-posta adresi başka bir kullanıcı tarafından kullanılmaktadır.";
            }

            // 4. Parola Güncelleme Mantığı (Eğer yeni parola alanı doldurulduysa)
            if (!string.IsNullOrWhiteSpace(yeniParola))
            {
                // Eski parola girilmiş mi kontrol et
                if (string.IsNullOrWhiteSpace(eskiParola))
                {
                    return "Parolanızı değiştirmek için mevcut (eski) parolanızı girmelisiniz.";
                }

                // Girilen eski parola doğru mu (Şifrelenip veritabanındaki ile karşılaştırılır)
                string girilenEskiParolaSifreli = SifrelemeServisi.Sifrele(eskiParola);
                if (kullanici.Parola != girilenEskiParolaSifreli)
                {
                    return "Mevcut (eski) parolanızı hatalı girdiniz.";
                }

                // Yeni parolanın karmaşıklık kurallarına uygunluğu
                if (yeniParola.Length < 8 ||
                    !yeniParola.Any(char.IsUpper) ||
                    !yeniParola.Any(char.IsLower) ||
                    !yeniParola.Any(char.IsDigit))
                {
                    return "Yeni parola en az 8 karakter uzunluğunda olmalı, büyük-küçük harf ve rakam içermelidir.";
                }

                // Şifreyi güncelle
                kullanici.Parola = SifrelemeServisi.Sifrele(yeniParola);
            }

            // Bilgilerin güncellenmesi
            kullanici.AdSoyad = guncelKullanici.AdSoyad;
            kullanici.Eposta = guncelKullanici.Eposta;
            kullanici.DogumTarihi = guncelKullanici.DogumTarihi;

            _context.SaveChanges();

            return "BAŞARILI";
        }


        public Kullanici? GirişYap(string eposta, string parola, out string hataMesaji)
        {
            hataMesaji = string.Empty;

            if (string.IsNullOrWhiteSpace(eposta) || string.IsNullOrWhiteSpace(parola))
            {
                hataMesaji = "E-posta veya parola alanı boş bırakılamaz.";
            }


            var kullanıcı = _context.Kullanicilar.FirstOrDefault(k => k.Eposta == eposta);
            if (kullanıcı == null)
            {
                hataMesaji = "Bu e-posta adresine ait bir kullanıcı bulunamadı.";
                return null;
            }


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