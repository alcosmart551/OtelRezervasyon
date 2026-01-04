using System.ComponentModel.DataAnnotations;

namespace OtelRezervasyonProject.Models
{
    public class Sehirler
    {
        [Key]
        public int Id { get; set; }
        public string SehirAd { get; set; } = string.Empty;
        public virtual ICollection<Oteller>? Oteller { get; set; }
    }
}