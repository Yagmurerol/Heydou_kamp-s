using hey.dou.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace hey.dou.Controllers
{
    // Giriş bilgisi oturumda (Session) tutulduğu için kontrol de oradan yapılır
    public class EtkinlikController : Controller
    {
        private readonly HeydouContext _context;

        public EtkinlikController(HeydouContext context) // Veritabanı bağlamını başlatır
        {
            _context = context;
        }

        public async Task<IActionResult> Index() // Anket sonucu seçilen aktif etkinlikleri listeler
        {
            if (HttpContext.Session.GetInt32("UserId") == null) return RedirectToAction("Login", "Account");

            var secilenEtkinlikler = await _context.Events
                                               .Where(e => e.AnketSonucuSecildi.GetValueOrDefault() == true)
                                               .ToListAsync();

            return View(secilenEtkinlikler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KatilimiKaydet(int etkinlikId, bool katiliyor) // Kullanıcının bir etkinliğe katılım durumunu (evet/hayır) kaydeder veya günceller
        {
            if (HttpContext.Session.GetInt32("UserId") is not int kullaniciId) return RedirectToAction("Login", "Account");

            var etkinlikAcik = await _context.Events.AnyAsync(e => e.EventId == etkinlikId && e.KatilimOylamasiAcik == true);
            if (!etkinlikAcik) return NotFound();

            var katilimKaydi = await _context.Katilimlars
                                             .FirstOrDefaultAsync(k => k.EtkinlikId == etkinlikId && k.KullaniciId == kullaniciId);

            if (katilimKaydi == null)
            {
                katilimKaydi = new Katilim
                {
                    EtkinlikId = etkinlikId,
                    KullaniciId = kullaniciId,
                    KatilimDurumu = katiliyor,
                    Etkinlik = null!
                };
                _context.Katilimlars.Add(katilimKaydi);
            }
            else
            {
                katilimKaydi.KatilimDurumu = katiliyor;
                _context.Katilimlars.Update(katilimKaydi);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Katilimcilar), new { id = etkinlikId });
        }

        public async Task<IActionResult> Katilimcilar(int id) // Belirli bir etkinliğe katılacağını bildiren kullanıcıların listesini görüntüler
        {
            if (HttpContext.Session.GetInt32("UserId") == null) return RedirectToAction("Login", "Account");

            var etkinlik = await _context.Events.FindAsync(id);

            if (etkinlik == null || etkinlik.KatilimOylamasiAcik.GetValueOrDefault() == false)
            {
                return NotFound();
            }

            var katilimcilar = await _context.Katilimlars
                                             .Where(k => k.EtkinlikId == id && k.KatilimDurumu.GetValueOrDefault() == true)
                                             .ToListAsync();

            var kullaniciIdleri = katilimcilar.Select(k => k.KullaniciId).ToList();
            ViewBag.EtkinlikAd = etkinlik.Title;
            ViewBag.Adlar = await _context.Kullanicilars
                .Where(k => kullaniciIdleri.Contains(k.KullaniciId))
                .OrderBy(k => k.AdSoyad)
                .Select(k => k.AdSoyad)
                .ToListAsync();

            return View(katilimcilar);
        }
    }
}