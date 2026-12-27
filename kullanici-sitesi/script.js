const sayfa = document.getElementById("sayfa");
const TANITIM = {
  dizi: "Bir bölüm daha dedirten hikâyeler.",
  film: "Bu akşam ne izlesem diyenlere.",
  kitap: "Elinden bırakmak istemeyeceğin sayfalar.",
};

function turdekiler(tur) {
  return Depo.icerikler().filter((i) => i.kategori === tur);
}

function anaSayfa() {
  document.title = "Dizi Film Kitap";
  const kapilar = Object.entries(KATEGORILER).map(([tur, ad]) =>
    oge("a", { className: `kapi ${tur}`, href: `#${tur}` },
      oge("div", {}, oge("h2", { textContent: ad }), oge("p", { textContent: TANITIM[tur] })),
      oge("div", { className: "raf" },
        ...turdekiler(tur).slice(0, 3).map((i) => oge("img", { src: gorselAdresi(i.gorsel), alt: "" })))));
  sayfa.replaceChildren(
    oge("h1", { className: "giris", tabIndex: -1, textContent: "Bugün ne izlesek, ne okusak?" }),
    oge("div", { className: "kapilar" }, ...kapilar));
}

function turSayfasi(tur) {
  document.title = `${KATEGORILER[tur]} | Dizi Film Kitap`;
  const icerikler = turdekiler(tur);
  const kutu = oge("div", { className: tur },
    oge("div", { className: "tur-baslik" },
      oge("h1", { tabIndex: -1, textContent: KATEGORILER[tur] }),
      oge("p", { textContent: TANITIM[tur] })));
  if (icerikler.length) {
    kutu.append(oge("ul", { className: "liste" }, ...icerikler.map((i) =>
      oge("li", {},
        oge("img", { src: gorselAdresi(i.gorsel), alt: `${i.isim} kapağı` }),
        oge("h2", { textContent: i.isim }),
        oge("p", { textContent: i.aciklama })))));
  } else {
    kutu.append(oge("p", { className: "bos", textContent: "Burada henüz bir şey yok. Yakında tekrar bak." }));
  }
  sayfa.replaceChildren(kutu);
}

function goster() {
  const tur = location.hash.slice(1);
  const turMu = Object.hasOwn(KATEGORILER, tur);
  turMu ? turSayfasi(tur) : anaSayfa();
  for (const bag of document.querySelectorAll("nav a")) {
    const secili = bag.hash === `#${tur}`;
    bag.className = secili ? tur : "";
    secili ? bag.setAttribute("aria-current", "page") : bag.removeAttribute("aria-current");
  }
}

addEventListener("hashchange", () => {
  goster();
  scrollTo(0, 0);
  sayfa.querySelector("h1").focus({ preventScroll: true });
});
// Admin panelinde bir şey değişince açık olan sayfa da yenilenir.
addEventListener("storage", goster);
goster();

const form = document.getElementById("mesaj-formu");
const durum = document.getElementById("durum");

function durumYaz(metin, hatali) {
  durum.textContent = metin;
  durum.classList.toggle("hatali", hatali);
}

form.addEventListener("submit", (olay) => {
  olay.preventDefault();
  const mesaj = form.mesaj.value.trim();
  if (!mesaj) {
    durumYaz("Göndermeden önce mesajını yaz.", true);
    form.mesaj.focus();
    return;
  }
  const kayit = {
    id: yeniKimlik(),
    ad: form.ad.value.trim(),
    mesaj,
    tarih: new Date().toISOString(),
    okundu: false,
  };
  if (Depo.mesajlariYaz([...Depo.mesajlar(), kayit])) {
    form.reset();
    durumYaz("Mesajın gönderildi, teşekkürler.", false);
  } else {
    durumYaz("Mesaj gönderilemedi. Tarayıcının hafızası dolu ya da kapalı.", true);
  }
});
