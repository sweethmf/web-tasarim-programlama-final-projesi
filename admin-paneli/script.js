const $ = (id) => document.getElementById(id);
const form = $("form");
let duzenlenen = null; // Düzenlenen içeriğin kimliği, yeni eklemede null
let gorsel = null;     // Formdaki fotoğraf
let fotoSirasi = 0;    // Art arda seçimde yalnızca son fotoğraf kullanılsın

function durumYaz(metin, hatali = false) {
  $("durum").textContent = metin;
  $("durum").classList.toggle("hatali", hatali);
}

// ---------- Bölümler ----------

function bolumAc(ad) {
  for (const dugme of document.querySelectorAll("[data-bolum]")) {
    const secili = dugme.dataset.bolum === ad;
    $(dugme.dataset.bolum).hidden = !secili;
    secili ? dugme.setAttribute("aria-current", "page") : dugme.removeAttribute("aria-current");
  }
}
document.querySelectorAll("[data-bolum]").forEach((d) =>
  d.addEventListener("click", () => bolumAc(d.dataset.bolum)));

// Yanlışlıkla silmemek için ilk tıklama onay ister, ikincisi siler.
function silDugmesi(ad, sil) {
  const dugme = oge("button", { type: "button", className: "sil", textContent: "Sil" });
  dugme.setAttribute("aria-label", `Sil: ${ad}`);
  const sifirla = () => {
    dugme.classList.remove("emin");
    dugme.textContent = "Sil";
    dugme.setAttribute("aria-label", `Sil: ${ad}`);
  };
  dugme.addEventListener("click", () => {
    if (dugme.classList.contains("emin")) return sil();
    dugme.classList.add("emin");
    dugme.textContent = "Silinsin mi?";
    dugme.setAttribute("aria-label", `Silinsin mi? ${ad}`);
  });
  dugme.addEventListener("blur", sifirla);
  return dugme;
}

// ---------- İçerikler ----------

function icerikleriGoster() {
  const tur = $("suzgec").value;
  const liste = Depo.icerikler().filter((i) => !tur || i.kategori === tur);
  $("icerik-listesi").replaceChildren(...liste.map((i) => {
    const duzenle = oge("button", { type: "button", textContent: "Düzenle", onclick: () => duzenlemeyeBasla(i) });
    duzenle.setAttribute("aria-label", `Düzenle: ${i.isim}`);
    return oge("li", {},
      oge("img", { src: gorselAdresi(i.gorsel), alt: "" }),
      oge("div", { className: "bilgi" },
        oge("h3", { textContent: i.isim }),
        oge("span", { className: `etiket ${i.kategori}`, textContent: KATEGORILER[i.kategori] }),
        oge("p", { textContent: i.aciklama })),
      oge("div", { className: "islemler" }, duzenle, silDugmesi(i.isim, () => icerikSil(i))));
  }));
  if (!liste.length) {
    $("icerik-listesi").append(oge("li", { className: "bos", textContent: "Burada içerik yok. Formu doldurup ilkini ekleyebilirsin." }));
  }
}

function gorselAyarla(yeni) {
  gorsel = yeni;
  $("onizleme").hidden = !yeni;
  if (yeni) $("onizleme").src = gorselAdresi(yeni);
}

function formuTemizle() {
  fotoSirasi++;
  const tur = form.kategori.value;
  form.reset();
  form.kategori.value = tur;
  duzenlenen = null;
  gorselAyarla(null);
  $("form-baslik").textContent = "Yeni içerik ekle";
  $("kaydet").textContent = "Ekle";
  $("vazgec").hidden = true;
}

function duzenlemeyeBasla(icerik) {
  formuTemizle();
  durumYaz("");
  duzenlenen = icerik.id;
  form.kategori.value = icerik.kategori;
  $("isim").value = icerik.isim;
  $("aciklama").value = icerik.aciklama;
  gorselAyarla(icerik.gorsel);
  $("form-baslik").textContent = "İçeriği düzenle";
  $("kaydet").textContent = "Kaydet";
  $("vazgec").hidden = false;
  form.scrollIntoView({ block: "nearest" });
  $("isim").focus();
}

function icerikSil(icerik) {
  if (!Depo.icerikleriYaz(Depo.icerikler().filter((i) => i.id !== icerik.id))) {
    return durumYaz("Silinemedi. Tarayıcının hafızası kapalı olabilir.", true);
  }
  if (duzenlenen === icerik.id) formuTemizle();
  durumYaz(`${icerik.isim} silindi.`);
  icerikleriGoster();
}

// Tarayıcı hafızası küçük olduğu için fotoğraf küçültülerek saklanır.
async function kucult(dosya) {
  const resim = new Image();
  resim.src = URL.createObjectURL(dosya);
  try {
    await resim.decode();
    const oran = Math.min(1, 700 / resim.naturalWidth, 1000 / resim.naturalHeight);
    const tuval = document.createElement("canvas");
    tuval.width = Math.max(1, Math.round(resim.naturalWidth * oran));
    tuval.height = Math.max(1, Math.round(resim.naturalHeight * oran));
    const cizim = tuval.getContext("2d");
    cizim.fillStyle = "#fff";
    cizim.fillRect(0, 0, tuval.width, tuval.height);
    cizim.drawImage(resim, 0, 0, tuval.width, tuval.height);
    return tuval.toDataURL("image/jpeg", 0.82);
  } finally {
    URL.revokeObjectURL(resim.src);
  }
}

$("fotograf").addEventListener("change", async () => {
  const dosya = $("fotograf").files[0];
  if (!dosya) return;
  const sira = ++fotoSirasi;
  try {
    const sonuc = await kucult(dosya);
    if (sira !== fotoSirasi) return;
    gorselAyarla(sonuc);
    durumYaz("");
  } catch {
    if (sira !== fotoSirasi) return;
    $("fotograf").value = "";
    durumYaz("Bu dosya açılamadı. JPG, PNG veya WEBP bir fotoğraf seç.", true);
  }
});

form.addEventListener("submit", (olay) => {
  olay.preventDefault();
  const isim = $("isim").value.trim();
  const aciklama = $("aciklama").value.trim();
  if (!isim) { durumYaz("İsim yaz.", true); return $("isim").focus(); }
  if (!aciklama) { durumYaz("Açıklama yaz.", true); return $("aciklama").focus(); }
  if (!gorsel) { durumYaz("Bir fotoğraf seç.", true); return $("fotograf").focus(); }

  const kayit = { id: duzenlenen ?? yeniKimlik(), kategori: form.kategori.value, isim, aciklama, gorsel };
  const eski = Depo.icerikler();
  const yeni = eski.some((i) => i.id === kayit.id)
    ? eski.map((i) => (i.id === kayit.id ? kayit : i))
    : [...eski, kayit];
  if (!Depo.icerikleriYaz(yeni)) {
    return durumYaz("Kaydedilemedi, tarayıcının hafızası dolu. Birkaç içerik silip tekrar dene.", true);
  }
  const mesaj = duzenlenen ? `${isim} güncellendi.` : `${isim} eklendi.`;
  formuTemizle();
  durumYaz(mesaj);
  icerikleriGoster();
});

$("vazgec").addEventListener("click", () => { formuTemizle(); durumYaz(""); });
$("suzgec").addEventListener("change", icerikleriGoster);

// ---------- Mesajlar ----------

function mesajlariGoster() {
  const mesajlar = Depo.mesajlar();
  const okunmamis = mesajlar.filter((m) => !m.okundu).length;
  $("okunmamis").hidden = !okunmamis;
  $("okunmamis").textContent = okunmamis;
  $("okunmamis").title = "Okunmamış mesaj";

  $("mesaj-listesi").replaceChildren(...mesajlar.toReversed().map((m) => {
    const ad = m.ad || "İsimsiz";
    const bilgi = oge("div", { className: "bilgi" }, oge("h3", { textContent: ad }));
    if (!m.okundu) bilgi.append(oge("span", { className: "etiket yeni", textContent: "Yeni" }), " ");
    bilgi.append(
      oge("time", { dateTime: m.tarih, textContent: new Date(m.tarih).toLocaleString("tr-TR", { dateStyle: "long", timeStyle: "short" }) }),
      oge("p", { textContent: m.mesaj }));
    return oge("li", {}, bilgi, oge("div", { className: "islemler" },
      oge("button", {
        type: "button",
        textContent: m.okundu ? "Okunmadı yap" : "Okundu yap",
        onclick: () => mesajlariDegistir((l) => l.map((x) => (x.id === m.id ? { ...x, okundu: !m.okundu } : x))),
      }),
      silDugmesi(`${ad} mesajı`, () => mesajlariDegistir((l) => l.filter((x) => x.id !== m.id)))));
  }));
  if (!mesajlar.length) {
    $("mesaj-listesi").append(oge("li", { className: "bos", textContent: "Henüz mesaj yok. Kullanıcı sitesinden gönderilenler burada görünür." }));
  }
}

function mesajlariDegistir(islem) {
  Depo.mesajlariYaz(islem(Depo.mesajlar()));
  mesajlariGoster();
}

// Kullanıcı sitesinden mesaj gelince liste kendiliğinden yenilenir.
addEventListener("storage", () => { icerikleriGoster(); mesajlariGoster(); });

bolumAc("icerikler");
icerikleriGoster();
mesajlariGoster();
