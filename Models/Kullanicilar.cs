using System.ComponentModel.DataAnnotations;

namespace OtelRezervasyonProject.Models
{
    public class Kullanicilar
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad alanı boş geçilemez")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı boş geçilemez")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta alanı boş geçilemez")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre alanı boş geçilemez")]
        public string Sifre { get; set; } = string.Empty;

        public string? Telefon { get; set; }

        // Admin paneli erişimi için kritik alan
        public bool IsAdmin { get; set; } = false;
    }
}