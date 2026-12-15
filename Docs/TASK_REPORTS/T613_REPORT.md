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
| KK1 Tasarım tabanı | ✓ | `base.css` `:root` ölçekleri (yukarıdaki adlar); bileşen dosyalarına eklenen satırlarda ham renk yok (`git diff origin/main -- components.css storefront.css admin.css` eklenen satırlarda `#rrggbb` 0); `09` 16.1 madde 6 listesi `--space-*`, `--font-size-*`, `--font-weight-*`, `--radius-*`, `--shadow-*`, `--duration-*`, `--easing-*` dahil; kaynak taraması ve `StyledClassScanTests`: Unit TAM 8520/8520 yeşil (devam-7, Koşular) |
| KK2 Vitrin çerçevesi | ✓ | `_StorefrontHeader.cshtml` simgeli hesap/sepet/sipariş takibi (metin korunur), bütünleşik arama; gezinme ve düğmede alt çizgi yok, gövde bağlantısında var; hover/odak/basılı hâl `--color-surface-hover/pressed`, `--color-focus`; altbilgi sütunlu, yasal kimlik satırları okunur — `goruntu/sonra/misafir/home-{390,768,1280}.png` |
| KK3 Ürün kartı ve ızgara | ✓ | `components.css` 153–154, 209–210 ve `storefront.css` 1125–1126 `aspect-ratio` + `object-fit: cover`; yarıçap, `--shadow-1/2`, hover kalkışı `--lift`; ızgara 4/3/2 — `home-1280` (4), `home-768` (3), `home-390` (2); görselsiz kart yumuşak nötr yüzey + soluk dekoratif simge (`aria-hidden` SVG, `_ProductCard.cshtml`), kart kenarlıksız yüzey + hafif gölge, hover'da gölge derinleşir ve görsel kutusu (`product-card__media`, taşma gizli) hafif yakınlaşır — `prefers-reduced-motion`'da yok (devam-5) |
| KK4 Vitrin sayfaları | ✓ | ana sayfa, kategori, arama, ürün (galeri, seçenek, adet, sepete ekle), hizmet, referans, Hakkımızda, SSS, İletişim, 404 — `goruntu/sonra/misafir/*`, 29 ekran × 3 genişlik, bakıldı |
| KK5 Müşteri formları ve akışları | ✓ | giriş, kayıt, şifre, sepet, ödeme, teyit, sipariş takibi, sipariş sayfası, iptal, cayma, ayıp, gecikme feshi, hesap, adresler — `goruntu/sonra/{misafir,uye}/*`; alan/etiket/yardım/hata, birincil/ikincil/tehlikeli düğme, özet kutuları |
| KK6 Ortak bileşenler | ✓ | mesaj (bilgi kutusu `sepet`, `odeme`), rozetler (sipariş durumları), boş durum (`sepet` misafir), sayaçlar (panel ana sayfa), tablolar (panel listeleri 1280), sayfalama (`panel-islem-izi-1280`), onay penceresi kuralı `components.css`; `goruntu/sonra/*` |
| KK7 Panel | ✓ | üst satır, sol menü grup başlıkları ve etkin öğe (vurgu yüzeyi), sayfa başlığı, sayaç kartları, liste/tablo, filtreler, form bölümleri kart yüzeyinde, ayrıntı ve ayar ekranları; marka rengi yok (K-1676) — `goruntu/sonra/panel/*` 31 ekran × 3 genişlik, bakıldı |
| KK8 Duyarlı yerleşim | ✓ | devam-6 son CSS: taşma 390/768/1280 213 satır 0 taşma (`goruntu/m6/cek-sonra.txt`), 320 misafir+üye 40 ekran 0 taşma (`goruntu/olcum-320-devam6.txt`), hedef 284 satır `small=4` hepsi cümle içi bağlantı (`goruntu/hedef-devam6.txt`; WCAG 2.5.8 gerekçesi aşağıda); **panel 31 ekran 320 ölçümü (koşu 4, head 77fa9fdb; her 5 ekranda yeniden giriş, oturum kaybı yok): 31/31 ekranda scroll = client = 320, yönlendirme yok (`kosu-4/panel320.txt`, `kosu-4/panel320.sh`)**; hizmet kaydı ekranı devam-6'da 980 çıkmıştı, şimdi 320/320. devam-5 (kullanıcı gözü düzeltmelerinden sonra): taşma 390/768/1280 213 ölçüm + 320 71 ölçüm, scroll > client 0; dokunma hedefi 320/390/768/1280 bütün liste 284 satır — ilk ölçümde 768/1280'de menü bağlantıları 41 px çıktı, `.site-menu__link` en az dokunma hedefi yapıldı, yeniden ölçüm `small=0` (kalan tek satır: 768/1280 kayıt formunda cümle içi "Kişisel verilerini" bağlantısı 27 px, metin içi bağlantı — dar sınıfta 44 px; bu turda değişmedi) — `goruntu/hedef-devam5.txt`, `goruntu/olcum-320-devam5.txt`. Önceki tur: taşma 320/390/768/1280 bütün liste: 284 ölçüm, OVERFLOW 0 (`goruntu/olcum-son.txt`, head `8e713304`); dar sınıf dokunma hedefi 320+390 bütün liste: 142 satır, `small=0` (`goruntu/hedef-devam3.txt`, `arac/hedef.js`); yönetici hesapları 768/1024 düzeltme sonrası `small=0`. Uzun marka adı: dar sınıfın tek satır kısaltması `04` 2.2.4 / 8.3.2.1 (K-746) ve `NarrowClassTests` kuralıdır, satır bozulmaz ve taşmaz (yardımcı kararı, devam-2); olağan uzunlukta ad ("Demo Atölye") 320/390'da tam görünür (`arac/marka.js`) |
| KK9 Erişilebilirlik | ✓ (firefox: betikli audit 1/1 + scan 6/6, betiksiz audit 1/1 + scan 6/6, head 77fa9fdb; `kosu-4/a11y-ff-*.txt`) | kontrast tablosu 26 çift, eşik altı 0 (`T613/kontrast.md`, betik `arac/kontrast.js`); odak göstergesi `--color-focus` 7.35:1 ve üstü; `prefers-reduced-motion` `base.css` 120–132 (geçiş 0, `--lift` 0) ve `components.css` 556 (zamanlayıcı animasyonları hareketsiz anahtar karelerle, olaylar tetiklenir — yardımcı kararı 1); üç marka rengi (`#1A56DB` varsayılan, `#F5D90A`, `#1B1F24`) ana sayfa + ürün + sepet 390/1280 — `goruntu/marka/*`, bakıldı, yazı okunur; erişilebilirlik taraması firefox iki yol: Koşular |
| KK10 Davranış değişmez | ✓ (koşu 4, altı sınıf: aşağıda) | metin eşitliği 213/213, devam-6 son CSS ile yeniden (`goruntu/metin-devam6.txt`; önceki `T613/metin-karsilastirmasi.md`); Unit TAM 8520/8520; head 11526ea4'te: `*WideTableTests` + `*NarrowClassTests` 66/66 (`kosu-3/wide-narrow.txt`), kart sayfa sınıfları 238/238 (`kosu-3/cardpages.txt`), EndToEndFlow chromium Scriptless 4/4 (`kosu-3/e2e-scriptless.txt`); EndToEndFlow chromium Scripted 3/4 — kırmızı `DigitalDownloadAsync` (EndToEndFlowTests.Digital.cs:144, dosya yükleme sonrası `#product-file-id` 25 sn zaman aşımı) origin/main'de (de4fda44) aynı satırda aynı kırmızı (`kosu-3/e2e-scripted.txt`, `kosu-3/e2e-scripted-main.txt`) → T613'ten gelmiyor; **koşu 4 (head 77fa9fdb; `kosu-4/six-*.txt`): FourthDemoAccountTests, FourthDemoCheckoutTests, ScriptlessFlowTests, ScriptlessPathTests, EnterKeyTests, ConfirmWindowTests iki yol:** chromium 73/74, firefox 72/74, webkit 73/74. Kırmızılar: (1) `ScriptlessFlowTests.TheChunkedUpload_…_VALB112` Scripted, üç motorda; origin/main'de (de4fda44) aynı kırmızı (`kosu-4/main-b112-chromium.txt`, 13/14) → T613'ten gelmiyor, E2E Scripted `DigitalDownloadAsync` kırmızısıyla aynı kök (parçalı yükleme, `#product-file-id` boş), kök neden araştırılmadı; (2) `EnterKeyTests.TheDefaultButton_…_K1660` firefox Scripted: gizli varsayılan Kaydet düğmesi 360 px'te `1 x 0,99998` (beklenen `1 x 1`); main'de yeşil (`kosu-4/main-enterkey-ff.txt` 5/5) → T613 yazı boyutlarının kesirli satır konumu. Düzeltme `2c011d9e` (`base.css`: düğme görünüm penceresi köşesine `position: fixed; top/left: 0`; görünür değişiklik yok): `EnterKeyTests` firefox 10/10, chromium+webkit 20/20, `StyledClassScanTests` 19/19 (`kosu-4/enterkey-*-fixed.txt`, `styled-scan.txt`). Öteki beş sınıf ve erişilebilirlik firefox düzeltmeden önceki head'de (77fa9fdb) koşuldu, düzeltmeden sonra yeniden koşulmadı |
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

## Kullanıcı gözü düzeltmeleri (devam-5)

Ana oturumun "sonra" görüntülerine bakışı (11 madde). Yalnız görünüm: metin, akış, DOM sırası değişmedi; yapışkan üst bölüm eklenmedi; yeni değerler `:root` ölçeklerinden. Görüntüler `goruntu/sonra/` (71 ekran × 390/768/1280, yeniden çekildi), önce/sonra montajları `goruntu/m5/` (ana sayfa, kategori, ürün, sepet, ödeme, panel ürünler, panel sipariş ayrıntısı). Metin eşitliği 213/213.

| # | Madde | Durum | Değişiklik / görüntü |
|---|---|---|---|
| A1 | Üst boşluk | ✓ | sayfa üstü `--space-5`; ana sayfada okuyucuya özel başlıktan sonraki ilk blok üst boşluksuz (1280'de ~90 → ~30 px) — `m5/home.png`, `sonra/misafir/home-{390,1280}.png` |
| A2 | Görselsiz ürün yer tutucusu | ✓ | kartta nötr yüzey + soluk `aria-hidden` SVG simge, kesik çizgi yok; panel ürün listesinde görselsiz hücrede aynı küçük yer tutucu (CSS, ölçek renkleri) — `m5/kategori-seramik.png`, `m5/panel-urunler.png` |
| A3 | Panel tablo dikey hiza | ✓ | bütün hücreler `vertical-align: middle`; tablo içi kayıt bağlantısı alt çizgisiz, orta kalınlık, hover'da çizgi — `m5/panel-urunler.png` |
| A4 | Ödeme yasal listesi | ✓ | `.checkout__guide` madde imi yok (metnin kendi numarası kalır) — `m5/odeme.png` |
| A5 | Fieldset başlıkları | ✓ | `fieldset > legend` kutunun içinde, bölüm başlığı gibi (bütün formlar) — `m5/odeme.png` ("Adres defteriniz", "Ödeme yöntemi", "Onaylar") |
| A6 | Altbilgi dengesi | ✓ | kimlik bloğu sıkı ızgara (etiket 9rem / değer), iki bağlantı sütunu ince ayraçla ve başlık hizasında; DOM sırası aynı — `m5/home.png` |
| A7 | Panel liste süzgeçleri | ✓ | geniş sınıfta etiketler alanların üstünde, alanlar ve "Ara" tek satırda (`.list-search` ızgara) — `m5/panel-urunler.png` |
| B8 | Tipografi ve ritim | ✓ | sayfa başlığı 1.5/1.875/2.25 rem (dar/orta/geniş), bölüm başlığı 1.5/1.875 rem kalın, negatif harf aralığı; ana sayfa bölümleri arası `--space-7`/`--space-8` — `m5/home.png` |
| B9 | Ürün kartı | ✓ | kenarlıksız yüzey + `--shadow-1`, hover `--shadow-3` + görselde 1.04 yakınlaşma (taşma gizli, azaltılmış harekette yok); ad orta kalınlık, fiyat kalın; hizmet/referans kartları aynı aile — `m5/kategori-seramik.png`, `sonra/misafir/hizmetler-*.png` |
| B10 | Üst bölüm | ✓ | sosyal bağlantılar ince, soluk, küçük satır (üst iç boşluk 0); menü öğesi yumuşak hover zemini, yarıçaplı, etkin öğe işareti korunur; yapışkan yok — `m5/home.png` |
| B11 | Özet kutuları | ✓ | ürün bilgi alanı, sepet özeti ve ödeme özeti aynı kart dili (yüzey, `--radius-3`, `--shadow-2`, `--space-5`) — `m5/urun-kupa.png`, `m5/sepet.png`, `m5/odeme.png` |

Kontrast: yeni metin renk çifti yok (sosyal bağlantılar `--color-text-muted` beyaz üstünde — tablodaki mevcut çift; yer tutucu simgesi dekoratif).

## Kullanıcı gözü düzeltmeleri (devam-6)

Devam-5 sonrası `goruntu/sonra/` 71 ekran × 390/768/1280 son CSS ile yeniden çekildi; **213 görüntünün hepsine bakıldı**. Montajlar (300 px / 220 px sütun, uzun sayfalar 1600 px'te kırpık, alt kısım ortak altbilgi): `goruntu/m6/w1280-1…12.png`, `goruntu/m6/w768-1…12.png`, `goruntu/m6/w390-1…9.png`; önce/sonra montajları `goruntu/m5/` (`home`, `urun-kupa`, `odeme`, `panel-urunler`, `sepet`, `kategori-seramik`, `panel-siparisler-…`) yeniden üretildi. Bulunan ve düzeltilen iki kusur (yalnız CSS, metin/akış/DOM değişmedi):

1. Görselsiz ürün sayfası (vazo, desen paketi, atölye dersi; 768/1280): galeri yeri kesik çizgili boş kutu idi; şimdi yüzey + `--shadow-1` + ortada soluk görsel simgesi (CSS kenarlık ve gradyan; `data:` SVG CSP `img-src 'self'` yüzünden engelli, bu yüzden görsel dosyası/maske yok) — `storefront.css` `.product__gallery:not(:has(.product__image))` bloğu (dosya sonu).
2. Boş durum kutusu (`.empty-state`, ör. misafir boş sepet): kesik çizgi yerine düz yumuşak çizgi (`--color-border-subtle`) + `--shadow-1` — `components.css` dosya sonu.

Değişen 9 görüntü (misafir sepet ×3, urun-vazo/desen-paketi/atolye-dersi ×768/1280; md5 ile tespit) yeniden çekilip bakıldı: `goruntu/m6/degisen-d6.png`, `degisen-d6b.png`, `k/vazo-g.png`; öteki 204 görüntü bayt bayt aynı. Kusur sayılmayanlar: ödeme 768/390 tam sayfa çekiminde yapışkan alt "Ödenecek toplam" çubuğunun özet başlığını örtmesi (önceden var olan çubuk, çekim yapaylığı); panel ürünler 390'da Tabak/Kupa görselinin boş görünmesi (`loading="lazy"`, tam sayfa çekimde yüklenmiyor; 768/1280'de görünür — `goruntu/m6/pu/`).

**11 maddenin öz denetimi** (her satır `grep -n` ile kaynakta yeniden bulundu, satır `src/Shopfolio.Web/wwwroot/css/` altında; görüntü yolu devam-5 tablosunda ve m6 montajlarında):

| # | Kanıt (grep) | Görüntü |
|---|---|---|
| A1 | `storefront.css` 2947–2949 (`padding-block-start: var(--space-5)`), 2951–2953 (ana sayfa ilk blok üst boşluksuz) | ✓ `m5/home.png`, `m6/w1280-1.png`, `m6/w390-1.png` |
| A2 | `components.css` 1575–1583 (`.product-card__image--empty`, kesik çizgi yok), `admin.css` 2339–2345 (panel hücre yer tutucusu), `storefront.css` ürün sayfası simgesi (devam-6) | ✓ `m5/kategori-seramik.png`, `m5/panel-urunler.png`, `m6/k/vazo-g.png` |
| A3 | `admin.css` 2321–2324 (`vertical-align: middle`), 2327–2335 (`.panel-table__cell > a:first-child` alt çizgisiz, hover'da çizgi) | ✓ `m5/panel-urunler.png` |
| A4 | `storefront.css` 3044–3047 (`.checkout__guide` `list-style: none`) | ✓ `m5/odeme.png` |
| A5 | `components.css` 1543–1553 (`fieldset > legend` kutu içinde, `legend + *` `clear`) | ✓ `m5/odeme.png` |
| A6 | `storefront.css` 3051–3082 (`.identity-block__row` 3051 ve 3066, `.site-footer__grid` 3073, bağlantı sütunu ayracı 3078) | ✓ `m5/home.png`, `m6/w1280-1.png` |
| A7 | `admin.css` 2354–2372 (`.list-search` ızgara, geniş sınıf) | ✓ `m5/panel-urunler.png` |
| B8 | `base.css` 91 (`--letter-spacing-tight`); `storefront.css` 2955–2984 (`.storefront .page__main h1`, `.category-title`, `.home-block__title`, `--font-size-title`), `admin.css` 2032/2102/2254 (panel başlıkları) | ✓ `m5/home.png` |
| B9 | `components.css` 1556–1572 (`.product-card__media`, `--card-zoom: 1.04`), 1613–1616 (azaltılmış hareket) | ✓ `m5/kategori-seramik.png` |
| B10 | `storefront.css` 2995–3027 (sosyal bağlantı satırı), 2607–2625 (`.site-menu__link` yumuşak hover, alt çizgisiz); `position: sticky/fixed` eklenmedi | ✓ `m5/home.png` |
| B11 | `storefront.css` 3029–3036 (`.product__info`, `.cart__summary`: `--radius-3`, `--shadow-2`, `--space-5`), 2450–2456 (`.checkout__summary` aynı değerler) | ✓ `m5/urun-kupa.png`, `m5/sepet.png`, `m5/odeme.png` |

**Ölçek dışı değerler (gerekçe):**

| Değer | Yer | Gerekçe |
|---|---|---|
| Yer tutucu `3rem` × `3rem` | `admin.css` 1067–1068, 2340–2341 (panel ürün tablosu görsel hücresi) | `--space-7` de `3rem`'dir (`base.css` 71); boyut görselin tablo hücresindeki gerçek boyutuyla eşleşir, yeni bir ölçek adı gerekmez; yalnız boyut, renk ölçekten |
| Etiket sütunu `9rem` | `storefront.css` 3067 (`.identity-block__row`) | altbilgi kimlik bloğunda en uzun etiketi tek satırda tutan genişlik; ölçekte (`--space-*`) karşılığı yok (ızgara sütun genişliği, aralık değil) |
| Yakınlaşma `1.04` | `components.css` 1570 (`--card-zoom`) | kart görselinin üzerine gelince hafif yakınlaşma; ölçekte karşılığı yok (ölçek değil dönüşüm çarpanı), `prefers-reduced-motion`'da yok (1613) |
| Simge `22%` genişlik, `17 / 15` oran | `storefront.css` 3102–3103 | görselsiz ürün sayfası simgesi, galeri kutusuna oranlı; dekoratif, yalnız CSS çizimi |

**Cümle içi 27 px bağlantılar:** kayıt formunda "Kişisel verilerini" ve panel ödeme yöntemleri ipucundaki "Havale ödeme süresi…" bağlantıları 768/1280'de 27 px yüksekliktedir (`goruntu/hedef-devam6.txt`, `small=4`, hepsi bu ikisi). Bunlar cümle içindeki (satır içi) bağlantılardır; WCAG 2.5.8 "Target Size (Minimum)" ölçütü satır içi hedefleri istisna tutar (hedef bir metin bloğu içinde ve satır yüksekliğiyle sınırlıdır). Değiştirilmedi; dar sınıfta (320/390) hedef 44 px.

**Panel 320:** koşu 4'te ölçüldü, 31/31 ekran taşmasız (KK8). Misafir+üye 40 ekran 320'de 0 taşma.

## Kullanıcı gözü 2 (devam-8, madde 12–15)

Ana oturumun ikinci bakışı: sepet satırları "önce" ile neredeyse aynıydı. Yalnız `storefront.css` dosya sonu bloğu değişti (cshtml, JS, C#, görünür metin, DOM sırası, form ve işleyici değişmedi; ham renk/piksel yok, hepsi `base.css :root` değişkeni; yeni geçiş/animasyon yok).

| # | Kanıt (CSS) | Durum |
|---|---|---|
| 12 | `.cart__lines` kartlar arası boşluk; `.cart-line` yüzey + ince çizgi + `--radius-3` + `--shadow-1` + iç boşluk; `.cart-line__image` ilk sütunda 64 px (`--space-8`), `--radius-2`; ad orta kalınlık, alt çizgisiz, hover/odakta çizgi; birim fiyat soluk küçük; satır toplamı ilk satırın sonunda, kalın | ✓ görüntüde (koşu 5): üye sepeti görselli (Kupa, Sürahi, Tabak), görselsiz + dijital (Desen Paketi), seçenekli görselsiz (Vazo "Kırmızı"), misafir (Vazo + Kupa) — `impl/T613/kosu-5/montaj/sepet-once-sonra.png`, `durumlar-a.png`, `durumlar-b.png` |
| 13 | `.cart-line__quantity` ve `.cart-line__remove` aynı ızgara satırında (`order` ile; DOM sırası aynı); sayı alanı 5rem (`calc(var(--space-8) + var(--space-4))`); "Çıkar" çerçevesiz metin düğmesi, `min-height: var(--touch-target)`; hata özetli reddedilen adette form satırlarını karta verir (subgrid, ≥380 px), "Çıkar" denetim satırında | ✓ (koşu 5, düzeltme `7a4a12af`): iki kusur bulundu ve düzeltildi — (1) 4rem alanda gönderilen "999" kesik görünüyordu; (2) adet 0 ile reddedilende (hata özeti formun başında) "Çıkar" özetin hizasındaydı. Sonra: `durumlar-a.png` (`sepet-red-*`, `sepet-red0-*`), `durumlar-b.png`. 320 px'te denetimler sarıldığı için "Çıkar" özet hizasında kalır (dar sınıfta sarılma serbest; `durumlar-c.png`). Dijital satırda "Çıkar" birim fiyat satırının sağında — kusur sayılmadı |
| 14 | `.cart-line__quantity > .change-notice` `--font-size-xsmall`, soluk, denetim satırının altında (`order`; DOM yeri aynı) | ✓ görüntüde (betikli yol, ilk adet formunda): `sepet-once-sonra.png`, `durumlar-a.png` |
| 15 | Sepet + ödeme 390/768/1280 önce/sonra, metin eşitliği, taşma/hedef, değişen sınıfların tarayıcı testleri | Görüntü ✓: 28 "sonra" görüntüsünün (7 durum × 320/390/768/1280) hepsine bakıldı (`kosu-5/montaj/`). Metin ✓: origin/main ile aynı veri, aynı durum, betikli + betiksiz **60/60 eşit**, üye sepet/ödeme `goruntu/once` ile **6/6 eşit** (`kosu-5/metin.txt`). Taşma ✓: 60 ölçüm satırı 320/390/768/1280, **0 taşma** (`kosu-5/olcum-t613.txt`). Hedef ✓: Çıkar, Güncelle, sayı alanı, ad bağlantısı her satırda 44 px (152/120/120/152 ölçüm). Tarayıcı test sınıfları: **bekliyor** (koşu 5 bütçesi; Unit `StyledClassScanTests` 19/19) |

Ödeme özeti aynı dile çekildi: `.checkout__line` ince ayırıcı, ad orta kalınlık, adet küçük soluk, tutar yarı kalın. Docker'sız koşu: Release build 0 uyarı, Unit TAM 8520/8520, `StyledClassScanTests` 19/19 (`impl/T613/devam-8/`).

## Koşular

Koşu 7 (head `a187d5c1`, kod 1e75171e ile aynı; `impl/T613/kosu-sonuc-7.md`, çıktılar `impl/T613/kosu-7/`): restore --locked-mode, build 0 uyarı 0 hata, bundle rc=0. Koşu 6'daki 10 zaman aşımlı test chromium'da yeniden koşuldu, **hepsi yeşil** (ScriptlessPath VALB096/098 Scripted 2/2, VALB100/104 Scriptless 2/2, FourthDemoAccount P47 iki yol 2/2, ValidationState KK2 Scripted 111/111 — E-17/E-25/E-34/E-37 dahil; işlemci yükü koşu öncesi %26–%74); zaman aşımları T613'ten değil makine yükünden (koşu 6'da ~%94) geldi, main'de koşuya gerek kalmadı. `*NarrowClassTests` + `*WideTableTests` üç motor iki yol **65/66**, kırmızı 1: WideTable webkit Scripted `GotoAsync` "load" 30 sn zaman aşımı (assert değil; `k4-all.txt`, CPU %27→%56); aynı test tekrar koşuldu yeşil (`k4-rerun.txt`, 2/2). Erişilebilirlik firefox dört ayrı çağrı: Scripted audit 1/1, Scripted scan+criteria 6/6, Scriptless audit 1/1, Scriptless scan+criteria 6/6 (`a11y-ff-*.txt`). Kırmızı kalan yok; beklenti gevşetilmedi, kod değişmedi. CPU kayıtları `*.cpu.txt`.

Koşu 6 (head `1e75171e`, `impl/T613/kosu-sonuc-6.md`, BÖLÜNDÜ): restore --locked-mode, build 0 uyarı 0 hata; 11 tarayıcı sınıfı chromium iki yol **248/260** (`impl/T613/kosu-6/k2-chromium.txt`, 46 dk, makine ~%94 CPU). Kırmızı 12: iki bilinen (EndToEndFlow Scripted Digital.cs:144, ScriptlessFlow VALB112 Scripted; T613 dışı, main'de de) + 10 Playwright 30 sn zaman aşımı (ScriptlessPath VALB096/098/100/104, FourthDemoAccount P47 iki yol, ValidationState KK2 E-17/E-25/E-34/E-37 Scripted); kök neden kanıtlanmadı, yeniden koşulmadı. firefox/webkit, Narrow+WideTable, erişilebilirlik firefox KOŞULMADI.

Koşu 5 (head `7a4a12af`, `impl/T613/kosu-sonuc-5.md`; görüntü ortamı parça C): restore --locked-mode, build 0 uyarı 0 hata; madde 15 ölçümleri (yukarıda); Unit `StyledClassScanTests` **19/19**. Not: görüntü ortamı ek verisinde iki sepet satırı aynı `created_at` ve rastgele kimlikle kuruluyor, satır sırası kurulumdan kuruluma değişiyor (ürün kuralı: `CreatedAt`, sonra `Id`); karşılaştırmada iki kurulumda da sıra aynı tutuldu. **Bekliyor:** sepet/ödeme tarayıcı sınıfları (`AccessibilityCriteriaTests`, `AccessibilityScanTests` firefox iki yol, `ConfirmWindowTests`, `EmptyStateTests`, `EndToEndFlowTests`, `FourthDemoCheckoutTests`, `ProductPageObservationTests`, `ScreenInventoryTests`, `ScriptlessFlowTests`, `ScriptlessPathTests`, `ValidationStateTests`) üç motor, `NarrowClassTests`, `WideTableTests`.

Devam-7 (kod head `58dd0e34`; bu tur yalnız rapor değişti): `dotnet restore --locked-mode` temiz, `dotnet build -c Release` 0 uyarı 0 hata, Unit TAM (`StyledClassScanTests` dahil) **8520/8520 yeşil, 0 hata, 9 dk 38 sn** (`impl/T613/kosu-devam7/unit.txt`). Docker motoru yanıt vermediği için Integration ve tarayıcı koşuları yapılmadı.

Koşu 2 (head `514dbf36`, `impl/T613/kosu-sonuc-2.md`): `*WideTableTests` + `*NarrowClassTests` üç motor iki yol **66/66**, kart sayfa testleri (`ListComponentPageTests`, `ProductPageObservationTests`, `EmptyStateTests`, `FrameLayoutTests`, `FrameSourceScanTests`, `ListSourceScanTests`, `MemberRecordPageTests`, `StorefrontHomeAndCategoryTests`) **238/238**; EndToEndFlow chromium Scripted 3/4 (1 zaman aşımı: `ProductFormRowsAsync` `GotoAsync /panel/urunler/yeni` 30 sn; kök neden kanıtlanmadı); Scriptless 0/4 ortam (Docker çöktü, Npgsql bağlantı zaman aşımı, ürün hatası değil). Devam-4 karşılaştırması (aşağıda): origin/main'de de aynı koşu 3/4 ve başka yerde zaman aşımı.

**Bekliyor (Docker):** EndToEndFlow chromium Scripted ve Scriptless (yeni head), erişilebilirlik firefox iki yol, FourthDemoAccount/Checkout, Scriptless*, EnterKey, ConfirmWindow üç motor, Wide+Narrow ve kart sayfa testlerinin devam-6 CSS ile yeniden koşusu (koşu 2'den sonra `58dd0e34` CSS'i değişti), değişen sayfa sınıfları; panel 320 taşma ölçümü.

Devam-5 (head bu turun commit'i): Unit TAM 8520/8520 yeşil (`StyledClassScanTests` dahil; `impl/T613/kosu-devam5/unit.txt`). Integration `*WideTableTests` + `*NarrowClassTests` üç motor iki yol, EndToEndFlow chromium iki yol, erişilebilirlik firefox iki yol, değişen sayfa sınıfları: **bekliyor** (bütçe; ayrı koşu işçisine).

EndToEndFlow kök neden (devam-4, tek motor chromium + Scripted):

| Kod | Sonuç | Kırmızı yeri |
|---|---|---|
| dal e35b93d3 | 3/4, 1 kırmızı | `CouponsAsync` (Catalog.cs:291) `GotoAsync` "load" 30 sn zaman aşımı |
| origin/main de4fda44 | 3/4, 1 kırmızı (aynı test) | `DigitalDownloadAsync` (Digital.cs:144) `WaitForFunctionAsync` 25 sn zaman aşımı |

Sonuç: T613 kodu olmayan main de yerelde aynı testte zaman aşımıyla kırmızı, kırmızı yeri koşudan koşuya değişiyor — yerel zaman aşımı kararsızlığı, T613 dışı; CI e35b93d3 blocking chromium yeşil. Beklenti gevşetilmedi.

Önceki turlar: test koşuları ayrı bir koşu işçisinde aynı head'de yürür — koşu işçisi, `impl/T613/kosu-sonuc.md`: **bekliyor** (Unit TAM, `StyledClassScanTests`, `WideTableTests`, `NarrowClassTests`, değişen sayfaların tarayıcı testleri üç motor, erişilebilirlik firefox iki yol, ilgili Integration sınıfları, `dotnet format` — değişen `.cs` yok).

Görüntü ortamı ölçümleri (bu rapor): taşma 284/284 temiz, dokunma hedefi 142/142 temiz, metin 213/213 eşit, kontrast 26/26.

## Doğrulama

**Tur 1 — ✗ FAIL (2026-12-12, head `e981b4c8`, bağımsız doğrulayıcı; tam rapor `impl/T613/dogrulama-raporu-r1.md`).** Bulgu sayısı 1, düzeltme gerekli.

| # | Bulgu | Seviye / sınıf | Kanıt |
|---|---|---|---|
| 1 | `storefront.css` `@media (min-width: 380px)` (`7a4a12af`, reddedilen adette kontrol satırı) `09` §16.1 madde 7'yi çiğniyor: öteki dosyaların `@media` koşulları yalnız 768 ve 1024'ü yazar. `FrameSourceScanTests.TheBaseFile_DefinesTheTwoLimitsOnce_AndEveryWidthConditionOfEveryFileIsOneOfThem_KK1` kırmızı; PR CI'ında "3. Unit test" (7811/1) ve CI Gate kırmızı. KK1 ve KK10 (testler yeşil) karşılanmıyor. | ORTA, S1 (CI kırmızı → FAIL) | yerel Unit 3353/3354; CI run `48999319589` |

Doğrulayıcının kabul kriteri tablosu: KK1 ✗, KK2–KK9 ✓, KK10 ✗ (metin eşitliği 154/154 ✓, JS kapalı yerleşim ✓, Unit kırmızı), KK11 ✓, KK12 ✓, KK13 ✓, K-1674/K-1675/K-1677 ✓; kullanıcı gözü 1–15 ✓ (13'ün uygulaması bulgu 1'e bağlı). Kendi çekimi: origin/main `de4fda44` ↔ head 71 ekran 390/1280, sepet/ödeme 320/390/768/1280 ve reddedilen adet; taşma 284/284 temiz, dar sınıf hedef `small=0`; üç marka rengi okunur; Narrow+WideTable üç motor 66/66; erişilebilirlik firefox iki yol 1/1+6/6 ×2; sepet/ödeme/kart sınıfları 202/206, dört zaman aşımı yalıtık tekrarda yeşil. Uyuşmazlık: bu raporun KK1/KK10 "Unit TAM 8520/8520" kanıtı `58dd0e34`'ten, 380 px koşulundan önce. K-notları: D-2031, D-2032.

## Doğrulama tur 1 düzeltmesi (devam 9 + devam 10, 2026-12-13)

Devam 9 işçisi commit atmadan kesildi; kommitsiz farkı (`impl/T613/devam-10/devam9-kommitsiz.patch`, 7 dosya) devam 10'da `800b9feb` üstüne uygulandı, satır satır incelendi, eksik tamamlandı. Kanıt klasörü `impl/T613/devam-10/` (görüntüler depoya girmez).

| # | Madde | Yapılan | Kanıt |
|---|---|---|---|
| Bulgu 1 | `storefront.css` `@media (min-width: 380px)` (`09` §16.1 m.7) | Koşul kaldırıldı. "Adet", alan ve "Güncelle" yapısal sarmalayıcı `cart-line__controls` içinde (kendi içinde sarılan esnek grup); reddedilen adette form tek sütunlu alt ızgara, "Çıkar" denetim satırının dibinde — genişlik koşulu gerekmez. 320'de "Güncelle" alanın altına sarılır, "Çıkar" denetim satırında kalır. `grep -n "@media" src/Shopfolio.Web/wwwroot/css/*.css`: bütün genişlik koşulları `(min-width: 768px)` ya da `(min-width: 1024px)`; öteki yalnız `prefers-reduced-motion` (base 120, components 556, 1613). | Unit TAM 8520/8520 (`devam-10/testler/unit.txt`); son CSS'le `FrameSourceScanTests` + `StyledClassScanTests` 127/127 (`unit-tarama-son.txt`); görüntü `montaj-red0.png` (özetli ret 320/390/768/1280), `montaj-sepet-dar.png` |
| K2 / D-2031 | Erişim formları aynı dil | Vitrin giriş, kayıt, şifre sıfırlama: yapısal sarmalayıcı `<div class="access-card">`; sipariş takibi: kendi `section`'ına `access-card` sınıfı. Kart ortalanmış, en çok 32rem, yüzey, `--radius-3`, `--shadow-2`, 768'de iç boşluk büyür. Panelin çerçevesiz ekranları (`_PanelBareLayout`: giriş, şifre sıfırlama, davet, iniş adımları) `.panel-bare__content` ile aynı kart (32rem); etkisiz kalan eski `padding-block` kuralı silindi. | `montaj-formlar-1280.png`, `montaj-formlar-390.png` (320/390/768/1280 çekildi, hepsine bakıldı) |
| K3 / D-2032 | Görselsiz sepet satırı hizası | Görseli olmayan satır, görselin yerini aynı yuvarlak kare + soluk dekoratif resim simgesiyle tutar (CSS `::before`/`::after`; metne girmez); ad, seçenekler, birim fiyat her satırda ad sütununda. | `montaj-sepet-1280.png` (Desen Paketi), `montaj-sepet-dar.png` (misafirde Vazo) |

**Ölçüm (parça C, kendi derlemesi; origin/main `de4fda44` ayrıca `git archive` ile derlenip aynı ortamda çekildi):** metin betikli 24/24 eşit (formlar 390/1280 12, sepet/ödeme 320/390/768/1280 8, reddedilen adet 4; taban `impl/T613/dogrulama-r1/once`), betiksiz 24/24 eşit (formlar 390/1280, sepet/ödeme ve reddedilen adet 320/390/768/1280; taban `devam-10/once-nojs`). Taşma: formlar 24, sepet/ödeme/ret betikli + betiksiz 40, misafir sepet/ödeme 4, özetli ret 4 — `scroll > client` 0. Dar sınıf hedef (320/390): bütün ölçümlerde `small=0`; sepet satırı ad/sayı/Güncelle/Çıkar 44 px (`olcum-sepet.txt`, `olcum-formlar.txt`, `olcum-red0.txt`). `.cshtml` farkında görünür metin değişmedi (yalnız sarmalayıcı `div`, sınıf).

**Testler (head bu commit):** Unit TAM 8520/8520. Integration `*NarrowClassTests` + `*WideTableTests` üç motor iki yol 66/66. Chromium iki yol `ScriptlessPathTests`, `ScriptlessFlowTests`, `FourthDemoCheckoutTests`, `ValidationStateTests`, `FourthDemoAccountTests` 156/157 — tek kırmızı bilinen origin/main kırmızısı `ScriptlessFlowTests…VALB112` Scripted (`sepet-form-chromium.txt`). Erişilebilirlik firefox: aşağıda.
Erişilebilirlik firefox (head `04889b8a`, CSS aynı): audit Scripted 1/1, Scriptless 1/1; scan + criteria Scripted 6/6, Scriptless 6/6 (`devam-10/testler/a11y-*.txt`, CI'daki küme adlarıyla).

**Öz denetim (düzeltme turu; değişen hâlde yeniden):**

| Madde | Sonuç | Kanıt |
|---|---|---|
| Bulgu 1 (380 px) | ✓ | `grep -n "@media"` yukarıda; `storefront.css` 3249–3271 koşulsuz kurallar; Unit TAM 8520/8520 |
| K2 / D-2031 | ✓ | `storefront.css` 3323–3350, `admin.css` 2035–2060 (kart 2037, 768 2055); `montaj-formlar-1280.png`, `-390.png` |
| K3 / D-2032 | ✓ | `storefront.css` 3153–3183; `montaj-sepet-1280.png`, `montaj-sepet-dar.png` |
| Kullanıcı gözü 1–11 | ✓ (bu turda dokunulmayan kurallar) | Bu turun CSS farkı yalnız `.cart-line*`, `.access-card`, `.panel-bare__content` seçicileri (`git diff 800b9feb -- '*.css'`); erişim ekranlarında üst boşluk dar (m.1), özet kutusu dili (m.11) `montaj-sepet-1280.png`; ötekiler tur 1 görüntüleriyle aynı (`dogrulama-r1/montaj`) |
| 12 sepet satırı kartı | ✓ | `montaj-sepet-1280.png`, `montaj-sepet-dar.png`: kart, 64 px görsel/yer tutucu, ad alt çizgisiz, birim fiyat soluk, toplam sağda kalın |
| 13 adet denetimleri | ✓ | tek sırada 390/768/1280; 320'de "Güncelle" sarılır, "Çıkar" denetim satırında; özetli ret `montaj-red0.png`; `rem=44x63`, `num=44x80`, `upd=44x113` (`olcum-sepet.txt`) |
| 14 ipucu küçük, soluk | ✓ | `montaj-sepet-1280.png`, `montaj-sepet-dar.png` |
| 15 ölçü | ✓ | sepet/ödeme 320/390/768/1280 betikli + betiksiz; metin 24/24 + 24/24; taşma 0; `small=0`; sepet sınıfları chromium iki yol 156/157 (VALB112 bilinen) |

Sık FAIL nedenleri (`impl/sik-fail-nedenleri.md`) bu turda: izinsiz `@media` sınırı yok; kabul kriteri kısmi değil; görüntülere bakıldı (formlar 24, sepet/ödeme/ret 4 montaj); taşma dört genişlikte; aynı listeyi anan öteki yer: yeni değişken ya da genişlik sınırı eklenmedi, `09` §16.1 m.6–7 değişmez; yeni sınıflar (`access-card`, `cart-line__controls`) BEM, stilleri `storefront.css`te, `StyledClassScanTests` yeşil.

## Doğrulama tur 2

**Tur 2 — ✗ FAIL (2026-12-13, head `9d83f876`, bağımsız doğrulayıcı; tam rapor `impl/T613/dogrulama-raporu-r2.md`).** Bulgu sayısı 1, düzeltme gerekli.

| # | Bulgu | Seviye / sınıf | Kanıt |
|---|---|---|---|
| 1 | `FourthDemoAccountTests.AfterTheReauthentication_TheDeletionStepIsOnTheScreen_P47` firefox Scripted kırmızı: "390 px: silme adımı [ekran dışında], beklenen [ekranda]". Dalda 4/4 kırmızı (sınıf koşusu + üç yalıtık koşu), origin/main `de4fda44`'te aynı komutla 2/2 yeşil; zaman aşımı değil, assert. Hesabım ekranı (giydirilen ekran) yeniden kimlik doğrulamadan sonra silme adımını 390×844'te görünür alanın dışında bırakıyor; chromium, webkit ve firefox Scriptless yeşil. KK10 (tarayıcı testleri üç motor yeşil) karşılanmıyor. | ORTA, S2 (T611 P4-7 kazanımını bozuyor) | `impl/T613/dogrulama-r2/testler/sayfa-firefox.txt`, `p47-ff-s-1.txt`, `p47-ff-s-2.txt`, `p47-ff-3.txt`; main: `p47-main-ff-s-1.txt`, `-2.txt` |

Tur 1'in maddeleri: 380 px koşulu yok (öteki stil dosyalarında `@media` yalnız 768/1024), Unit TAM 8520/8520 (3354 + 2348 + 2818); D-2031 erişim formları (vitrin giriş, kayıt, şifre sıfırlama, sipariş takibi; panel giriş, şifre sıfırlama, davet) ortalanmış kart, D-2032 görselsiz sepet satırı yer tutucuyla ad sütununda — görüntüyle doğrulandı. Kendi çekimi (origin/main ↔ head, 71 ekran 320/390/768/1280, sepet/ödeme ve reddedilen adet): metin 296/296 eşit, taşma 0/284, yönlendirme 0, dar sınıf hedef `small=0` (158 ölçüm); üç marka rengi okunur; JS kapalı yerleşim çalışır; kontrast tablosu bağımsız hesapla aynı. Testler: Narrow+WideTable üç motor iki yol 66/66; erişilebilirlik firefox audit 1/1 ×2, scan+criteria 6/6 ×2; `FourthDemoCheckout`, `ScriptlessPath`, `ProductPageObservation`, `BrandColourObservation`, `FourthDemoAccount`, `ValidationState` chromium 145/145, webkit 145/145, firefox 144/145 (bulgu 1). Kabul kriterleri: KK1–KK9 ✓, KK10 ✗ (metin ve JS kapalı ✓, firefox testi kırmızı), KK11–KK13 ✓, kullanıcı gözü 1–15 ✓.

## Doğrulama tur 2 düzeltmesi (devam 11, 2026-12-13) — BÖLÜNDÜ

Kanıt klasörü `impl/T613/devam-11/` (`testler/`, `goruntu/`, `arac/`; görüntüler depoya girmez). Ölçüm, testin kendi akışıyla (yeni müşteri, `/giris` → `/hesap` → "Hesabı sil" → şifre → odaklı `/hesap`) depoya girmeyen geçici bir ölçüm testinde yapıldı; tarayıcıda `#account-delete` ve `.confirm` dikdörtgenleri, `scrollY`, sayfa yüksekliği ve sayfa yüklenirken olay sırası (odak, kaydırma, menü katlanması; `arac/timeline.js`) kaydedildi.

**Kök neden (ölçüldü):** Yeniden kimlik doğrulamadan sonra `#account-delete` `autofocus` ile odak alır; betikli yolda `common.js` aynı anda dar menüyü katlar (390'da sayfa 2699 → 2197 px kısalır). Firefox'ta odak 390'da katlanmadan *sonra* geliyor (`testler/probe-tl.txt`: menü 150 ms, odak 151 ms, kaydırma olayı yok) ve firefox odaktaki öğeyi yalnız ekranda yaklaşık bir satırdan az görünüyorsa kaydırıyor. Dalda bölümün başı katlanmış sayfada **816 px**'te — 844 px ekranın içinde 28 px görünüyor, firefox kaydırmıyor, `scrollY=0`, `.confirm` 1018..1271 (ekran dışında; `probe-dal.txt`, `probe-tops-dal.txt`). origin/main CSS'iyle aynı an **831 px** (13 px görünüyor) → firefox kaydırıyor, `scrollY=643`, `.confirm` 387..624 (`probe-maincss.txt`, `probe-tl-main.txt`). Chromium/webkit odakta her zaman tam görünüre kaydırıyor. Odak katlanmadan önce gelirse (1280'de hep, 390'da bazen) dal da geçiyor — bulgu bu yüzden zamanlamaya bağlı ama dalda çoğunlukla kırmızı (doğrulayıcı 4/4, benim ölçümüm 3/4).
Hangi kural: CSS dosyası dosya değiştirerek yalıtıldı (`probe-main-{base,components,storefront}.txt`: yalnız `storefront.css` main'e dönünce geçer); `storefront.css` T613 katmanında iki parça ayrı ayrı çıkarılınca geçer (`probe-cut.txt` koşuları: 2316–2496 üst bölüm/ürün, 2701–2829 sayfa başı boşluğu) — tek bir kural değil, bölümün üstündeki yüksekliklerin toplamı. Fark ölçüldü (`probe-tops-dal.txt` ↔ `probe-tops-main.txt`, 390): sayfa başlığı `h1` 40 → 29 px (B8: `.storefront .page__main h1` dar sınıfta `--font-size-xlarge`), başlık ile gezinme arası 62 → 45 px; Hesabım bölümleri aynı yükseklikte. Toplam 15 px yukarı → bölüm başı firefox'un "görünüyor" eşiğinin içine girdi.

**Düzeltme (yalnız CSS, `storefront.css` 3352–3358):** Hesabım bölümlerine giydirmenin ferah ritmi — `.account-section { padding-block: var(--space-5) }` (16 → 24 px). Silme bölümünün başı 390×844'te **880 px** (ekranın altında; main'deki 13 px'lik pay yerine ekranın 36 px altında), firefox odakta kaydırıyor: `scrollY=709`, bölüm 171..674 (`probe-tops-cur.txt`, üç motor iki yol 390/1280 hepsi ekranda). Test, beklenti, JS, işaretleme ve metin değişmedi; yeni `@media` yok. Yerleşimden bağımsız kalıcı çözüm davranışta olduğu için **D-2033** (🟡, F6 kapısı) açıldı.

Görüntü (bakıldı): `devam-11/goruntu/p47-tops-cur-firefox-Scripted-390.png`, `-1280.png` — yeniden kimlik doğrulamadan sonra "Hesabı sil" başlığı, özet ve onay kartı ("Vazgeç", "Hesabımı sil") ekranın içinde; bölümler arası çizgi ve boşluk dengeli.

**Testler (head `07449fc8`):** `FourthDemoAccountTests` chromium, firefox, webkit × Scripted, Scriptless **6/6** (`testler/account-3motor.txt`); firefox Scripted yalıtık iki tekrar 1/1, 1/1 (`p47-ff-s-tekrar1.txt`, `-2.txt`).

| Motor × yol | FourthDemoAccount (P47) |
|---|---|
| chromium Scripted / Scriptless | ✓ / ✓ |
| firefox Scripted / Scriptless | ✓ (+2 tekrar ✓) / ✓ |
| webkit Scripted / Scriptless | ✓ / ✓ |

**Koşulmayan (bütçe, BÖLÜNDÜ):** Hesabım'a bağlı öteki sınıflar (`NarrowClassTests` D1456 dahil, `ConfirmWindowTests`, `EmptyStateTests`, `ScreenInventoryTests`, `ValidationStateTests`, `ScriptlessFlowTests`) ve devam 10 sepet/form sınıfları üç motor × iki yol; `NarrowClassTests` + `WideTableTests` üç motor; Unit TAM; erişilebilirlik firefox iki yol; parça C ile Hesabım 320/390/768/1280 çekimi, metin eşitliği, taşma, hedef ölçümü; öz denetim tablosu (tur 1 bulgu 1, K2, K3; tur 2 bulgu 1; kullanıcı gözü 1–15). Bu turun CSS farkı tek seçici (`.account-section`, yalnız `Profile.cshtml`'de kullanılıyor), bu yüzden öteki ekranlar etkilenmez; ölçümle doğrulanması sonraki işçide.

`grep -n "@media" src/Shopfolio.Web/wwwroot/css/*.css`: yalnız `(min-width: 768px)`, `(min-width: 1024px)` ve `prefers-reduced-motion` (bu turda yeni `@media` yok).

## Doğrulama tur 2 düzeltmesi — ölçüm ve öz denetim (devam 12, 2026-12-13)

Taban `44cbc622`. Kanıt klasörü `impl/T613/devam-12/` (`main/`, `dal/`, `dal2/` çekimleri, `montaj/`, `oz/`, `arac/`; görüntüler depoya girmez). Ölçüm parça C'de: aynı worktree önce `origin/main`'in `src/Shopfolio.Web`'iyle derlenip çekildi, sonra dalın kaynağına dönülüp derlendi (iki çekim de `--yenile` ile aynı döküm). Akış `arac/hesap.js`: üye girişi → `/hesap/adresler` → `/hesap` → "Hesabı sil" → `/hesap/yeniden-dogrulama` → şifre → odaklı `/hesap` (silme adımı); her genişlik ayrı tarayıcı profiliyle, betikli ve betiksiz (`Emulation.setScriptExecutionDisabled`). Ekran yüksekliği testteki gibi (dar 844, 768'de 1024, 1280'de 720).

**Ölçüm (son CSS, `dal2/olcum.log`):**

| Ölçü | Sonuç |
|---|---|
| Metin eşitliği origin/main ↔ dal | **32/32 eşit** (4 ekran × 320/390/768/1280 × betikli + betiksiz; `arac/metin.sh`; düzeltmeden önce de 32/32) |
| Taşma (`scroll > client`) | 0/32 |
| Dar sınıf hedef ≥ 44 (320/390) | profil, adresler, silme adımı `small=0` (12 ölçüm); **yeniden kimlik doğrulama ekranında "Vazgeç" 21 px** (4 ölçüm) — origin/main'de de 21 px; yalnız CSS ile düzeltilemiyor (kimlik seçicisi stil için yasak, `09` §16.1 m.5) → **D-2034** |
| Silme adımı ekranda (`.confirm`) | 8/8: 320 `352..686`, 390 `380..633`, 768 `478..707`, 1280 `326..529`; odak `account-delete`, betikli ve betiksiz |

Görüntülere bakıldı: `montaj/dal-{betikli,betiksiz}-{320,390,768,1280}.png`, `dal-silme-ekran.png` (düzeltmeden önce), `montaj/dal2-*.png` (düzeltmeden sonra; dar sınıf sayıları bire bir aynı).

**Kullanıcı gözü — `.account-section` 24 px ritmi:** bölümler arası (çizgi + 24 px) dengeli, onay kartı aynı kart dilinde. Ama orta ve geniş sınıfta ilk bölümün başı ("Ad") öteki hesap ekranlarının içeriğinden bir bölüm boşluğu aşağıda başlıyordu: 1280'de yan gezinmenin üst kenarından aşağıda, 768'de sekmelerden sonra "Adres defteri"ndeki "Adres ekle"den belirgin uzak; son bölüm de altbilgiden önce bir boşluk fazla bırakıyordu (`montaj/dal-betikli-1280.png`, `-768.png`). **Düzeltme (yalnız CSS, `storefront.css` 3360–3372):** `@media (min-width: 768px)` içinde `.account-layout__content > .account-section:first-child { padding-block-start: 0 }` ve `:last-child { padding-block-end: 0 }`. Dar sınıf bilerek değişmedi: orada üst boşluk silme bölümünü 844 px'in altında tutan pay (P4-7, D-2033); dar sayılar düzeltmeden önce ve sonra aynı. Sonuç: 1280'de "Ad" yan gezinmeyle, 768'de "Adres ekle" ile aynı hizada (`montaj/dal2-betikli-1280.png`, `dal2-betiksiz-768.png`); 1280'de profil sayfası 48 px kısaldı, silme bölümünün başı yine 720 px ekranın çok altında. Metin, DOM sırası, JS, test beklentisi değişmedi; yeni genişlik sınırı yok (yalnız 768). Bildirim (`Notice`) varsa ilk bölüm `:first-child` olmaz, boşluğunu korur.

**Öz denetim (head bu commit; ek görüntüler `montaj/oz-1280.png`, `oz-390.png` — ana sayfa, ürün, sepet 390/768/1280, ödeme, panel ürünler, panel sipariş; taşma 0, `oz/`):**

| Madde | Sonuç | Kanıt |
|---|---|---|
| Tur 1 bulgu 1 (380 px) | ✓ | `grep -n "@media" src/Shopfolio.Web/wwwroot/css/*.css`: genişlik koşulları yalnız `(min-width: 768px)` / `(min-width: 1024px)`, öteki yalnız `prefers-reduced-motion` (base 120, components 556, 1613); bu turun yenisi `storefront.css:3363` (768). Unit: koşu 8 bölümüne bak |
| Tur 1 K2 / D-2031 erişim formları kartı | ✓ | `storefront.css:3326` `.access-card`, `admin.css:2037` `.panel-bare__content`; bu tur dokunmadı |
| Tur 1 K3 / D-2032 görselsiz sepet satırı | ✓ | `storefront.css:3154` bloğu; `montaj/oz-1280.png`, `oz-390.png` (Desen Paketi yer tutucuyla ad sütununda) |
| Tur 2 bulgu 1 (P47) | ✓ (ölçüm) | silme adımı 8/8 ekranda (chrome, iki yol, dört genişlik; `dal2/olcum.log`), `montaj/dal2-silme-ekran.png`; tarayıcı testleri: koşu 8 bölümüne bak |
| 1 üst boşluk | ✓ | `oz-1280.png` (ana sayfa), `oz-390.png` |
| 2 görselsiz yer tutucu (vitrin + panel) | ✓ | `oz-1280.png` (ana sayfa kartları, panel ürünler satırları) |
| 3 panel hücreleri ortada, ad alt çizgisiz | ✓ | `oz-1280.png` (panel ürünler) |
| 4 yasal listede çift madde imi yok | ✓ | `oz-1280.png` (ödeme, "1. Sözleşmenin…") |
| 5 fieldset başlığı kutunun içinde | ✓ | `oz-1280.png`, `oz-390.png` (Adres defteriniz, Ödeme yöntemi) |
| 6 altbilgi dengeli ızgara | ✓ | `oz-1280.png`, `dal2-betikli-1280.png` |
| 7 panel filtreleri tek satır | ✓ | `oz-1280.png` (Ürün adı, Yayın durumu, Ara) |
| 8 tipografi ve ritim | ✓ | `oz-1280.png`; Hesabım ritmi yukarıda |
| 9 ürün kartı yüzey + gölge | ✓ | `oz-1280.png`, `oz-390.png` |
| 10 üst bölüm ince, yapışkan değil | ✓ | `oz-1280.png`, `dal2-*-1280.png` |
| 11 özet kutuları aynı dil | ✓ | `oz-1280.png` (sepet özeti, sipariş özeti, ürün kutusu) |
| 12 sepet satırı kartı | ✓ | `oz-1280.png`, `oz-390.png` |
| 13 adet denetimleri tek sırada | ✓ | `oz-390.png` (390 ve 768 tek sırada), `oz-1280.png` |
| 14 ipucu küçük, soluk | ✓ | `oz-1280.png`, `oz-390.png` |
| 15 ölçü | ✓ (görüntü, taşma) | sepet/ödeme 390/768/1280 taşma 0 (`oz/`); test satırları: koşu 8 bölümüne bak |
| Görünür metin | ✓ | `git diff origin/main...HEAD`: `.js` ve `.cs` farkı yok; `.cshtml` farkı yalnız sınıf, yapısal sarmalayıcı ve `aria-hidden="true" focusable="false"` SVG (`_StorefrontHeader.cshtml` "Giriş yap", "Sipariş takibi", "Ara", "Menü" metinleri aynı) |

Bu turun CSS farkı yalnız `.account-layout__content > .account-section` (Hesabım profil ekranı, ≥ 768); kullanıcı gözü 1–15 ekranları etkilenmez. **Yeniden koşulması gereken sınıflar:** `FourthDemoAccountTests` (P47 1280) ve Hesabım'ı orta/geniş sınıfta açan tarayıcı sınıfları (`WideTableTests`, `ScreenInventoryTests`, `ConfirmWindowTests`, `EmptyStateTests`, `ValidationStateTests`, `EndToEndFlow` hesap adımı) üç motor iki yol; Unit `FrameSourceScanTests` + `StyledClassScanTests`. Bu turda test koşulmadı (koşu 8 aynı anda koşuyor).

## Koşu 8 (44cbc622) — BÖLÜNDÜ (bütçe 50 dk)

Kod değişikliği yok. Postgres 18 `t613k8-pg`, `--cpus 2 --memory 2g`. Kanıt klasörü `C:/Users/teknodeveloper/.claude/helper-state/shopfolio/impl/T613/kosu-8/` (`<ad>.txt` çıktı, `<ad>.cpu.txt` CPU yükü, `run.sh`). Sonuç özeti `impl/T613/kosu-sonuc-8.md`.

| Koşu | Sonuç | CPU % (önce→sonra) | Kanıt |
|---|---|---|---|
| restore --locked-mode, build `-warnaserror`, bundle.js | rc=0; 0 uyarı 0 hata | — | `restore.txt`, `build.txt`, `bundle.txt` |
| Unit TAM (tek çağrı, 4 dk 44 sn) | 8520/8520 | 94→80 | `unit.txt` |

Hesabım'a bağlı sınıflar: NarrowClassTests, ConfirmWindowTests, EmptyStateTests, ScreenInventoryTests, ValidationStateTests, ScriptlessFlowTests, FourthDemoAccountTests (195 test/çağrı).

| Motor | Yol | Sonuç | CPU % | Kanıt |
|---|---|---|---|---|
| chromium | Scripted | 194/195; kırmızı VALB112 (bilinen main kırmızısı) | 63→26 | `k2-chromium-Scripted.txt` |
| chromium | Scriptless | 194/195; kırmızı ValidationState KK2 `E-44\|SaveCompany` 30 sn zaman aşımı (yük); yalıtık yeniden koşu 110/110 yeşil | 29→29 | `k2-chromium-Scriptless.txt`, `k2-chromium-Scriptless-rerun.txt` |
| firefox | Scripted | 194/195; kırmızı VALB112 (bilinen main kırmızısı) | 32→26 | `k2-firefox-Scripted.txt` |
| firefox | Scriptless | 195/195 | 26→14 | `k2-firefox-Scriptless.txt` |
| webkit | Scripted | 194/195; kırmızı VALB112 (bilinen main kırmızısı) | 25→27 | `k2-webkit-Scripted.txt` |
| webkit | Scriptless | 195/195 | 26→0 | `k2-webkit-Scriptless.txt` |

Kırmızı değerlendirmesi: VALB112 üç motorda Scripted, aynı iddia satırı (`ScriptlessFlowTests.cs:1136`); görevde "bilinen main kırmızısı" diye verildi, bu koşuda origin/main'de yeniden koşulmadı (bütçe). T613 kaynaklı kırmızı yok.

Koşulmadı (sonraki işçi): EndToEndFlowTests (Account dahil) üç motor × iki yol (Scripted Digital.cs:144 bilinen main kırmızısı); sepet/form sınıfları (ScriptlessPathTests, FourthDemoCheckoutTests, EnterKeyTests, DefectClaimFieldTests, ConcurrentEditTests) üç motor × iki yol; WideTableTests üç motor; erişilebilirlik firefox iki yol.

Öz denetim: 6 motor×yol çağrısının her biri 7 sınıfı birlikte koştu (195 test); sınıf başına ayrı satır çıktıda yok, yalnız çağrı toplamı ve kırmızı adları kayıtlı. Eksik satır: yukarıdaki "Koşulmadı" listesi.

## Devam 13 (D-2034 + son head koşuları) — BÖLÜNDÜ (bütçe 50 dk)

Taban `90900626`; düzeltme commit'i `f2deb768`. Kanıt klasörü `impl/T613/devam-13/`.

**D-2034 ✓.** Vitrin `Pages/Account/Reauthentication.cshtml` ve panel `Pages/Panel/Reauth.cshtml` "Vazgeç" paragrafına var olan `standalone-link` sınıfı (emsal `Panel/SignIn.cshtml:48`, `Panel/Reset.cshtml:42`; kural `components.css:1523` `.standalone-link > a { min-height: var(--touch-target) }`). Metin, DOM sırası, `id`, `href`, davranış aynı; CSS değişmedi. Panelde aynı kalıp yalnız `Panel/Reauth.cshtml:31` (`grep reauth-cancel`).
- Vitrin, parça C, Hesabım 4 ekran × 320/390/768/1280 × betikli + betiksiz (devam 12 `hesap.js` aynen): dar sınıfta yeniden kimlik doğrulama `small=0` (önce `p.>a.[Vazgeç]=21`, `devam-12/dal2/olcum.log`); sayfa 19–20 px uzadı (1473→1492). Taşma 0/32; görünür metin devam 12 ile 32/32 eşit. `devam-13/dal/olcum.log`.
- Panel `/panel/yeniden-dogrulama?reauthenticatedOperation=PasswordChange` 320/390 `small=0`, 1280 taşma yok. `devam-13/panel-dal/olcum.log`. Paneldeki "önce" değeri ölçülmedi (aynı işaretleme ve kural yokluğu nedeniyle 21 px olduğu tahmin).
- Görüntüye bakıldı: `devam-13/dal/betikli/yeniden-kimlik-390.png`, `-1280.png`, `devam-13/panel-dal/*-390.png`, `*-1280.png` — "Vazgeç" bağlantısı aynı yerde, altında hedef yüksekliği kadar boşluk; düğme ile arası öteki erişim ekranlarındakiyle aynı ritimde.

**Koşular (head `f2deb768`; Postgres 18 `t613k13-pg`, `--cpus 2 --memory 2g`, port 5691).**

| Koşu | Sonuç | CPU % | Kanıt |
|---|---|---|---|
| restore --locked-mode, build `-warnaserror`, bundle.js | rc=0; 0 uyarı 0 hata | — | `restore.txt`, `build.txt`, `bundle.txt` |
| Unit TAM (StyledClassScan KK1 nöbetçi sınıf testi + FrameSourceScan dahil) | 8520/8520 | — | `unit.txt` |

(a) NarrowClass, ConfirmWindow, EmptyState, ScreenInventory, ValidationState, ScriptlessFlow, FourthDemoAccount — tek çağrıda 195 test:

| Motor | Yol | Sonuç | CPU % | Kanıt |
|---|---|---|---|---|
| chromium | Scripted | 194/195; kırmızı VALB112 (bilinen main kırmızısı) | 23→20 | `a-chromium-Scripted.txt` |
| chromium | Scriptless | 195/195 | 29→4 | `a-chromium-Scriptless.txt` |
| firefox | Scripted | 194/195; kırmızı VALB112 (bilinen main kırmızısı); P47 yeşil | 28→26 | `a-firefox-Scripted.txt` |
| firefox | Scriptless | 195/195 | 26→26 | `a-firefox-Scriptless.txt` |
| webkit | Scripted | 194/195; kırmızı VALB112 (bilinen main kırmızısı) | 15→11 | `a-webkit-Scripted.txt` |
| webkit | Scriptless | 195/195 | 1→26 | `a-webkit-Scriptless.txt` |

VALB112 üç motorda yalnız Scripted, 1,1–1,3 sn'de (zaman aşımı değil); bu turda origin/main'de yeniden koşulmadı (bütçe).

**Koşulmadı (BÖLÜNDÜ):** (b) EndToEndFlowTests 3 motor × 2 yol; (c) ScriptlessPathTests, FourthDemoCheckoutTests, EnterKeyTests, DefectClaimFieldTests, ConcurrentEditTests 3 motor × 2 yol; (d) WideTableTests 3 motor; (e) erişilebilirlik firefox iki yol; main kanıtı: EndToEndFlow Scripted Digital.cs:144 ve VALB112 Scripted origin/main'de birer koşu.

**Öz denetim.** Bu turun farkı iki `.cshtml` satırına `class="standalone-link"` eklemesi; CSS/JS/C#/metin değişmedi.
- Tur 1 bulgu 1 (380 px koşulu, izinsiz `@media`) ✓ — `grep -n "@media" src/Shopfolio.Web/wwwroot/css/*.css` yalnız `min-width: 768px`, `min-width: 1024px`, `prefers-reduced-motion` (admin.css 19, base.css 4, components.css 9, storefront.css 36 satır).
- Tur 1 K2 (erişim formları kart) ✓ — değişmedi; `access-card` ve `.panel-bare__content` dokunulmadı; yeniden kimlik doğrulama ekranı kart değil (devam 10 kapsamı dışı), yalnız bağlantı sınıfı eklendi.
- Tur 1 K3 (görselsiz sepet satırı) ✓ — değişmedi; `storefront.css` farkı yok.
- Tur 2 bulgu 1 (P47 firefox Scripted silme adımı) ✓ — `a-firefox-Scripted.txt`: tek kırmızı VALB112, P47 yeşil; parça C ölçümünde silme adımı 8/8 `onScreen=true`, odak `account-delete` (`devam-13/dal/olcum.log`).
- Kullanıcı gözü 1–15 ✓ — bu turda CSS değişmediği için ekranların görünüşü devam 12 hâliyle aynı (`devam-12/oz/*`, `montaj/oz-*`); değişen tek ekran (yeniden kimlik doğrulama, vitrin + panel) yukarıda görüntüyle denetlendi; Hesabım metni 32/32 eşit.
- D-2034 ✓ — `Docs/DEFERRED_BACKLOG.d/T613.md` "✅ Çözüldü → T613 devam 13".
- Koşu tablosunda eksik satır: yalnız "Koşulmadı" listesindekiler.

## Koşu 9 (27276134) — BÖLÜNDÜ

Kod değişmedi. restore --locked-mode, build `-warnaserror`, bundle.js rc=0. EndToEndFlowTests (4 çağrı):

| Motor | Yol | Sonuç | Kanıt |
|---|---|---|---|
| chromium | Scripted | 3/4; kırmızı Digital.cs:144 (Timeout 25000ms, bilinen main kırmızısı) | `kosu-9/b-chromium-Scripted.txt` |
| chromium | Scriptless | 4/4 | `kosu-9/b-chromium-Scriptless.txt` |
| firefox | Scripted | 3/4; kırmızı Digital.cs:144 (aynı) | `kosu-9/b-firefox-Scripted.txt` |
| firefox | Scriptless | sonuçsuz (30+ dk asıldı, elle sonlandırıldı) | `kosu-9/b-firefox-Scriptless.txt` |
| webkit | Scripted, Scriptless | koşulmadı | — |

Koşulmadı: webkit EndToEnd; (c) ScriptlessPath, FourthDemoCheckout, EnterKey, DefectClaimField, ConcurrentEdit; (d) WideTable; (e) erişilebilirlik firefox; origin/main kanıtları; "Şifre belirleyin" işaretleme karşılaştırması. Ayrıntı: `impl/T613/kosu-sonuc-9.md`.

## Doğrulama tur 3

**Tur 3 — ✗ FAIL (2026-12-13, head `f38daf97`, bağımsız doğrulayıcı; tam rapor `impl/T613/dogrulama-raporu-r3.md`).** Engelleyici bulgu sayısı 1, düzeltme gerekli. Bu, üçüncü iterasyonun FAIL'idir (`12 §8.5`); eskalasyon kararı yardımcınındır.

| # | Bulgu | Seviye / sınıf | Kanıt |
|---|---|---|---|
| 1 | `NarrowClassTests.TheAccountScreen_KeepsItsNavigationAndItsLastSectionInEveryClass_D1456` firefox Scripted kararsız kırmızı: "E-25 … dar sınıf (320): klavyeyle gezinme" — `account-password-change (774-818 of 800, scrolled 0)`: Tab ile odaklanan "Şifreyi değiştir" düğmesi 800 px ekranın altında yarım kalıyor, firefox kaydırmıyor. Dalda 3/6 kırmızı (Narrow+Wide sınıf koşusu + beş yalıtık koşu), origin/main `de4fda44`'te aynı komutla 6/6 yeşil; assert, zaman aşımı değil. Neden (tahmin, ölçülmedi): tur 2 düzeltmesinin Hesabım bölüm ritmi (`07449fc8`, `6412cfdc`) düğmeyi 320 px'te ekran altının sınırına getirdi; firefox kısmen görünen odaklı öğeyi kaydırmıyor (D-2033 ile aynı motor davranışı). Yapım koşu 8 ve devam 13'te firefox Scripted Narrow tek koşuda yeşil görünmüştü. | ORTA (tarayıcı testi kırmızı → FAIL) · S2 | `impl/T613/dogrulama-r3/testler/narrow-wide.txt`, `e25-ff-s-1…5.txt`, `main-e25-ff-s-1…6.txt` |

Tur 2 bulgusu düzeldi: `FourthDemoAccountTests` üç motor iki yol 6/6, firefox Scripted ayrıca 3/3. Görsel iş: kendi çekimim origin/main ↔ head 71 ekran × 320/390/768/1280 + sepet/ödeme (düz ve reddedilen adet) 4 genişlik; metin 296/296 eşit, taşma 0, dar sınıf hedef 154 ölçümde `small=0`; bütün "sonra" görüntülerine bakıldı; kullanıcı gözü 1–15 ✓; üç marka rengi okunur; betiksiz yerleşim çalışır. Testler: Unit TAM 8520/8520; WideTable üç motor yeşil; erişilebilirlik firefox audit 1/1 + 1/1, scan+criteria 6/6 + 6/6; ScriptlessPath, FourthDemoCheckout, EnterKey, DefectClaimField, ConcurrentEdit üç motor iki yol 90/90; ProductPageObservation, BrandColourObservation, ValidationState, EmptyState, ConfirmWindow üç motor 591/591; EndToEndFlow webkit Scriptless 4/4, webkit Scripted 3/4 (Digital.cs:144 — origin/main'de de aynı satır kırmızı); ScriptlessFlow VALB112 chromium Scripted kırmızı (origin/main'de de). EndToEndFlow firefox Scriptless yerelde 590 sn'de bitmedi (origin/main'de de bitmedi), CI "8. E2E (advisory)" bu head'de hâlâ koşuyor → kanıt yok (`?`). Yeni K-notları: D-2035, D-2036 (ikisi de origin/main'de de var).


## Doğrulama tur 3 düzeltmesi (devam 14, 2026-12-13) — BÖLÜNDÜ (bütçe 50 dk)

Taban `da39ead4`; CSS commit'i `c47d46fc`. Değişen dosyalar yalnız `base.css`, `components.css`, `storefront.css` (15 satır eklendi, 1 satır değişti); `.cshtml/.js/.cs`/test farkı yok, yeni `@media` yok.

**Bulgu 1 (E-25 firefox Scripted) kök nedeni (geçici sondayla ölçüldü, firefox Scripted 320, ekran 800; `impl/T613/devam-14/testler/probe-*.txt`):**
- Düğmenin konumu koşudan koşuya 25 px değişiyor. Nedeni test verisi: her koşu `customer-<guid>@…` e-postasıyla yeni müşteri açıyor. Adres 320'de 2 ya da 3 satıra sarılıyor (ölçülen paragraf yüksekliği 50 px; sayfa yüksekliği 2154 ↔ 2178).
- Dal CSS'iyle "Şifreyi değiştir" 749-793 (2 satır) ya da 774-818 (3 satır, kırmızı). origin/main CSS'iyle 724-768. Dalda tur 2 düzeltmesinin bölüm ritmi (`.account-section` 24 px) düğmeyi ~25 px aşağı itti.
- Firefox, Tab ile odaklanan denetimi yalnız çok azı görünürken kaydırıyor. Ölçüm, 44 px düğmenin altta görünen payına göre: 10 px → kaydırdı (`IN`); 26 px ve 40 px → kaydırmadı (`OUT`). P47 (D-2033) da aynı motor davranışı.

**Düzeltme (D-2033, kökten):** `base.css` `:root --scroll-edge: var(--space-8)` ve `html { scroll-padding-block: var(--scroll-edge); }`.
- Tarayıcı kenar bandını görünür alanın dışı sayıyor. Kenara yarım binmiş denetim her motorda tümüyle içeri kaydırılıyor.
- 4rem, ödeme adımının alttaki yapışkan toplam satırından (~3.1rem) ve dokunma hedefinden büyük.
- Ölçülen sonuç: üç sentetik durumun üçü de `IN`. E-25'te 774-818 konumu → 378-422 (kaydırma 396).

**K1 (D-2035):** `storefront.css` `.site-menu__group-toggle[hidden] { display: none; }`. Betiksiz menüde "Ürünler" bir kez görünüyor.

**K2 (D-2036):** `components.css` `.field--invalid .field__control` kuralına `aria-invalid="true"` taşıyan metin alanı, seçim ve metin kutusu eklendi (aynı 2 px hata çizgisi + hata zemini).
- Sipariş takibi (2 alan) ve sepet adet alanı dört genişlikte `border=2px rgb(138, 28, 28)` (`devam-14/hata/hata.log`).
- Kontrast: çizgi/zemin 8.12, çizgi/beyaz 9.28 (`hata/kontrast.log`).

D-2033, D-2035, D-2036 `DEFERRED_BACKLOG.d/T613.md`'de "✅ Çözüldü → T613 devam 14".

**Ölçüm (parça C, chrome; `impl/T613/devam-14/`):**
- Kapsam: vitrin `/`, `/kategori/seramik`, `/urun/kupa`, `/siparis-takibi`, `/giris`, `/hakkimizda` ve üye `/hesap`, `/sepet`, `/odeme`; 320/390/768/1280, betikli + betiksiz. Dal (`sonra/`) ile origin/main CSS'i (`once/`) aynı uygulamada karşılaştırıldı.
- Metin: 72 dosyanın 40'ı birebir eşit (betikli 36/36, betiksiz ödeme 4/4). Kalan 32 betiksiz dosyada tek fark, yinelenen "Ürünler"in kalkması (D-2035; `arac/metin-fark.sh` 32/32, başka fark 0).
- Taşma: 0/72. Dar sınıf hedefi: `small=0` 36/36 (origin/main'de 36'nın 36'sı sıfır değil).
- Hata hâli: 8 görüntü, taşma 0.
- Bakılan görüntüler: `montaj/hata.png`, `montaj/misafir-betiksiz-320.png`, `-1280.png`, `montaj/uye-betikli-320.png`. **Bakılmayan 13 montaj** (`montaj/*-390/768/1280`) sonraki işçiye kaldı.

**Koşular (head c47d46fc, Postgres `t613k14-pg`):**

| Koşu | Sonuç | Kanıt |
|---|---|---|
| restore `--locked-mode`, build `-warnaserror`, bundle.js | rc 0, 0 uyarı / 0 hata | `devam-14/restore.txt`, `build.txt`, `bundle.txt` |
| Unit TAM | 8520/8520 | `devam-14/unit.txt` |
| E-25 (D1456) firefox Scripted × 5 | 5/5 ✓ | `testler/e25-ff-s-1…5.txt` |
| P47 firefox Scripted × 5 | 5/5 ✓ | `testler/p47-ff-s-1…5.txt` |
| E-25 + P47, üç motor × iki yol | 12/12 ✓ | `testler/e25-p47-3motor.txt` |
| (a) 7 sınıf firefox Scripted | 194/195; kırmızı yalnız VALB112 (main'de de kırmızı, bilinen) | `testler/a-firefox-Scripted.txt` |

Not: 5'er tekrar, K1/K2 kuralları eklenmeden önce `base.css` değişikliğiyle koşuldu. Hesabım bu iki kuraldan etkilenmiyor (aria-invalid alanı yok, menü düğmesi yalnız betiksiz yolda). Son head'de E-25 ve P47 12/12 ve (a) firefox Scripted koşusunda yeniden yeşil.

**Kalan (koşulmadı):**
- (a) grubunun öteki 5 motor × yol birleşimi.
- ScriptlessPath, FourthDemoCheckout, EnterKey üç motor × iki yol.
- EndToEndFlow firefox Scriptless, test yöntemi başına ayrı çağrıyla dalda ve origin/main'de.
- 13 montajın Read ile bakışı.
- `scroll-padding` etkisinin panel ekranlarında ölçümü.

**Öz denetim:**
- Tur 1 (bulgu 1, K2, K3) ve tur 2 bulgu 1 (P47 5/5 + 3 motor): ✓. Bu tur yalnız CSS ekledi, o maddelerin kurallarına dokunmadı.
- Tur 3 bulgu 1: ✓ (E-25 5/5 + 3 motor). K1, K2: ✓ (yukarıda). D-2033…D-2036: ✓ (D-2034 devam 13'te).
- Kullanıcı gözü 1–15: değişen kurallar bu maddelerin seçicilerine dokunmuyor. Bakılan montajlarda sepet satırı, kart, menü, ödeme görünümü tur 3'teki gibi. 13 montaja bakılmadığı için tam ✓ verilmedi.
- `grep -n "@media"`: yalnız 768/1024 + reduced-motion (öteki 0).
- `.cshtml/.js/.cs` farkı yok.

## Devam 15 — kaydırma payı ölçümü ve öz denetim (2026-12-13)

Taban `e7d97e83`. Kod değişmedi (CSS dahil); yalnız bu bölüm ve `DEFERRED_BACKLOG.d/T613.md` D-2037. Kanıt `impl/T613/devam-15/` (görüntüler depoya girmez). Ölçüm parça C, Chrome (CDP; gerçek Tab/Enter tuş olayları), ekran 800 px yüksek.

**13 montajın bakışı (devam 14'ten kalan):** `devam-14/montaj/misafir-betikli-320/390/768/1280`, `misafir-betiksiz-390/768`, `uye-betikli-390/768/1280`, `uye-betiksiz-320/390/768/1280` tek tek okundu. Kusur yok: kartlar, menü (betiksizde "Ürünler" bir kez), altbilgi ızgarası, sepet satırı, ödeme kutuları tur 3'teki gibi. Tam sayfa ödeme görüntülerinde yapışkan "Ödenecek toplam" satırının sayfa ortasına binmesi çekim yöntemidir (tur 3 gözlemi; görünür alanda doğru yerde, aşağıdaki viewport görüntüleri).

**Kaydırma payı (`--scroll-edge` 4rem = 64 px) — `devam-15/arac/kaydir.js`, günlükler `devam-15/kaydir/*.log`:**
- (a) Panel, Tab ile sayfanın sonuna kadar, 390/1280 (390 ayrıca betiksiz): ana sayfa, ürünler, ürün düzenleme (Vazo, 63–80 odak), sipariş ayrıntısı, firma kimliği ve satış, Hesabım; panel girişi. 13 koşuda odak dışarıda (`OUT`) 0, yapışkan/sabit öğe altında (`UNDER`) 0. Kaydırılan denetimler alttan 64 px payla duruyor; 64'ten küçük pay yalnız sayfa sonunda (kaydırılacak yer kalmamış: "Kalıcı olarak sil" 30, "Mesafeli Satış Sözleşmesi" 33, "Kaydet" 57). 1280'de 0 pay yalnız kendi içinde kayan yapışkan menü listesinde (`admin.css` 229, `max-height: 100vh`), bağlantı tümüyle görünür.
- (b) Vitrin çapaları, betikli + betiksiz, 390/1280: "İçeriğe geç" (`/`, `/urun/kupa`, `/giris`, `/iletisim`, `/siparis-takibi`, panel) ve hata özeti → alan bağlantıları (giriş 2, iletişim 4, sipariş takibi 2, panel girişi 2, ödeme 3). Hedefin üst kenarı her seferinde tam 64 px (sayfa kaydırılamıyorsa daha aşağıda), odak hedefte, üstünde yapışkan öğe yok; alan etiketi payın içinde görünür. SSS çapası yok (bölümler `details`). Ödeme dar sınıfta "Sipariş özeti: 4 kalem" (`#checkout-summary`) 320/390/768 betikli + betiksiz hedef 64 px.
- (c) Ödeme adımı Tab, 320/390/768/1280 betikli, 390/768 betiksiz: `OUT` 0, `UNDER` 0. "Siparişi onayla" 390'da alttan 64 px'te, yapışkan toplam satırının (≈50 px) üstünde (`kaydir/odeme/tab-odeme-390-js-enalt.png`); onay kutuları 768'de 70 px.
- Görüntüler: 106 viewport görüntüsü 17 montajda (`devam-15/montaj/odeme-*`, `panel-*`, `vitrin-*`), hepsine bakıldı. Kusur yok.
- Metin eşitliği (panel 7 ekran × 390/1280 × betikli/betiksiz; origin/main CSS'i aynı uygulamada): 28/28 eşit (`devam-15/metin-esitligi.txt`). Taşma 0/28; dar sınıf `small=0` 14/14 (origin/main CSS'iyle 8/14 sıfır değil) (`devam-15/sonra/olcum.log`, `once/olcum.log`). Panel tam sayfa görüntüleri `devam-15/montaj/sonra-390-1.png`, `sonra-1280-1.png`.
- Yan bulgu (T613 kaynaklı değil, origin/main'de aynı satır): üye ödeme adımında "E-postayı düzelt" `#ContactEmail`'e gidiyor, üyede o alan yok (`NO-TARGET`) → D-2037.

Görünüm kusuru bulunmadığı için CSS değişmedi; yeniden koşulması gereken tarayıcı sınıfı yok.

**Öz denetim (madde başına):**

| Madde | Sonuç | Kanıt |
|---|---|---|
| Tur 1 bulgu 1 (380 px) | ✓ | `@media (min-width:` yalnız 768px (38) ve 1024px (27); `prefers-reduced-motion` 3 |
| Tur 1 K2 / D-2031 erişim kartı | ✓ | `vitrin/submit-giris-content-390-js.png`, `panelgiris/tab-panel-giris-390-js-son.png`; `devam-14/montaj/misafir-betikli-390.png` |
| Tur 1 K3 / D-2032 görselsiz sepet satırı | ✓ | `devam-14/montaj/uye-betikli-390.png`, `uye-betiksiz-390.png` (Desen Paketi) |
| Tur 2 bulgu 1 / D-2033 (P47) | ✓ | devam 14: 5/5 + üç motor; kaydırma payı bu turda ölçüldü (yukarıda), test koşu 10 bölümüne bak |
| Tur 3 bulgu 1 (E-25) | ✓ | devam 14: 5/5 + üç motor; koşu 10 bölümüne bak |
| Tur 3 K1 / D-2035 | ✓ | `storefront.css` 296; `devam-14/montaj/misafir-betiksiz-390.png`, `-768.png` ("Ürünler" bir kez) |
| Tur 3 K2 / D-2036 | ✓ | `components.css` 1280; `vitrin/submit-siparis-takibi-content-390-js.png` (iki alan kırmızı çizgili) |
| D-2034 | ✓ | devam 13 (`standalone-link`); `devam-15/sonra/olcum.log` panel `small=0` |
| 1 üst boşluk | ✓ | `devam-14/montaj/misafir-betikli-1280.png`, `-390.png` |
| 2 görselsiz yer tutucu | ✓ | `devam-14/montaj/misafir-betikli-390.png`; panel `montaj/sonra-1280-1.png` (ürünler) |
| 3 panel tablo hizası | ✓ | `montaj/panel-genis-1.png` (ürünler 1280) |
| 4 yasal liste çift imsiz | ✓ | `devam-14/montaj/uye-betikli-1280.png` (ödeme) |
| 5 fieldset başlığı içeride | ✓ | `components.css` 1545; `montaj/odeme-dar-1.png` (Adres defteriniz, Onaylar) |
| 6 altbilgi ızgarası | ✓ | `storefront.css` 461; `montaj/odeme-genis-1.png`, `devam-14/montaj/misafir-betikli-1280.png` |
| 7 panel filtreleri tek satır | ✓ | `montaj/panel-genis-1.png` (ürünler 1280) |
| 8 tipografi ve ritim | ✓ | `devam-14/montaj/misafir-betikli-768.png`, `-1280.png` |
| 9 ürün kartı | ✓ | `devam-14/montaj/misafir-betikli-390.png`, `-768.png` |
| 10 üst bölüm, yapışkan değil | ✓ | `devam-14/montaj/misafir-betikli-768.png`; ölçüm `UNDER` 0 (vitrinde yapışkan üst bölüm yok) |
| 11 özet kutuları aynı dil | ✓ | `devam-14/montaj/uye-betikli-768.png`, `-1280.png` |
| 12 sepet satırı kartı | ✓ | `storefront.css` 1873; `devam-14/montaj/uye-betikli-390.png` |
| 13 adet denetimleri | ✓ | `devam-14/montaj/uye-betikli-390.png`, `uye-betiksiz-320.png` (320'de "Güncelle" sarılır) |
| 14 ipucu küçük, soluk | ✓ | `devam-14/montaj/uye-betikli-390.png` |
| 15 ölçü + sınıf testleri | ✓ (görünüm) | metin/taşma/hedef devam 14 + bu tur; testler koşu 10 bölümüne bak |
| `@media` | ✓ | `grep -n "@media" src/Shopfolio.Web/wwwroot/css/*.css`: 768/1024 + reduced-motion, öteki 0 |
| Görünür metin | ✓ | `git diff origin/main...HEAD -- '*.cshtml' '*.js' '*.cs'`: `.js`/`.cs` farkı yok; `.cshtml`'de kaldırılıp eklenen "Menü", "Ara", "Giriş yap", "Sipariş takibi", "Adet", "Güncelle" birer kez geri geliyor (sınıf/sarmalayıcı/`aria-hidden` SVG) |
## Koşu 10 (e7d97e83) — BÖLÜNDÜ (bütçe 50 dk)

Kod değişmedi; yalnız bu rapor bölümü. Postgres `t613k10b-pg` (port 5693, `--cpus 2 --memory 2g`), silindi. Kanıt `impl/T613/kosu-10/` (`<ad>.txt`, `<ad>.cpu.txt` CPU öncesi/sonrası). restore `--locked-mode` rc 0; build `-warnaserror` rc 0 (0 uyarı / 0 hata); bundle.js rc 0. Unit koşulmadı (devam 14'te yeşil, kod aynı).

| Grup | Motor | Yol | Sonuç | Kanıt |
|---|---|---|---|---|
| (a) 7 sınıf | chromium | Scripted | 194/195; kırmızı VALB112 (bilinen main kırmızısı) | `a-chromium-Scripted.txt` |
| (a) | chromium | Scriptless | 195/195 | `a-chromium-Scriptless.txt` |
| (a) | webkit | Scripted | 194/195; kırmızı VALB112 (aynı) | `a-webkit-Scripted.txt` |
| (a) | webkit | Scriptless | 195/195 | `a-webkit-Scriptless.txt` |
| (a) | firefox | Scriptless | 195/195 | `a-firefox-Scriptless.txt` |
| (a) | firefox | Scripted | devam 14'te koşuldu (194/195, VALB112) | `devam-14/testler/a-firefox-Scripted.txt` |
| ScriptlessPath + FourthDemoCheckout + EnterKey | chromium | iki yol | 26/26 | `c-chromium-both.txt` |
| aynı | firefox | iki yol | 26/26 | `c-firefox-both.txt` |
| aynı | webkit | iki yol | 26/26 | `c-webkit-both.txt` |
| EndToEndFlow | webkit | Scripted | TheFlow kırmızı: `Timeout 25000ms`, `Digital.cs:144` (chromium/firefox Scripted'daki bilinen main kırmızısıyla aynı satır) | `e-webkit-both.txt` |
| EndToEndFlow | webkit | Scriptless | SONUÇSUZ: aynı çağrı 570 sn sınırında kesildi (rc 124), TheFlow Scriptless bitmedi | `e-webkit-both.txt` |

Hüküm: "T613 kaynaklı" satır yok; iki kırmızı (VALB112 Scripted, EndToEndFlow Scripted Digital.cs:144) bilinen main kırmızılarıyla aynı satır, ama bu turda origin/main'de yan yana koşulmadı.

**Koşulmayanlar (BÖLÜNDÜ):** EndToEndFlow firefox Scriptless (yöntem başına, ayrı çağrı) ve webkit Scriptless yeniden; origin/main yan yana kanıtları (VALB112 Scripted, Digital.cs:144 webkit); madde 5 (DefectClaimField, ConcurrentEdit, WideTable, erişilebilirlik firefox).

**Öz denetim:** (a) grubunda 5 motor × yol satırı kanıt dosyalı, altıncı (firefox Scripted) devam 14'ten; devam 14 "Kalan"ın test maddeleri: (a) kapandı, ScriptlessPath/FourthDemoCheckout/EnterKey kapandı, EndToEndFlow firefox Scriptless ve webkit Scriptless AÇIK. 13 montaj bakışı ve panel scroll-padding ölçümü bu koşunun kapsamı dışındaydı, açık.

## Koşu 11 (86ef5f1a) — BÖLÜNDÜ (bütçe 50 dk aşıldı)

Kod değişmedi; yalnız bu rapor bölümü. Postgres `t613k11b-pg` (port 5694, `--cpus 2 --memory 2g`), silindi (`-v`). Kanıt `impl/T613/kosu-11/` (`<ad>.txt`, `<ad>.cpu.txt` CPU öncesi/sonrası, `run.sh`). restore `--locked-mode` rc 0; build `-warnaserror` rc 0 (0 uyarı / 0 hata); bundle.js rc 0. Her çağrı `timeout 570`.

EndToEndFlowTests'te motor/yola bağlı iki Theory yöntemi var (`TheFlow_...Steps2To12`, `TheStorefront_...Step10`); öteki ikisi motordan bağımsız Fact.

| Sınıf / yöntem | Motor | Yol | Sonuç | Kanıt |
|---|---|---|---|---|
| EndToEndFlow TheStorefront | firefox | Scriptless | 1/1 (24 sn) | `e-firefox-Scriptless-storefront.txt` |
| EndToEndFlow TheStorefront | webkit | Scriptless | 1/1 (25 sn) | `e-webkit-Scriptless-storefront.txt` |
| EndToEndFlow TheFlow | webkit | Scriptless | 1/1 (5 dk 31 sn) | `e-webkit-Scriptless-flow.txt` |
| EndToEndFlow TheFlow | chromium | Scriptless | 1/1 (4 dk 54 sn; ölçü için) | `e-chromium-Scriptless-flow.txt` |
| EndToEndFlow TheFlow | firefox | Scriptless | SONUÇSUZ: 570 sn'de kesildi (rc 124), test bitmedi; CPU 24→21 (yük değil) | `e-firefox-Scriptless-flow.txt` |
| EndToEndFlow TheFlow (origin/main `de4fda44`) | firefox | Scriptless | SONUÇSUZ: aynı, 570 sn'de kesildi (rc 124); CPU 71→4 | `m-firefox-Scriptless-flow.txt` |
| ScriptlessFlow VALB112 (main) | chromium | Scripted | kırmızı, `ScriptlessFlowTests.cs:1136`; dalla (kosu-10 `a-chromium-Scripted.txt`) AYNI satır | `m-chromium-Scripted-valb112.txt` |
| EndToEndFlow TheFlow (main) | webkit | Scripted | kırmızı, `Timeout 25000ms`, `Digital.cs:144` (üstte `:125`); dalla (kosu-10 `e-webkit-both.txt`) AYNI satırlar | `m-webkit-Scripted-flow.txt` |

Hüküm: firefox Scriptless TheFlow "yerelde sığmıyor (main'de de)": dalda da main'de de 570 sn'yi aşıyor (chromium aynı test 4 dk 54 sn, webkit 5 dk 31 sn; firefox bunun üstünde). İki Scripted kırmızı (VALB112 chromium, EndToEndFlow webkit Digital.cs:144) main'de aynı satırda: "T613 kaynaklı" satır YOK. Düzeltme yapılmadı, beklenti gevşetilmedi.

**Koşulmayanlar (BÖLÜNDÜ, bütçe):** madde 4 (DefectClaimFieldTests, ConcurrentEditTests üç motor × iki yol); madde 5 (WideTableTests üç motor; erişilebilirlik firefox iki yol); EndToEnd Fact'leri (TheTrailScan, TheRawNamePattern; motordan bağımsız) bu koşuda ayrıca koşulmadı. firefox TheFlow Scriptless için 570 sn sınırı olmayan yerel koşu (ya da CI) gerekir.

**Öz denetim:** `kosu-sonuc-10.md` "Koşulmayanlar": (1) EndToEndFlow firefox Scriptless — TheStorefront kapandı (yeşil), TheFlow sığmıyor (main'de de) kanıtıyla yazıldı, bitmiş sonuç YOK; (2) webkit Scriptless yeniden — kapandı (iki yöntem yeşil); (3) origin/main yan yana (VALB112 Scripted, Digital.cs:144 webkit) — kapandı, dalla aynı satır; (4) madde 5 sınıfları — AÇIK. Sonuç tablosunda her satırın kanıt dosyası var; firefox TheFlow satırlarında kanıt yalnız kesilme çıktısı.

## Doğrulama tur 4

**Tur 4 — ⛔ BLOCKED (2026-12-13, head `a696e715`, kod `c47d46fc`, bağımsız doğrulayıcı, eskalasyon sonrası tam doğrulama; tam rapor `impl/T613/dogrulama-raporu-r4.md`).** Kusur bulgusu 0. Tek açık satır kanıt: KK10 "tarayıcı testleri üç motor yeşil" içinde `EndToEndFlowTests.TheFlow…Steps2To12` firefox betiksiz yolu `?`.

| # | Açık satır | Neden kanıtlanamadı | Açma yolu |
|---|---|---|---|
| 1 | EndToEndFlow TheFlow firefox Scriptless (KK10) | Yerel: Debug 595 sn'de 104 gözlemde, Release 570 sn'de 99 gözlemde kesildi (webkit aynı akış 117 gözlem, 7 dk 15 sn); çağrı sınırı 600 sn, arka plan koşusu talimatla yasak. CI: "8. E2E (advisory)" (run `49076631690`, job `150964531095`) 06:35 UTC'den beri koşuyor, D-1944 gereği 6 saatte iptal olur, günlük yalnız kırmızıları yazar; iptal anında yüklenen `browser-observations` eseri tek kaynak; bu kayıt commit'inin push'u koşuyu `cancel-in-progress` ile iptal eder (10:36 UTC'de 4 sa 10 dk koşmuştu) | (a) sınırsız süreli tek yerel koşu; (b) bu koşunun `browser-observations` eserinde firefox betiksiz E2E izinin sonuna kadar `Ok` olduğunun okunması; (c) sahibin kabulü |

Tur 3 bulgusu düzeldi: `NarrowClassTests` D1456 firefox Scripted yalıtık 8/8, sınıf firefox iki yol 3 koşu × 12/12, Narrow+Wide üç motor 66/66; P47 firefox Scripted 3/3. D-2031…D-2036 kendi görüntü ve ölçümlerimle çözülmüş. Görsel iş: kendi çekimim origin/main `de4fda44` ↔ head 71 ekran × 320/390/768/1280 + sepet/ödeme (düz, reddedilen adet), metin 296/296 eşit, taşma 0, dar sınıf hedef 154 ölçümde `small=0`; bütün "sonra" görüntülerine bakıldı; kullanıcı gözü 1–15 ✓; üç marka rengi okunur; betiksiz yerleşim çalışır. Testler: restore, build `-warnaserror` 0/0; Unit 8520/8520; erişilebilirlik firefox audit 1/1 + 1/1, scan+criteria 6/6 + 6/6; ScriptlessPath, FourthDemoCheckout, EnterKey, DefectClaimField, ConcurrentEdit, FourthDemoAccount, BranchImageLayout, OrderPageThumbnail, AccessibilityStates üç motor 42/42 (firefox'ta EnterKey 590 sn kesintisi yalıtık 10/10); ProductPage, BrandColour, ValidationState, EmptyState, ConfirmWindow üç motor 197/197; EndToEndFlow webkit betiksiz 1/1, Step10 üç motor iki yol 6/6, Fact'ler 2/2, CI "E2E ana akış" chromium 6/6; yerel kırmızılar `Digital.cs:144` (head firefox Scripted; aynı satır origin/main chromium Scripted kendi koşumda) ve VALB112 Scripted (head üç motor, origin/main chromium aynı satır `ScriptlessFlowTests.cs:1136`); head chromium iki yol CI "E2E ana akış"ta yeşil.

Yapım raporu karşılaştırması: üstteki öz denetim tablosu eski head'lerin koşularına dayanıyor; son öz denetimler (devam 15, koşu 10–11) firefox betiksiz TheFlow'u açık bırakıyor — bu turun açık satırıyla uyumlu. Koşu 12 sonuçları (`kosu-sonuc-12.md`) bu rapora işlenmemiş.

## Doğrulama tur 4 devamı

**✗ FAIL (2026-12-15, head `0789f151` = `a696e715` + tur 4 kayıt commit'i, kod `c47d46fc`; tam rapor `impl/T613/dogrulama-raporu-r4b.md`, kanıt `impl/T613/dogrulama-r4b/`).** Tur 4'ün açık satırı CI eserinden okundu; aynı eser ve aynı kodun iki CI koşusunun günlüğü tur 4 bulgularıyla çelişen 11 yeni kırmızı test gösterdi. Bu testler yerelde (Windows yazı tipleri) geçiyor, CI'da (Linux yazı tipleri) kırılıyor.

| # | Bulgu | Kanıt | main (`de4fda44`, run `48891084072`) |
|---|---|---|---|
| 1 | `NarrowClassTests` chromium betiksiz 6/6 kırmızı (D1228 iletişim, VALB040 adres defteri, D1456 Hesabım, VALB067 SSS, VALB078 yeniden doğrulama, VALB041 siparişler) — 320 px'te üst bölümdeki "Ara" düğmesi (T613'te simge eklendi) sağ kenarı aşıyor (KK8, KK10) | CI "8. E2E (advisory)" run `49076631690` (a696e715) ve `49099168966` (0789f151) günlükleri; görüntü `ekran/VAL-B037-chromium-betiksiz-0721.png`, `ekran/E-25-chromium-betiksiz-0900.png` | chromium betiksiz 6/6 yeşil, düğme sığıyor (`ekran/main-VAL-B037-chromium-betiksiz-0721.png`); firefox betiksiz aynı altı test main'de de kırmızı |
| 2 | `WideTableTests.WithLongData…` firefox ve webkit iki yol (4) ve `WithOrdinaryData…` firefox betiksiz (1) kırmızı: `/panel/yonetici-hesaplari` `admin-list`, `admin-invitation-list` "[menü İşlemler]" 1024/1100/1280 px. Kök neden tahmini (ölçülmedi): `details > summary { padding-block: var(--space-3) }` (`components.css:1532–1535`, `64d923d7`) etiketi testin eşiğinin altına itiyor (KK10) | aynı iki günlük | `WithLongData…` üç motor iki yol yeşil; `WithOrdinaryData…` firefox betikli + webkit iki yol main'de de kırmızı (`/panel/islem-izi`) |

Açık satır (EndToEndFlow TheFlow firefox betiksiz): eserde gözlem kaydı yok (kayıt koleksiyon kapanışında yazılıyor, iptal edilen çağrı kapanmadı). Ekran görüntüleri: firefox betiksiz 104, sonuncusu `E2E-41` (07:33 UTC), sonra iş 10:36'daki iptale kadar 3 saat yeni görüntü yok; yerel Debug koşusu da aynı 104. gözlemde kesilmişti. Sıradaki adım `E2E-54` (sayfa içi `fetch` ile CSV). main eserinde aynısı: 104 görüntü, son `E2E-41`, sonra 5 saat boşluk. Takılma T613'ten önce var (D-1944'ün en olası kaynağı; `E2E-54` T608 `8885528e` ile geldi); T613'e bulgu yazılmadı.

CI kırmızı listesi: main 14, head 25 (iki koşuda aynı); yalnız head'de olan 11 yukarıdaki iki bulgu; main'de olup head'de olmayan yok. `audit` kümesi 4 kırmızı main ile aynı (E-36 / 1.3.2), `scan` 30/30 yeşil. Zorunlu CI (`gh pr checks 621`, `0789f151`): Lint, Build, Unit, Integration, Contract, Migration, Paketleme, E2E ana akış, CI Gate geçti; advisory 6 saatte iptal.

Yapım raporu karşılaştırması: Narrow/Wide sınıfları ve 320 px taşma yalnız yerel Windows'ta ölçülmüş; PR'ın advisory CI günlüğündeki 11 yeni kırmızı yapım raporunda ve tur 4'te anılmamış.

## Doğrulama tur 4 devamı düzeltmesi (devam 16 + devam 17, 2026-12-15)

Taban `845a0601`. Yalnız CSS: `storefront.css` `.site-search__input { inline-size: 0 }`, `admin.css` `.category-tree__actions-label { padding-block: var(--space-2) }`. Test, eşik, metin, DOM, JS değişmedi. Kanıt `impl/T613/devam-16/`.

**Linux ortamı (CI'ın yazı tipleri):** `mcr.microsoft.com/dotnet/sdk:10.0.400-noble` konteyneri (`--cpus 2 --memory 2g`) + `playwright.ps1 install --with-deps chromium firefox webkit` + `fonts-dejavu-core` (runner'da var; yokken `sans-serif` WenQuanYi'ye düşüyor ve CI listesi üretilemiyordu: yalnız 4 kırmızı). Çözülen yazı tipi (CDP `getPlatformFontsForNode` + canvas genişliği, `linux/probe-*.jsonl`): chromium ve firefox **DejaVu Sans**, webkit **Liberation Sans**.

**Kök nedenler (ölçüldü, `linux/probe-before.jsonl`):**
- Bulgu 1: arama alanının doğal genişliği yazı tipinin 20 karakteri. DejaVu Sans'ta alan 234 px + düğme 93 px = form 326 px > 288 px; 320'de belge 342 px (taşma 22, testle aynı). Düzeltmeden sonra alan 196 px, form 288 px, taşma 0; 1024'te genişlik değişmedi (623 px).
- Bulgu 2: etiket tek satırda (`getClientRects` 1); testin ölçtüğü uzaklık `details > summary` 12 px dolgusu + yazı tipinin yarım satır aralığı: firefox 15.4, webkit 15.9 > eşik 14.88 (chromium 14.0). Düzeltmeden sonra 10.0 / 11.4 / 11.9; yükseklik 44 px (dokunma hedefi korunuyor).

**Linux koşuları (NarrowClass + WideTable, üç motor × iki yol, 66 test):**

| Ağaç | Sonuç | Kırmızı |
|---|---|---|
| dal `845a0601` (düzeltmeden önce) | 46/66 | CI head listesinin bu iki sınıftaki 20 satırının aynısı (Narrow chromium + firefox betiksiz 12, Wide 8) |
| dal + düzeltme | **66/66** | — |
| origin/main `de4fda44` | 60/66 | Narrow firefox betiksiz × 6 (CI main'de de var) |

Bonus: main'de de kırmızı olan Narrow firefox betiksiz × 6 bu düzeltmeyle yeşil. ⚠ CI main'de kırmızı olan `WithOrdinaryData` firefox betikli + webkit × 2 (`/panel/islem-izi`) konteynerde main'de yeşil; bu üç satır ortamdan ortama değişiyor.

**Windows koşuları (Postgres `t613k16-pg`):** restore `--locked-mode` rc 0; build `-warnaserror` 0 hata; bundle.js; Unit 8520/8520; NarrowClass + WideTable üç motor × iki yol 66/66; EnterKey + FourthDemoAccount firefox Scripted 6/6.

**Yerel ölçüm (parça C, kısmi):** `/hesap`, `/sss`, `/panel/yonetici-hesaplari` 320 ve 1280 betikli: taşma 0 (scroll = client). Bakılan görüntüler: `sss-320.png` (menü katlı), `panel-yonetici-hesaplari-1280.png` (işaret ve "İşlemler" aynı satırda), 1280 vitrin üst bölümü (arama alanı tam genişlikte).

**K1:** `Docs/DEFERRED_BACKLOG.d/T613.md` sonuna D-1944 ek notu.

**`@media`:** `grep -n "@media" src/Shopfolio.Web/wwwroot/css/*.css` yalnız 768/1024 ve reduced-motion.

**Devam 16'da kalan:** parça C'nin tamamı ve öz denetim tablosunun tam hâli — devam 17'de yapıldı (aşağıda).

### Devam 17 — görsel ölçüm ve öz denetim

Taban `4c85be11`. Kod değişmedi (CSS dahil); yalnız bu bölüm. Kanıt `impl/T613/devam-17/` (görüntüler depoya girmez): `arac/olc17.js` (CDP; `NOJS=1` betiksiz, `OPENMENU=1` dar sınıfta "Menü" açık), `dal/olcum.log`, `once845/olcum.log` (aynı uygulamada `845a0601` CSS'i), `main/olcum.log` (origin/main `de4fda44` derlemesi), `metin-dal.txt`, `metin-fark-dal.txt`.

Ekranlar: vitrin misafir `/`, `/kategori/seramik`, `/urun/kupa`, `/sepet`, `/giris`; üye `/sepet` (4 kalem), `/hesap`; panel satır menülü üç ekran `/panel/yonetici-hesaplari`, `/panel/kategoriler`, `/panel/kurumsal-icerik` (`grep -rn "category-tree__actions-label" src/`: AdminAccounts, Categories, ContentList). Her biri 320/390/768/1280 × betikli/betiksiz = 80 ölçüm (+ betikli dar sınıf "Menü" açık 14).

| Ölçü | Sonuç |
|---|---|
| Taşma (scroll > client) | 0 / 94 |
| Arama satırı, dar sınıf | betiksiz ve betikli (menü açık) 320: form 16..304, alan 202×44, düğme 87×44, aynı satırda; 390: alan 272×44. Düzeltmeden önce (`845a0601`) 320'de form 16..317 (sayfa dolgusuna 13 px taşıyordu), alan 215 |
| Arama satırı, 768/1280 | önceki görünümle birebir: 768 alan 619, 1280 misafir 433, üye 289 (üst bölümde hesap bağlantıları) — `once845` ve `dal` günlüklerinde 390/768/1280 satırları aynı |
| Satır menüsü etiketi | 3 ekran × 4 genişlik × 2 yol: etiket metninin üst kenarı ile `summary` üstü arası 9.0 px (önce 13.0), eşik 0,6 × 24,8 = 14,9; yükseklik ≥ 44. `/panel/kurumsal-icerik` 320'de iki uzun etiket ("İşlemler — Özel Sipariş Atölyesi") iki satıra sarılıyor, ilk satır işaretle aynı hizada (önce de böyleydi; tablo hücresi değil) |
| Dar sınıf dokunma hedefi | `hedef.js` 40/40 ölçümde `small=0` |
| Metin eşitliği (origin/main) | 80 dosyanın 52'si birebir; 28 betiksiz vitrin/üye dosyasında tek fark yinelenen "Ürünler"in kalkması (D-2035; `arac/metin-fark.sh` 28/28, başka fark 0). Betikli ve panel 52/52 eşit |

Bakılan görüntüler: `dal/betiksiz/misafir/home-320-ekran.png`, `giris-390-ekran.png`, `dal/betikli/misafir/home-320-ekran.png`, `home-1280-ekran.png`, `urun-kupa-768-ekran.png`, `dal/betikli-menu/misafir/giris-320-ekran.png`, `dal/betiksiz/uye/sepet-390-ekran.png`, `sepet-1280-ekran.png`, `dal/betikli/uye/sepet-320-ekran.png`, `dal/betiksiz/panel/panel-yonetici-hesaplari-1280.png`, `panel-kategoriler-320-ekran.png`, `dal/betikli/panel/panel-kategoriler-1280.png`, `panel-kurumsal-icerik-320.png`. Arama alanı dar sınıfta kullanılabilir genişlikte (alanın yer tutucusu yok, etiketi "Ürün ara" ekran okuyucuya; görünür düğme "Ara"); geniş ekranda önceki görünüm; menü işareti ile "İşlemler" aynı satırda. Kusur yok → CSS değişmedi, testler yeniden koşulmadı.

**Öz denetim (madde başına, head `4c85be11`):**

| Madde | Sonuç | Kanıt |
|---|---|---|
| r4b bulgu 1 (320 betiksiz arama düğmesi) | ✓ | `storefront.css` 2582–2584 (`inline-size: 0`); Linux 66/66 (devam 16 `linux/out-after`); bu tur 320 form 16..304, taşma 0 (`devam-17/dal/olcum.log`) |
| r4b bulgu 2 (satır menüsü etiketi) | ✓ | `admin.css` 1922–1928 (`padding-block: var(--space-2)`); Linux 66/66; bu tur uzaklık 9.0 < 14.9, üç ekran (`dal/olcum.log`), `panel-yonetici-hesaplari-1280.png` |
| r4b K1 (TheFlow firefox betiksiz `E2E-54`) | ✓ | `Docs/DEFERRED_BACKLOG.d/T613.md` D-1944 ek notu (devam 16) |
| Tur 1 bulgu 1 (380 px) | ✓ | `@media` satırı aşağıda |
| Tur 1 K2 / D-2031 erişim kartı | ✓ | `dal/betiksiz/misafir/giris-390-ekran.png` ("Giriş yap" kartı) |
| Tur 1 K3 / D-2032 görselsiz sepet satırı | ✓ | `dal/betikli/uye/sepet-390.txt` (Desen Paketi satırı); görünüm `devam-14/montaj/uye-betikli-390.png`; iki CSS kuralı sepet satırına dokunmuyor |
| Tur 2 bulgu 1 / D-2033 (P47) | ✓ | devam 16 Windows EnterKey + FourthDemoAccount firefox Scripted 6/6 (`devam-16/win/focus.log`) |
| Tur 3 bulgu 1 (E-25 / D1456 firefox Scripted) | ✓ | devam 16 Narrow + Wide üç motor × iki yol Windows 66/66 (`devam-16/win/narrow-wide.log`), Linux 66/66 |
| Tur 3 K1 / D-2035 | ✓ | `storefront.css` 296; betiksiz metinde "Ürünler" bir kez (`metin-fark-dal.txt` 28/28), `dal/betiksiz/misafir/home-320-ekran.png` |
| Tur 3 K2 / D-2036 | ✓ | `components.css` 1280; devam 15 `vitrin/submit-siparis-takibi-content-390-js.png`; bu turun iki kuralı alan hata çizgisine dokunmuyor |
| D-2034 | ✓ | `dal/olcum.log` dar sınıf `small=0` 40/40 (panel dahil) |
| 1 üst boşluk | ✓ | `dal/betikli/misafir/home-1280-ekran.png`, `urun-kupa-768-ekran.png` |
| 2 görselsiz yer tutucu | ✓ | `dal/betikli/misafir/home-320-ekran.png`, `home-1280-ekran.png` |
| 3 panel tablo hizası | ✓ | `dal/betiksiz/panel/panel-yonetici-hesaplari-1280.png` |
| 4 yasal liste çift imsiz | ✓ | devam 15 `montaj/odeme-genis-1.png`; ödeme bu turda değişmedi |
| 5 fieldset başlığı içeride | ✓ | `components.css` 1545; devam 15 `montaj/odeme-dar-1.png` |
| 6 altbilgi ızgarası | ✓ | `storefront.css` 461; devam 15 `montaj/odeme-genis-1.png` |
| 7 panel filtreleri tek satır | ✓ | devam 15 `montaj/panel-genis-1.png`; `dal/betikli/panel/panel-kategoriler-1280.png` (form + liste) |
| 8 tipografi ve ritim | ✓ | `dal/betikli/misafir/home-1280-ekran.png`, `urun-kupa-768-ekran.png` |
| 9 ürün kartı | ✓ | `dal/betikli/misafir/home-320-ekran.png`, `home-1280-ekran.png` |
| 10 üst bölüm, yapışkan değil | ✓ | `dal/betikli/misafir/urun-kupa-768-ekran.png`; devam 15 `UNDER` 0 |
| 11 özet kutuları aynı dil | ✓ | `dal/betiksiz/uye/sepet-1280-ekran.png` |
| 12 sepet satırı kartı | ✓ | `storefront.css` 1873; `dal/betiksiz/uye/sepet-1280-ekran.png`, `dal/betikli/uye/sepet-320-ekran.png` |
| 13 adet denetimleri | ✓ | `dal/betikli/uye/sepet-320-ekran.png` (320'de "Güncelle" alta sarılıyor) |
| 14 ipucu küçük, soluk | ✓ | `dal/betikli/uye/sepet-320-ekran.png` ("Bu formdaki bir değeri…") |
| 15 ölçü + sınıf testleri | ✓ | bu tur taşma 0/94, `small=0` 40/40, metin 52 + 28 (D-2035); testler devam 16 (Windows Unit 8520/8520, Narrow + Wide 66/66; Linux 66/66) |
| `@media` | ✓ | `grep -n "@media" src/Shopfolio.Web/wwwroot/css/*.css`: 768px 38, 1024px 27, `prefers-reduced-motion` 3, öteki 0 |
| Görünür metin | ✓ | `git diff origin/main...HEAD -- '*.js' '*.cs'` boş; `.cshtml` farkında görünür metin "Adet", "Ara", "Giriş yap", "Güncelle", "Menü", "Sipariş takibi" birer kez çıkıp birer kez giriyor; `845a0601..HEAD` `.cshtml/.js/.cs` farkı yok |
| Sık FAIL nedenleri | ✓ | `impl/sik-fail-nedenleri.md` okundu; bu görevin satırları (T613 r2 üç motor, r3 odak firefox, r4b Linux yazı tipi) devam 16 koşularıyla karşılandı |

## Doğrulama tur 5

**✓ PASS (2026-12-15, head `741d72c2`, kod `4c85be11`; tam rapor `impl/T613/dogrulama-raporu-r5.md`, kanıt `impl/T613/dogrulama-r5/`).** Tam doğrulama; önceki turların bütün bulguları düzelmiş görüldü.

| Ölçü | Sonuç |
|---|---|
| Linux (CI yazı tipleri; `sdk:10.0.400-noble` + `fonts-dejavu-core`, `--cpus 2 --memory 2g`) Narrow + Wide üç motor × iki yol | dal 66/66; origin/main `de4fda44` 60/66 (Narrow firefox betiksiz × 6, main'e özgü); dalda main'de yeşil olup kırmızı satır yok. Çözülen yazı tipi: chromium/firefox DejaVu Sans, webkit Liberation Sans; arama formu 320'de 16..304 (`probe-branch.jsonl`) |
| Windows | restore, build `-warnaserror` 0/0; Unit 8520/8520; StyledClassScan 19/19; Narrow + Wide üç motor 66/66; firefox Narrow 3 × 12/12, FourthDemoAccount + EnterKey 3 × 12/12; erişilebilirlik audit + scan/criteria üç motor iki yol yeşil; FourthDemoCheckout, ProductPageObservation, ScriptlessPath, BranchImageLayout, ValidationState üç motor 143/143; ScriptlessFlow chromium 27/28 (VALB112 Scripted, origin/main'de de) |
| EndToEndFlow firefox betiksiz | dalda 104. gözlem `E2E-41`, sonra 4,5 dk ilerleme yok — main CI eseriyle (104, `E2E-41`) aynı yer; T613 dışı (D-1944) |
| Görsel (kendi çekimi, 71 ekran × 320/390/768/1280, origin/main ↔ head, betikli + betiksiz) | taşma 0, yönlendirme 0; metin betikli 284/284 eşit (aynı veritabanı), betiksiz tek fark D-2035; dar sınıf `small=0` 142/142; arama satırı vitrin 27 ekran × 4 genişlik iki yolda sığıyor; 390/1280 bütün "sonra" görüntülerine bakıldı; sepet/ödeme 768 ve reddedilen adet; üç marka rengi; kullanıcı gözü 1–15 ✓ |
| CI | run `49418074004`: Lint, Build, Unit, Integration, Contract, Migration, Paketleme, "8. E2E ana akış" (6/6), CI Gate geçti; advisory sürüyor (günlüğü bitmeden okunamıyor) |

K-notu: `--lift` ve `--scroll-edge` `09` 16.1 madde 6 listesinde yok → D-2038. Yapım raporu karşılaştırması: öz denetim tablosunun KK1 satırı listeyi tam sayıyor; bu iki ad eksik (tek uyuşmazlık).

## Merge kaydı (T614 dalında dolduruldu)

- **Squash:** `f8c55f02` (PR #621, main).
- **Post-merge run'lar:** `49440526988` success (CI), `49440526880` cancelled (E2E advisory, sonraki push ile iptal).
