using System;
using System.ComponentModel.DataAnnotations;

namespace OtelRezervasyonProject.Models
{
    public class Yorumlar
    {
        [Key]
        public int Id { get; set; }
        public int OdaId { get; set; }
        public int KullaniciId { get; set; }
        public string Mesaj { get; set; } = null!;
        public int Puan { get; set; }
        public DateTime Tarih { get; set; }

        // Navigation Properties
        public virtual Odalars? Oda { get; set; }
        public virtual Kullanicilar? Kullanici { get; set; }
    }
}