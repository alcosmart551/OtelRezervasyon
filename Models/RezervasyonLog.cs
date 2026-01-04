using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelRezervasyonProject.Models
{
    [Table("RezervasyonLog")]
    public class RezervasyonLog
    {
        [Key]
        public int LogId { get; set; }
        public int SilinenRezervasyonId { get; set; }
        public DateTime SilinmeTarihi { get; set; }
        public string? Aciklama { get; set; }
    }
}