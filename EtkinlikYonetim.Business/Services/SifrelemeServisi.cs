using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace EtkinlikYonetim.Business.Services
{
    public class SifrelemeServisi
    {
        // AES-256 için anahtar tam 32 karakter olmalıdır.
        private static readonly string AnahtarMetin = "EtkinlikYonetimProjesiSecretKey!";

        public static string Sifrele(string duzMetin)
        {
            if (string.IsNullOrEmpty(duzMetin)) return string.Empty;

            // Anahtar metni 32 karaktere tamamlama / hizalama
            string anahtar = AnahtarMetin.PadRight(32, '0').Substring(0, 32);
            byte[] keyBytes = Encoding.UTF8.GetBytes(anahtar);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = new byte[16]; // 16 byte sıfır IV (veya sabit bir IV)

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] inputBytes = Encoding.UTF8.GetBytes(duzMetin);
                        cs.Write(inputBytes, 0, inputBytes.Length);
                        cs.FlushFinalBlock();
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public static string SifreCoz(string sifreliMetin)
        {
            if (string.IsNullOrEmpty(sifreliMetin)) return string.Empty;

            string anahtar = AnahtarMetin.PadRight(32, '0').Substring(0, 32);
            byte[] keyBytes = Encoding.UTF8.GetBytes(anahtar);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = new byte[16];

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        byte[] cipherBytes = Convert.FromBase64String(sifreliMetin);
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.FlushFinalBlock();
                    }
                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            }
        }
    }
}