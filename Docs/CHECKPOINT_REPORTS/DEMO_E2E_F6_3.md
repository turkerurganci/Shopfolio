# Shopfolio — Üçüncü uçtan uca demo bulguları (F6)

> **Kaynak:** 2026-12-04 tarihli, boş kurulumdan başlayan üçüncü tarayıcı demosu (T609 sonrası main `4e83a02f`); depo dışı iki dosyadan aktarıldı: `demo3-duzeltme-plani.md` (bulgular ve düzeltme planı) ve `demo3-log.md` (56 adımlık gözlem kaydı). Adım numaraları kaynaktaki gibi korunur.
> **Karar:** bulguların T610'a toplanması K-1656'da, kapsam sınırı (gözlemler) K-1657'dedir ([`PRODUCT_DISCOVERY_STATUS.md`](../PRODUCT_DISCOVERY_STATUS.md)); task `11 §5` F6 — T610. İkinci demonun kaydı: [`DEMO_E2E_F6_2.md`](DEMO_E2E_F6_2.md).

## Bölüm A — Demo bulguları ve düzeltme planı (`demo3-duzeltme-plani.md`)

Demo: main `4e83a02f` (T609 sonrası), boş kurulumdan 56 adım; kayıt `demo3-log.md`. İkinci demonun bulguları (Y1–Y3, P2-1…19)
tek tek denendi.

### 1. İkinci demo bulgularının durumu

- **Düzeldi:** Y1, Y3, P2-1…P2-19'un hepsi (P2-14 yeniden üretilemedi; P2-1 kuralına göre — geri ödemesi hiç başlamamış dijital/hizmet
  kalemi tutar bazlı geri ödeme için listede kalır).
- **Kısmen:** Y2 — ürünün yan sütundaki yayın düğmesi kaydedilmemiş görseli artık kaydediyor; ama aşağıdaki iki yol hâlâ görseli kaybediyor.

### 2. P1 (kalan)

#### Y2-kalan · Kaydedilmemiş galeri görseli öteki yayın düğmelerinde kayboluyor
- **Görülen (adım 15):** Yeni üründe galeriye görsel yüklenir, Kaydet'e basılmaz; ürün yayını için önce varyant gerektiğinden **varyant
  satırındaki** "Yayına al"a basılır → "Kaydedildi" çıkar, görsel gider (`product_images` 0 satır). İki denemede aynı. Varyant satırının
  "Taslağa al" / "Arşive al" düğmeleri de aynı yapıda.
- **Görülen (adım 18):** Kurumsal içerikte (Hakkımızda) galeriye görsel yükle → Kaydet'siz "Yayına al" → görsel kayboluyor; ürün formundaki
  "Formda kaydedilmemiş değişiklikler var; yayın düğmesi önce onları kaydeder." notu burada yok.
- **Kök neden ipucu:** T609 yalnız ürünün yan sütun düğmelerini `form="product-save"` + `formaction=...?handler=SaveProduct` +
  `Input.PublishStatus` ile bağladı (`src/Shopfolio.Web/Pages/Panel/_ProductFormBody.cshtml`, `ProductForm.cshtml.cs` `HasUnsavedEntries`).
  Varyant satırı düğmeleri ve `_ContentFormBody.cshtml` / `ContentForm.cshtml` bu kurala bağlanmadı.
- **Düzeltme yönü:** Kural genel olsun: formda kaydedilmemiş değişiklik varken **her** yayın durumu düğmesi (ürün, varyant, kurumsal içerik)
  önce formu kaydeder ve bunu notla söyler — ya da yüklenen görsel yükleme anında kayda bağlanır. Hangisi seçilirse seçilsin üç yerde aynı.
- **Test:** (1) yeni ürün: görsel yükle → Kaydet yok → varyant "Yayına al" → ürün "Yayına al" → vitrinde görsel var; (2) kurumsal içerik:
  görsel yükle → Kaydet yok → "Yayına al" → vitrinde görsel var. İkisi de ana akış tarayıcı testine (T608) eklenir.

### 3. P3 bulguları (küçük)

| # | Ekran | Bulgu (adım) |
|---|---|---|
| 1 | Başarı mesajı yok | Kurumsal içerik "Yayına al" (18), panel "Ödendi işaretle" (34), müşteri gecikme feshi (38), panel "Müşteriden IBAN iste" (40), müşteri ayıp talebi (42), panel firma iptali (46). Öteki işlemler "Kaydedildi" / "Başarılı: …" gösteriyor |
| 2 | Panel sipariş | Ödeme beklenirken "Tutar ve ödeme kaydı"nda satır adı "Ödenen toplam" (34); ödeme yokken "Sipariş toplamı" gibi bir ad olmalı |
| 3 | Panel + müşteri sipariş | Kargo sözü kalkınca (fesih, kapanış, teslim) boş "Teslimat" başlığı kalıyor (39, 50) |
| 4 | Panel sipariş kalemi | "İade malı bekleniyor" başlığı ve hemen altında "İade malı bekleniyor: 1 adet" tekrar (43) |
| 5 | Sepet | Boş sepet metni "Sepetin boş." — "sen" dili; site "siz" diliyle (46; P2-8'in kardeşi) |
| 6 | E-posta | E-posta değişikliği geri alınınca gelen şifre sıfırlama e-postası "Hesabınız için şifre sıfırlama istendi … Bunu siz istemediyseniz dikkate almayın; şifreniz değişmez" diyor; oysa şifre geri almada geçersiz kılındı (48) |
| 7 | Geri alma başarı metni | Hiç bağlanmamış Google girişi için de "Değişiklik süresince bağlanan Google girişi kaldırıldı" yazıyor; cümle yalnız gerçekten kaldırıldıysa çıkmalı (47; koşullu dil yerine koşullu gösterim) |
| 8 | İşlem izi | Telefonlar biçimsiz ("2125550000"), IBAN boşluksuz (52; P2-6'nın kardeşi) |

### 4. Gözlemler (hata değil; kapsam dışı)

E-postalar 20–60 sn gecikmeli (outbox) · duyuru bağlantısı sitenin kendi sayfası için de tam adres istiyor · fesih ekranı geri ödenecek
tutarı göstermiyor · dışa aktarmada dijital/hizmet kaleminde "Kargoya verme tarihi" teslim işareti tarihiyle dolu · fesih/cayma/ayıp
geri ödemeleri dışa aktarmada yok (Post-MVP parkında) · otomatik iptal edilen misafir siparişi üyelikte hesaba düşmüyor · davet kabulü
aynı tarayıcıdaki yöneticinin oturumunu kapatıyor.

### 5. Düzeltme planı (F6, sıradaki boş numara T610)

**Sahip yerine karar (ikinci demodaki sahip kararıyla aynı düzen): bütün bulgular tek task'ta — T610; onay beklenmez.** T610 Y2-kalan ve
P3-1…8'i kapsar; her bulgu için önce kırmızı test; ana akış tarayıcı testine iki Y2 senaryosu eklenir. Stok ve geri ödeme kuralına
dokunmaz (bildirim, etiket, metin, görsel kaydı); sipariş sayfalarına dokunduğu için doğrulama güvenli tarafta tutulur.
Sonra dördüncü demo (baştan); temiz biterse playbook öğrenim listesi sahiple konuşulur, ardından F6 kapısı.

## Bölüm B — Adım kaydı (`demo3-log.md`)

Boş kurulumdan aynı hikâye (`demo-plan.md`, adım sırası `demo2-log.md`). "İkinci demo" sütunu oradaki bulgunun (Y1–Y3, P2-1…19)
şimdi düzelip düzelmediğini söyler. "Yeni sorun" önceki iki demoda görülmeyen hata ya da tutarsızlıktır.

| # | Ekran | Eylem | Gözlenen | İkinci demo bulgusu → şimdi | Yeni sorun |
|---|---|---|---|---|---|
| 0 | terminal | Boş kurulum, `admin create-admin` | "Yönetici hesabı açıldı."; libgssapi hatası yok | — | — |
| 1 | E-01 | Boş vitrin | "localhost" (marka/firma yok — beklenen) | — | — |
| 2–3 | E-29, E-31 | Yanlış şifre, doğru şifre, panel ana sayfası | "E-posta adresi ya da şifre hatalı."; e-posta kalır, şifre silinir; uyarı + kurulum listesi + 6 sayaç | — | — |
| 4 | E-44 | Önce boş kaydet, sonra tüzel kişi tam | İkisinde de "Kaydedildi"; "Firma kimliğinin zorunlu alanları: Tamam"; "Satış kapalı değil: Tamam" | — | — |
| 5 | E-45 | Havale IBAN'sız → geçersiz IBAN → geçerli | Kutu işaretlenince etiket "IBAN (zorunlu)"; "IBAN geçerli bir IBAN olmalıdır."; hata sonrası kutu işaretli; "Satış yalnız havaleyle açık" | — | — |
| 6 | e-posta | IBAN bildirimi | Konu "Demo Atölye: Havale IBAN'ı girildi", gövde başlığı "Demo Atölye" | P2-7 "localhost:" → **düzeldi** | — |
| 7 | E-46 | Kargo 89,90 / 750 / 150; iade adresi | Kayıttan sonra alan "89,90"; iade adresi eksiği kalktı | P2-16 "89,9" → **düzeldi** | — |
| 8 | E-47 | Aydınlatma: yer tutuculu yayın → hata; doldur → yayın | "Metin içinde doldurulmamış köşeli…"; konum alanı korunuyor; yayın sürüm 1 | — | — |
| 9 | E-47 | Çerez politikası (ödeme çerçevesi yer tutucusu doldurularak) yayına al | Satış açıldı; panel uyarısı ve liste kalktı | — | — |
| 10 | E-01 | Marka yokken vitrin | "Demo Atölye", firma kimliği altbilgide, telefon "0212 555 00 00" | — | — |
| 11 | E-43 | Ad, logo, simge, renk #B5452F | "Kaydedildi" bildirimi | — | — |
| 12 | E-34 | Seramik, Ev Tekstili; Seramik > Kupalar, Tabaklar | "Kaydedildi"; "yayında ürünü olmadığı için menüde görünmüyor" | — | — |
| 13 | E-33 | Boş formdan Renk (Mavi/Yeşil) seçenekli kupa; önce üretim yeri boş | Etiket "Üretim yeri (zorunlu)"; tip Dijital/Hizmet seçilince "(isteğe bağlı)", Fiziksel'e dönünce "(zorunlu)"; "Varyant ekle" ile eklenen satırda Renk kutusu (Mavi/Yeşil) hemen var; hata sonrası girdiler korunuyor; kayıtta "Kaydedildi" | P2-14 → **düzeldi** (yeniden üretilmedi); P2-15 → **düzeldi**; P2-10 (ürün kaydı) → **düzeldi** | — |
| 14 | E-33 | Galeriye görsel yükle | "Görsel yüklendi" bildirimi; yan sütunda "Formda kaydedilmemiş değişiklikler var; yayın düğmesi önce onları kaydeder." | P2-10 (görsel yükleme) → **düzeldi** | — |
| 15 | E-33 | Görsel yüklendikten sonra Kaydet'e basmadan **varyant satırındaki** "Yayına al" (yeni üründe ürün yayını için önce varyant yayını gerekir) | Varyant yayına alındı, "Kaydedildi" çıktı; **görsel kayboldu** (galeri boş, `product_images` 0 satır). İkinci denemede de aynı. Yükle → **ürünün** yan sütundaki "Yayına al" ise görseli kaydediyor | **Y2 → kısmen**: yalnız ürünün yayın düğmesi kaydediyor; varyant satırının yayın/taslak düğmeleri kaydedilmemiş görseli sessizce atıyor. Yeni üründe doğal sıra (önce varyant, sonra ürün) yine görseli kaybettiriyor | — |
| 16 | E-33 | Tabak, indirimli örtü (%15), kırlent (stok 1), isme özel kupa (istisna, 7 gün), dijital paket (zip), hizmet (21 gün) — hepsi yükle → Kaydet → varyant → ürün | Hepsi yayında, görselli; dijitalde stok gizli, "Yüklendi: desen-kaliplari.zip (211,7 KB)"; hizmette etiket "Kontenjan" | — | — |
| 17 | E-35 | %10 HOSGELDIN10; sabit 50 TL asgarisiz → hata; 500 ile kayıt | "Asgari sepet tutarı boş olamaz."; hata sonrası girdiler korunuyor; "Kaydedildi" | — | — |
| 18 | E-41 | Hakkımızda (3 paragraf), hizmet (iki kupaya bağlı), SSS, şube, duyuru | Hepsi yayında. Düzenleme başlıkları kaydın adı ("Kurumsal Hediye Üretimi", "Kargo ne kadar sürede gelir?", "Moda Atölyesi") | P2-19 (başlık) → **düzeldi** | **YENİ (Y2'nin kardeşi): Hakkımızda'da galeriye görsel yükleyip Kaydet'e basmadan "Yayına al" denince görsel kayboluyor**; uyarı da yok (ürün formundaki "kaydedilmemiş değişiklik" notu burada yok). Kurumsal içerikte "Yayına al" sonrası başarı mesajı yok (ürün varyantında "Kaydedildi" çıkıyor) |
| 19 | E-42 | Mağaza öncelikli, Instagram şemasız → hata, düzelt; WhatsApp | "Bağlantı http:// ya da https:// ile…"; girdiler korunuyor; "Kaydedildi" | — | — |
| 20–21 | E-01 | Ziyaretçi ana sayfası | Duyuru bandı, Instagram/WhatsApp, menü, 7 ürün görselli, indirim rozeti (340/400 TL, %15), kurumsal bant; `--brand-color` #B5452F | — | — |
| 23 | E-04 | İsme özel kupa, renkli kupa | "Cayma hakkı yoktur: tüketicinin istekleri…", "7 iş günü içinde kargoya verilir"; kupada görsel, Renk seçimi, paragraflar ayrı | — | — |
| 24–26 | E-08/E-10/E-11 | Hizmet sayfası, iletişim formu (Zeynep, "Ürün hakkında"), 404 | Hizmette "İlgili ürünler" (2 kupa); 404 dönüş yolları | — | — |
| 27 | E-20/E-21/E-22 | Kısa şifre → hata; kayıt; doğrulama bağlantısı → düğme; giriş | "Şifre en az 10 karakter…" (ad/e-posta korunuyor); "Doğrulama bağlantısını … gönderdik"; "Hesabınız açıldı…" | — | — |
| 28 | E-26 | Adres ekle | "Kaydedildi"; telefon "0532 555 11 22" | — | — |
| 29 | E-12 | Yeşil kupa ×2, örtü, tabak | "Ürün sepete eklendi"; küçük resimler 64 px; 1.020 TL, kargo ücretsiz | — | — |
| 30 | E-13 | Ödeme adımı ilk açılış; kupon; kutusuz onay → hata; onay | **İlk açılışta** ÖBF: "Teslimat bilgileri: Ayşe Yılmaz, 0532 555 11 22, Ihlamur Sok. No: 5 D: 3, Beşiktaş / İstanbul", fatura dolu; MSS "ALICI: Ayşe Yılmaz"; kupon -102 TL; iki onay hatası; hata sonrası kupon korunuyor | **Y3 → düzeldi**; P2-6 (ÖBF telefonu) → **düzeldi** | — |
| 31 | E-14/E-16/E-12 | Teyit, sipariş sayfası, sepet | 2026-G3UQLY, 918 TL, son gün 8 Ara; saklanan ÖBF önizlemeyle aynı; sepet notu "Sepetiniz … onayladığınızda …" | P2-8 ("sen" dili) → **düzeldi** | — |
| 32 | E-12/E-13 | Misafir (Mehmet): desen + ders + kırlent → 2026-QYR7ZQ (ödenmedi); sepete tabak ×2, ödemeye geç | "Bu sepet, ödemesi beklenen 2026-QYR7ZQ numaralı siparişinize bağlı; bu onay o siparişi iptal edecek." | — | — |
| 33 | E-14 | İkinci siparişi onayla | 2026-E63UHK (1.410 TL; desen + ders + kırlent + tabak ×2) açıldı; QYR7ZQ "İptal edildi / Ödenmedi"; çökme yok | — | — |
| 34 | E-37/E-38 | Panel liste; G3UQLY ayrıntı; ödendi işaretle (onay penceresi) | Teslimat telefonu "0532 555 11 22"; e-posta geçmişi "Sipariş alındı (B-1)", "Havale/EFT seçildi (B-2)" | P2-6 (panel telefonu) → **düzeldi**; P2-17 → **düzeldi** | (a) Ödendi işaretledikten sonra başarı mesajı yok (ikinci demo adım 34c'de yazılmıştı ama P2-10 listesine girmemişti). (b) Ödeme beklenirken "Tutar ve ödeme kaydı"nda satır adı "Ödenen toplam: 918 TL" (henüz ödenmedi) |
| 35–36 | E-38 | Kargo "abc" → hata; "YK 123456789" → onay → kargoda; teslim 10 Ara → hata; 4 Ara → teslim | "Takip numarası en çok 64 karakter…"; "Teslim tarihi ileri bir tarih olamaz." | — | — |
| 37 | E-38, e-posta, E-16 | E63UHK ödendi (dijital uyarılı onay sayfası); misafir sayfası; indir | E-postada "Dijital ürününüz indirmeye hazır"; dijital kalemde yalnız "Teslim işareti / 4 Aralık 2026"; "Kalan indirme hakkı: 5" → 4 | P2-3 (tekrar + "açık: 0 adet") → **düzeldi** | — |
| 38 | E-17 | E63UHK 31 gün geriye; misafir gecikme feshi (tabak ×2, kırlent), IBAN, onay | "Teslim edilmeyen 3 ürün için sözleşme feshedilecek; … 14 gün içinde IBAN'ınıza…"; müşteri sayfasında iade teslim alma yok | — | Fesihten sonra başarı mesajı yok (küçük) |
| 39 | E-38 | Panel: hizmet açıkken fesih sonrası; iki geri ödemeyi işle; hizmeti tamamla | **"İade malı bekleniyor / İade malını teslim al / Stoğa ekle" yok**; stok tabak 17 → 19, kırlent 0 → 1 (tek artış); "Kargoya verme sözü" kalktı, "Hizmetin ifa süresi" bir kez; geri ödemeler işlendi → "Kargolanmadan kapandı / Kısmen geri ödendi" | **Y1 → düzeldi**; P2-2 (panel) → **düzeldi** | Söz kalkınca panelde ve müşteri sayfasında **boş "Teslimat" başlığı** kalıyor (küçük) |
| 40 | E-38/E-16 | "Müşteriden IBAN iste" seçenekleri; dijital kaleme IBAN iste; misafir sayfası | Geri ödemesi biten tabak/kırlent listede yok; dijital ve hizmet listede (hiç geri ödemesi olmamış — tasarım: tutar bazlı geri ödeme için açık); istek kabul edildi, müşteriye "IBAN bilgisi gerekli" gitti. Misafir sayfası "Kargolanmadan kapandı / Kısmen geri ödendi", "Geri ödemeler: 360 TL … Sofra Tabağı (2 adet)", "300 TL … Nakışlı Kırlent"; kargo sözü yok | P2-1 → **düzeldi** (kuralına göre); P2-2 (müşteri) → **düzeldi** | IBAN isteğinden sonra panelde başarı mesajı yok (küçük) |
| 41 | E-18 | Ayşe giriş; G3UQLY teslim edilmiş sipariş; kupa ×1 cayma (IBAN), onay penceresi | Teslim edilmiş siparişte kargo sözü yok (yalnız kargo bilgisi); cayma sonrası "Başarılı: Kaydedildi" | P2-2 (teslim sonrası söz) → **düzeldi**; P2-10 (cayma) → **düzeldi** | — |
| 42 | E-19 | Tabak için ayıp talebi | Kalem başına "Ayıplı adet: 1" (kupada cayma sonrası açık adet 1); talep "Açık" | — | Talep gönderildikten sonra başarı mesajı yok (küçük) |
| 43 | E-16/E-38 | Müşteri "IBAN'ı düzelt"; panel kupa iadesini teslim al → Stoğa ekle → 225 TL işle; "Müşteriden IBAN iste" seçenekleri | Müşteride "Başarılı: Kaydedildi"; IBAN isteği listesinde geri ödemesi biten kupa yok | P2-10 (müşteri IBAN kaydı) → **düzeldi**; P2-1 → **düzeldi** | Panel kaleminde "İade malı bekleniyor" başlığı ve hemen altında "İade malı bekleniyor: 1 adet" tekrar (küçük) |
| 44 | E-38 | Ayıplı tabağı teslim al → IBAN iste → müşteri IBAN girer → 162 TL işle; E63UHK'de tutar bazlı 1.000 TL → hata; ayıp talebini çöz | "Tutar sıfırdan büyük olmalı … aşmamalı. **Geri ödenebilecek en çok tutar: 750 TL.**"; talep çözüldü ("Yeniden aç") | P2-4 → **düzeldi** | — |
| 45 | E-39/E-40 | Talepler; iletişim talebi; telefon; e-posta ile cevapla; kapat | Telefon "0533 555 12 34"; `mailto:` bağlantısı; "Talep kapatıldı" | P2-6 (talep telefonu) → **düzeldi** | — |
| 46 | E-12/E-38 | Ayşe boş sepet; yeni sipariş 2026-HPJX2M (kupa, 339,90 TL); panelden ödenmeden firma iptali | "İptal edildi / Ödenmedi"; iptalden sonra işlemsiz ipucu yok | P2-5 → **düzeldi** | Boş sepet metni "**Sepetin** boş." — hâlâ "sen" dili (P2-8'in kardeşi, küçük) |
| 47 | E-31/E-32, e-posta | Ayşe e-posta değişikliği (yeniden doğrulama → yeni adres doğrulama); eski adrese bildirim; "Bu değişikliği ben yapmadım" → onay ekranı → geri al | Bildirim e-postası geldi (geri alma bağlantısı, 7 gün); geri alma başarı metni koşulsuz: "hesabın şifresi geçersiz oldu ve bu adrese bir şifre sıfırlama bağlantısı gönderildi"; siparişler hesapta kaldı | P2-9 → **düzeldi** | Başarı metni hiç bağlanmamış Google girişi için de "Google girişi kaldırıldı" diyor (gözlem) |
| 48 | e-posta, E-33 | Geri alma sonrası gelen şifre sıfırlama bağlantısı; kısa şifre; yeni şifre; eski adresle giriş | Kısa şifre: "en az 10 karakter …" hatası; yeni şifre kuruldu, "bütün oturumlar kapatıldı"; ayse@demo.test ile giriş, iki sipariş listede | — | Sıfırlama e-postası "Hesabınız için şifre sıfırlama istendi … Bunu siz istemediyseniz dikkate almayın; **şifreniz değişmez**" diyor; oysa şifre geri almada zaten geçersiz kılındı (çelişkili, küçük) |
| 49 | E-30, E-34 | Mehmet (misafir) kayıt → doğrulama e-postası → "E-postamı doğrula" → giriş | "Hesabınız açıldı. … önceki misafir siparişleriniz varsa Siparişlerim'de görünür."; Siparişlerim'de E63UHK ("Kargolanmadan kapandı / Kısmen geri ödendi") | — | — (otomatik iptal edilen QYR7ZQ hesaba düşmüyor; ikinci demodaki gözlemle aynı) |
| 50 | E-31 | Mehmet "Hesabı sil" → yeniden doğrulama → onay ("geri alınamaz") → sil; sipariş takibinden E63UHK | "Hesabınız silindi" sayfası; "Hesabınız silindi" e-postası geldi; sipariş takibi numara + e-postayla siparişi açtı | — | — |
| 51 | P-?? Yönetici hesapları | Zeynep'i davet et → davet e-postası → hesabı aç (e-posta salt okunur) → Zeynep giriş → çıkış → yönetici giriş → "Yöneticiyi kaldır" (onay penceresi) | "Davet gönderildi" / davet listesi son gün; "Hesabınız açıldı…"; Zeynep panelde "(siz)"; "Yönetici kaldırıldı" | — | — |
| 52 | P-?? Hesabım, İşlem izi | Yönetici e-posta değişikliği (yeniden doğrulama → yeni adres → doğrulama bağlantısı); işlem izi üç sayfa | Yeniden doğrulamada **"Vazgeç" var**; işlem izinde iki ayrı olay: "Yönetici e-postası için değişiklik istedi" ve "Yönetici e-postasını değiştirdi"; değerler okunur: "Yayın durumu: Taslak → Yayında", "Marka adı: — → Demo Atölye; Logo: — → yüklendi", "İade ili: — → İstanbul", "Tutar: 162 TL", "Geçiş: Kargolanmadan kapanış" | P2-19 (Vazgeç) → **düzeldi**; P2-12 → **düzeldi**; P2-11 → **düzeldi** | İşlem izinde telefonlar biçimsiz ("2125550000", "2125550001") ve IBAN boşluksuz (P2-6'nın kardeşi, küçük) |
| 53 | P-?? Satış özeti | Varsayılan dönem (5 Kas – 4 Ara) | Sipariş 1, ciro 918 TL ("geri ödemeler düşülmez"), iptal ve iade 2, ödeme tamamlama %33,3 (1/3), iletişim talebi 1, kargo sözü "Değerlendirilemez", iptal-iade oranı %100 (1/1); en çok satanlar kupa 2 / 450 TL, örtü 306 TL, tabak 162 TL (kupon sonrası) | — | — (E63UHK 31 gün geriye alındığı için dönem dışında; beklenen) |
| 54 | P-?? Dışa aktarma | Siparişler CSV, 1 Kas – 4 Ara | 7 kalem satırı (G3UQLY 3, E63UHK 4); son sütunlar "Geç ödeme tarihi / tutarı / **Geç ödeme iadesi** tarihi / tutarı"; kupon payı ve KDV satır başına doğru | Gözlemdeki yanıltıcı "Geri ödeme" sütun adı → **düzeldi** | Dijital ve hizmet kaleminde "Kargoya verme tarihi" dolu (teslim işareti tarihi; gözlem); fesih/cayma/ayıp geri ödemeleri dosyada yok (tasarım, gözlem) |
| 55 | P-?? Ürün formu, E-05 | Kırlent stoğu 1 → 0, Kaydet; ürün sayfası; varyant satırında "Arşive al"; ürünü "Arşive al"; ürün sayfası | "Kaydedildi" bildirimi; vitrinde "Tükendi", sepete ekleme yok; varyant arşiv hatası "**yayında kalan son varyantı**. Önce ürünü taslağa ya da arşive alın."; ürün arşivde, "Kaydedildi"; vitrinde "Bu ürün artık satılmıyor" | P2-18 → **düzeldi**; P2-10 (ürün kaydı, arşiv) → **düzeldi** | — |
| 56 | P-?? Firma kimliği ve satış, E-05 | "Satışı geçici olarak kapat" (onay penceresi) → durum satırları; vitrinde tabak; "Satışı yeniden aç" | "Satış kapalı / Satış geçici olarak kapatıldı."; satır "Satış kapalı değil: **Eksik: satış geçici olarak kapatıldı**"; "Anahtar tek başına satışı açmaz…" notu; ürün sayfasında "Satış şu anda kapalı.", sepete ekleme yok; yeniden açınca bütün satırlar "Tamam" | P2-13 → **düzeldi** | — |

**Sonuç:** Y1, Y3 ve P2-1…19 düzeldi; Y2 kısmen (adım 15, 18). Yeni küçük bulgular P3-1…8 ve plan: `demo3-duzeltme-plani.md`.
