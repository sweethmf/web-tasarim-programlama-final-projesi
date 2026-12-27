// İki sitenin ortak kullandığı dosya: örnek içerikler ve tarayıcı hafızası.

const KATEGORILER = { dizi: "Dizi", film: "Film", kitap: "Kitap" };

const ORNEKLER = [
  {"id": "ornek-1", "kategori": "dizi", "isim": "Breaking Bad", "aciklama": "Kanser olduğunu öğrenen kimya öğretmeni Walter White, ailesine para bırakmak için eski bir öğrencisiyle uyuşturucu üretmeye başlar. Attığı her adım onu geri dönülmez biçimde değiştirir.", "gorsel": "ornek-breaking-bad.svg"},
  {"id": "ornek-2", "kategori": "dizi", "isim": "Dark", "aciklama": "Küçük bir Alman kasabasında kaybolan çocuklar, dört ailenin nesiller boyunca sakladığı sırları açığa çıkarır. Geçmiş, bugün ve gelecek aynı mağarada birbirine bağlanır.", "gorsel": "ornek-dark.svg"},
  {"id": "ornek-3", "kategori": "dizi", "isim": "Chernobyl", "aciklama": "1986'daki nükleer felaketi ve sonrasında gerçeği ortaya çıkarmaya çalışan insanları anlatan beş bölümlük mini dizi. Yalanın bedelini sakin ama sarsıcı bir dille gösterir.", "gorsel": "ornek-chernobyl.svg"},
  {"id": "ornek-4", "kategori": "film", "isim": "Yıldızlararası", "aciklama": "Dünya yaşanmaz hale gelirken eski pilot Cooper, insanlığa yeni bir yuva bulmak için uzaya gider. Geride bıraktığı kızıyla arasına yalnızca mesafe değil, zaman da girer.", "gorsel": "ornek-yildizlararasi.svg"},
  {"id": "ornek-5", "kategori": "film", "isim": "Başlangıç", "aciklama": "Dom Cobb, insanların rüyalarına girip fikirlerini çalan bir hırsızdır. Bu kez görevi tam tersidir: birinin zihnine, kendisine ait sanacağı bir fikir yerleştirmek.", "gorsel": "ornek-baslangic.svg"},
  {"id": "ornek-6", "kategori": "film", "isim": "Esaretin Bedeli", "aciklama": "İşlemediği bir cinayetten müebbet hapis alan bankacı Andy, Shawshank Hapishanesi'nde Red ile dost olur. Umudu yıllar boyunca sessizce canlı tutmanın hikâyesi.", "gorsel": "ornek-esaretin-bedeli.svg"},
  {"id": "ornek-7", "kategori": "kitap", "isim": "Küçük Prens", "aciklama": "Antoine de Saint-Exupéry'nin çölde kalan bir pilot ile başka bir gezegenden gelen çocuğun karşılaşmasını anlattığı kitap. Sevgi, dostluk ve büyümek üzerine her yaşta yeniden okunur.", "gorsel": "ornek-kucuk-prens.svg"},
  {"id": "ornek-8", "kategori": "kitap", "isim": "1984", "aciklama": "George Orwell'in romanında Winston Smith, düşüncelerin bile izlendiği bir ülkede yaşar. Tuttuğu gizli günlük ve yasak bir aşk, düzene karşı ilk isyanı olur.", "gorsel": "ornek-1984.svg"},
  {"id": "ornek-9", "kategori": "kitap", "isim": "Kürk Mantolu Madonna", "aciklama": "Sabahattin Ali'nin içine kapanık kahramanı Raif Efendi, Berlin'de bir tabloya, ardından tablodaki kadına âşık olur. Yarım kalan bir sevdanın sade ve derin romanı.", "gorsel": "ornek-kurk-mantolu-madonna.svg"}
];

const Depo = {
  oku(anahtar, varsayilan) {
    try {
      const veri = JSON.parse(localStorage.getItem(anahtar));
      return Array.isArray(veri) ? veri : varsayilan;
    } catch {
      return varsayilan;
    }
  },
  // Kaydedemezse (hafıza dolu ya da kapalı) false döner.
  yaz(anahtar, veri) {
    try {
      localStorage.setItem(anahtar, JSON.stringify(veri));
      return true;
    } catch {
      return false;
    }
  },
  icerikler() { return this.oku("rafta-icerikler", ORNEKLER); },
  icerikleriYaz(liste) { return this.yaz("rafta-icerikler", liste); },
  mesajlar() { return this.oku("rafta-mesajlar", []); },
  mesajlariYaz(liste) { return this.yaz("rafta-mesajlar", liste); },
};

function yeniKimlik() {
  return Date.now().toString(36) + Math.random().toString(36).slice(2, 8);
}

// Örneklerde dosya adı, panelden yüklenenlerde fotoğrafın kendisi saklanır.
function gorselAdresi(gorsel) {
  return gorsel.startsWith("data:image/") ? gorsel : "../gorseller/" + gorsel;
}

// Kısa yoldan öğe oluşturur. Metinler HTML olarak yorumlanmaz.
function oge(etiket, ozellikler = {}, ...cocuklar) {
  const e = document.createElement(etiket);
  Object.assign(e, ozellikler);
  e.append(...cocuklar);
  return e;
}
