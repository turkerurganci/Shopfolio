# Shopfolio — Dördüncü uçtan uca demo bulguları (F6)

> **Kaynak:** 2026-12-05 tarihli, boş kurulumdan başlayan dördüncü tarayıcı demosu (T610 sonrası main `f69443a0`); depo dışı üç dosyadan aktarıldı: `demo4-duzeltme-plani.md` (bulgular ve düzeltme planı), `demo4-log.md` (56 adımlık gözlem kaydı) ve `demo4-bicimsiz-siniflar.txt` (CSS kuralı olmayan sınıflar). Adım numaraları ve bulgu adları kaynaktaki gibi korunur. Ekran görüntüleri (390 ve 1280 px) depoya girmez.
> **Karar:** bulguların T611'e toplanması K-1661'de, kapsam sınırı (gözlemler) K-1662'dedir ([`PRODUCT_DISCOVERY_STATUS.md`](../PRODUCT_DISCOVERY_STATUS.md)); task `11 §5` F6 — T611. Üçüncü demonun kaydı: [`DEMO_E2E_F6_3.md`](DEMO_E2E_F6_3.md).

## Bölüm A — Demo bulguları ve düzeltme planı (`demo4-duzeltme-plani.md`)

Demo: main `f69443a0` (T610 sonrası), boş kurulumdan 56 adım; kayıt `demo4-log.md`. Bu turda her ekranın **görünüşüne** de bakıldı
(önceki üç demoda ağırlık metin ve davranıştaydı; yerleşim eksikliği o yüzden görülmemişti).

### 1. Üçüncü demo bulgularının durumu

Y2-kalan ve P3-1…8'in **hepsi düzeldi** (ekranda denendi).

### 2. P1 — G1 · Ekranların yerleşim biçimi yazılmamış

- **Görülen:** İşaretlemede kullanılan 694 CSS sınıfının **273'ünün hiçbir kuralı yok** (sayfa sayfa liste: `demo4-bicimsiz-siniflar.txt`; araç:
  `node araclar/unstyled-classes.js <Shopfolio.Web klasörü>`). Ekranlar ham, tek sütun liste olarak çiziliyor; `04` §2.1.2 ve ekranların
  "Responsive notları" geniş sınıfta (1024 px ve üstü) iki sütun istiyor. Görüntüler: `demo4-ekranlar/` (1280 ve 390 px).
- **En ağırı:** E-12 sepet (5.12.18) · E-13 ödeme adımı (5.13.32: özet sağda ve görünür kalır; dar ve orta sınıfta katlanmış özet satırı) · E-14 teyit ·
  E-16 sipariş sayfası (5.16.21) · E-17, E-18, E-19 işlem ekranları · E-33 ürün formu (9.5, 9.5.24: yayın durumu yan sütunda; dar sınıfta başta) ·
  E-37 panel sipariş ayrıntısı (9.9.42: solda işin, sağda kaydın bölümleri; adres düzeltme formları kalemlerden önce gelmez).
- **Daha hafif:** E-31 uyarılar ve kurulum listesi · onay sayfası · müşteriden beklenenler · ulaşmayan e-postalar · E-06 · E-10 · E-15 · E-26 · E-45 · E-46 · E-49.
- **Ortak parçalar (bir kez düzelir, her yerde görünür):**
  1. Sınıfsız düğmeler: `src/Shopfolio.Web/Infrastructure/Forms/ConflictControls.cs` `Button` sınıf vermiyor → E-33, E-35, E-41, E-42, E-43, E-44, E-45, E-46'nın asıl
     "Kaydet" düğmesi tarayıcının gri düğmesi. "Paylaş" ve ödeme adımındaki "Sepete dön" de öyle.
  2. Alanlar arası ve alan ile düğme arası boşluk yok (E-20, E-25, E-30, E-33, E-41, E-46, E-49 …).
  3. Onay kutusu ve seçenek düğmeleri: ödeme adımında çok büyük; E-45'te "Havale/EFT açık" kutusu etiketinden kopuk; E-46'da il kutusu satır sonunda adından ayrılıyor.
  4. Tablolar: sütunlar eşit genişlikte, sipariş numarası, tutar ve e-posta ortadan kırılıyor (E-27, E-35, E-36, E-52); E-33 varyant tablosunda başlık ortada hücre solda.
  5. Altbilgide yasal bağlantılar dikeyde birbirinden kopuk; adreste ilçe ile il arasında ayraç yok. Ürün sayfasında kırıntı yolu hizasız; E-03'ün başlığı çerçeveye yapışık.
  6. Yasal metinlerde listeler madde işaretsiz; E-13'te dört maddelik işlem rehberi tek paragraf.
  7. E-51'de "Değerlendirilemez" kutudan taşıyor; "Özel aralık" alanları seçilmeden de açık. E-41'de yayın durumu rozeti iki kez.
  8. "Bu formdaki bir değeri değiştirmek sayfayı kendiliğinden günceller." notu erişilebilirlik kuralıdır, **kalır**; ama gövde metni gibi değil, alanın yanında küçük ipucu gibi durur.
- **Nöbetçi test (tekrarını önler):** işaretlemede geçen her sınıfın en az bir CSS kuralı olduğunu ölçen mimari test. Kuralı gerekmeyen sınıf
  işaretlemeden kaldırılır ya da gerekçesiyle izin listesine girer.

### 3. P2 bulguları

| # | Ekran | Bulgu (adım) |
|---|---|---|
| P4-1 | E-43, E-13 | Metin alanında Enter asıl işlemi çalıştırmıyor: Marka'da "Logoyu yükle" çalışıyor (10–11; D-1951). Ödeme adımının adres alanında Enter denenmedi; aynı kural orada da ölçülür. Kuponda Enter kuponu uygular, doğru |
| P4-2 | E-33 | Taslak ürünün adı boşaltılıp kaydedilince girilenler gidiyor, boş "Yeni ürün" formu çıkıyor (16; D-1947). Beklenen: aynı ürünün formu, girilenler yerinde, alan hatası |
| P4-3 | E-37, E-47 | Başarı mesajı yok: yasal metni yayına alma (8–9), kargoya ver, teslim edildi (34–37), tamamlandı, geri ödemeyi işle (38–40), iade malını teslim al, stoğa ekle (43), ayıbı çözüldü işaretle, tutar bazlı geri ödeme (44). **Kural genel:** E-37'nin başarılı **her** işlemi ve yasal metnin yayını "Kaydedildi" der; işlemler tek tek değil, hepsi birden sayılarak ölçülür |
| P4-4 | E-13 | Kayıtlı adres seçiliyken boş "zorunlu" yeni adres alanları açık; "Yeni adres" seçilince açılmalı (29–33) |

### 4. P3 bulguları (küçük)

| # | Ekran | Bulgu (adım) |
|---|---|---|
| P4-5 | E-13 | Özet satırı "El Yapımı Kupa × 2 500 TL" okunamıyor; adet ile tutar ayrılmalı (29–33) |
| P4-6 | E-37 | "Kargo bilgisini düzelt" ve "Teslim tarihini düzelt" alanları kayıttaki değerle dolu gelmiyor; adres düzeltme dolu geliyor (34–37) |
| P4-7 | E-25 | "Hesabı sil" için yeniden doğrulamadan sonra sayfanın başına dönülüyor; silme onayı altta, ekranda görünmüyor (49–50) |
| P4-8 | E-43 | "Marka adı girilene kadar sitenin alan adı gösterilir" yazıyor; vitrin işletme adını gösteriyor (10–11). Metin gerçeği söylemeli |
| P4-9 | Formlar | Telefon alanları "2125550000" gösteriyor; öteki yerlerde "0212 555 00 00" |
| P4-10 | E-04 | "Bu ürün zaten sepetinde" — "sen" dili; "sepetinizde" (P3-5'in kardeşi; `02`, `04`'teki alıntılar da) |
| P4-11 | E-52 | "İade malını teslim aldı" satırı ürünü söylemiyor; iki kalemde iki eş satır (52) |
| P4-12 | E-47 | Durum satırında "Henüz yayına alınmadı" iki kez (8–9) |

### 5. Gözlemler (hata değil; kapsam dışı)

Havale siparişinden sonra ürünler ödeme onaylanana kadar sepette kalır (`02` sepet kuralı) · aynı siparişte bekleyen IBAN ikinci geri ödemede yeniden istenmez ·
E-postalar 20–60 sn gecikmeli · üçüncü demonun gözlemleri (`demo3-duzeltme-plani.md` §4) sürer.

### 6. Düzeltme planı (F6, sıradaki boş numara T611)

**Sahip yerine karar (ikinci ve üçüncü demodaki düzenle aynı): bütün bulgular tek task'ta — T611; onay beklenmez.** Sıra: (1) nöbetçi test kırmızı,
(2) ortak parçalar, (3) ekranlar — müşteri tarafı önce, (4) P4-1…12. Para, stok ve durum kuralına dokunulmaz.
**Ölçü görüntüdür:** her biçimlenen ekran 390, 768 ve 1280 px'te açılıp ekran görüntüsüyle kendi "Responsive notları"na karşı bakılır.
Sonra beşinci demo (baştan); temiz biterse playbook öğrenim listesi sahiple konuşulur, ardından F6 kapısı.

### 7. Playbook öğrenim adayı

Üç demo ve yüzlerce test yerleşimin hiç yazılmadığını görmedi: hepsi metne ve davranışa bakıyordu. Aday kural: arayüz task'ı ekran görüntüsüne
bakılmadan PASS almaz; kullanılan her sınıfın kuralı olduğunu ölçen test ilk arayüz task'ıyla gelir.


## Bölüm B — Demo kaydı (`demo4-log.md`)

Boş kurulumdan aynı hikâye (`demo-plan.md`, adım sırası `demo3-log.md`). "Üçüncü demo" sütunu oradaki bulgunun (Y2-kalan, P3-1…8)
şimdi düzelip düzelmediğini söyler. Bu turda her ekranın **görünüşüne** de (ekran görüntüsüyle) bakıldı; önceki üç demoda ağırlık metin ve davranıştaydı.

| # | Ekran | Eylem | Gözlenen | Üçüncü demo bulgusu → şimdi | Yeni sorun |
|---|---|---|---|---|---|
| 0–3 | terminal, E-29, E-31 | Boş kurulum; yanlış şifre; doğru şifre; panel ana sayfası | Beklendiği gibi; kurulum listesi ve 6 sayaç | — | — |
| 4 | E-44 | Önce boş, sonra tüzel kişi tam kaydet | "Kaydedildi" iki kez; "Firma kimliğinin zorunlu alanları: Tamam" | — | **Görünüş:** kayıt formlarının asıl "Kaydet" düğmesi biçimsiz (tarayıcının gri düğmesi). Kaynak `ConflictControls.Button` sınıf vermiyor; Firma kimliği, Ödeme yöntemleri, Kargo/süreler, Marka, Ürün, Kurumsal içerik, Kupon, Ana sayfa ve menü etkileniyor |
| 5 | E-45 | Geçersiz IBAN → hata; geçerli IBAN | Hata sonrası kutu işaretli; kaydedildi | — | **Görünüş:** "Havale/EFT açık" onay kutusu satırın ortasında, etiketinden kopuk (`field--checkbox` sınıfının biçimi yok) |
| 7 | E-46 | Kargo 89,90 / 750 / 150; iade adresi | Değerler korunuyor, "Kaydedildi" | — | **Görünüş:** alanlar arası boşluk yok; il listesinde onay kutusu satır sonunda adından ayrılıyor |
| 8–9 | E-47 | Aydınlatma (yer tutuculu → hata → doldur) ve çerez politikası yayına | Satış açıldı | — | Yasal metin yayına alınınca **başarı mesajı yok**; metin önizlemesinde listeler madde işaretsiz; durum satırı "Henüz yayına alınmadı" iki kez |
| 10–11 | E-43 | Ad, logo, simge, renk; ad alanında **Enter** | Kaydet çalışıyor | — | (a) **Enter kaydetmiyor, "Logoyu yükle"yi çalıştırıyor** ("Yüklenecek görseli seçin.") — D-1951 ekranda doğrulandı. (b) "Marka adı girilene kadar sitenin alan adı gösterilir: localhost" yazıyor; vitrin o sırada işletme adını ("Demo Atölye") gösteriyor |
| 12 | E-34 | Seramik, Ev Tekstili; Kupalar, Tabaklar | "Kaydedildi" | — | — |
| 13–15 | E-33 | Renk seçenekli kupa; görsel yükle → **Kaydet'siz varyant "Yayına al"** → ürün "Yayına al" | Görsel kalıyor, "Kaydedildi" çıkıyor | **Y2-kalan (ürün) → düzeldi** | **Görünüş:** ürün formunun seçenek, görsel ve varyant bölümleri biçimsiz (dar kutular, etiketler bitişik); "Seçenekler ve varyantlar" tablosunda başlık ortada hücre solda, satır çizgisi yok |
| 16 | E-33 | Tabak, örtü (%15), kırlent (stok 1), isme özel kupa, dijital paket, hizmet | Hepsi yayında, görselli | — | Taslak ürünün adı boşaltılıp kaydedilince girilenler gidiyor, **boş "Yeni ürün" formu** çıkıyor (kayıt duruyor) — D-1947 ekranda doğrulandı |
| 17–19 | E-35, E-41, E-42 | Kuponlar; Hakkımızda, hizmet, referans, SSS, şube, duyuru; mağaza öncelikli ana sayfa, Instagram, WhatsApp | Kurumsal içerik: görsel yükle → Kaydet'siz "Yayına al" → görsel kalıyor, "Kaydedildi" çıkıyor | **Y2-kalan (içerik) → düzeldi**; P3-1 (içerik yayını) → **düzeldi** | **Görünüş:** içerik formunda yayın durumu rozeti iki kez; alanlar arası boşluk yok; kupon tablosunda sözcük ortasından kırılma |
| 20–26 | E-01, E-03, E-04, E-06, E-08, E-10 | Ziyaretçi: ana sayfa, ürün, hizmet, iletişim formu (Zeynep), arama, 404 | Beklendiği gibi | — | **Görünüş:** ürün sayfasında kırıntı yolu hizasız, "Paylaş" düğmesi biçimsiz; arama sayfasının başlığı üst çerçeveye yapışık; altbilgide yasal bağlantılar dikeyde birbirinden kopuk, ilçe ile il arasında ayraç yok |
| 27–28 | E-20, E-21, E-22, E-26 | Ayşe: kısa şifre → hata; kayıt; doğrulama; giriş; adres ekle | Beklendiği gibi | — | **Görünüş:** Kayıt formunda alanlar arası boşluk yok |
| 29–33 | E-12, E-13, E-14, E-16 | Sepet; ödeme adımı; kupon; kutusuz onay → hata; sipariş 2026-HCVC88 (918 TL); misafir Mehmet 2026-ZXVM7Q, sonra 2026-U3A89E (1.410 TL) | İlk misafir siparişi ikincisiyle kendiliğinden iptal; kupon alanında Enter kuponu uyguluyor | — | **Görünüş (en ağırı):** sepet, ödeme adımı, teyit ve sipariş sayfası biçimsiz, tek sütun ham liste; `04` iki sütun istiyor. Ödeme adımında kayıtlı adres seçiliyken boş "zorunlu" yeni adres alanları açık; özet satırı "El Yapımı Kupa × 2 500 TL" okunamıyor; işlem rehberinin dört maddesi tek paragraf; onay kutuları çok büyük; "Sepete dön" biçimsiz |
| 34–37 | E-36, E-37, e-posta | Ödendi işaretle; kargoya ver; teslim edildi; dijital indirme | Ödendi sonrası "Kaydedildi"; ödeme beklerken satır adı "Sipariş toplamı"; teslimden sonra boş "Teslimat" başlığı yok | P3-1 (ödendi), P3-2, P3-3 → **düzeldi** | "Kargoya ver", "Teslim edildi olarak işaretle" sonrası **başarı mesajı yok**. **Görünüş:** panel sipariş ayrıntısı biçimsiz tek sütun; adres düzeltme formları kalemlerden önce geliyor; "Kargo bilgisini düzelt" ve "Teslim tarihini düzelt" alanları dolu gelmiyor |
| 38–40 | E-17, E-37, E-16 | U3A89E 31 gün geriye; gecikme feshi; iki geri ödeme; hizmeti tamamla; IBAN iste | Fesih ve IBAN isteği sonrası "Kaydedildi"; stok bir kez artıyor (TABAK-26 17→19, KIRLENT-45 0→1) | P3-1 (fesih, IBAN isteği) → **düzeldi** | "Geri ödemeyi işle" ve "Tamamlandı olarak işaretle" sonrası **başarı mesajı yok** |
| 41–42 | E-18, E-19 | Ayşe: yeşil kupa ×1 cayma (IBAN); tabak ayıp talebi | Ayıp talebi sonrası "Kaydedildi" | P3-1 (ayıp talebi) → **düzeldi** | **Görünüş:** cayma, ayıp ve fesih ekranları biçimsiz |
| 43 | E-37 | Kupa iadesini teslim al → Stoğa ekle → 225 TL işle | "İade malı bekleniyor" kalem başına bir kez | P3-4 → **düzeldi** | "İade malını teslim al", "Stoğa ekle", "Geri ödemeyi işle" sonrası **başarı mesajı yok** |
| 44 | E-37, E-16 | Ayıplı tabağı teslim al → 162 TL işle (siparişte bekleyen IBAN kullanıldı); ayıp talebini çöz; U3A89E'de 1.000 TL → hata, 150 TL → işlendi | "Geri ödenebilecek en çok tutar: 750 TL." | — | "Çözüldü olarak işaretle" ve "Tutar bazlı geri ödeme yap" sonrası **başarı mesajı yok** |
| 45 | E-38, E-39 | Talepler; iletişim talebini kapat | "Talep kapatıldı" | — | — |
| 46 | E-12, E-37 | Ayşe boş sepet; 2026-UUSAMM; firma iptali | "Sepetiniz boş."; iptal sonrası "Kaydedildi" | P3-1 (firma iptali), P3-5 → **düzeldi** | — |
| 47 | E-25, E-28, e-posta | Ayşe e-posta değişikliği, eski adresten geri alma | Başarı metninde Google cümlesi yok | P3-7 → **düzeldi** | — |
| 48 | e-posta, E-23 | Sıfırlama e-postası; kısa şifre → hata; yeni şifre; giriş | "Hesabınızın e-posta adresi eski hâline döndürüldü ve şifreniz geçersiz kılındı; yeni bir şifre belirlemek için bu bağlantıyı kullanın." | P3-6 → **düzeldi** | **Görünüş:** sipariş geçmişi tablosunda sipariş numarası ve tutar ortadan kırılıyor |
| 49–50 | E-20, E-25, E-15 | Mehmet kayıt → misafir siparişi hesapta; hesabı sil; sipariş takibi | Beklendiği gibi | — | Yeniden doğrulamadan sonra Hesabım sayfasının **başına** dönülüyor; silme onayı sayfanın altında, ekranda görünmüyor |
| 51 | E-49 | Zeynep'i davet et → hesap aç → giriş → kaldır | Beklendiği gibi; onay penceresi var | — | — |
| 52 | E-50, E-52 | Yönetici e-posta değişikliği; işlem izi | Telefon "0212 555 00 01", IBAN boşluklu | P3-8 → **düzeldi** | İşlem izi sütunları eşit genişlikte; e-postalar sözcük ortasından kırılıyor. "İade malını teslim aldı" satırı ürünü söylemiyor (iki eş satır) |
| 53 | E-51 | Satış özeti | Sayılar doğru | — | **Görünüş:** "Değerlendirilemez" kutudan taşıyor; "Özel aralık" alanları seçilmeden de açık |
| 54 | E-53 | Siparişler CSV | 7 kalem satırı, tutarlar doğru | — | — |
| 55 | E-33, E-05 | Kırlent stok 0 → Tükendi; son varyantı arşivle → hata; ürünü arşivle | Beklendiği gibi | — | — |
| 56 | E-44, E-05 | Satışı geçici kapat → yeniden aç | Beklendiği gibi | — | — |

**Telefon genişliği (390 px):** 13 ekranın hiçbirinde yatay taşma yok; ana sayfa, panel ana sayfası ve panel sipariş listesi düzgün. Biçimsiz ekranlar dar sınıfta da biçimsiz.

**Sonuç:** Üçüncü demonun bulguları (Y2-kalan, P3-1…8) **hepsi düzeldi**; işlev hatası az ve küçük. Ama arayüz tamamlanmamış: işaretlemede
kullanılan 694 CSS sınıfının **273'ünün kuralı yok** (`demo4-bicimsiz-siniflar.txt`); ekran görüntüleri `demo4-ekranlar/`. Plan: `demo4-duzeltme-plani.md`.


## Bölüm C — CSS kuralı olmayan sınıflar (`demo4-bicimsiz-siniflar.txt`)

Araç çıktısı: `node araclar/unstyled-classes.js <Shopfolio.Web klasörü>`. Her satır: sayfa (kuralsız sınıf sayısı / sayfada kullanılan sınıf sayısı) ve kuralsız sınıflar. Nöbetçi mimari test (T611 KK1) bu listenin tekrarını önler.

```text
Pages/Account/Addresses.cshtml (4/16): address-card__recipient address-card__place address-card__line address-card__phone
Pages/Account/OrderHistory.cshtml (3/12): order-history__date order-history__items order-history__total
Pages/Account/Profile.cshtml (1/8): account-section
Pages/Index.cshtml (1/14): home-intro__text
Pages/Orders/Tracking.cshtml (4/7): order-tracking form__field form__actions order-tracking__reminder
Pages/Orders/_ConfirmationScreen.cshtml (7/12): order-confirmation__heading order-confirmation__card order-confirmation__form order-confirmation__transfer copy copy-button copy-result
Pages/Orders/_DefectClaimScreen.cshtml (10/17): operation-screen operation-screen__claim operation-screen__name operation-screen__description operation-screen__form operation-screen__buttons operation-screen__items operation-screen__quantity operation-screen__return operation-screen__address
Pages/Orders/_OperationScreen.cshtml (8/14): operation-screen operation-screen__form operation-screen__items operation-screen__quantity operation-screen__name operation-screen__refund operation-screen__fee operation-screen__buttons
Pages/Orders/_OrderDocumentText.cshtml (1/1): order-document__text
Pages/Orders/_OrderIbanForm.cshtml (2/4): order-iban order-iban__reason
Pages/Orders/_OrderPage.cshtml (30/33): order-page order-page__heading order-page__date order-page__expected order-page__transfer order-page__iban copy copy-button copy-result order-page__items order-items order-items__item order-items__name order-items__quantity order-items__open order-items__price order-items__amount order-ite
Pages/Orders/_PaymentFrame.cshtml (1/2): payment-page
Pages/Orders/_WithdrawalScreen.cshtml (11/17): operation-screen operation-screen__chosen operation-screen__fee operation-screen__form operation-screen__items operation-screen__last-day operation-screen__condition operation-screen__return operation-screen__address operation-screen__refund operation-screen__buttons
Pages/Panel/AdminAccounts.cshtml (3/15): admin-accounts admin-accounts__name admin-accounts__action
Pages/Panel/Brand.cshtml (1/13): brand-form
Pages/Panel/Categories.cshtml (1/17): category-tree__actions-label
Pages/Panel/Coupons.cshtml (1/11): coupons__new
Pages/Panel/DataExport.cshtml (1/8): export-responsibility
Pages/Panel/Index.cshtml (7/7): home-warnings home-warnings__item home-warnings__link setup-checklist setup-checklist__list setup-checklist__item setup-checklist__note
Pages/Panel/LegalTexts.cshtml (1/7): legal-texts__row-state
Pages/Panel/Members.cshtml (2/20): member-record__deletion member-record__orders
Pages/Panel/OrderDetail.cshtml (18/22): order-detail__header order-detail__meta order-detail__back order-detail__section order-detail__transfer order-detail__items order-detail__item order-detail__item-name order-detail__exemption order-detail__pending-refund order-detail__claims order-detail__claim order-detail__claim-text orde
Pages/Panel/Orders.cshtml (1/12): request-filter__search
Pages/Panel/PaymentMethods.cshtml (3/8): payment-methods__card field--checkbox payment-methods__state
Pages/Panel/Products.cshtml (2/9): product-search list-search__submit
Pages/Panel/RequestDetail.cshtml (4/12): request-detail__back request-detail__retention request-detail__section request-detail__reply
Pages/Panel/SalesSummary.cshtml (2/22): summary-period summary-period__dates
Pages/Panel/ShippingAndDefaults.cshtml (4/8): province-list province-list__boxes field__error province-list__box
Pages/Panel/_ContentFormBody.cshtml (2/32): content-form__unsaved button--danger
Pages/Panel/_OrderDeliveryFields.cshtml (2/2): order-detail__question order-detail__declaration
Pages/Panel/_OrderDetailCorrections.cshtml (4/7): order-detail__section order-detail__reminder order-detail__question order-detail__declaration
Pages/Panel/_OrderDetailItemSteps.cshtml (7/13): order-detail__section order-detail__warning order-detail__reason-warning order-detail__reminder button--danger order-detail__question order-detail__list
Pages/Panel/_OrderDetailRefunds.cshtml (1/4): order-detail__section
Pages/Panel/_OrderInternalNote.cshtml (2/5): order-detail__note-author order-detail__note
Pages/Panel/_OrderRefundLine.cshtml (2/6): order-detail__refund order-detail__iban-awaited
Pages/Panel/_OrderServicePrimary.cshtml (1/4): order-detail__item-name
Pages/Panel/_ProductFormBody.cshtml (28/33): product-form__heading product-form__type product-form__back product-form__entries product-form__categories product-form__category product-form__options product-form__option product-form__values product-form__value product-form__gallery product-form__image product-form__variant-entries
Pages/Panel/_ProductVariantEntry.cshtml (5/8): product-form__variant-entry product-form__new-variant product-form__stock product-form__variant-file product-form__file-state
Pages/Payment/Return.cshtml (1/1): payment-return
Pages/Product.cshtml (3/36): product__return product__return-title buy-state--sold-out
Pages/Search.cshtml (1/5): search-categories
Pages/Shared/_AccountNav.cshtml (2/5): account-nav account-nav__item
Pages/Shared/_AddressForm.cshtml (1/5): address-form
Pages/Shared/_AwaitingCustomerList.cshtml (7/9): awaiting-customer awaiting-customer__title awaiting-customer__item awaiting-customer__text awaiting-customer__reason awaiting-customer__date awaiting-customer__more
Pages/Shared/_ChangeNotice.cshtml (1/1): change-notice
Pages/Shared/_ConfirmForm.cshtml (7/14): confirm__form confirm__body confirm__item confirm__item-name confirm__item-quantity confirm__cancel confirm__submit
Pages/Shared/_ContentRecordBody.cshtml (3/13): content-page rich-text content-page__share
Pages/Shared/_CouponField.cshtml (4/13): coupon--limit coupon__closed-text coupon--applied coupon__discount
Pages/Shared/_EmptyState.cshtml (1/5): empty-state__action
Pages/Shared/_GalleryUpload.cshtml (1/11): gallery-upload__count
Pages/Shared/_HomeCardBlock.cshtml (1/7): home-cards__grid
Pages/Shared/_IbanField.cshtml (1/2): iban-field
Pages/Shared/_ItemRecords.cshtml (3/7): item-records__quantity item-records__moment item-records__detail
Pages/Shared/_LegalTextSection.cshtml (5/18): legal-section__published legal-section__differs legal-section__complete is null
Pages/Shared/_ListSearch.cshtml (1/6): list-search__submit
Pages/Shared/_Loading.cshtml (1/3): loading__text
Pages/Shared/_Message.cshtml (1/7): message__close
Pages/Shared/_NotFound.cshtml (5/9): not-found__title not-found__message not-found__home not-found__products not-found__products-title
Pages/Shared/_OriginLabel.cshtml (1/3): origin-label__text
Pages/Shared/_Pager.cshtml (1/6): pager__item
Pages/Shared/_PanelBareLayout.cshtml (2/5): panel-page panel-page--bare
Pages/Shared/_PanelLayout.cshtml (1/23): panel-page
Pages/Shared/_PendingCounters.cshtml (4/7): pending-counters pending-counters__title pending-counters__item pending-counters__name
Pages/Shared/_PeriodIndicator.cshtml (2/3): period-indicator__text period-indicator__interest
Pages/Shared/_ProductCard.cshtml (1/11): product-card__image--empty
Pages/Shared/_ReasonSelect.cshtml (1/1): reason-select
Pages/Shared/_ShareButton.cshtml (3/3): share share-button share-result
Pages/Shared/_SingleUpload.cshtml (1/5): single-upload__current
Pages/Shared/_StorefrontFooter.cshtml (1/11): site-footer__identity
Pages/Shared/_UndeliveredEmails.cshtml (6/11): undelivered-emails undelivered-emails__title undelivered-emails__notice undelivered-emails__first-sent undelivered-emails__address undelivered-emails__reminder
Pages/Shared/_UnexpectedError.cshtml (1/5): error-page__title
Pages/Shared/_UploadStatus.cshtml (2/3): upload-status upload-status__blocked
Pages/Storefront/Cart.cshtml (12/18): cart cart__lines cart-line cart-line__name cart-line__price cart-line__quantity cart-line__total cart-line__remove cart__delivery cart__summary cart__breakdown cart__proceed
Pages/Storefront/Checkout.cshtml (18/28): checkout checkout__section checkout__email link-button checkout__reminder checkout__book field__reason checkout__methods checkout__summary checkout__lines checkout__shipping coupon__closed-text coupon__discount checkout__total checkout__confirm checkout__legal checkout__summary-text chec
Pages/Storefront/Contact.cshtml (4/26): contact contact__title contact-sent__new contact-form
Pages/Storefront/Faq.cshtml (1/7): faq
Pages/Storefront/Register.cshtml (3/6): registration__privacy registration-sent field__follow
Pages/Storefront/SignIn.cshtml (2/9): sign-in__privacy registration-sent

classes used 694, without any rule 273
```
