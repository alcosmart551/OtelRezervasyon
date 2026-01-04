using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelRezervasyonProject.Models
{
    public class Rezervasyonlar
    {
        [Key]
        public int Id { get; set; }

        public int KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public virtual Kullanicilar? Kullanici { get; set; }

        public int OdaId { get; set; }

        [ForeignKey("OdaId")]
        public virtual Odalars? Oda { get; set; }

        [Required]
        public DateTime GirisTarihi { get; set; }

        [Required]
        public DateTime CikisTarihi { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ToplamTutar { get; set; }
    }
}