using System.ComponentModel.DataAnnotations;

namespace Dizi_Film_Kitap.Models
{
    public class Mesaj
    {
        public int Id { get; set; }

        [MaxLength(80)]
        public string? Ad { get; set; }

        [MaxLength(2000)]
        public string Metin { get; set; } = string.Empty;

        public DateTime Tarih { get; set; }

        public bool Okundu { get; set; }
    }
}