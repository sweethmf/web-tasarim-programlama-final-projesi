using System.ComponentModel.DataAnnotations;

namespace Dizi_Film_Kitap.Models
{
    public class Icerik
    {
        public int Id { get; set; }

        [MaxLength(20)]
        public string Kategori { get; set; } = string.Empty;

        [MaxLength(120)]
        public string Isim { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Aciklama { get; set; } = string.Empty;

        [MaxLength(260)]
        public string GorselYolu { get; set; } = string.Empty;
    }
}