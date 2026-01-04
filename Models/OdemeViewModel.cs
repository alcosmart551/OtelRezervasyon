namespace OtelRezervasyonProject.Models
{
    public class OdemeViewModel
    {
        public int OdaId { get; set; }
        public string OtelAdi { get; set; } = string.Empty;
        public DateTime GirisTarihi { get; set; }
        public DateTime CikisTarihi { get; set; }
        public decimal ToplamTutar { get; set; }
    }
}