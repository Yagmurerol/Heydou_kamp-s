using Microsoft.AspNetCore.Mvc;
using hey.dou.Models;
using hey.dou.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.Linq;

namespace hey.dou.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("giris")]
    public class AuthController : ControllerBase
    {
        private readonly GirisServisi _giris;

        public AuthController(GirisServisi giris) // Giriş servisini alır
        {
            _giris = giris;
        }

        [HttpPost("giris")]
        public async Task<IActionResult> GirisYap([FromBody] LoginModel gelenVeri) // Gelen kimlik bilgilerini doğrulayarak JSON formatında yanıt döner
        {
            var kullanici = await _giris.GirisYapAsync(gelenVeri.Email, gelenVeri.Sifre, rol => rol == gelenVeri.Rol);

            if (kullanici == null)
            {
                return Unauthorized(new { mesaj = "Giriş başarısız! Bilgiler hatalı." });
            }

            return Ok(new
            {
                mesaj = "Giriş başarılı",
                kullaniciId = kullanici.KullaniciId,
                adSoyad = kullanici.AdSoyad,
                rol = kullanici.Rol
            });
        }
    }
}