using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelRezervasyonProject.Models
{
    public class Oteller
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Otel adı zorunludur.")]
        public string OtelAd { get; set; } = string.Empty;

        public int Yildiz { get; set; }

        // Yeni Eklenen Resim Alanı
        public string? ResimUrl { get; set; }

        public int SehirId { get; set; }

        [ForeignKey("SehirId")]
        public virtual Sehirler? Sehir { get; set; }

        // Bir otelin birden fazla odası olabilir
        public virtual ICollection<Odalars>? Odalar { get; set; }
    }
}