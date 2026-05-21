using System.ComponentModel.DataAnnotations;

namespace FilmArsivApp.Models
{
    public class Film
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Film adı zorunludur.")]
        [Display(Name = "Film Adı")]
        public string FilmAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Film türü zorunludur.")]
        [Display(Name = "Tür")]
        public string Tur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yönetmen adı zorunludur.")]
        [Display(Name = "Yönetmen")]
        public string Yonetmen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yayın yılı zorunludur.")]
        [Range(1888, 2100, ErrorMessage = "Geçersiz yayın yılı.")]
        [Display(Name = "Yayın Yılı")]
        public int YayinYili { get; set; }

        [Required(ErrorMessage = "Puan zorunludur.")]
        [Range(0.0, 10.0, ErrorMessage = "Puan 0 ile 10 arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public double Puan { get; set; }

        [Display(Name = "Afiş Resmi")]
        public string? AfisYolu { get; set; }
    }
}
