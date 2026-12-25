using Microsoft.AspNetCore.Mvc;
using hey.dou.Models;
using hey.dou.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace hey.dou.Controllers
{
    public class AccountController : Controller
    {
        private readonly GirisServisi _giris;

        public AccountController(GirisServisi giris) // Giriş servisini alır
        {
            _giris = giris;
        }

        [HttpGet]
        public IActionResult Login() // Giriş sayfasını görüntüler
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("giris")]
        public async Task<IActionResult> StudentLogin(string email, string password) // Öğrenci ve Kulüp Başkanı girişini yönetir
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "E-posta ve şifre boş bırakılamaz.";
                return View("Login");
            }

            var kullanici = await _giris.GirisYapAsync(email, password, rol => rol is "Ogrenci" or "KulupBaskani");

            if (kullanici == null)
            {
                ViewBag.Error = "E-posta, şifre hatalı veya yetkiniz yok.";
                return View("Login");
            }

            // Girişten önceki oturum verisi kalmasın
            HttpContext.Session.Clear();
            HttpContext.Session.SetInt32("UserId", kullanici.KullaniciId);
            HttpContext.Session.SetString("AdSoyad", kullanici.AdSoyad ?? "Öğrenci");
            HttpContext.Session.SetString("Rol", kullanici.Rol ?? "Ogrenci");

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("giris")]
        public async Task<IActionResult> StaffLogin(string email, string password) // Personel girişini yönetir
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "E-posta ve şifre boş bırakılamaz.";
                return View("Login");
            }

            var kullanici = await _giris.GirisYapAsync(email, password, rol => rol is not ("Ogrenci" or "KulupBaskani"));

            if (kullanici == null)
            {
                ViewBag.Error = "E-posta veya şifre hatalı.";
                return View("Login");
            }

            // Girişten önceki oturum verisi kalmasın
            HttpContext.Session.Clear();
            HttpContext.Session.SetInt32("UserId", kullanici.KullaniciId);
            HttpContext.Session.SetString("AdSoyad", kullanici.AdSoyad ?? "Personel");
            HttpContext.Session.SetString("Rol", kullanici.Rol ?? "Personel");

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout() //  oturumu sonlandırır ve temizler
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}