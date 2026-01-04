using System.ComponentModel.DataAnnotations;

namespace OtelRezervasyonProject.Models
{
    public class OdaTipleri
    {
        [Key]
        public int Id { get; set; }

        [Required]
        // View tarafında TipAd arandığı için bu ismi kullanıyoruz
        public string TipAd { get; set; } = string.Empty;

        public decimal Fiyat { get; set; }

        public virtual ICollection<Odalars>? Odalar { get; set; }
    }
}