using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelRezervasyonProject.Models
{
    [Table("Odalar")]
    public class Odalars
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Oda numarası girilmelidir.")]
        public string OdaNo { get; set; } = string.Empty;

        [Required]
        public int Kapasite { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Fiyat { get; set; }

        // Yeni Eklenen Resim Alanı
        public string? ResimUrl { get; set; }

        public bool Durum { get; set; } = true;

        // Otel İlişkisi
        public int OtelId { get; set; }
        [ForeignKey("OtelId")]
        public virtual Oteller? Otel { get; set; }

        // Oda Tipi İlişkisi
        public int? OdaTipId { get; set; }
        [ForeignKey("OdaTipId")]
        public virtual OdaTipleri? OdaTip { get; set; }
    }
}