using Dizi_Film_Kitap.Models;
using Microsoft.EntityFrameworkCore;

namespace Dizi_Film_Kitap.Data
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Icerik> Icerikler { get; set; }
        public DbSet<Mesaj> Mesajlar { get; set; }
        public DbSet<Yonetici> Yoneticiler { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Icerik>().HasData(
                new Icerik
                {
                    Id = 1,
                    Kategori = "dizi",
                    Isim = "Breaking Bad",
                    Aciklama = "Kanser olduğunu öğrenen kimya öğretmeni Walter White, ailesine para bırakmak için eski bir öğrencisiyle uyuşturucu üretmeye başlar. Attığı her adım onu geri dönülmez biçimde değiştirir.",
                    GorselYolu = "/gorseller/ornek-breaking-bad.svg"
                },
                new Icerik
                {
                    Id = 2,
                    Kategori = "dizi",
                    Isim = "Dark",
                    Aciklama = "Küçük bir Alman kasabasında kaybolan çocuklar, dört ailenin nesiller boyunca sakladığı sırları açığa çıkarır. Geçmiş, bugün ve gelecek aynı mağarada birbirine bağlanır.",
                    GorselYolu = "/gorseller/ornek-dark.svg"
                },
                new Icerik
                {
                    Id = 3,
                    Kategori = "dizi",
                    Isim = "Chernobyl",
                    Aciklama = "1986'daki nükleer felaketi ve sonrasında gerçeği ortaya çıkarmaya çalışan insanları anlatan beş bölümlük mini dizi. Yalanın bedelini sakin ama sarsıcı bir dille gösterir.",
                    GorselYolu = "/gorseller/ornek-chernobyl.svg"
                },
                new Icerik
                {
                    Id = 4,
                    Kategori = "film",
                    Isim = "Yıldızlararası",
                    Aciklama = "Dünya yaşanmaz hale gelirken eski pilot Cooper, insanlığa yeni bir yuva bulmak için uzaya gider. Geride bıraktığı kızıyla arasına yalnızca mesafe değil, zaman da girer.",
                    GorselYolu = "/gorseller/ornek-yildizlararasi.svg"
                },
                new Icerik
                {
                    Id = 5,
                    Kategori = "film",
                    Isim = "Başlangıç",
                    Aciklama = "Dom Cobb, insanların rüyalarına girip fikirlerini çalan bir hırsızdır. Bu kez görevi tam tersidir: birinin zihnine, kendisine ait sanacağı bir fikir yerleştirmek.",
                    GorselYolu = "/gorseller/ornek-baslangic.svg"
                },
                new Icerik
                {
                    Id = 6,
                    Kategori = "film",
                    Isim = "Esaretin Bedeli",
                    Aciklama = "İşlemediği bir cinayetten müebbet hapis alan bankacı Andy, Shawshank Hapishanesi'nde Red ile dost olur. Umudu yıllar boyunca sessizce canlı tutmanın hikâyesi.",
                    GorselYolu = "/gorseller/ornek-esaretin-bedeli.svg"
                },
                new Icerik
                {
                    Id = 7,
                    Kategori = "kitap",
                    Isim = "Küçük Prens",
                    Aciklama = "Antoine de Saint-Exupéry'nin çölde kalan bir pilot ile başka bir gezegenden gelen çocuğun karşılaşmasını anlattığı kitap. Sevgi, dostluk ve büyümek üzerine her yaşta yeniden okunur.",
                    GorselYolu = "/gorseller/ornek-kucuk-prens.svg"
                },
                new Icerik
                {
                    Id = 8,
                    Kategori = "kitap",
                    Isim = "1984",
                    Aciklama = "George Orwell'in romanında Winston Smith, düşüncelerin bile izlendiği bir ülkede yaşar. Tuttuğu gizli günlük ve yasak bir aşk, düzene karşı ilk isyanı olur.",
                    GorselYolu = "/gorseller/ornek-1984.svg"
                },
                new Icerik
                {
                    Id = 9,
                    Kategori = "kitap",
                    Isim = "Kürk Mantolu Madonna",
                    Aciklama = "Sabahattin Ali'nin içine kapanık kahramanı Raif Efendi, Berlin'de bir tabloya, ardından tablodaki kadına âşık olur. Yarım kalan bir sevdanın sade ve derin romanı.",
                    GorselYolu = "/gorseller/ornek-kurk-mantolu-madonna.svg"
                }
            );
        }
    }
}