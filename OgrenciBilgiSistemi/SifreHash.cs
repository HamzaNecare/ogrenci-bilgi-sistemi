using System;
using System.Security.Cryptography;

namespace OgrenciBilgiSistemi
{
    // Şifreler veritabanında düz metin yerine "PBKDF2-SHA512$tur$tuz$hash" biçiminde tutulur.
    public static class SifreHash
    {
        private const string Onek = "PBKDF2-SHA512";
        private const int TurSayisi = 210000;
        private const int TuzUzunlugu = 16;
        private const int HashUzunlugu = 32;

        public static string Olustur(string sifre)
        {
            byte[] tuz = new byte[TuzUzunlugu];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tuz);
            }

            byte[] hash = Hesapla(sifre, tuz, TurSayisi, HashUzunlugu);
            return string.Join("$", Onek, TurSayisi, Convert.ToBase64String(tuz), Convert.ToBase64String(hash));
        }

        // Kayıtlı değer hash biçiminde değilse (boş ya da düz metin) giriş reddedilir.
        public static bool Dogrula(string sifre, string kayitli)
        {
            string[] parcalar = (kayitli ?? "").Split('$');
            if (string.IsNullOrEmpty(sifre) || parcalar.Length != 4 || parcalar[0] != Onek)
            {
                return false;
            }

            byte[] beklenen = Convert.FromBase64String(parcalar[3]);
            byte[] hesaplanan = Hesapla(sifre, Convert.FromBase64String(parcalar[2]), int.Parse(parcalar[1]), beklenen.Length);

            // İlk farkta durmaz; süre farkından şifre hakkında bilgi sızmasın.
            int fark = 0;
            for (int i = 0; i < beklenen.Length; i++)
            {
                fark |= beklenen[i] ^ hesaplanan[i];
            }
            return fark == 0;
        }

        private static byte[] Hesapla(string sifre, byte[] tuz, int tur, int uzunluk)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(sifre, tuz, tur, HashAlgorithmName.SHA512))
            {
                return pbkdf2.GetBytes(uzunluk);
            }
        }
    }
}
