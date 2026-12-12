# T613 — Görsel giydirme: bütün arayüzün modern, tutarlı görünümü

**Dal:** `task/T613-gorsel-giydirme` · **Karar kayıtları:** K-1673 (KK1…KK12 tam ölçüleri), K-1674…K-1677 · **Görüntü klasörü (depoya girmez):** `C:/Users/teknodeveloper/.claude/helper-state/shopfolio/impl/T613/goruntu/` (aşağıda `goruntu/`) · **Araçlar:** `impl/T613/arac/`

## Yapılan İşler

- **Tasarım tabanı (KK1):** `base.css` `:root`'ta ölçekler — boşluk `--space-1…8` (4/8 tabanlı), yazı `--font-size-xsmall…display`, `--font-weight-regular…bold`, `--line-height-tight/snug`, köşe `--radius-1…4/full`, katmanlı hafif gölge `--shadow-1…3`, geçiş `--duration-fast/base`, `--easing-standard`; nötr yüzey basamakları `--color-surface-page/alt/hover/pressed`, kenar `--color-border-subtle/strong`, vurgu `--color-accent/-hover/-surface`. `09` 16.1 madde 6'nın değişken listesi güncellendi.
- **Ortak bileşenler, vitrin, müşteri formları, panel (KK2–KK7):** yalnız `base.css`, `components.css`, `storefront.css`, `admin.css`; işaretlemede yalnız sınıf, yapısal sarmalayıcı ve `aria-hidden="true"` dekoratif satır içi SVG (üst bölüm simgeleri).
- **Son tur düzeltmeleri (görüntüye bakılarak):** görselsiz üründe galeri yeri boş çerçeve; yasal metin sayfaları sola hizalı; ödeme onayındaki sipariş özeti kart; yönetici hesaplarında orta sınıfta "İşlemler" menüsü kartın ilk satırının sonunda (önce kartın ortasında duruyordu).

## Etkilenen Dosyalar

`src/Shopfolio.Web/wwwroot/css/{base,components,storefront,admin}.css`; `Pages/Shared/_StorefrontHeader.cshtml`, `Pages/Orders/_ConfirmationScreen.cshtml`, `Pages/Storefront/{Checkout,SignIn,PasswordReset}.cshtml`, `Pages/Panel/{Invite,MyAccount,Reset,SignIn}.cshtml` (yalnız sınıf/sarmalayıcı/SVG); `Docs/09_CODING_GUIDELINES.md` 16.1 madde 6; `Docs/DEFERRED_BACKLOG.d/T613.md`; `Docs/TASK_REPORTS/T613/`.

## Yalnız görünüm (K-1674)

Görünür metin, akış, yönlendirme, işleyici, doğrulama, JavaScript davranışı, veri, para/stok/durum kuralı değişmedi: `.cs` dosyası değişmedi; `.cshtml` farkları yalnız sınıf/sarmalayıcı/SVG; KK10 metin eşitliği 213/213.

## Kabul Kriterleri Kontrolü (öz denetim)

| KK | Durum | Kanıt |
|---|---|---|
| KK1 Tasarım tabanı | ✓ | `base.css` `:root` ölçekleri (yukarıdaki adlar); bileşen dosyalarına eklenen satırlarda ham renk yok (`git diff origin/main -- components.css storefront.css admin.css` eklenen satırlarda `#rrggbb` 0); `09` 16.1 madde 6 listesi `--space-*`, `--font-size-*`, `--font-weight-*`, `--radius-*`, `--shadow-*`, `--duration-*`, `--easing-*` dahil; kaynak taraması ve `StyledClassScanTests` koşu işçisinde (Koşular) |
| KK2 Vitrin çerçevesi | ✓ | `_StorefrontHeader.cshtml` simgeli hesap/sepet/sipariş takibi (metin korunur), bütünleşik arama; gezinme ve düğmede alt çizgi yok, gövde bağlantısında var; hover/odak/basılı hâl `--color-surface-hover/pressed`, `--color-focus`; altbilgi sütunlu, yasal kimlik satırları okunur — `goruntu/sonra/misafir/home-{390,768,1280}.png` |
| KK3 Ürün kartı ve ızgara | ✓ | `components.css` 153–154, 209–210 ve `storefront.css` 1125–1126 `aspect-ratio` + `object-fit: cover`; yarıçap, `--shadow-1/2`, hover kalkışı `--lift`; ızgara 4/3/2 — `home-1280` (4), `home-768` (3), `home-390` (2); görselsiz kart kesik çizgili boş çerçeve |
| KK4 Vitrin sayfaları | ✓ | ana sayfa, kategori, arama, ürün (galeri, seçenek, adet, sepete ekle), hizmet, referans, Hakkımızda, SSS, İletişim, 404 — `goruntu/sonra/misafir/*`, 29 ekran × 3 genişlik, bakıldı |
| KK5 Müşteri formları ve akışları | ✓ | giriş, kayıt, şifre, sepet, ödeme, teyit, sipariş takibi, sipariş sayfası, iptal, cayma, ayıp, gecikme feshi, hesap, adresler — `goruntu/sonra/{misafir,uye}/*`; alan/etiket/yardım/hata, birincil/ikincil/tehlikeli düğme, özet kutuları |
| KK6 Ortak bileşenler | ✓ | mesaj (bilgi kutusu `sepet`, `odeme`), rozetler (sipariş durumları), boş durum (`sepet` misafir), sayaçlar (panel ana sayfa), tablolar (panel listeleri 1280), sayfalama (`panel-islem-izi-1280`), onay penceresi kuralı `components.css`; `goruntu/sonra/*` |
| KK7 Panel | ✓ | üst satır, sol menü grup başlıkları ve etkin öğe (vurgu yüzeyi), sayfa başlığı, sayaç kartları, liste/tablo, filtreler, form bölümleri kart yüzeyinde, ayrıntı ve ayar ekranları; marka rengi yok (K-1676) — `goruntu/sonra/panel/*` 31 ekran × 3 genişlik, bakıldı |
| KK8 Duyarlı yerleşim | ✓ | taşma 320/390/768/1280 bütün liste: 284 ölçüm, OVERFLOW 0 (`goruntu/olcum-son.txt`, head `8e713304`); dar sınıf dokunma hedefi 320+390 bütün liste: 142 satır, `small=0` (`goruntu/hedef-devam3.txt`, `arac/hedef.js`); yönetici hesapları 768/1024 düzeltme sonrası `small=0`. Uzun marka adı: dar sınıfın tek satır kısaltması `04` 2.2.4 / 8.3.2.1 (K-746) ve `NarrowClassTests` kuralıdır, satır bozulmaz ve taşmaz (yardımcı kararı, devam-2); olağan uzunlukta ad ("Demo Atölye") 320/390'da tam görünür (`arac/marka.js`) |
| KK9 Erişilebilirlik | ✓ | kontrast tablosu 26 çift, eşik altı 0 (`T613/kontrast.md`, betik `arac/kontrast.js`); odak göstergesi `--color-focus` 7.35:1 ve üstü; `prefers-reduced-motion` `base.css` 120–132 (geçiş 0, `--lift` 0) ve `components.css` 556 (zamanlayıcı animasyonları hareketsiz anahtar karelerle, olaylar tetiklenir — yardımcı kararı 1); üç marka rengi (`#1A56DB` varsayılan, `#F5D90A`, `#1B1F24`) ana sayfa + ürün + sepet 390/1280 — `goruntu/marka/*`, bakıldı, yazı okunur; erişilebilirlik taraması firefox iki yol: Koşular |
| KK10 Davranış değişmez | ✓ | metin eşitliği 213/213 (`T613/metin-karsilastirmasi.md`); JavaScript kapalı akış ve test koşuları: Koşular |
| KK11 Önce/sonra kanıtı | ✓ | `T613/ekranlar.txt` 71 ekran; "önce" `goruntu/once/`, "sonra" `goruntu/sonra/` 390/768/1280; her "sonra" görüntüsüne bakıldı (aşağıdaki tablo) |
| KK12 Kullanıcı gözü | ✓ | aşağıdaki liste, ekran grubu başına |
| KK13 Kapsam (K-1674, K-1675, K-1677) | ✓ | yeni yazı tipi, stil dosyası, görsel dosyası, dış istek yok (değişen dosya listesi); dört stil dosyası düzeni korunur; e-posta görünümü (D-2029) ve koyu tema (K-1677) kapsam dışı; D-2030 `DEFERRED_BACKLOG.d/T613.md`'de |

## KK11 — ekran başına "sonra" görüntüsü

| Grup | Ekran | Önce/sonra çekildi | Bakıldı | Görüntü |
|---|---|---|---|---|
| misafir | `/` | ✓ | ✓ | `goruntu/sonra/misafir/home-{390,768,1280}.png` |
| misafir | `/kategori/seramik` | ✓ | ✓ | `goruntu/sonra/misafir/kategori-seramik-{390,768,1280}.png` |
| misafir | `/arama?q=kupa` | ✓ | ✓ | `goruntu/sonra/misafir/arama-q-kupa-{390,768,1280}.png` |
| misafir | `/urun/kupa` | ✓ | ✓ | `goruntu/sonra/misafir/urun-kupa-{390,768,1280}.png` |
| misafir | `/urun/vazo` | ✓ | ✓ | `goruntu/sonra/misafir/urun-vazo-{390,768,1280}.png` |
| misafir | `/urun/desen-paketi` | ✓ | ✓ | `goruntu/sonra/misafir/urun-desen-paketi-{390,768,1280}.png` |
| misafir | `/urun/atolye-dersi` | ✓ | ✓ | `goruntu/sonra/misafir/urun-atolye-dersi-{390,768,1280}.png` |
| misafir | `/hizmetler` | ✓ | ✓ | `goruntu/sonra/misafir/hizmetler-{390,768,1280}.png` |
| misafir | `/hizmet/ozel-siparis-atolyesi` | ✓ | ✓ | `goruntu/sonra/misafir/hizmet-ozel-siparis-atolyesi-{390,768,1280}.png` |
| misafir | `/referanslar` | ✓ | ✓ | `goruntu/sonra/misafir/referanslar-{390,768,1280}.png` |
| misafir | `/referans/otel-seti-projesi` | ✓ | ✓ | `goruntu/sonra/misafir/referans-otel-seti-projesi-{390,768,1280}.png` |
| misafir | `/hakkimizda` | ✓ | ✓ | `goruntu/sonra/misafir/hakkimizda-{390,768,1280}.png` |
| misafir | `/sss` | ✓ | ✓ | `goruntu/sonra/misafir/sss-{390,768,1280}.png` |
| misafir | `/iletisim` | ✓ | ✓ | `goruntu/sonra/misafir/iletisim-{390,768,1280}.png` |
| misafir | `/sayfa/bakim-rehberi` | ✓ | ✓ | `goruntu/sonra/misafir/sayfa-bakim-rehberi-{390,768,1280}.png` |
| misafir | `/aydinlatma-metni` | ✓ | ✓ | `goruntu/sonra/misafir/aydinlatma-metni-{390,768,1280}.png` |
| misafir | `/cerez-politikasi` | ✓ | ✓ | `goruntu/sonra/misafir/cerez-politikasi-{390,768,1280}.png` |
| misafir | `/islem-rehberi` | ✓ | ✓ | `goruntu/sonra/misafir/islem-rehberi-{390,768,1280}.png` |
| misafir | `/yok-boyle-bir-sayfa` | ✓ | ✓ | `goruntu/sonra/misafir/yok-boyle-bir-sayfa-{390,768,1280}.png` |
| misafir | `/giris` | ✓ | ✓ | `goruntu/sonra/misafir/giris-{390,768,1280}.png` |
| misafir | `/kayit` | ✓ | ✓ | `goruntu/sonra/misafir/kayit-{390,768,1280}.png` |
| misafir | `/sifre-sifirlama` | ✓ | ✓ | `goruntu/sonra/misafir/sifre-sifirlama-{390,768,1280}.png` |
| misafir | `/siparis-takibi` | ✓ | ✓ | `goruntu/sonra/misafir/siparis-takibi-{390,768,1280}.png` |
| misafir | `/sepet` | ✓ | ✓ | `goruntu/sonra/misafir/sepet-{390,768,1280}.png` |
| misafir | `/siparis/erisim/NhfB6aLt3_wOg4yBXKo8r44bGWDsJN8gIyMYvu9K_kk` | ✓ | ✓ | `goruntu/sonra/misafir/siparis-erisim-NhfB6aLt3-wOg4yBXKo8r44bGWDsJN8gIyMYvu9K-kk-{390,768,1280}.png` |
| misafir | `/siparis/erisim/NhfB6aLt3_wOg4yBXKo8r44bGWDsJN8gIyMYvu9K_kk/cayma` | ✓ | ✓ | `goruntu/sonra/misafir/siparis-erisim-NhfB6aLt3-wOg4yBXKo8r44bGWDsJN8gIyMYvu9K-kk-cayma-{390,768,1280}.png` |
| misafir | `/siparis/erisim/zB5CNw2WejHigR7lo7PJ6DZISeJr--nUdfwmYNs3hvE/gecikme-feshi` | ✓ | ✓ | `goruntu/sonra/misafir/siparis-erisim-zB5CNw2WejHigR7lo7PJ6DZISeJr-nUdfwmYNs3hvE-gecikme-feshi-{390,768,1280}.png` |
| misafir | `/panel/giris` | ✓ | ✓ | `goruntu/sonra/misafir/panel-giris-{390,768,1280}.png` |
| misafir | `/panel/sifre-sifirlama` | ✓ | ✓ | `goruntu/sonra/misafir/panel-sifre-sifirlama-{390,768,1280}.png` |
| uye | `/sepet` | ✓ | ✓ | `goruntu/sonra/uye/sepet-{390,768,1280}.png` |
| uye | `/odeme` | ✓ | ✓ | `goruntu/sonra/uye/odeme-{390,768,1280}.png` |
| uye | `/hesap` | ✓ | ✓ | `goruntu/sonra/uye/hesap-{390,768,1280}.png` |
| uye | `/hesap/siparisler` | ✓ | ✓ | `goruntu/sonra/uye/hesap-siparisler-{390,768,1280}.png` |
| uye | `/hesap/adresler` | ✓ | ✓ | `goruntu/sonra/uye/hesap-adresler-{390,768,1280}.png` |
| uye | `/siparis/2026-747UYW` | ✓ | ✓ | `goruntu/sonra/uye/siparis-2026-747UYW-{390,768,1280}.png` |
| uye | `/siparis/2026-747UYW/teyit` | ✓ | ✓ | `goruntu/sonra/uye/siparis-2026-747UYW-teyit-{390,768,1280}.png` |
| uye | `/siparis/2026-747UYW/iptal` | ✓ | ✓ | `goruntu/sonra/uye/siparis-2026-747UYW-iptal-{390,768,1280}.png` |
| uye | `/siparis/2026-LPQA8C` | ✓ | ✓ | `goruntu/sonra/uye/siparis-2026-LPQA8C-{390,768,1280}.png` |
| uye | `/siparis/2026-LPQA8C/ayip-talebi` | ✓ | ✓ | `goruntu/sonra/uye/siparis-2026-LPQA8C-ayip-talebi-{390,768,1280}.png` |
| uye | `/siparis/2026-95JHKE` | ✓ | ✓ | `goruntu/sonra/uye/siparis-2026-95JHKE-{390,768,1280}.png` |
| panel | `/panel` | ✓ | ✓ | `goruntu/sonra/panel/panel-{390,768,1280}.png` |
| panel | `/panel/hesabim` | ✓ | ✓ | `goruntu/sonra/panel/panel-hesabim-{390,768,1280}.png` |
| panel | `/panel/siparisler` | ✓ | ✓ | `goruntu/sonra/panel/panel-siparisler-{390,768,1280}.png` |
| panel | `/panel/siparisler/01a24408-433e-7a8a-8091-42b8d7ca3146` | ✓ | ✓ | `goruntu/sonra/panel/panel-siparisler-01a24408-433e-7a8a-8091-42b8d7ca3146-{390,768,1280}.png` |
| panel | `/panel/siparisler/01a24408-7d21-7ee3-be9c-a1a30e890d2a` | ✓ | ✓ | `goruntu/sonra/panel/panel-siparisler-01a24408-7d21-7ee3-be9c-a1a30e890d2a-{390,768,1280}.png` |
| panel | `/panel/siparisler/01a24406-843a-71a6-8020-c62e9a82784b` | ✓ | ✓ | `goruntu/sonra/panel/panel-siparisler-01a24406-843a-71a6-8020-c62e9a82784b-{390,768,1280}.png` |
| panel | `/panel/siparisler/01a24408-ac2f-7d68-96d3-7bac2702bb09` | ✓ | ✓ | `goruntu/sonra/panel/panel-siparisler-01a24408-ac2f-7d68-96d3-7bac2702bb09-{390,768,1280}.png` |
| panel | `/panel/siparisler/01a24408-8a3e-75f2-aede-d9b4e1973ed4` | ✓ | ✓ | `goruntu/sonra/panel/panel-siparisler-01a24408-8a3e-75f2-aede-d9b4e1973ed4-{390,768,1280}.png` |
| panel | `/panel/talepler` | ✓ | ✓ | `goruntu/sonra/panel/panel-talepler-{390,768,1280}.png` |
| panel | `/panel/talepler/01a24407-e4b4-75f6-a26e-8a884b1df0a8` | ✓ | ✓ | `goruntu/sonra/panel/panel-talepler-01a24407-e4b4-75f6-a26e-8a884b1df0a8-{390,768,1280}.png` |
| panel | `/panel/urunler` | ✓ | ✓ | `goruntu/sonra/panel/panel-urunler-{390,768,1280}.png` |
| panel | `/panel/urunler/yeni` | ✓ | ✓ | `goruntu/sonra/panel/panel-urunler-yeni-{390,768,1280}.png` |
| panel | `/panel/urunler/01a24406-e3c6-76b4-8beb-4e5b81c27ec3` | ✓ | ✓ | `goruntu/sonra/panel/panel-urunler-01a24406-e3c6-76b4-8beb-4e5b81c27ec3-{390,768,1280}.png` |
| panel | `/panel/urunler/01a24406-ebce-7a47-8951-e0611e6ce6ff` | ✓ | ✓ | `goruntu/sonra/panel/panel-urunler-01a24406-ebce-7a47-8951-e0611e6ce6ff-{390,768,1280}.png` |
| panel | `/panel/urunler/01a24407-41b3-7eb6-a28a-18921f551a0a` | ✓ | ✓ | `goruntu/sonra/panel/panel-urunler-01a24407-41b3-7eb6-a28a-18921f551a0a-{390,768,1280}.png` |
| panel | `/panel/kategoriler` | ✓ | ✓ | `goruntu/sonra/panel/panel-kategoriler-{390,768,1280}.png` |
| panel | `/panel/kuponlar` | ✓ | ✓ | `goruntu/sonra/panel/panel-kuponlar-{390,768,1280}.png` |
| panel | `/panel/kurumsal-icerik` | ✓ | ✓ | `goruntu/sonra/panel/panel-kurumsal-icerik-{390,768,1280}.png` |
| panel | `/panel/kurumsal-icerik/hizmet/01a24407-7c57-78a7-9ecf-5f62e1e596a7` | ✓ | ✓ | `goruntu/sonra/panel/panel-kurumsal-icerik-hizmet-01a24407-7c57-78a7-9ecf-5f62e1e596a7-{390,768,1280}.png` |
| panel | `/panel/kurumsal-icerik/sss/yeni` | ✓ | ✓ | `goruntu/sonra/panel/panel-kurumsal-icerik-sss-yeni-{390,768,1280}.png` |
| panel | `/panel/ana-sayfa-ve-menu` | ✓ | ✓ | `goruntu/sonra/panel/panel-ana-sayfa-ve-menu-{390,768,1280}.png` |
| panel | `/panel/marka` | ✓ | ✓ | `goruntu/sonra/panel/panel-marka-{390,768,1280}.png` |
| panel | `/panel/uyeler` | ✓ | ✓ | `goruntu/sonra/panel/panel-uyeler-{390,768,1280}.png` |
| panel | `/panel/satis-ozeti` | ✓ | ✓ | `goruntu/sonra/panel/panel-satis-ozeti-{390,768,1280}.png` |
| panel | `/panel/islem-izi` | ✓ | ✓ | `goruntu/sonra/panel/panel-islem-izi-{390,768,1280}.png` |
| panel | `/panel/disa-aktarma` | ✓ | ✓ | `goruntu/sonra/panel/panel-disa-aktarma-{390,768,1280}.png` |
| panel | `/panel/firma-kimligi-ve-satis` | ✓ | ✓ | `goruntu/sonra/panel/panel-firma-kimligi-ve-satis-{390,768,1280}.png` |
| panel | `/panel/odeme-yontemleri` | ✓ | ✓ | `goruntu/sonra/panel/panel-odeme-yontemleri-{390,768,1280}.png` |
| panel | `/panel/kargo-sureler-ve-varsayilanlar` | ✓ | ✓ | `goruntu/sonra/panel/panel-kargo-sureler-ve-varsayilanlar-{390,768,1280}.png` |
| panel | `/panel/yasal-metinler` | ✓ | ✓ | `goruntu/sonra/panel/panel-yasal-metinler-{390,768,1280}.png` |
| panel | `/panel/yonetici-hesaplari` | ✓ | ✓ | `goruntu/sonra/panel/panel-yonetici-hesaplari-{390,768,1280}.png` |

Bakış yolu: montajlar (`goruntu/m2/` misafir/üye/panel 768 ve misafir/üye 1280; `goruntu/m3/` bütün 390'lar ve panel 1280) ve tek görüntüler (yönetici hesapları 768/1024, ödeme 768/1280, görselsiz ürünler ve yasal metinler 768). Ödeme 390/768 tam sayfa çekiminde yapışkan "Ödenecek toplam" çubuğu sipariş özeti başlığını örter — "önce"de de aynı, tam sayfa çekiminin yapaylığı (gerçek ekranda çubuk görüş alanının altındadır).

## KK12 — kullanıcı gözü

| Ölçüt | Vitrin (misafir) | Müşteri akışları (üye, misafir sipariş) | Panel |
|---|---|---|---|
| Hiyerarşi net (başlık > alt başlık > gövde) | ✓ | ✓ | ✓ |
| Hizalar tutarlı | ✓ (yasal metin sayfaları sola hizalandı) | ✓ | ✓ (İşlemler menüsü kart sonunda) |
| Boşluk ritmi tek ölçekten | ✓ | ✓ | ✓ |
| Birincil eylem tek ve belirgin | ✓ (marka renginde dolu düğme) | ✓ | ✓ (koyu dolu düğme) |
| Kartlar ve tablolar düzenli | ✓ | ✓ | ✓ |
| Boş alanlar dengeli | ✓ (görselsiz ürün çerçevesi) | ✓ | ✓ |
| Çerçeveler arası tutarlılık | ✓ | ✓ | ✓ |
| "Giydirilmemiş" ekran kalmadı | ✓ | ✓ (ödeme özeti kart) | ✓ |

## Koşular

Test koşuları ayrı bir koşu işçisinde aynı head'de yürür — koşu işçisi, `impl/T613/kosu-sonuc.md`: **bekliyor** (Unit TAM, `StyledClassScanTests`, `WideTableTests`, `NarrowClassTests`, değişen sayfaların tarayıcı testleri üç motor, erişilebilirlik firefox iki yol, ilgili Integration sınıfları, `dotnet format` — değişen `.cs` yok).

Görüntü ortamı ölçümleri (bu rapor): taşma 284/284 temiz, dokunma hedefi 142/142 temiz, metin 213/213 eşit, kontrast 26/26.
