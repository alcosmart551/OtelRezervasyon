using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtelRezervasyonProject.Models;

namespace OtelRezervasyonProject.Models
{
    public class OtelRezervasyonDbContext : DbContext
    {
        public OtelRezervasyonDbContext(DbContextOptions<OtelRezervasyonDbContext> options)
            : base(options)
        {
        }

        // --- TABLOLAR ---
        public DbSet<Oteller> Oteller { get; set; }
        public DbSet<Odalars> Odalars { get; set; }
        public DbSet<Kullanicilar> Kullanicilar { get; set; }
        public DbSet<Sehirler> Sehirler { get; set; }
        public DbSet<OdaTipleri> OdaTipleri { get; set; }
        public DbSet<Rezervasyonlar> Rezervasyonlar { get; set; }

        // YENİ EKLENEN: Log Tablosu
        public DbSet<RezervasyonLog> RezervasyonLog { get; set; }

        // --- AYARLAR ---
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Trigger Hatası Çözümü:
            // EF Core'a bu tabloda bir trigger olduğunu söylüyoruz.
            modelBuilder.Entity<Rezervasyonlar>()
                .ToTable(tb => tb.HasTrigger("trg_RezervasyonSilindi"));

            // 2. Tablo İsim Eşleştirmeleri
            modelBuilder.Entity<Odalars>().ToTable("Odalar");
            modelBuilder.Entity<RezervasyonLog>().ToTable("RezervasyonLog");

            base.OnModelCreating(modelBuilder);
        }
    }
}