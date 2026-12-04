# T609 — İkinci demo bulguları: stok, görsel, ödeme önizlemesi, panel, işlem izi

**Faz:** F6 | **Durum:** ✓ Tamamlandı — doğrulama tur 3 ✓ PASS (PR #610; tur 1, tur 2 ✗ FAIL) | **Tarih:** 2026-12-04

> Taslağı **yapım chat'i** doldurur; **doğrulama chat'i** finalize eder.
> Validator bu raporu **Faz 3'e kadar açmaz** (izolasyon kuralı).

Bulgu kaynağı `Docs/CHECKPOINT_REPORTS/DEMO_E2E_F6_2.md` (Y1–Y3, P2-1…P2-19, K-1652). İş üç yapım parçasında (A: sipariş ve para, B: ürün formu, ödeme, e-posta adı, form küçükleri, C: işlem izi, başarı mesajları, panel küçükleri) ve bir kapanış turunda yapıldı; bu rapor bütün task'ı anlatır.

---

## Yapılan İşler

- **Y1 (KK1, KK2) — mal hiç çıkmadı kuralı kalem düzeyinde.** `ShipmentClosure.GoodsNeverWentOut` sipariş kapanışından bağımsız, kalemin birim gerçeğini okur (kargo bilgisi yazılmadan feshedilen fiziksel birim). Katalog (iade malı teslim alma/ret), panel adımları, fesih stok kararı ve stok ekleme komutu bu tek kuralı okur; sunucu da reddeder. Fesih stoğu tek işlemde iade eder; teslim almayla ikinci kez eklenmez.
- **Y2 (KK3, KK4) — Kaydet'siz yayın.** Ürün formu kaydedilmemiş girdileri gösterirken yan sütunun geçiş düğmeleri kaydetme formunun düğmesi olur (K-1654); yüklenen görsel yayına alınca üründe kalır. `SaveProductInput.PublishStatus` (`07`).
- **Y3 (KK5, KK6) — ödeme önizlemesi.** İlk açılışta seçili kayıtlı adres model tarafında seçilir; ÖBF/MSS önizlemesi aynı adresten dolar.
- **P2-1, P2-4, P2-5, P2-17 (KK7).** Geri ödemesi bitmiş kalemde IBAN isteği reddedilir; tutar hatası kalan en çok tutarı söyler; iptal sonrası işlemsiz ipucu yok; e-posta geçmişinde bildirim adları.
- **P2-2, P2-3 (KK8).** Bayat "kargoya verilir" sözü ve sayacı yok (`ShippingPromise.IsDue`, `PromisesShipping`); "Hizmetin ifa süresi" ve teslim tarihi bir kez; "açık: 0 adet" yok.
- **P2-6…P2-10 (KK9).** Telefon `DisplayFormat.Phone` ile gruplu; marka adı yokken e-posta işletme adını yazar (K-1651, `02 §3.29.3`, §9.1.4, `08`); sepet notu "siz" dilinde; geri alma metinleri koşulsuz; ürün kaydı, yayın hareketi (arşiv dahil), görsel yükleme ve cayma beyanı başarı mesajı taşır (K-1655, `07 §6.3.1`).
- **P2-11…P2-13 (KK10).** İşlem izi tek kural evinde okunur (`AuditTexts`); e-posta değişikliği iki adlı; satış durumu cümlesi "Eksik: …".
- **P2-14…P2-16, P2-18 (KK11).** "Üretim yeri" fizikselde zorunlu etiketli; tutar alanı "89,90"; arşiv hatası "varyant" der; P2-14 yeniden üretilemedi (⚠ 1).
- **P2-19 (KK12).** Kurumsal içerik başlığı kaydın adı; yeniden doğrulamada "Vazgeç".
- **K-1652 (KK13).** Dışa aktarma sütunları "Geç ödeme iadesi tarihi / tutarı".
- **Tarayıcı:** (a) karışık sipariş feshi (E2E-39), (b) Kaydet'siz yayın (E2E-23), (c) ilk açılış önizlemesi (E2E-30) ana akışa eklendi; işlem izi ham değer taraması E-53 gözlemine genişledi.

## Etkilenen Modüller / Dosyalar

- Ordering: `ShipmentClosure.cs`, `OrderOperationFacts.cs`, `OrderOperationCatalog.cs`, `OrderTransitions.Returns.cs`, `OrderTransitions.LateDeliveryTermination.cs`, `PanelRefundSteps.cs`, `Contracts/IPanelRefundSteps.cs`, `Contracts/ShippingPromise.cs`, `OrderPeriods.cs`, `OrderExport.cs`, `PanelOrderReader.cs`, `Documents/OrderDocuments.cs`
- Panel sayfaları: `OrderDetail.*` (ItemSteps, Refunds, Upkeep, cshtml, cshtml.cs), `ProductForm.cshtml.cs`, `_ProductFormBody.cshtml`, `_ProductVariantEntry.cshtml`, `SaveProductInput.cs`, `AuditTrail.cshtml.cs`, `ContentForm.cshtml.cs`, `FirmIdentity.cshtml.cs`, `Reauth.cshtml`, `ShippingAndDefaults.cshtml.cs`, `Coupons.cshtml.cs`, `Members.cshtml`, `RequestDetail.cshtml`, `PanelAccessTexts.cs`
- Vitrin ve ortak: `Storefront/Checkout.cshtml(.cs)`, `ProductView.cs`, `Product.cshtml.cs`, `OrderPageModels.cs`, `_OrderPage.cshtml`, `AfterSalesScreenModels.cs`, `AuditTexts.cs`, `CartTexts.cs`, `EmailRevertTexts.cs`, `RequestFormat.cs`, `NoticeRoutes.cs`, `StorefrontFrameBuilder.cs`, `wwwroot/js/pages/panel/product-form.js`
- Bildirim/Branding: `BrandingContracts.cs`, `DispatchSender.cs`
- Belgeler: `02` v0.121, `07` v0.55, `08` v0.27 (sürüm notları), `PRODUCT_DISCOVERY_STATUS.md` (K-1654, K-1655; belge tablosu hücreleri), `DEFERRED_BACKLOG.d/T609.md` (D-1940, D-1941), `STATUS_CHANGELOG.d/T609.md`

## Para kalemleri

> Kalem başına: düzeltmeyi geçici boz → test kırmızı → geri al → yeşil; çıkış yolu; geri alma.

- **Y1 stok.** Kırmızı (düzeltme geri çevrilince): Unit 11/104 kırmızı; Integration 12/12 kırmızı; fesihten sonra stok beklenen 21, gelen 19 (`OrderOperationsTests.TheGoodsOfALateDeliveryTermination_AreTakenIn_1_11_28`: `Assert.False` ← True); panelde "İade malını teslim al" bulundu. Tarayıcıda (E2E-39) geri çevrili hâlde stok önce 14, fesihten sonra 12, panelden sonra 14 (iki kez eklenmiş). Yeşil: Unit ✓, Integration ✓; tarayıcıda stok bir kez artar (betikli ✓, betiksiz ✓). Çıkış yolu: fesih stoğu tek işlemde iade eder; `AddReturnedStock` `ConditionNotMet` ile yazmadan döner. Geri alma: değişiklik yalnız okuma kuralı ve ret dalıdır; yazılan veri yoktur (stok satırı artışı fesihteki tek iadeyle sınırlı).
- **P2-1 / P2-4 geri ödeme.** P2-1 kırmızı: sunucu denetimi kaldırılınca beklenen 422, gelen 303 SeeOther (`RequestRefundIban_OnAnItemWhoseRefundIsOver_…_T609_P21_KK7`). P2-4 kırmızı: ret tutarsız, "Geri ödenebilecek en çok tutar: 50 TL." yok (`TheAmountBasedRefundsRefusal_NamesTheMostThatIsLeft_T609_P24_KK7`). Yeşil: ikisi de Integration ✓. Çıkış yolu: ret yazmadan döner, B14 (IBAN isteği e-postası) gitmez, kayıt yazılmaz (testte doğrulanır). Geri alma: yazma yolu eklenmedi, yalnız ret koşulu.

## Kabul Kriterleri Kontrolü (öz denetim)

Her satır bulgu adıyla; kırmızı = düzeltme geçici geri çevrilince (parça işçilerinin kaydı, devir notları); yeşil = son hâl.

| Bulgu | KK | Test | Kırmızı çıktı özeti | Düzeltme | Yeşil |
|---|---|---|---|---|---|
| Y1 | KK1 | `SecondDemoOrderTextsTests.GoodsNeverWentOut_IsTheUnitsFact_NotTheOrdersClosing_Y1`; `OrderOperationCatalogTests.ReceivingReturnedGoods_IsClosed…`; `LateDeliveryAndFirmCancellationTests.Termination_OfAMixedPreparingOrder_GivesTheStockBackOnce_…`; `OrderDetailPageTests.T609A.ThePanel_OfAMixedPreparingOrder_…`; `OrderOperationsTests…_1_11_28` | Preparing için beklenen True, gelen False; fesih sonrası stok 21 beklenen, 19 gelen; panelde "İade malını teslim al" bulundu | `ShipmentClosure.cs`, `OrderOperationFacts.cs`, `OrderTransitions.Returns.cs`, `.LateDeliveryTermination.cs`, `OrderDetail.ItemSteps.cs` | ✓ Unit, Integration |
| Y1 (a) | KK2 | `EndToEndFlowTests.T609A` `MixedOrderLateTerminationAsync` (E2E-39) | Y1 geri çevrili, betiksiz: teslim alma formu 1, stok 14 → 12 → 14 | test kurulumu (ifa süresi, uyarı ayıklama) | ✓ chromium betikli ve betiksiz |
| Y2 | KK3 | `ProductFormPageTests.T609.AnUploadedImage_PublishedWithoutSave_IsKeptOnTheProduct_Y2` | Integration: galeri 1 beklendi, 0 | `ProductForm.cshtml.cs`, `_ProductFormBody.cshtml`, `SaveProductInput.cs` | ✓ Integration 234/234 |
| Y2 (b) | KK4 | E2E-23 (`EndToEndFlowTests.SecondDemoForms.cs`) | "küçük resim 1; not False; durum Published; ürünün görsel kaydı 0; vitrinde görsel 0" | aynı | ✓ chromium betikli (HEAD); betiksiz ⚠ 3 |
| Y3 | KK5 | E2E-30; `CheckoutPageTests` (T607 sınıfı) | ÖBF/MSS dolu False; "Teslimat bilgileri: , , , /" | `Storefront/Checkout.cshtml(.cs)` | ✓ chromium betikli; CheckoutPageTests ✓ |
| Y3 (c) | KK6 | E2E-30 üye adım 28, ilk açılış | "seçili kayıtlı adres 1; ÖBF dolu False; MSS dolu False" (demo adımı 30 birebir) | aynı | ✓ chromium betikli |
| P2-1 | KK7 | `OrderDetailPageTests.T609A.RequestRefundIban_OnAnItemWhoseRefundIsOver_…_T609_P21_KK7` | beklenen 422, gelen 303 | `PanelRefundSteps.RefundSettledItemsAsync`, `OrderDetail.Refunds.cs` | ✓ Integration |
| P2-4 | KK7 | `…TheAmountBasedRefundsRefusal_NamesTheMostThatIsLeft_T609_P24_KK7` | "Geri ödenebilecek en çok tutar: 50 TL." yok | `PanelRefundSteps`, `OrderDetail.Refunds.cs` | ✓ Integration |
| P2-5 | KK7 | `…ThePanel_OfAnUnpaidOrderTheFirmCancelled_KeepsNoNotShippedHint_T609_P25_KK7` | "Kalem kargoya verilmemiş; …" bulundu | `OrderDetail.ItemSteps.cs` | ✓ Integration |
| P2-17 | KK7 | `SecondDemoOrderTextsTests.TheEmailHistory_NamesEveryCustomerNotice_WithItsCodeBeside_P217` | beklenen "Sipariş alındı (B-1)", gelen "B-1" | `OrderDetail.cshtml.cs` | ✓ Unit |
| P2-2 | KK8 | `TheShippingPromise_IsDue_…_P22`; `TheProductPage_PromisesShipping_…_P22`; `ThePanel_AfterTheTerminationBeforeShipping_…_T609_P22_KK8` | `IsDue` Preparing/açık birim True beklenirken eski; SalesClosed True; panelde "Kargoya verme sözü" bulundu | `ShippingPromise.cs`, `OrderPeriods.cs`, `ProductView.cs`, `OrderPageModels.cs`, `OrderDetail.cshtml` | ✓ Unit, Integration |
| P2-3 | KK8 | `TheDeliveryDate_IsNotWrittenTwice_…_P23`; `TheOpenUnits_…_P23` | "3 Aralık 2026" ikinci kez; "(açık: 0 adet)" | `OrderPageModels.cs`, `_OrderPage.cshtml` | ✓ Unit |
| P2-6 | KK9 | `ThePanel_WritesTheDeliveryTelephoneGrouped_T609_P26_KK9`; `ConfirmationStepTests` (Unit + Integration); `RequestsPageTests` ayrıntı | ham telefon: "0532 555 11 22" yok; "5551112233" | `OrderDetail.cshtml`, `RequestDetail.cshtml`, `Members.cshtml`, `OrderDocuments.cs` | ✓ Unit, Integration |
| P2-7 | KK9 | `SecondDemoFormsT609Tests.WithoutABrandName_TheEmailGoesByTheBusinessName_AsTheStorefrontDoes_P27` | emailName null ≠ "Demo Atölye" | `BrandingContracts.cs`, `DispatchSender.cs`, `StorefrontFrameBuilder.cs` | ✓ Unit |
| P2-8 | KK9 | `TheCartSentenceOfTheUnpaidOrder_SpeaksInTheSizVoice_P28` | "Sepetinin" ile başlıyor | `CartTexts.cs` | ✓ Unit |
| P2-9 | KK9 | `EmailRevertLandingsTests.TheRevertSentences_AreUnconditional_P2_9` | metinde "varsa" | `EmailRevertTexts.cs` | ✓ Unit |
| P2-10 | KK9 | `ProductFormPageTests.T609` (kayıt, arşiv, yükleme); `AfterSalesScreenTests.T609.TheConfirmedWithdrawal_…_P2_10` | adreste notice yok, mesaj çizilmiyor | `ProductForm.cshtml.cs`, `_ProductFormBody.cshtml`, `AfterSalesScreenModels.cs`, `NoticeRoutes.cs`, `07 §6.3.1` (K-1655) | ✓ Integration |
| P2-11 | KK10 | `AuditValueTextsTests.*_P2_11`; `EndToEndFlowTests.Trail.TheTrailScan_…_P2_11` (E-53) | "PublishStatus: Draft → Published", "Announcement", GUID, "ContentFirst → StoreFirst" | `AuditTexts.cs`, `AuditTrail.cshtml.cs` | ✓ Unit |
| P2-12 | KK10 | `AuditValueTextsTests.TheEmailChangeRequest_AndTheChange_HaveTwoNames_P2_12` | iki satır da "…değiştirdi" | `AuditTexts.OperationOf` | ✓ Unit |
| P2-13 | KK10 | `FirmSettingsPureRulesTests` | "Satış geçici olarak kapatıldı" (eksik: yok) | `FirmIdentity.cshtml.cs` | ✓ Unit |
| P2-14 | KK11 | E2E-13 iki satır (yeni form, kayıtlı seçenekli ürün) | YOK: yeniden üretilemedi (⚠ 1) | — (kod değişmedi) | ✓ chromium betikli |
| P2-15 | KK11 | `TheOriginField_IsMarkedRequired_ForAPhysicalProduct_P215` + E2E-13 | Unit: Physical/null Optional ≠ Required; E2E-13 Dijital "(zorunlu)" kaldı | `ProductForm.cshtml.cs`, `product-form.js` | ✓ Unit, betikli |
| P2-16 | KK11 | `AnAmountField_ShowsBothKurusDigits_AndReadsBackTheSameValue_P216` | "89,9" ≠ "89,90", "0,5" ≠ "0,50" | `RequestFormat.cs`, `ShippingAndDefaults`, `_ProductVariantEntry`, `Coupons` | ✓ Unit, Integration |
| P2-18 | KK11 | `ThePublishRefusalsOfAVariant_SayVaryant_NotSecenek_P218` | "varyant" bulunamadı | `ProductForm.cshtml.cs` | ✓ Unit |
| P2-19 | KK12 | `PanelHeadingAndCancelTests.*_P2_19` | başlık "Hizmetlerimiz"/"SSS"; Vazgeç yok | `ContentForm.cshtml.cs`, `Reauth.cshtml`, `PanelAccessTexts.cs` | ✓ Unit |
| K-1652 | KK13 | `OrderExportTests.TheLatePaymentsRefundColumns_SayWhatTheyCarry_…_K1652`; `DataExportTests` | "Geç ödeme iadesi tarihi" yok (eski sütun adları) | `OrderExport.cs` | ✓ Unit, Integration |

`09 §25` ilgili satırlar: PR gövdesinde. Bu belgenin kendi `09`'a dokunan değişikliği yok.

## Test Sonuçları

- **Unit TAM (Release, kapanış turu, birleştirilmiş son hâl):** 8470 / 8470 ✓ (`Architecture*` ad alanı 1955 ✓ + geri kalanı 6515 ✓; Consistency dahil).
- **Dotnet build** (Unit, Release): 0 uyarı, 0 hata. `dotnet format Shopfolio.slnx --no-restore --verify-no-changes --include <dalın değiştirdiği 73 .cs>`: temiz.
- **Integration (parça işçileri, ilgili sınıflar; TAM: CI):** A: `OrderDetailPageTests`, `LateDeliveryAndFirmCancellationTests`, `OrderOperationsTests` 148/148; `DataExportTests`, `RequestsPageTests`, `ConfirmationStepIntegrationTests` 81/81. B: `ProductFormPageTests`, `CheckoutPageTests`, `CartPageTests`, `CouponsPageTests`, `CouponTests`, `DispatchRetryAndMarkTests`, `PageFormPatternTests` 234/234. C: ürün formu ve satış sonrası ekran sınıfları 56 + 194 ✓. Integration TAM: CI.
- **Tarayıcı (chromium):** A: tam akış betikli ✓ ve betiksiz ✓ (5 dk 54 sn / 6 dk) — Y1 geri çevrilince yalnız E2E-39 kırmızı. B: son hâlde betikli tam akış ✓ (5 dk 28 sn, 118 gözlem); E2E-23 ve E2E-30 kırmızıları ayrı koşularda görüldü. Kapanış turunda tarayıcı koşulmadı; CI `e2e-main` koşar.
- Kırmızı yöntem: düzeltme geçici geri çevrildi, test koşuldu, `git checkout -- src` ile geri alındı; hiçbiri commit'e girmedi.

## Altyapı Değişiklikleri

Yok (göç, CI iskeleti, imaj değişmedi).

## Known Limitations / Follow-up

- **D-1940** (T609 C, ⚪): şifresiz hesapta geri alma metni sıfırlama bağlantısı gitti der (DÜŞÜK) — `DEFERRED_BACKLOG.d/T609.md`, açık.
- **D-1941** (T609 C, ⚪): işlem izi alan adı eşitliği tek yönlü korunuyor (DÜŞÜK) — aynı dosya, açık.
- **K-1651, K-1652** önceden kayıtlı (`PRODUCT_DISCOVERY_STATUS.md` satır 1719–1720); **K-1654, K-1655** bu task'ta eklendi (satır 1721–1722); **K-1653**: karar kaydında ve belgelerde bulunmuyor (`grep -rn "K-1653" Docs` boş), bu task onu kullanmadı.
- D-1936…D-1939 açılmadı (boş).

## ⚠ Kararlar ve açık noktalar

1. **P2-14 yeniden üretilemedi.** Demodaki "Varyant ekle ile eklenen satırda seçenek değeri kutusu yok" `main`'in `product-form.js`'iyle iki biçimde de yeşil: yeni form ("ilk satırda Mavi 1; eklenen satırda Mavi 1") ve kayıtlı seçenekli Vazo (aynı). Temiz derlemeli kırmızı denemesi (B parçası, `90bf48db` işaretlemesi + js) yeşil çıktı; E2E-13'e iki satır olarak kalıcı eklendi (gerileme koruması). Kod değiştirilmedi. `Varyant ekle` ölçümündeki sabit 200 ms bekleme D-1704 taramasını kırdığı için eklenen satırın seçenekleri dolana dek koşullu beklemeye çevrildi.
2. **Y2 yolu (K-1654, ⚠ öneriyle).** "Yayına al" kaydedilmemiş değişiklik varken kaydetme formunun düğmesi olur (görsel yükleme kayda bağlanmaz — K-1100, K-1171 (5) korunur).
3. **P2-1 "bitmiş" tanımı** (`PanelRefundSteps.RefundSettledItemsAsync`): kaleme geri ödeme gönderilmiş ve üstünde bekleyen geri ödeme, geri ödeme adımı borçlu kayıt (UC-131), açık ayıp talebi ve açık "mal dönmedi" kapanışı (K-1105) yok. Henüz hiç geri ödenmemiş kalem açık kalır (tutar bazlı geri ödemede IBAN gerekebilir).
4. **P2-3 ifadesi.** Teslim tarihi iade kaydı aynı günü gösteriyorsa ikinci kez yazılmaz; "(açık: N adet)" yalnız bazı birimler kapalı bazıları açıkken (N ≥ 1) yazılır.
5. **Tarayıcı betiksiz yol (b, c) yerelde koşulmadı.** B'nin son değişiklikleri (Y2 düğme seçicisi, D-1704 koşullu bekleme) yalnız betikli yolu etkiler; betiksiz yol devir-B2'de (öncesinde) yeşildi, son hâlde yerelde koşulmadı. C'nin akış değişiklikleri (E-53 iz taraması) de yerelde koşulmadı. Her ikisi CI `e2e-main`'de görülür.
6. **Birleştirme:** parçaların dalları birleştirilirken `STATUS_CHANGELOG.d/T609.md` add/add çakışması satırlar birlikte tutularak çözüldü.
7. **K-1653:** karar kaydında yok (yukarıda); bu task kullanmadı.

## Doğrulama — tur 1 (2026-12-04)

- **Durum:** ✗ FAIL — 2 bulgu (ikisi S1; biri ORTA, biri DÜŞÜK), düzeltme gerekli. Doğrulanan uç `18f179a5` (main `90bf48db` dalda, birleştirme gerekmedi); ayrıntı: doğrulama raporu (yardımcının `dogrulama-raporu-r1.md`).
- **Bulgu 1 (Y3; KK3, KK5, KK6; ORTA):** kayıtlı adresli üye ödeme adımını açınca önizlemenin teslimat satırı doluyor, ama ÖBF "Fatura bilgileri: , , /" ve MSS "ALICI:" boş — demonun Y3'te adını verdiği "ALICI:" hâlâ boş. Sayfa "fatura adresi teslimat adresiyle aynı" kutusunu ilk açılışta işaretli çiziyor (`Checkout.cshtml` `sameAsShippingChecked: !HasFormContentType || …`), model ise kutuyu işaretsiz okuyup faturayı boş adresten kuruyor (`CheckoutModel.ShowAsync`: `form.IsBillingSameAsShipping && shipping is not null`). Hiçbir şeye dokunmadan kutuları işaretleyip onaylayan üyenin siparişinde fatura adı "Ayşe Müşteri", sipariş sayfasındaki ÖBF "Fatura bilgileri: Ayşe Müşteri, Atatürk Cad. 5, Çankaya / Ankara" yazıyor: onaylanan metin ile siparişte gösterilen metin farklı (chromium betiksiz, akışın adım 30'u; doğrulayıcının geçici ölçümü). E2E-30 yalnız teslimat satırını ve "Ayşe Müşteri"nin metinde geçmesini ölçüyor; boş fatura satırı ve boş "ALICI:" testten geçiyor (her iki yolun gözleminde "Fatura bilgileri: , , /" görünüyor).
- **Bulgu 2 (P2-16; KK11; DÜŞÜK):** kargo ayarı sayfası `Amount()` yeniden `RequestFormat.FormatDecimal`'a döndürülünce Unit, `PaymentAndShippingPagesTests` ve akış yeşil kalıyor; birim testi yalnız `FormatAmount`'u, E2E-07 yalnız veritabanını okuyor. Düzeltme ekranda çalışıyor (E2E-07 ekran görüntüsü "89,90"), ama gerilemeyi yakalayan test yok.
- **Kabul kriterleri:** 1 (Y1), 2 (Y2), 4–10 kodda, testte ve kırmızı denemede ✓ (Y1 üç ayrı değişinim: kural, katalog, "Stoğa ekle" bekçisi; P2-1 sunucu reddi, P2-4, P2-2, P2-6, P2-8, P2-13, P2-15, P2-18, P2-19, K-1652 kırmızı); 3 (Y3) ✗; 8'in P2-16 kısmı test yönünden `~`.
- **Testler:** Unit 7769/7769 + Consistency 701/701, betik testleri 4/4; build `-warnaserror` temiz, format temiz; Integration (TAM: CI) 738/738 — dokunulan ve ilgili 20 sınıf; `EndToEndFlowTests` chromium betikli 4/4, betiksiz 4/4; dal CI run `47210912411` zorunlu işler ve CI Gate yeşil, "8. E2E (advisory)" sürüyor.
- **K-notu:** D-1944 (main'de advisory E2E işi 6 saatte iptal).

## Düzeltme 1 (2026-12-04)

Doğrulama tur 1'in iki bulgusu. Her parçada önce test yazıldı, düzeltmenin gövdesi geçici olarak eski davranışa çevrilip testin kırmızı verdiği görüldü (derleme kırmızısı değil, test kırmızısı), sonra dosya geri alındı.

### B1 — Y3 fatura satırı ve "ALICI" (KK3, KK5, KK6)

- **Neden:** sayfa "fatura adresi teslimat adresiyle aynı" kutusunu ilk açılışta işaretli çiziyordu (`Checkout.cshtml`: `!HasFormContentType || form.IsBillingSameAsShipping`), model ise değeri `false` okuyup önizlemedeki faturayı boş alanlardan kuruyordu. Onaylanan metin ≠ siparişte saklanan metin.
- **Düzeltme:** değer tek yerde, modelde kurulur: hiçbir şey gönderilmeden açılan adımda `CheckoutModel.OnGetAsync` formu `IsBillingSameAsShipping = true` ile açar (`02 §3.14.2`, `03 2.4.3`: varsayılan teslimat adresiyle aynı); girişten dönen müşterinin saklanan formu kendi değerini korur (`04 §3.6.2`). Görünüm kutuyu yalnız `form.IsBillingSameAsShipping`'ten çizer — önizleme ve kutu aynı değerden. Form kural kanıtı (`FormFieldRuleEvidence` 7.1.5.5, "kaldırılınca fatura formu açılır") görünüm satırından modelin satırına taşındı.
- **Testler:**
  - `CheckoutPageTests.TheFirstPreview_OfAMemberWithASavedAddress_CarriesTheBillingLineAndTheBuyer_AsTheTickedBoxSays_T609_Y3` (yeni): ilk GET'te kutu işaretli, ÖBF teslimat satırı, "Fatura bilgileri: Ali Veli, Atatürk Bulvarı 1, Çankaya / Ankara" ve MSS "ALICI: Ali Veli".
  - E2E-30 (`EndToEndFlowTests.SecondDemoForms.cs` `FirstPreviewAsync`): teslimat satırı, fatura satırı ve "ALICI: Ayşe Müşteri" ayrı ayrı ölçülür; ardından üye yalnız onay kutularını işaretleyip onaylar, sipariş sayfasındaki ÖBF'nin alıcı bölümü ve MSS'nin ALICI satırı onaylanan önizlemeyle karşılaştırılır.
- **Kırmızı (eski kod):** sayfa testi `Not found: "Fatura bilgileri: Ali Veli, Atatürk Bulvarı 1, Çan…"` (kutu ve teslimat satırı geçti); E2E-30 chromium betikli iki satır ✗: "fatura [, , /]; MSS ALICI []" ve "onaylanan […Fatura bilgileri: , , /]; saklanan […Fatura bilgileri: Ayşe Müşteri, Atatürk Cad. 5, Çankaya / Ankara]" — doğrulamanın gördüğü ayrılık birebir.
- **Yeşil:** sayfa testi ✓; E2E-30 betikli ve betiksiz: "fatura [Ayşe Müşteri, Atatürk Cad. 5, Çankaya / Ankara]; MSS ALICI [Ayşe Müşteri]"; onaylanan = saklanan.

### B2 — P2-16 sayfa bağlantısı (KK11)

Her yerin kendi çağrısını ölçen sayfa testi; her biri o çağrı `FormatDecimal`'a döndürülünce kırmızı:

| Yer | Test | Kırmızı (çağrı eski biçimde) |
|---|---|---|
| `ShippingAndDefaults.Amount()` (kargo ücreti, ücretsiz kargo eşiği, asgari sipariş) | `PaymentAndShippingPagesTests.TheSavedShippingAmounts_AreDrawnWithTheirKurusDigits_AfterTheSave_T609_P216` — kayıttan sonra `Input.ShippingFee` "89,90", eşik "750,50", asgari "120,10" | `Expected "89,90" Actual "89,9"` |
| `_ProductVariantEntry` varyant fiyatı | `ProductFormPageTests.TheVariantPrice_IsDrawnWithItsKurusDigits_P2_16` — `Input.Variants[0].Price` "89,90" | `Not found: name="Input.Variants[0].Price" value="89,90"` |
| `Coupons` tutar | `CouponsPageTests.AnAmountCouponsForm_DrawsTheAmountAndTheMinimumBasket_WithTheirKurusDigits_T609_P216` — `Input.Amount` "89,90" | `Expected "89,90" Actual "89,9"` |
| `Coupons` asgari sepet | aynı test — `Input.MinimumBasketAmount` "150,50" (tutar çağrısı doğruyken ayrı denendi) | `Expected "150,50" Actual "150,5"` |

### Öz denetim (düzeltme 1)

| Madde | Durum | Kanıt |
|---|---|---|
| B1 — ilk açılışta teslimat, fatura, ALICI dolu | ✓ | `CheckoutPageTests…T609_Y3`; E2E-30 iki yol; kırmızı yukarıda |
| B1 — kutu ve model aynı kaynaktan | ✓ | `Checkout.cshtml` `sameAsShippingChecked: form.IsBillingSameAsShipping`; değer `OnGetAsync`'te; sayfa testi kutuyu ve fatura satırını aynı yanıtta ölçer |
| B1 — onaylanan önizleme = saklanan ÖBF/MSS | ✓ | E2E-30 ikinci satır (alıcı bölümü ve ALICI karşılaştırması); eski kodda ✗ |
| B2 — kargo ayarı sayfa bağlantısı | ✓ | `PaymentAndShippingPagesTests…T609_P216`; kırmızı |
| B2 — varyant fiyatı | ✓ | `ProductFormPageTests…P2_16`; kırmızı |
| B2 — kupon tutarı / asgari sepet | ✓ | `CouponsPageTests…T609_P216`; iki ayrı kırmızı |
| KK5 (Y3) | ✓ | B1 satırları |
| KK6 (T608 (c) senaryosu fatura/ALICI'yı ölçer) | ✓ | E2E-30 ölçümü genişletildi, eski kodda kırmızı |
| KK11 (P2-14…-16, -18) | ✓ | P2-16 için yukarıdaki dört kırmızı; P2-14, -15, -18 değişmedi (tur 1'de ✓) |
| Var olan testler | ✓ | `FormInventoryConsistencyTests`, `FormFieldEnforcementTests` kanıt satırı taşınınca yeşil; Unit TAM yeşil |

### Testler (düzeltme 1)

- Unit TAM: 8470/8470 (Consistency dahil).
- Integration (TAM: CI): `CheckoutPageTests`, `PaymentAndShippingPagesTests`, `ProductFormPageTests`, `CouponsPageTests` — 163/163.
- Tarayıcı: `EndToEndFlowTests` chromium, `SHOPFOLIO_BROWSER_PATHS=Scripted` 4/4 ve `Scriptless` 4/4 (ayrı çağrılar); firefox/webkit CI'da.
- `dotnet format --verify-no-changes --include <değişen .cs>`: çıkış 0; build 0 uyarı.

## Doğrulama — tur 2 (2026-12-04)

**Sonuç: ✗ FAIL** (2 bulgu, S1). Doğrulanan uç `4164963a`; tam kapsam (KK1–KK13) yeniden.

- Tur 1 bulguları kapandı: Y3 fiziksel sepette ilk önizleme teslimat, fatura ve "ALICI: Ayşe Müşteri" dolu, onaylanan = saklanan (E2E-30 betikli ve betiksiz ✓; düzeltme geri alınınca `CheckoutPageTests…T609_Y3` ve E2E-30 kırmızı). P2-16 kargo, kupon, varyant sayfa testleri `FormatDecimal`'a dönülünce kırmızı.
- **Bulgu 1 (Y3; KK5; ORTA):** yalnız dijital/hizmet sepetinde, kayıtlı adresli üyenin ödeme adımı ilk önizlemesi sayfada görünmeyen kayıtlı adresi teslimat ve fatura satırına yazıyor ("Teslimat bilgileri: Ayşe Müşteri, 0532 555 11 22, Atatürk Cad. 5, Çankaya / Ankara", "Fatura bilgileri: Ayşe Müşteri, …", "ALICI: Ayşe Müşteri"); sayfada adres seçeneği ve "aynı" kutusu yok, fatura adı alanı boş. Fatura adresi yazılıp onaylanınca sipariş "Teslimat bilgileri: , , , /" ve yazılan fatura adresini saklıyor. `ShowAsync` kayıtlı adres seçimini ve `IsBillingSameAsShipping` önizlemesini sepette fiziksel kalem olup olmadığına bakmadan yapıyor (main'de seçim yalnız görünümdeydi; T609 B ile modele geçti). Öneri: seçim ve "aynı" değeri yalnız fiziksel kalemli sepette; dijital/hizmet sepeti için ilk önizleme testi.
- **Bulgu 2 (P2-7; KK9; DÜŞÜK):** `DispatchSender`'da `BrandNames.NameOf(brand, identity.BusinessName)` eski `brand.HasBrandName ? brand.DisplayName : null` hâline döndürülünce Unit ve `CustomerNoticeQueueTests`, `CustomerNoticeAfterOrderQueueTests`, `DispatchRetryAndMarkTests` yeşil kalıyor; birim testi yalnız `BrandNames.NameOf`'u ölçüyor.
- K-notu: D-1945 (saklı formda "Yeni adres" seçimi kayıtlı adrese dönüyor; kodda görüldü).

## Düzeltme 2 (2026-12-04)

Doğrulama tur 2'nin iki bulgusu ve K2 (D-1945). Kırmızı yöntemi: düzeltmenin gövdesi geçici olarak eski davranışa çevrildi, test koşuldu (test kırmızısı, derleme kırmızısı değil), dosya geri alındı; hiçbiri commit'e girmedi.

### B1 — Y3 dijital/hizmet sepeti (KK5)

- **Neden:** `ShowAsync` kayıtlı adresi ve "fatura = teslimat" önizlemesini sepette fiziksel kalem olup olmadığına bakmadan kuruyordu; onayın adres bölümü (`AddressBooks`) ise teslimatı ve "aynı" değerini yalnız fiziksel kalemli sepette kullanıyordu.
- **Düzeltme (tek kural):** sayfa adres kuralını üyelik modülünün tek evinden okur — `IMembershipModule.GetAddressRequirement` (`AddressFieldRules.RequirementOf`); "fatura = teslimat" kararı `AddressRequirement.TakesBillingFromShipping` yöntemine taşındı, `AddressBooks` ve ödeme adımı aynı yöntemi çağırır. Ödeme adımı sepeti okur, kalemlerin tiplerinden kuralı (`AddressNeed`) alır: kayıtlı adres seçimi ve teslimat önizlemesi yalnız `AsksShipping` iken; fatura ya teslimattan (`TakesBillingFromShipping`) ya sayfanın fatura alanlarından. Görünüm teslimat bölümünü ve "aynı" kutusunu da `AddressNeed`'den çizer. Özet okumasının adresleri olduğu gibi taşıdığı için (`CheckoutInput`: doğrulanmaz, başka bir şeye kullanılmaz) adresler kalemler bilindikten sonra özete konur; okuma tek kez yapılır.
- **Test:** `CheckoutPageTests.AMemberWithASavedAddress_AndNoPhysicalItem_SeesNoSavedAddressInThePreview_AndTheOrderKeepsWhatThePreviewWasMadeOf_T609_Y3_KK5` (Digital, Service): ilk GET'te teslimat bölümü, adres defteri, "aynı" kutusu ve kayıtlı adres yok, ÖBF teslimat satırı boş; fatura alanları yazılıp (sayfanın hiç çizmediği "aynı" değeri de gönderilerek) yeniden hesaplanınca ÖBF fatura satırı yazılan adres; onaydan sonra siparişin teslimat alanları boş, fatura alanlarından kurulan satır = onaylanan önizlemenin fatura satırı (saklanan metin kişisel değerleri yer tutucu olarak tutar, siparişin adresi doldurur).
- **Kırmızı:** teslimat kapısı kaldırılınca (`if (AddressNeed.AsksShipping || true)`) iki tip de `DoesNotContain() Failure … "Teslimat bilgileri: Kayıtlı Alıcı, 0532 123 4…"`; `TakesBillingFromShipping` gövdesi `isBillingSameAsShipping`'e çevrilince iki tip de `Not found: "Fatura bilgileri: Fatura Kişi, Fatura Sokak 7, Kad…"`. Fiziksel sepet testi (`…T609_Y3`, `…P27`) iki denemede de yeşil.
- **Ana akış:** E2E-30'a gözlem — adım 28'in üyesi, adım 39'un kurulumunda hizmet yayına alındıktan sonra sepetinde yalnız "Atölye Dersi" ile ödeme adımını açar: "adres seçenekleri 0; aynı kutusu 0", önizlemelerde "Ayşe Müşteri / Atatürk Cad. 5" yok. Sepetin adım 30'dan kalan satırları ölçüm için çıkarılır ve sonra geri konur. (Akışta adım 30 anında dijital/hizmet ürünü yayında değil; dijital ürün dosyası yalnız betikli yolda yükleniyor.)

### K2 — D-1945 saklı formda "Yeni adres"

- `04` 3.6.2: misafirken yazılan adres "formda yeni adres olarak durur ve adres defteri seçenek olarak yanına gelir". Kayıtlı adres yalnız hiçbir şey saklanmadan açılan adımda seçilir (`OnGetAsync` → `choosesSavedAddress: kept is null`); gönderilen ve saklanan form kendi seçimini korur.
- **Test:** `CheckoutPageTests.AFormKeptAcrossTheSignIn_KeepsItsNewAddress_AndDoesNotTurnToTheSavedOne_D1945` — "Yeni adres" ve yazılan adresle girişe giden üye döndüğünde `book-new` işaretli, ÖBF teslimat satırı yazılan adres; saklanmadan açılan adımda kayıtlı adres seçili.
- **Kırmızı:** `choosesSavedAddress: true` ile `Pattern not found … id=\"book-new\"[^>]*checked`. D-1945 `DEFERRED_BACKLOG.d/T609.md`'de ✅ kapandı.

### B2 — P2-7 e-posta adı (KK9)

- **Test:** `DispatchRetryAndMarkTests.WithNoBrandName_TheEmailsSenderAndBrandLine_AreTheBusinessName_NotTheDomain_T609_P27` — marka adı boş, `companies.business_name` "Ayşe Atölyesi": gönderilen B-4 e-postasının gönderen adı "Ayşe Atölyesi", HTML ve düz metin gövdesinde ad var.
- **Kırmızı:** `DispatchSender`'da `BrandNames.NameOf(brand, identity.BusinessName)` → `brand.HasBrandName ? brand.DisplayName : null`: `Expected "Ayşe Atölyesi" Actual "magaza.example.com"`.

### Madde 4 — "bozunca yeşil kalan test" taraması

Doğrulama tur 1 ve 2'nin kırmızı listesinde olmayan ya da birim testi yalnız yardımcıyı ölçen düzeltmeler geçici olarak geri çevrildi (Unit TAM + ilgili Integration sınıfları):

| Bulgu | Geri çevrilen yer | Sonuç | İşlem |
|---|---|---|---|
| P2-5 | `OrderDetail.ItemSteps.cs` "kargoya verilmemiş" ipucunun fesih şartı | `OrderDetailPageTests…T609_P25_KK7` kırmızı | — |
| P2-7 (vitrin) | `StorefrontFrameBuilder.WithBusinessNameFallback` → `brand` | `StorefrontShowcaseT607Tests…P24`, `SecondDemoFormsT609Tests…P27` kırmızı | — |
| P2-3 | müşteri sipariş sayfası `OrderPageModel.OpenUnitsText(item)` → eski "(açık: N adet)" ifadesi | **yeşil kaldı** (birim testi yalnız yardımcıyı ölçüyor) | `SecondDemoOrderTextsTests.TheCustomersOrderPage_DrawsTheOpenUnitsAndThePromise_ThroughTheirRules_P22_P23`; kırmızı: `Not found: "@if (OrderPageModel.OpenUnitsText(item) is string "…` |
| P2-2 (müşteri sayfası) | `_OrderPage.cshtml` `Model.PromiseText` → `Model.Shipping?.PromiseText` | **yeşil kaldı** (panel testi yalnız paneli ölçüyor) | aynı test; kırmızı: `Not found: "@if (Model.PromiseText is string promise)"` |
| P2-2 (panel, ifa süresi bir kez) | `MarkPeriods` | `OrderDetailPageTests…T609_P22_KK8` "Hizmetin ifa süresi" sayısını ölçüyor | — |
| P2-2 (ürün sayfası) | `Product.cshtml.cs` `PromisesShipping` | `StorefrontShowcaseT607Tests…P214` kaynak satırını ölçüyor | — |
| P2-17 | `NoticeNameOf` gövdesi | görünüm çağrısı T609 öncesinden; birim testi gövdeyi ölçüyor | — |
| P2-9 | metin sabitleri | birim testi metni doğrudan ölçüyor | — |

Öteki satırlar (Y1, Y2, Y3 fiziksel, P2-1, P2-4, P2-6, P2-8, P2-10, P2-11, P2-13, P2-15, P2-16, P2-18, P2-19, K-1652) doğrulama tur 1/2'de geri çevrilince kırmızı görüldü (rapor KK satırları).

### Öz denetim (düzeltme 2)

| Madde | Durum | Kanıt |
|---|---|---|
| B1 — seçim ve "aynı" yalnız fiziksel sepette | ✓ | `Checkout.cshtml.cs` `ShowAsync`: `AddressNeed.AsksShipping` bloğu, `TakesBillingFromShipping`; `…T609_Y3_KK5` iki kırmızı |
| B1 — önizleme ve onay kuralı tek yerden (ikinci denetim yok) | ✓ | `AddressBooks.cs` ve `Checkout.cshtml.cs` aynı `AddressRequirement.TakesBillingFromShipping`'i, `RequirementOf`'u (modül arayüzünden) okur; görünüm `Model.AddressNeed`'den çizer; `FormFieldRuleEvidence` 7.1.5.5 kanıt satırı yeni çağrıya taşındı (`FormInventoryConsistencyTests`, `FormFieldEnforcementTests` yeşil) |
| B1 — onaylanan = saklanan | ✓ | `…T609_Y3_KK5`: siparişin teslimat alanları boş, fatura satırı = onaylanan önizlemenin satırı |
| B1 — fiziksel sepet korunur | ✓ | `…T609_Y3`, `…P27` yeşil; E2E-30 fiziksel satırları iki yolda ✓ |
| B1 — ana akış gözlemi | ✓ | E2E-30 "yalnız hizmetli sepet" satırı, betikli ve betiksiz ✓ |
| K2 / D-1945 | ✓ | `…D1945`; kırmızı yukarıda; backlog ✅ |
| B2 — P2-7 bağlantısı | ✓ | `DispatchRetryAndMarkTests…T609_P27`; kırmızı yukarıda |
| KK5 (Y3) | ✓ | B1 satırları |
| KK9 (P2-6…-10) | ✓ | P2-7 B2; P2-6, P2-8, P2-10 tur 2'de kırmızı; P2-9 metin testi |
| Madde 4 taraması | ✓ | tablo yukarıda; iki yeşil kalan bağlantı kapandı |
| Yeni adlar İngilizce | ✓ | `AddressNeed`, `TakesBillingFromShipping`, `choosesSavedAddress`, `ServiceOnlyPreviewAsync`, `EmptyCartAsync` |

### Testler (düzeltme 2)

- Unit TAM: 8471/8471 (Consistency dahil); build `-warnaserror` 0 uyarı.
- Integration (TAM: CI): `CheckoutPageTests`, `ConfirmationStepIntegrationTests`, `DispatchRetryAndMarkTests`, `CustomerNoticeQueueTests`, `CustomerNoticeAfterOrderQueueTests`, `AddressTests` 118/118; `PageFormPatternTests`, `FormSecurity*` 27/27.
- Tarayıcı: `EndToEndFlowTests` chromium, `SHOPFOLIO_BROWSER_PATHS=Scripted` 4/4 (5 dk 2 sn) ve `Scriptless` 4/4 (4 dk 56 sn), ayrı çağrılar; firefox/webkit CI'da.
- `dotnet format --include <değişen .cs>`: çıkış 0.
- ⚠ E2E-30 hizmetli sepet satırının düzeltme geri çevrilmiş kırmızı koşusu yapılmadı (süre); B1 kırmızısı sayfa testinde. İlk deneme (adım 30 anında dijital ürün) ürün yayında olmadığı için sepete eklenemedi; gözlem adım 39 kurulumuna taşındı.

## Doğrulama — tur 3 (2026-12-04)

- **Durum:** ✓ PASS — tam kapsam (KK1–KK13, kontrol listesi, `09 §25`, güvenlik) baştan; 0 bulgu, 1 K-notu. Doğrulanan uç `344fc1a7` (main `90bf48db` dalın atası, birleştirme gerekmedi); ayrıntı: doğrulama raporu (yardımcı durum klasörü, `dogrulama-raporu-r3.md`).
- **Tur 2 bulguları kapandı:** Y3 dijital/hizmet sepeti — ekranda (E2E-30, adım 39 kurulumu, chromium betikli ve betiksiz) "adres seçenekleri 0; aynı kutusu 0; teslimat [, , , /]; fatura [, , /]; MSS ALICI []", sayfada görünmeyen kayıtlı adres yok; teslimat kapısı kaldırılınca (`AsksShipping || AddressBook.Count > 0`) `CheckoutPageTests…T609_Y3_KK5` iki tip ve E2E-30 kırmızı ("teslimat [Ayşe Müşteri, 0532 555 11 22, Atatürk Cad. 5, …]"); `TakesBillingFromShipping` gövdesi `isBillingSameAsShipping` olunca `…T609_Y3_KK5` kırmızı. P2-7: `DispatchSender` eski hâline dönünce `DispatchRetryAndMarkTests…T609_P27` kırmızı. D-1945: `choosesSavedAddress: true` ile `…D1945` kırmızı.
- **Kırmızı denemeler (üç toplu değişinim + iki tarayıcı koşusu):** her bulgunun düzeltmesi geçici geri çevrildi; Y1 (kural; "Stoğa ekle" bekçisi ayrı), Y2, Y3 (fiziksel, dijital, onay kuralı, saklı form), P2-1…P2-13, P2-15…P2-19, K-1652 ilgili testlerde kırmızı; P2-14 (kod değişmedi) için `product-form.js`'in "Varyant ekle" sonrası seçenek eşitlemesi kaldırılınca E2E-13 "eklenen satırda Mavi 0" kırmızı. Hepsi `git checkout -- src` ile geri alındı.
- **Testler:** Unit 7770/7770 + Consistency 701/701, betik testleri 4/4; build `-warnaserror` ve format temiz; Integration (TAM: CI) 931/931 — dokunulan ve ilgili 28 sınıf; `EndToEndFlowTests` chromium betikli 4/4 (127 gözlem ✓) ve betiksiz 4/4 (122 gözlem ✓). CI run `47248495174`: zorunlu işler, "8. E2E ana akış (blocking)" ve CI Gate ✓; "8. E2E (advisory)" koşuyor (D-1944).
- **Yapım raporuyla uyum:** öz denetim tabloları var ve kanıtlı; düzeltme 2'nin "E2E-30 hizmetli sepet kırmızı koşusu yapılmadı" notu bu turda kapandı (kırmızı görüldü).
- **K-notu:** D-1946 (dijital/hizmet siparişinin ÖBF'si boş "Teslimat bilgileri: , , , /" satırı taşır; önizleme = saklanan, varsayılan şablonun koşulsuz satırı).
