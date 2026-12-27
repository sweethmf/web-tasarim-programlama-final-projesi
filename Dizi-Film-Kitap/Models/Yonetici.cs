using System.ComponentModel.DataAnnotations;

namespace Dizi_Film_Kitap.Models
{
    public class Yonetici
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string KullaniciAdi { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Sifre { get; set; } = string.Empty;
    }
}