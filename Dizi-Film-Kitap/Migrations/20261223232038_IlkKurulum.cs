using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Dizi_Film_Kitap.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Icerikler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kategori = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Isim = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    GorselYolu = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Icerikler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mesajlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Metin = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Okundu = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mesajlar", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Icerikler",
                columns: new[] { "Id", "Aciklama", "GorselYolu", "Isim", "Kategori" },
                values: new object[,]
                {
                    { 1, "Kanser olduğunu öğrenen kimya öğretmeni Walter White, ailesine para bırakmak için eski bir öğrencisiyle uyuşturucu üretmeye başlar. Attığı her adım onu geri dönülmez biçimde değiştirir.", "/gorseller/ornek-breaking-bad.svg", "Breaking Bad", "dizi" },
                    { 2, "Küçük bir Alman kasabasında kaybolan çocuklar, dört ailenin nesiller boyunca sakladığı sırları açığa çıkarır. Geçmiş, bugün ve gelecek aynı mağarada birbirine bağlanır.", "/gorseller/ornek-dark.svg", "Dark", "dizi" },
                    { 3, "1986'daki nükleer felaketi ve sonrasında gerçeği ortaya çıkarmaya çalışan insanları anlatan beş bölümlük mini dizi. Yalanın bedelini sakin ama sarsıcı bir dille gösterir.", "/gorseller/ornek-chernobyl.svg", "Chernobyl", "dizi" },
                    { 4, "Dünya yaşanmaz hale gelirken eski pilot Cooper, insanlığa yeni bir yuva bulmak için uzaya gider. Geride bıraktığı kızıyla arasına yalnızca mesafe değil, zaman da girer.", "/gorseller/ornek-yildizlararasi.svg", "Yıldızlararası", "film" },
                    { 5, "Dom Cobb, insanların rüyalarına girip fikirlerini çalan bir hırsızdır. Bu kez görevi tam tersidir: birinin zihnine, kendisine ait sanacağı bir fikir yerleştirmek.", "/gorseller/ornek-baslangic.svg", "Başlangıç", "film" },
                    { 6, "İşlemediği bir cinayetten müebbet hapis alan bankacı Andy, Shawshank Hapishanesi'nde Red ile dost olur. Umudu yıllar boyunca sessizce canlı tutmanın hikâyesi.", "/gorseller/ornek-esaretin-bedeli.svg", "Esaretin Bedeli", "film" },
                    { 7, "Antoine de Saint-Exupéry'nin çölde kalan bir pilot ile başka bir gezegenden gelen çocuğun karşılaşmasını anlattığı kitap. Sevgi, dostluk ve büyümek üzerine her yaşta yeniden okunur.", "/gorseller/ornek-kucuk-prens.svg", "Küçük Prens", "kitap" },
                    { 8, "George Orwell'in romanında Winston Smith, düşüncelerin bile izlendiği bir ülkede yaşar. Tuttuğu gizli günlük ve yasak bir aşk, düzene karşı ilk isyanı olur.", "/gorseller/ornek-1984.svg", "1984", "kitap" },
                    { 9, "Sabahattin Ali'nin içine kapanık kahramanı Raif Efendi, Berlin'de bir tabloya, ardından tablodaki kadına âşık olur. Yarım kalan bir sevdanın sade ve derin romanı.", "/gorseller/ornek-kurk-mantolu-madonna.svg", "Kürk Mantolu Madonna", "kitap" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Icerikler");

            migrationBuilder.DropTable(
                name: "Mesajlar");
        }
    }
}
