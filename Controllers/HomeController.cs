using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonProject.Models;
using System.Diagnostics;

namespace OtelRezervasyonProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly OtelRezervasyonDbContext _context;

        public HomeController(OtelRezervasyonDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, int? sehirId, int? yildiz, decimal? minFiyat, decimal? maxFiyat)
        {
            // 1. DÜZELTME BURADA: Þehirleri çekerken tekrarlarý (duplicates) siliyoruz.
            // Önce hepsini çekip hafýzada 'DistinctBy' ile tekilleþtiriyoruz.
            var tumSehirler = await _context.Sehirler.ToListAsync();
            ViewBag.Sehirler = tumSehirler
                                .DistinctBy(s => s.SehirAd) // Ayný isimdekileri eler
                                .OrderBy(s => s.SehirAd)    // Alfabetik sýralar
                                .ToList();

            // 2. Temel Sorgu
            var query = _context.Oteller
                .Include(o => o.Sehir)
                .Include(o => o.Odalar)
                .AsQueryable();

            // 3. Arama Filtresi
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(x => x.OtelAd.ToLower().Contains(search) ||
                                         (x.Sehir != null && x.Sehir.SehirAd.ToLower().Contains(search)));
            }

            // 4. Þehir Filtresi
            if (sehirId.HasValue)
            {
                query = query.Where(x => x.SehirId == sehirId.Value);
            }

            // 5. Yýldýz Filtresi
            if (yildiz.HasValue)
            {
                query = query.Where(x => x.Yildiz >= yildiz.Value);
            }

            // 6. Fiyat Filtresi
            if (minFiyat.HasValue)
            {
                query = query.Where(x => x.Odalar != null && x.Odalar.Any(o => o.Fiyat >= minFiyat.Value));
            }

            if (maxFiyat.HasValue)
            {
                query = query.Where(x => x.Odalar != null && x.Odalar.Any(o => o.Fiyat <= maxFiyat.Value));
            }

            var oteller = await query.ToListAsync();
            return View(oteller);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}