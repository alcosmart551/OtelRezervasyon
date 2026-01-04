using System.Collections.Generic;

namespace OtelRezervasyonProject.Models
{
    public class ProfilViewModel
    {
        public Kullanicilar Kullanici { get; set; } = new Kullanicilar();
        public List<Rezervasyonlar> Rezervasyonlar { get; set; } = new List<Rezervasyonlar>();
    }
}