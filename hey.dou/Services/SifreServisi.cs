using System.Security.Cryptography;

namespace hey.dou.Services
{
    /// <summary>
    /// Şifreleri PBKDF2-SHA256 ile saklar. Biçim: "p1" + Base64(16 bayt tuz + 20 bayt hash) = tam 50 karakter;
    /// böylece veritabanındaki 50 karakterlik Sifre sütunu değişmeden kullanılır.
    /// Eski düz metin şifreler ilk başarılı girişte bu biçime çevrilir.
    /// </summary>
    public static class SifreServisi
    {
        private const string Onek = "p1";
        private const int Tekrar = 600_000;
        private const int TuzBoyu = 16;
        private const int HashBoyu = 20;

        // Kullanıcı yokken de aynı süre harcansın diye doğrulanan değer
        private static readonly string BosHash = Hashle(Guid.NewGuid().ToString());

        public static string Hashle(string sifre)
        {
            var tuz = RandomNumberGenerator.GetBytes(TuzBoyu);
            return Onek + Convert.ToBase64String(tuz.Concat(Turet(sifre, tuz)).ToArray());
        }

        /// <returns>Şifre doğru mu ve kaydın yeni biçime çevrilmesi gerekiyor mu.</returns>
        public static (bool Dogru, bool Guncelle) Dogrula(string sifre, string? kayit)
        {
            if (TryCoz(kayit ?? BosHash, out var tuz, out var hash))
            {
                var ayni = CryptographicOperations.FixedTimeEquals(Turet(sifre, tuz), hash);
                return (ayni && kayit != null, false);
            }

            // Eski kayıt: düz metin
            var dogru = CryptographicOperations.FixedTimeEquals(
                SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(sifre)),
                SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(kayit!)));
            return (dogru, dogru);
        }

        private static byte[] Turet(string sifre, byte[] tuz)
            => Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, HashBoyu);

        private static bool TryCoz(string kayit, out byte[] tuz, out byte[] hash)
        {
            tuz = hash = Array.Empty<byte>();
            var veri = new byte[TuzBoyu + HashBoyu];
            if (kayit.Length != 50 || !kayit.StartsWith(Onek, StringComparison.Ordinal)
                || !Convert.TryFromBase64String(kayit[Onek.Length..], veri, out var yazilan) || yazilan != veri.Length)
                return false;
            tuz = veri[..TuzBoyu];
            hash = veri[TuzBoyu..];
            return true;
        }
    }
}
