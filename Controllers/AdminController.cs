using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonProject.Models;

namespace OtelRezervasyonProject.Controllers
{
    public class AdminController : Controller
    {
        private readonly OtelRezervasyonDbContext _context;

        public AdminController(OtelRezervasyonDbContext context)
        {
            _context = context;
        }

        // YARDIMCI METOT: Admin mi?
        private bool IsAdminCheck()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "Admin";
        }

        // 1. DASHBOARD (Ana Sayfa)
        public async Task<IActionResult> Index()
        {
            if (!IsAdminCheck()) return RedirectToAction("Login", "Account");

            // Ýstatistikleri ViewBag ile taþýyoruz
            ViewBag.OtelSayisi = await _context.Oteller.CountAsync();
            ViewBag.OdaSayisi = await _context.Odalars.CountAsync();
            ViewBag.RezervasyonSayisi = await _context.Rezervasyonlar.CountAsync();
            ViewBag.LogSayisi = await _context.RezervasyonLog.CountAsync(); // Silinen kayýt sayýsý

            return View();
        }

        // 2. LOGLARI GÖRÜNTÜLEME SAYFASI (YENÝ)
        public async Task<IActionResult> Loglar()
        {
            if (!IsAdminCheck()) return RedirectToAction("Login", "Account");

            var loglar = await _context.RezervasyonLog
                .OrderByDescending(x => x.SilinmeTarihi) // En son silinen en üstte
                .ToListAsync();

            return View(loglar);
        }

        // 3. REZERVASYON SÝLME (Trigger'ý Test Etmek Ýçin)
        // Bu metodu tetiklediðinde SQL Trigger devreye girip Log tablosuna kayýt atacak.
        [HttpPost]
        public async Task<IActionResult> RezervasyonSil(int id)
        {
            if (!IsAdminCheck()) return RedirectToAction("Login", "Account");

            var rezervasyon = await _context.Rezervasyonlar.FindAsync(id);
            if (rezervasyon != null)
            {
                _context.Rezervasyonlar.Remove(rezervasyon);
                await _context.SaveChangesAsync(); // DbContext ayarý sayesinde burada hata vermez
            }

            // Silince Loglar sayfasýna gitsin ki sonucu görelim
            return RedirectToAction("Loglar");
        }

        // Diðer Admin sayfalarýna yönlendirmeler (Oteller, Odalar vb.) menüden yapýlýyor.
    }
}