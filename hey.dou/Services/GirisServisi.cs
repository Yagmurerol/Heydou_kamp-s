using hey.dou.Models;
using Microsoft.EntityFrameworkCore;

namespace hey.dou.Services
{
    public class GirisServisi
    {
        private readonly HeydouContext _context;

        public GirisServisi(HeydouContext context) => _context = context;

        /// <summary>Bilgiler doğruysa ve rol uygunsa kullanıcıyı, değilse null döndürür.</summary>
        public async Task<Kullanicilar?> GirisYapAsync(string email, string sifre, Func<string, bool> rolUygun)
        {
            var kullanici = await _context.Kullanicilars.FirstOrDefaultAsync(k => k.Email == email);
            var (dogru, guncelle) = SifreServisi.Dogrula(sifre, kullanici?.Sifre);
            if (kullanici == null || !dogru || !rolUygun(kullanici.Rol)) return null;

            if (guncelle)
            {
                kullanici.Sifre = SifreServisi.Hashle(sifre);
                await _context.SaveChangesAsync();
            }
            return kullanici;
        }
    }
}
