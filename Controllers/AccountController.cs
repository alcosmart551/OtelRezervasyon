using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonProject.Models;

namespace OtelRezervasyonProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly OtelRezervasyonDbContext _context;

        public AccountController(OtelRezervasyonDbContext context)
        {
            _context = context;
        }

        // --- GÝRÝÞ ÝÞLEMLERÝ ---
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            var user = await _context.Kullanicilar
                .FirstOrDefaultAsync(u => u.Email == email && u.Sifre == sifre);

            if (user != null)
            {
                // Session bilgilerini doldur
                HttpContext.Session.SetString("KullaniciAd", user.Ad + " " + user.Soyad);
                HttpContext.Session.SetString("KullaniciId", user.Id.ToString());

                // Rol kontrolü ve Yönlendirme
                if (user.IsAdmin)
                {
                    HttpContext.Session.SetString("UserRole", "Admin");
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    HttpContext.Session.SetString("UserRole", "User");
                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Hata = "E-posta veya þifre hatalý!";
            return View();
        }

        // --- KAYIT ÝÞLEMLERÝ ---
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Kullanicilar model)
        {
            if (ModelState.IsValid)
            {
                // Güvenlik: Yeni kayýt olan herkes varsayýlan olarak User olur
                model.IsAdmin = false;
                _context.Kullanicilar.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(model);
        }

        // --- PROFÝL SAYFASI ---
        public async Task<IActionResult> Profile()
        {
            var userIdStr = HttpContext.Session.GetString("KullaniciId");

            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login");
            }

            int userId = int.Parse(userIdStr);

            // Kullanýcý bilgilerini getir
            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (kullanici == null) return RedirectToAction("Logout");

            // Kullanýcýnýn rezervasyonlarýný, odalarý ve otelleriyle birlikte getir
            var rezervasyonlar = await _context.Rezervasyonlar
                .Include(r => r.Oda)
                    .ThenInclude(o => o.Otel)
                .Where(r => r.KullaniciId == userId)
                .OrderByDescending(r => r.Id)
                .ToListAsync();

            ViewBag.Rezervasyonlar = rezervasyonlar;

            return View(kullanici);
        }

        // --- ÇIKIÞ ÝÞLEMÝ ---
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Tüm session verilerini siler
            return RedirectToAction("Index", "Home");
        }
    }
}