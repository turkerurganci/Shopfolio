# T607 — Vitrin ve müşteri: marka rengi, görsel boyutu, paragraflar, cayma istisnası, havale sonrası sepet

**Faz:** F6 | **Durum:** ⏳ Devam ediyor (doğrulama tur 1: ✗ FAIL, düzeltme bekliyor) | **Tarih:** 2026-12-02

> Taslağı yapım chat'i doldurur; doğrulama chat'i finalize eder.

---

## Yapılan İşler

- **P1-2** Marka rengi bloğu (`FrameStyle.BrandVariables`) `base.css`, `components.css`, `storefront.css` bağlantılarından sonra gelir; `base.css`'in `:root` varsayılanı artık markayı ezmez.
- **P1-6** Sipariş sayfası kalem görseli küçük resimdir: işaretlemede `width/height 64`, stilde `.order-items__image` 4rem.
- **P1-7** `RichText.Paragraphs`: kendi blok işareti olmayan, boş satırlı metin paragraflara, tek satır sonu `<br>`'a çevrilir (yalnız izin listesindeki iki etiket).
- **P1-5 (K-1645)** Ürün sayfasında teslimat satırlarının altında cayma istisnası ve sebebi; metin `WithdrawalExemptions.ExemptionNote` (tek kural evi; özet, sipariş sayfası, ÖBF şablonu aynı yerden). İstisnasız üründe satır yok.
- **P2-3** Firma telefonu kimlik bloğunda tek telefon biçimiyle (`DisplayFormat.Phone`) yazılır.
- **P2-4 (K-1649)** Marka adı yokken vitrin "İşletme adı"nı, o da yoksa alan adını gösterir (`StorefrontFrameBuilder.WithBusinessNameFallback`); girilen marka adı kazanır; e-postalar kendi kuralında kalır.
- **P2-7** Kayıtlı adresi olan üyede ödeme adımı açılırken adres seçili gelir; "Yeni adres" yalnız üye seçtiğinde.
- **P2-8** "Bu formdaki bir değeri değiştirmek…" notu sepette bir kez yazılır.
- **P2-9 (K-1643)** Sepet kuralı değişmedi (`02 §3.16.12`); sepette ve ödeme adımında sepetin, ödemesi beklenen siparişe bağlı olduğu ve yeni onayın onu iptal edeceği söylenir (`CartTexts.LinkedToUnpaidOrders`, `CartView.LinkedUnpaidOrderNumbers`).
- **P2-14** Tükenmiş üründe "N iş günü içinde kargoya verilir" cümlesi yazılmaz (istisna satırı kalır).
- **P2-19 (K-1644)** Sıralama EKLENMEDİ; park kaydı `11 §9` madde 3'te var, testle denetlenir.
- **Belgeler:** K-1649 karar kaydı (K-260'ı daraltır); `02` v0.118 (§3.29.3, §3.27.22, 6.9.6), `04` v0.63 (2.2.3, 3.1.2 — E-01 üst bölüm), `PRODUCT_DISCOVERY_STATUS` sürüm satırları.

## Etkilenen Modüller / Dosyalar

- `src/Shopfolio.Web`: `Infrastructure/Security/RichText.cs`, `Modules/AfterSales/Contracts/WithdrawalExemptions.cs`, `Modules/Catalog` (`ProductPage`, `ProductPageReader`), `Modules/Ordering` (`Carts`, `CartContracts`, `ConfirmationSummaryText`), `Pages` (`Product*`, `Storefront/Cart`, `Checkout`, `ProductView`, `Frame/StorefrontFrameBuilder`, `Components/CartTexts`, `Orders/_OrderPage`, `Shared/_IdentityBlock`, `_StorefrontLayout`), `wwwroot/css/storefront.css`.
- Testler: `tests/Shopfolio.UnitTests/Pages/StorefrontShowcaseT607Tests.cs`; Integration `CartPageTests.T607`, `CheckoutPageTests.T607`, `StorefrontFrameTests.T607`, `StorefrontSearchAndProductTests.T607`; tarayıcı `BrandColourObservationTests`, `OrderPageThumbnailObservationTests`, `BrowserSeed`.
- Belgeler: `02`, `04`, `PRODUCT_DISCOVERY_STATUS`, `IMPLEMENTATION_STATUS`, `STATUS_CHANGELOG.d/T607.md`.

## Kabul Kriterleri Kontrolü

| # | Kriter | Sonuç | Kanıt |
|---|---|---|---|
| 1 | P1-2 hesaplanan `--brand-color` ayara eşit | ✓ | `BrandColourObservationTests` (chromium iki yol): `getComputedStyle(documentElement)` = #B5452F; duyuru bandı, "Sepete ekle", sepet rozeti de ölçülür |
| 2 | P1-6 sipariş sayfası görseli küçük | ✓ | `OrderPageThumbnailObservationTests` (600x400 görsel → 64 x 64 px, chromium iki yol) |
| 3 | P1-7 paragraflar ayrı | ✓ | Unit `...P17` (3 test) |
| 4 | P1-5 istisna ürün sayfasında; `04 §5.4.8` hizalı | ✓ | Unit `...P15` (5 test), Integration `...P15` (HygieneSensitive, MadeToOrder + istisnasız) |
| 5 | P2-3, P2-4 telefon biçimi; işletme adı | ✓ | Unit `...P23`, `...P24`; Integration `WithoutABrandName...P24`; K-1649 + `02`/`04` |
| 6 | P2-7, P2-8 adres seçili; not bir kez | ✓ | Integration `...P27`, `...P28`; Unit `...P28` |
| 7 | P2-9 sepet dolu; bağlı sipariş + iptal uyarısı | ✓ | Integration `ACartTiedToAnUnpaidOrder...P29`, olumsuz `ACartWithoutAnUnpaidOrder...P29`; Unit `...P29` |
| 8 | P2-14 tükenmişte cümle yok | ✓ | Integration `ASoldOutProduct...P214`; Unit `...P214` (2) |
| 9 | P2-19 sıralama yok; park kaydı var | ✓ | Unit `TheSortOrderOfProductLists_IsNotBuilt_AndItsParkRecordExists_P219`; `11 §9` madde 3 |

### Öz denetim (bitiş kapısı 2)

KK1–KK9 diff'te baştan denetlendi (`git diff origin/main -- src tests` + `grep -n`).

| Madde | Sonuç | Kanıt (dosya, test adı) |
|---|---|---|
| KK1 hesaplanan marka rengi ayara eşit (P1-2) | ✓ | `_StorefrontLayout.cshtml` `<style>` üç `<link>`'ten sonra; Unit `TheBrandColourBlock_StandsAfter...P12`, `NoStyleSheetOtherThanBaseCss...P12`; Integration `StorefrontFrameTests...P12`; tarayıcı `BrandColourObservationTests`. Kırmızı: düzeltme geri alınınca hesaplanan "#1a56db" (varsayılan), beklenen #B5452F |
| KK2 sipariş sayfası görsel boyutu (P1-6) | ✓ | `_OrderPage.cshtml:82` width/height 64; `storefront.css` `.order-items__image`; Unit `TheOrderPagesItemPicture_IsAThumbnail...P16`; tarayıcı `OrderPageThumbnailObservationTests`. Kırmızı: 600 x 400 px, düzeltmeyle 64 x 64 px |
| KK3 paragraflar ayrı (P1-7) | ✓ | `RichText.Paragraphs`; Unit 3 test `...P17` (boş satır, tek satır sonu, kendi blok işareti olan metin dokunulmaz ve izin listesi yine temizler). Kırmızı: 3 test |
| KK4 ürün sayfasında istisna satırı; `04` metni (P1-5) | ✓ | `Product.cshtml` `delivery__exemption`; `WithdrawalExemptions.ExemptionNote` tek ev (`ConfirmationSummaryText.ExemptionNote` ona yönlenir; Unit `TheExemptionTextIsWrittenInOnePlaceOnly_P15` ikinci kopyayı tarar); `04 §5.4.8` v0.62'de hizalı. Kırmızı: Unit 5 teori + kaynak testi, Integration HygieneSensitive/MadeToOrder |
| KK5 telefon biçimi; marka adı yedeği (P2-3, P2-4) | ✓ | `_IdentityBlock.cshtml:18`; `WithBusinessNameFallback` (boş/boşluklu işletme adı alan adına düşer; girilen marka adı kazanır); K-1649, `02` §3.29.3, §3.27.22, 6.9.6, `04` 2.2.3, 3.1.2. Kırmızı: Unit P23 kimlik bloğu, Integration `...P24` |
| KK6 adres seçili; not bir kez (P2-7, P2-8) | ✓ | `Checkout.cshtml` `selectedBookId` (gönderilmiş formda üyenin seçimi korunur); `Cart.cshtml` `changeNoticeShown`. Kırmızı: Integration `...P27`, `...P28`; Unit P28 |
| KK7 sepet dolu; bağlı sipariş ve iptal uyarısı (P2-9) | ✓ | `Carts.cs` `linkedUnpaid`; `Cart.cshtml`, `Checkout.cshtml` aynı cümle ailesi; `02 §3.16.12` değişmedi. Kırmızı: Unit + Integration `...P29`; olumsuz test yeşil kalır (beklenen) |
| KK8 tükenmişte cümle yok (P2-14) | ✓ | `ProductViews.DeliveryOf(..., soldOut)`; `Product.cshtml.cs:341`. Kırmızı: Unit + Integration `...P214` |
| KK9 sıralama yok; park kaydı var (P2-19; K-1644) | ✓ | `Category.cshtml`'e "Sırala" eklenince Unit `...P219` kırmızı; `11 §9` madde 3 park kaydı |
| `09 §25` ilgili satırlar | ✓ | tek kural evi (istisna metni, telefon biçimi: `DisplayFormat.Phone`); düzenli ifadeler `matchTimeoutMilliseconds` taşır; yeni komut/yazma yolu yok |
| Eşitlik/tarama (sık FAIL 1) | ✓ | P1-5 taraması iki yönlü: sayfa istisna cümlesini tek evden alır ve kaynakta ikinci kopya aranır; P1-2 taraması yalnız `base.css`'in değişken tanımlamasına izin verir (diğer iki dosya yasak) |
| Hedefi bu task olan backlog | ✓ | D-1892–D-1896 gerekmedi: P1-6 ölçümü yapıldı; ertelenen kalem yok |

Kırmızı kanıtı yöntemi: bütün src düzeltmeleri birlikte bozuldu (`git checkout -- src` ile geri alındı), derlendi, ilgili testler kırmızı görüldü, geri getirilip yeşil koşuldu (devir-2).

## Test Sonuçları

| Tür | Sonuç | Komut | Çıktı özeti |
|---|---|---|---|
| Unit TAM | ✓ 8351 yeşil | `dotnet test tests/Shopfolio.UnitTests --no-build` | 8351 başarılı, 0 kırmızı, 0 atlanan; 8 dk 21 sn |
| Integration (TAM: CI) | ✓ 217 + 117 yeşil | tek çağrı çok sınıf süzgeci | 217: `CartPageTests`, `CheckoutPageTests`, `CheckoutFormsTests`, `StorefrontFrameTests`, `StorefrontSearchAndProductTests`, `OrderPageTests`, `OrderConfirmationTests`, `PageFormPatternTests`, `FormSecurityTests`. 117: `AccessibilityRecordTests`, `CompanyIdentityTests`, `HomepageAndIdentityTrailTests`, `LegalTextPageTests`, `ContentPagesTests`, `RichTextSanitizerTests`, `ProductPageModelTests`, `ArchivedProductPageTests`, `BrandColourObservationTests`, `OrderPageThumbnailObservationTests`, `ProductPageObservationTests` |
| Tarayıcı | ✓ chromium iki yol (betikli/betiksiz) | — | firefox/webkit CI E2E'de; üç motor sonucu burada iddia edilmez |

### Unit TAM koşusu

Tek koşuda tamamı (ad alanı bölmesi gerekmedi): 8351 başarılı, 0 kırmızı, 0 atlanan, 8 dk 21 sn. Önceki turların Regex zaman aşımı kırmızıları (`RedirectSourceScanTests`, `NavigationConsistencyTests`, `AddressSourceScanTests`) makine yüküyle ilgiliydi; bu koşuda yeşil, main karşılaştırması gerekmedi. `dotnet format --verify-no-changes --include` (değişen 19 `.cs`): yalnız `StorefrontShowcaseT607Tests.cs` içe aktarma sırası uyarısı verdi, düzeltildi, sınıf 26/26 yeşil, yeniden denetim temiz.

## Doğrulama

| Alan | Sonuç |
|---|---|
| Doğrulama durumu | ✓ PASS — tur 3 (2026-12-02, baş `8f770c5e`); tur 2 ✗ FAIL (baş `e5e80a08`); tur 1 ✗ FAIL (baş `dd9b9cd3`) |
| Bulgu sayısı | Tur 3: 0 (tur 2 bulgusu kapandı). Tur 2: 1 (S1 DÜŞÜK: K-1649 bir belge cümlesine daha yansımamış — `07` `04` 3.1.2 eşleme satırı). Tur 1: 2 (S1 ORTA K-1649 belge yansıması; S1 DÜŞÜK yasal metinlerde firma telefonu) — tur 1'in Bulgu 2'si kapandı, Bulgu 1'in bir cümlesi kaldı |
| Düzeltme gerekli mi | Hayır (tur 3). Tur 2'de: evet (tek tablo hücresi + `07` sürüm satırı); ikinci iterasyon FAIL, `12 §8.5` eskalasyonuyla tur 3 açıldı |
| Bloke-etmeyen not (K) sayısı | 0 |

### Doğrulayıcı kanıtları (tur 3)

| # | Kriter | Sonuç | Kanıt |
|---|---|---|---|
| 1 | P1-2 marka rengi (adım 11, 21) | ✓ | `BrandColourObservationTests` yerelde 3 motor × 2 yol yeşil; CI E2E (run 46819780799) 6 + 30 + 784 yeşil. Stil bloğu stil dosyalarından önceye alınınca tarayıcı P12 ×2 (chromium), Integration P12, Unit P12 kırmızı |
| 2 | P1-6 görsel boyutu (adım 31) | ✓ | `OrderPageThumbnailObservationTests` 3 motor × 2 yol yeşil; CSS ve width/height kaldırılınca tarayıcı P16 ×2 ve Unit P16 kırmızı |
| 3 | P1-7 paragraflar (adım 24) | ✓ | Ekran (chromium, iki yol) `/hakkimizda`: `Birinci paragraf.<br>Ayni paragrafin ikinci satiri.` · `Ikinci paragraf.` · `Ucuncu paragraf.`; `Paragraphs` atlanınca Unit P17 ×3 kırmızı |
| 4 | P1-5 istisna satırı (adım 23) | ✓ | Ekran: hijyen "Cayma hakkı istisnası (…): koruyucu ambalajı açılmamışsa cayabilirsiniz.", kişiye özel "Cayma hakkı yoktur: …", istisnasız satır 0; satır teslimat satırının altında (`04 §5.4.8`). Bozulunca Unit P15 ×5 + Integration P15 ×2 kırmızı |
| 5 | P2-3, P2-4 (adım 25, 1, 10) | ✓ | Ekran: `/iletisim` "Telefon 0312 123 45 67" (kimlik bloğu, altbilgi aynı partial); marka adı yok + işletme adı "Demo Atölye" → üst bölüm ve sekme "Demo Atölye"; ikisi de yok → "localhost"; marka adı girilince "Örnek Mağaza". Firma telefonunun her gösterimi `DisplayFormat.Phone`'dan (kimlik bloğu, ÖBF/MSS, firma metinleri, e-posta). Tur 2 bulgusu kapandı (`07`:1082); "alan ad" taramasında D-1892 dışında çelişen cümle yok. Bozulunca Unit P23, Integration P23, P24 kırmızı |
| 6 | P2-7, P2-8 (adım 30, 29) | ✓ | Ekran: radyolar "Ev adresi:true, İş adresi:false, Yazlık adres:false, Yeni adres:false"; üç satırlı sepette `change-notice` 1 (betikli yolda metin 1 kez; betiksizde tasarım gereği gizli). Bozulunca Integration P27, P28, Unit P28 kırmızı |
| 7 | P2-9 (adım 31, 33) | ✓ | Ekran: misafir havale siparişi (2026-7BY64G / 2026-XRWQAJ; Placed, Pending, sepete bağlı) sonrası sepet 3 satırla dolu + "Sepetinin ödemesi beklenen … numaralı siparişe bağlı; yeni bir sipariş onayladığında o sipariş iptal edilir."; `/odeme` "Bu sepet, ödemesi beklenen … numaralı siparişinize bağlı; bu onay o siparişi iptal edecek." Bozulunca Integration P29 + Unit P29 kırmızı |
| 8 | P2-14 (adım 56) | ✓ | Ekran: stok 0 "Tükendi" var, "kargoya verilir" yok; stoklu üründe var. Bozulunca Integration P214 + Unit P214 kırmızı |
| 9 | P2-19 (adım 22) | ✓ | Sıralama kontrolü yok; `11 §9` madde 3 park kaydı (K-1644) |

Koşular: build `-warnaserror` 0 uyarı; format (22 `.cs`) çıkış 0; Unit 2644 + 5707 = 8351/8351; Integration (TAM: CI) 178/178 (T607 sınıfları + iki tarayıcı sınıfı, 3 motor) ve 193/193 (PageFormPatternTests, ContactPageTests, ContentPagesTests, OrderPageTests, FrameLayoutTests, CompanyIdentityTests, LegalTextPageTests, StorefrontReadersTests, ConfirmationStepIntegrationTests, ContentPanelPageTests, CustomerNoticeQueueTests, OneTimeValueTests). Yapım raporu uyuşmazlığı (bloke etmez): öz denetim tablosundaki "D-1892–D-1896 gerekmedi" satırı düzeltme 1'den önce yazılmış; D-1892 düzeltme 1'de açıldı.

### Doğrulayıcı kanıtları (tur 2)

| # | Kriter | Sonuç | Kanıt |
|---|---|---|---|
| 1 | P1-2 marka rengi | ✓ | Dalın tarayıcı testi yerelde 3 motor × 2 yol yeşil (DEMO-21); CI E2E 820/820. Bozulunca (stil bloğu stil dosyalarından önce) tarayıcı P12 + Integration P12 + Unit P12 kırmızı |
| 2 | P1-6 görsel boyutu | ✓ | DEMO-31 tarayıcı testi 3 motor × 2 yol yeşil; bozulunca (CSS + width/height kaldırıldı) tarayıcı P16 ve Unit P16 kırmızı |
| 3 | P1-7 paragraflar | ✓ | Adım 24 ekranda (chromium, iki yol): `/hakkimizda` → "Birinci paragraf.&lt;br&gt;Ayni paragrafin ikinci satiri." · "Ikinci paragraf." · "Ucuncu paragraf." (üç `<p>`); bozulunca Unit P17 ×3 kırmızı |
| 4 | P1-5 istisna satırı | ✓ | Adım 23 ekranda: hijyen "Cayma hakkı istisnası (…): koruyucu ambalajı açılmamışsa cayabilirsiniz.", kişiye özel "Cayma hakkı yoktur: …", istisnasızda satır yok; teslimat satırının altında. Bozulunca Unit P15 + Integration P15 ×2 kırmızı |
| 5 | P2-3, P2-4 | ✗ | P2-3 ✓: adım 25 `/iletisim` "Telefon 0312 123 45 67", ham değer yok; panelde firma kimliği kaydedilince ödeme adımının ÖBF/MSS kutularında "Telefon: 0312 123 45 67" ×2, ham değer yok (tur 1 Bulgu 2 kapandı); e-posta, ÖBF/MSS, iade adresi, firma yer tutucusu ve kimlik bloğu tek evden (`DisplayFormat.Phone`). P2-4 davranışı ✓ (adım 10 "Demo Atölye", adım 1 "localhost", marka adıyla "Örnek Mağaza"). ✗: `07` satır 1082 (`04` 3.1.2 eşlemesi) "Logo, marka adı ya da alan adı → E-01" — K-1649 yansımamış (Bulgu 1) |
| 6 | P2-7, P2-8 | ✓ | Adım 30 ekranda: "Ev adresi:true, İş adresi:false, Yazlık adres:false, Yeni adres:false"; adım 29: 3 satır, `change-notice` 1, metin 1 kez. Bozulunca Integration P27, P28 + Unit P28 kırmızı |
| 7 | P2-9 | ✓ | Adım 31 ekranda: havale siparişinden sonra sepet 3 satırla dolu + "Sepetinin ödemesi beklenen 2026-… numaralı siparişe bağlı; yeni bir sipariş onayladığında o sipariş iptal edilir."; adım 33: "Bu sepet, ödemesi beklenen 2026-… numaralı siparişinize bağlı; bu onay o siparişi iptal edecek." Bozulunca Integration P29 + Unit P29 kırmızı |
| 8 | P2-14 | ✓ | Adım 56 ekranda: "Tükendi" var, "kargoya verilir" yok; bozulunca Integration P214 + Unit P214 kırmızı |
| 9 | P2-19 | ✓ | Sıralama kontrolü yok; `11 §9` madde 3 park kaydı (K-1644) |

Tur 2 Bulgu 1 (S1 DÜŞÜK): `Docs/07_API_DESIGN.md` satır 1082 `| \`04\` 3.1.2 | Logo, marka adı ya da alan adı → E-01 | UC-01 | eşlendi |` — kaynağı `04` 3.1.2 K-1649 ile "logo, marka adı, işletme adı ya da alan adı" oldu; eşleme hücresi eski kuralı söyler, kod (işletme adı) bununla çelişir (`09 §25`). D-1892'nin kapsamında değil (D-1892 `07` §6060 civarını ve panel ipucunu taşır). `12 §8` gereği DÜŞÜK bulgu da aynı PR'da düzelir.

### Doğrulayıcı kanıtları (tur 1)

| # | Kriter | Sonuç | Kanıt |
|---|---|---|---|
| 1 | P1-2 marka rengi | ✓ | Yerel tarayıcı (3 motor × 2 yol): hesaplanan `--brand-color` "#B5452F", "Sepete ekle" arka planı rgb(181, 69, 47) (DEMO-21); düzeltme bozulunca "#1a56db" |
| 2 | P1-6 görsel boyutu | ✓ | 600 x 400 görsel 64 x 64 px işlenir (DEMO-31, 3 motor × 2 yol); bozulunca 600 x 400 |
| 3 | P1-7 paragraflar | ✓ | `/hakkimizda` (adım 24): üç ayrı `<p>`, tek satır sonu `<br>`; bozulunca unit P17 kırmızı |
| 4 | P1-5 istisna satırı | ✓ | Adım 23: hijyen ürününde koşullu cümle, kişiye özel üründe "Cayma hakkı yoktur: …", istisnasızda satır yok; metin ÖBF ile tek evden |
| 5 | P2-3, P2-4 | ~ | Adım 25 `/iletisim` "0212 555 00 00" ✓; adım 10 üst bölüm ve sekme "Demo Atölye", işletme adı yokken "localhost", marka adı girilince marka ✓. Kısmi: ÖBF/MSS `{{CompanyPhone}}` ve yasal metin `Phone` yer tutucusu ham değerle dolar (`LegalTextGenerator.cs:121`, `LegalTexts.cs:274`) |
| 6 | P2-7, P2-8 | ✓ | Adım 30: "Ev" seçili, "Yeni adres" seçili değil; adım 29: 3 adet formu, 1 not |
| 7 | P2-9 | ✓ | Adım 31: sepet 3 kalemle dolu + "Sepetinin ödemesi beklenen … siparişe bağlı; …iptal edilir."; adım 33: ödeme adımında aynı sipariş ve iptal cümlesi |
| 8 | P2-14 | ✓ | Adım 56: "Tükendi" var, "kargoya verilir" yok |
| 9 | P2-19 | ✓ | Sıralama yok; `11 §9` madde 3 park kaydı |

Bulgu 1: `02` §2 sözlük satırı `BrandName` ("girilene kadar site alan adını gösterir (K-260)"), `03` 3.5.4.6 ("Site alan adını gösterir") ve 8.6.2.4, `04` §1 izlenebilirlik satırı (`03 §3.5.4.6` → "Marka adı girilmemişse site alan adını gösterir"), `06` `BrandName` ("Boşken site ve e-postalar alan adını gösterir") K-1649 ile çelişir; kod (`StorefrontFrameBuilder.WithBusinessNameFallback`) bu cümlelere uymaz (`09 §25` "Kod hiçbir doküman cümlesiyle çelişmiyor mu").
Bulgu 2: firma telefonunun biçimi yalnız `_IdentityBlock`'ta; ödeme adımındaki ÖBF/MSS kutusunda ve sipariş belgelerinde "Telefon: 2125550000" kalır (`04 §8.2.6`, "Biçimler … ekranların gösterdiği her metinde aynıdır", K-824).

## Düzeltme 1

Doğrulama tur 1 FAIL'ının (Bulgu 1 ORTA, Bulgu 2 DÜŞÜK; ikisi KK5) düzeltmesi. Dal `task/T607-vitrin-ve-musteri`, başlangıç `32a0b4d7`.

**Bulgu 1 — K-1649 belgelere tam yansıdı.** `grep -n` ile bütün belgelerde "alan adı" + marka/`BrandName` geçen cümleler tarandı; vitrinin adını söyleyenler düzeltildi: `02` §2 sözlük satırı `BrandName`; `03` 3.5.4.6 ve 8.6.2.4; `04` §1 izlenebilirlik satırı (`03 §3.5.4.6`); `06` `BrandName` satırı (vitrin: işletme adı, o da yoksa alan adı; e-postalar `02 §9.1.4`'te kendi kuralını korur); `07` `03 §3.5.4.6` eşleme satırı (taramada çıkan beşinci belge). Sürümler: `02` v0.119, `03` v0.51, `04` v0.64, `06` v0.50, `07` v0.52; `PRODUCT_DISCOVERY_STATUS.md` aşama satırları ve K-1649 satırının etki listesi güncellendi. Bilerek dokunulmayanlar: e-posta cümleleri (`02 §9.1.4`, `08` 2.2.5, gönderen adı; K-1649 e-postayı değiştirmez), "marka adı yoksa alan adı" diyen `11` eski task madde cümleleri (T-yapım kayıtları, tarihçe). **⚠ 1:** panelin marka ekranındaki ipucu ("Marka adı girilene kadar sitenin alan adı gösterilir", `Brand.cshtml.cs:67`) ve onu anlatan `04` 9.15.3 (1), `07` 6060 hâlâ yalnız alan adını söyler; vitrinin ilk sırası artık işletme adı olduğundan ipucu işletme adı girilmiş sitede yanlış ad söyler. Ürün koduna bu turda dokunulmadı (talimat belge turu); DÜŞÜK kalem olarak D-1892 (`DEFERRED_BACKLOG.d/T607.md`, hedef F6 faz kapısı) yazıldı.

**Bulgu 2 — firma telefonu her yüzeyde `DisplayFormat.Phone`.** Firma telefonunu gösteren yüzeyler tarandı (`CompanyPhone`, `ReturnPhone`, `Phone` kullanımları; `src`, Migrations hariç): kimlik bloğu (T607'de yapılmıştı) ✓; e-posta şablonu `CustomerNoticeTemplates` "Firma telefonu" zaten `DisplayFormat.Phone` ✓; ÖBF ve mesafeli satış sözleşmesi `{{CompanyPhone}}` (`LegalTextGenerator.cs:121`) ham idi → düzeltildi; iade adresi satırındaki telefon (`LegalTextGenerator.cs:107`, iki metinde `{{ReturnAddress}}`) ham idi → düzeltildi; firma tarafından düzenlenen metinlerin `Phone` yer tutucusu (`LegalTexts.cs:274`) → düzeltildi. Sipariş belgeleri ÖBF/MSS kopyasını bu üretilmiş metinden alır; yeni siparişler biçimli telefonu taşır. PayTR `user_phone` sağlayıcıya giden makine değeridir (ekran değil), değişmedi. Panelde müşteri telefonları (`Members`, `OrderDetail`) ve belge `{{ShippingPhone}}` yer tutucusu müşteri telefonudur, firma telefonu değil; kapsam dışı (**⚠ 2:** ham gösteren yerler var; ayrı karar). **Yeni metin sürümü kuralı bozulmadı:** yayınlanmış satırlar değişmez; üretilmiş iki metnin biçimi değişince üretici bir sonraki eşitlemede yeni sürüm yazar (eski sürümler okunur kalır, `02`/`07` sürüm kuralı); firma düzenli metinler okuma anında doldurulur, satır yeniden yazılmaz.

**Kırmızı–yeşil (Bulgu 2):** yeni test `LegalTextTests.TheFirmTelephone_IsGroupedInTheGeneratedTexts_AndInTheFilledPrivacyNotice_P23` (firma 2125550000, iade 3121234567; ÖBF ve MSS "Telefon: 0212 555 00 00" ve "Telefon: 0312 123 45 67", ham değer yok, aydınlatma metni `{{Phone}}` "0212 555 00 00"). Düzeltme geri alınıp derlenince KIRMIZI: `Assert.Contains() Failure: ... Not found: "Telefon: 0212 555 00 00"` (ÖBF metni); düzeltme geri gelince YEŞİL. Bulgu 1 yalnız belge; makine denetimi yok.

**Koşular (TAM: CI):** Unit TAM 8351/8351 (6 dk 25 sn). Integration iki çağrı: `LegalTextTests`, `LegalTextPageTests`, `ConfirmationStepTests`, `FirmSettingsTests`, `PaymentAndShippingPagesTests`, `CheckoutPageTests`, `PageFormPatternTests`, `StorefrontFrameTests` 218/218; `CompanyIdentityTests`, `SalesGateTests`, `StartupDataTests`, `OrderConfirmationTests`, `FrozenValuesTests`, `InvoiceDataTests`, `MainFlowTests`, `HomeAndFirmPageTests`, `OrderPageTests`, `ContentPagesTests`, `FrameLayoutTests`, `StorefrontReadersTests`, `ContactPageTests`, `FormSecurityTests` 186/186 (sınıf adı hiç eşleşmeyen süzgeç sessiz geçer; toplamlar iki çağrıda da beklenen büyüklükte). `dotnet build -warnaserror` 0 uyarı; `dotnet format --include` (değişen 3 `.cs`) temiz.

### Öz denetim (düzeltme 1; KK1–KK9 baştan)

| Madde | Durum | Kanıt |
|---|---|---|
| KK1 hesaplanan marka rengi (P1-2) | ✓ | Değişmedi; `StorefrontFrameTests...P12` bu turda koşuldu, yeşil (tarayıcı gözlemi bu turda yeniden koşulmadı, kod değişmedi) |
| KK2 sipariş sayfası görsel boyutu (P1-6) | ✓ | Değişmedi; `_OrderPage.cshtml` width/height 64; Unit TAM yeşil |
| KK3 paragraflar (P1-7) | ✓ | Değişmedi; `RichText.Paragraphs` Unit `...P17` Unit TAM içinde yeşil |
| KK4 istisna satırı (P1-5) | ✓ | Değişmedi; `WithdrawalExemptions.ExemptionNote` tek ev; `...P15` yeşil |
| KK5 telefon biçimi (P2-3) | ✓ | Kimlik bloğu + ÖBF + MSS + iade adresi + firma yer tutucusu: `LegalTextGenerator.cs:107, 121`, `LegalTexts.cs:274`; yeni `LegalTextTests...P23` kırmızı: ÖBF'de "Telefon: 0212 555 00 00" bulunamadı → yeşil |
| KK5 marka adı yedeği (P2-4; K-1649) | ✓ | Kod değişmedi (`WithBusinessNameFallback`); belge: `02` §2/§3.29.3/§3.27.22/6.9.6, `03` 3.5.4.6/8.6.2.4, `04` 2.2.3/3.1.2/§1 satırı, `06` BrandName, `07` eşleme; grep sonrası kalan "alan adı" cümleleri yalnız e-posta kuralı ve panel ipucu (⚠ 1, D-1892) |
| KK6 adres seçili; not bir kez (P2-7, P2-8) | ✓ | Değişmedi; `CheckoutPageTests` (218'in içinde) yeşil |
| KK7 sepet dolu; bağlı sipariş uyarısı (P2-9) | ✓ | Değişmedi; `CheckoutPageTests` bu turda yeşil (`CartPageTests` koşulmadı, kod değişmedi) |
| KK8 tükenmişte cümle yok (P2-14) | ✓ | Değişmedi; Unit TAM yeşil |
| KK9 sıralama yok; park kaydı (P2-19) | ✓ | Değişmedi; `11 §9` madde 3 |
| `09 §25` | ✓ | Tek kural evi `DisplayFormat.Phone` (üç yeni çağrı, yeni biçimleyici yok); komut/yazma yolu yok; `LegalTextSourceScan` yeşil |
| Hedefi bu task olan backlog | ✓ | D-1892 yeni (DÜŞÜK, panel ipucu; hedef F6 faz kapısı, gerekçeli); öteki D yok |

## Altyapı Değişiklikleri

- **Şema/migration:** Yok
- **Config / ortam değişkeni:** Yok
- **Paketleme / dağıtım:** Yok
- **Yeni bağımlılık:** Yok

## Commit & PR

- **Branch:** `task/T607-vitrin-ve-musteri`
- **Commit:** son baş PR açılışında
- **PR:** PR açılışında
- **CI:** işçi okumaz
- **Post-merge run'lar:** *(validator doldurur)*

## Dış Varsayımlar

| # | Varsayım | Kanıt | Sonuç |
|---|---|---|---|
| 1 | Dış varsayım: yok | — | — |

## Known Limitations / Follow-up

| # | Kalem | Backlog ID | Neden ertelendi |
|---|---|---|---|
| 1 | Ürün listelerinde sıralama | `11 §9` park (K-1644) | MVP'ye girmez; sahip kararı |

## Düzeltme 2

Doğrulama tur 2 FAIL'ının (Bulgu 1 DÜŞÜK, KK5) düzeltmesi. Dal `task/T607-vitrin-ve-musteri`, başlangıç `6f1cd2cf`. Kod değişmedi.

**Bulgu 1:** `Docs/07_API_DESIGN.md:1082` eşleme satırı "Logo, marka adı, işletme adı ya da alan adı → E-01" oldu (`04` 3.1.2 ile aynı). `07` sürümü v0.53 (başlık, son satır) ve `PRODUCT_DISCOVERY_STATUS` `07` satırı; K-1649 etki listesi `04` 3.1.2 eşlemesini de sayar.

**Tarama:** `grep -niE "alan ad" Docs/*.md` (381 satır) tek tek okundu; marka/vitrin/logo/işletme adı/sekme/başlık geçen 92 satır ayrıca elle denetlendi, kalan 289 satırın hepsi alan adı = DNS adresi ya da alan adı = form/model alanı anlamındadır (marka yedeği yok). Sonuç:

| Dosya:satır | Durum |
|---|---|
| `02`:373, 964 (§3.27.22), 998 (§3.29.3), 1582 (6.9.6); `03`:906, 1529; `04`:1412, 2419 (2.2.3), 2731 (3.1.2); `06`:4303; `07`:2779 | K-1649 ile uyumlu (işletme adı → alan adı) |
| `07`:1082 | DÜZELTİLDİ (Bulgu 1) |
| `02`:1815 (9.1.4), `06`:1484, `08`:403, 647, 667, `11`:1794, 1805, 4131 | e-posta gönderen adı / bağlantı: marka adı yoksa alan adı — K-1649 e-postayı kapsam dışı bırakır (doğru) |
| `08`:463 (e-posta başlığı: logo yoksa marka adı), `04`:5310 / `07`:6438 sürüm satırları | vitrin yedeği söylemez / sürüm geçmişi |
| `04`:5071 (9.15.3 (1)), `07`:1518 (onun eşlemesi), `07`:6060, `11`:3218 (T362), `11`:5263 (T537) | D-1892 kapsamında (panel ipucu kodu + bu cümleler F6 faz kapısında aynı turda); D-1892 metnine `07`:1518 eklendi |
| `PRODUCT_DISCOVERY_STATUS`:96 (K-20), 336 (K-260), 347 (K-271) vb. karar kaydı | tarihçe; K-1649 K-260'ı daraltır (kayıt satırında yazılı) |
| `01`, `05`, `09`, `10`, `12`, `DEPLOY_RUNBOOK`, `DEFERRED_BACKLOG` | alan adı = DNS adresi / form alanı; marka yedeği yok |

**Koşular:** `Consistency` ad alanı Unit 701/701 yeşil (belge sürüm/izlenebilirlik sınıfları dahil).

### Öz denetim (düzeltme 2)

| Madde | Durum | Kanıt |
|---|---|---|
| KK1–KK4, KK6–KK9 | ✓ | Kod değişmedi; yalnız belge hücresi ve sürüm satırları |
| KK5 marka adı yedeği (P2-4; K-1649) | ✓ | `07`:1082 düzeltildi; yukarıdaki tarama tablosunda D-1892 dışında kalan vitrin cümlesi yok |
| KK5 telefon biçimi (P2-3) | ✓ | Değişmedi |
| `09 §25` kod belge çelişkisi | ✓ | Vitrin adını söyleyen her cümle K-1649 ile uyumlu ya da D-1892 kapsamında |

## Notlar

- **K-1649 / `02 §3.29.3` (K-260) çelişkisi:** yönetici kararıyla plan kabul kriteri geçerli; K-260 daraltıldı, belgeler hizalandı.
- **Ortak dosya:** `components.css` ve doğrulama mesajı altyapısına dokunulmadı; yalnız `storefront.css`'e kendi kuralları eklendi.
- **Diğer:** `dotnet format --include` değişen `.cs` dosyalarında koşulur (bkz. Unit TAM koşusu bölümü).
