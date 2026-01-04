using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonProject.Models;

namespace OtelRezervasyonProject.Controllers
{
    public class OdalarsController : Controller
    {
        private readonly OtelRezervasyonDbContext _context;

        public OdalarsController(OtelRezervasyonDbContext context)
        {
            _context = context;
        }

        // 1. TÜM ODALARI LİSTELE
        public async Task<IActionResult> Index()
        {
            var tumOdalar = await _context.Odalars
                .Include(o => o.Otel)
                .ThenInclude(ot => ot.Sehir)
                .Include(o => o.OdaTip)
                .Where(o => o.Durum == true)
                .ToListAsync();
            return View(tumOdalar);
        }

        // 2. BELİRLİ BİR OTELİN ODALARI
        public async Task<IActionResult> OtelOdalar(int id)
        {
            var odalar = await _context.Odalars
                .Include(o => o.Otel)
                .Include(o => o.OdaTip)
                .Where(x => x.OtelId == id && x.Durum == true)
                .ToListAsync();
            return View(odalar);
        }

        // 3. ODA DETAY SAYFASI
        public async Task<IActionResult> Details(int id)
        {
            var oda = await _context.Odalars
                .Include(o => o.Otel)
                .ThenInclude(ot => ot != null ? ot.Sehir : null)
                .Include(o => o.OdaTip)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (oda == null) return NotFound();

            return View(oda);
        }

        // 4. ÖDEME EKRANINI HAZIRLA (Details sayfasından buraya gelir)
        [HttpPost]
        public async Task<IActionResult> OdemeEkrani(int OdaId, DateTime GirisTarihi, DateTime CikisTarihi)
        {
            // Giriş Kontrolü
            var userIdStr = HttpContext.Session.GetString("KullaniciId");
            if (string.IsNullOrEmpty(userIdStr))
            {
                TempData["Hata"] = "Rezervasyon yapabilmek için lütfen giriş yapınız.";
                return RedirectToAction("Login", "Account");
            }

            // Oda ve Tarih Kontrolü
            var oda = await _context.Odalars.Include(o => o.Otel).FirstOrDefaultAsync(x => x.Id == OdaId);
            if (oda == null) return NotFound();

            if (GirisTarihi.Date < DateTime.Today)
            {
                TempData["Hata"] = "Geçmiş bir tarihe rezervasyon yapılamaz.";
                return RedirectToAction("Details", new { id = OdaId });
            }

            if (GirisTarihi >= CikisTarihi)
            {
                TempData["Hata"] = "Çıkış tarihi giriş tarihinden sonra olmalıdır.";
                return RedirectToAction("Details", new { id = OdaId });
            }

            // Fiyat Hesaplama
            TimeSpan fark = CikisTarihi.Date - GirisTarihi.Date;
            int gunSayisi = fark.Days;
            if (gunSayisi <= 0) gunSayisi = 1;

            decimal toplamTutar = (oda.Fiyat > 0 ? oda.Fiyat : 1500) * gunSayisi;

            // ViewModel Hazırla
            var model = new OdemeViewModel
            {
                OdaId = OdaId,
                OtelAdi = oda.Otel?.OtelAd ?? "Otel Bilgisi Yok",
                GirisTarihi = GirisTarihi,
                CikisTarihi = CikisTarihi,
                ToplamTutar = toplamTutar
            };

            // Senin hazırladığın "Odeme.cshtml" view'ını, bu model ile aç
            return View("Odeme", model);
        }

        // 5. ÖDEME ONAYLA (Kredi kartı sayfasındaki butona basınca burası çalışır)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OdemeOnayla(OdemeViewModel model)
        {
            var userIdStr = HttpContext.Session.GetString("KullaniciId");
            if (string.IsNullOrEmpty(userIdStr)) return RedirectToAction("Login", "Account");

            // Gerçek Kayıt İşlemi
            var yeniRezervasyon = new Rezervasyonlar
            {
                OdaId = model.OdaId,
                KullaniciId = int.Parse(userIdStr),
                GirisTarihi = model.GirisTarihi,
                CikisTarihi = model.CikisTarihi,
                ToplamTutar = model.ToplamTutar
            };

            _context.Rezervasyonlar.Add(yeniRezervasyon);
            await _context.SaveChangesAsync();

            // Başarılı sayfasına git
            return RedirectToAction("OdemeBasarili", new { id = yeniRezervasyon.Id });
        }

        // 6. ÖDEME BAŞARILI SAYFASI (Fiş Gösterme)
        public async Task<IActionResult> OdemeBasarili(int id)
        {
            var rezervasyon = await _context.Rezervasyonlar
                .Include(r => r.Oda).ThenInclude(o => o.Otel)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rezervasyon == null) return RedirectToAction("Index", "Home");

            return View(rezervasyon);
        }
    }
}