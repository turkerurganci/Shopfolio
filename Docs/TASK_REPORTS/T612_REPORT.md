# T612 — Beşinci demo bulguları: müşteri formu metinleri, başarı bildirimleri, hata özeti sırası, küçük düzeltmeler

**Faz:** F6 | **Durum:** ✓ Tamamlandı — doğrulama tur 1 PASS (2026-12-06) | **Tarih:** 2026-12-06

> Taslağı **yapım chat'i** doldurur; **doğrulama chat'i** finalize eder.
> Validator bu raporu **Faz 3'e kadar açmaz** (izolasyon kuralı).

Bulgu kaynağı `Docs/CHECKPOINT_REPORTS/DEMO_E2E_F6_5.md` (P5-1…P5-11; K-1669, K-1670, K-1671). İş bir ilk işçi ve beş devam turunda yapıldı (bağlam/süre bütçesiyle bölündü); bu rapor bütün task'ı anlatır.

---

## Yapılan İşler

- **P5-1 (KK1, KK2; adım 41).** Müşteriye giden doğrulama metninde model özelliği adı geçmez. Liste ya da iç içe satır tutan özellik de alandır: `FieldLabelRules` (mimari tarama) artık salt okunur listeleri ve satır listelerini de sayar; görünen adı yoksa ya da adı tek bir kod tanımlayıcısıysa (`"Items"`, `"OrderItems"`) ihlaldir; iki öznitelik biçimi (`[Display(Name)]`, `[DisplayName]`) okunur. Tarama ilk koşuda 14 ihlalle kırmızıydı; liste adları `FieldLabelCatalog`'a (Kalem, Görseller, İlgili ürünler, Sosyal medya bağlantıları, Kategoriler, İndirim, Seçenekler, Varyantlar, Seçenek değerleri) ve ekran etiketleri (`OrderScreenTexts.WithdrawalItemsLabel`, `CancelItemsLabel`) eklendi. Boş liste "seçim yapılmadı"dır: `FieldMessageCatalog.SelectionRequiredPattern` — "{0} için en az bir seçim yapın." (ör. "Cayılacak ürünler için en az bir seçim yapın."); kod `07` 6.2.2'nin `FieldRequired`'ı kalır, `ValidationPageFilter` satır tutan alanda bu kalıbı verir (`FieldTargets.HoldsRows`).
- **P5-7 (KK9, KK10; adım 41–42).** Cayma ve ayıp talebinde bütün alan hataları birlikte: yeni işaret `[HandlerFieldRules]` (yalnız işaretli işleyici), bağlamanın hatalarıyla işleyiciyi çalıştırır; işleyici kendi kurallarını (boş seçim, havale hattında IBAN zorunluluğu) ekleyip formu bir kez gösterir. Cayma'da IBAN zorunluluğu kapalı/adet değişti yanıtlarının önüne geçmez (geçerli seçim önce onlarla karşılaşır).
- **P5-5, P5-6 (KK7, KK8, KK11; adım 16, 31).** Hata özeti formun başında ve alan sırasında: E-33'te özet yayın durumu yan sütunundan önce (`_ProductFormBody.cshtml`); E-13'te özet sayfanın alan sırasında (`CheckoutModel.FormOrder`; ödeme yöntemi grubu özet bağlantısının hedefi olarak kimlik taşır). Ortak denetim `ErrorSummaryOrder.AssertAtHeadInFieldOrder` (özet başta, bütün hatalı alanlar birlikte, sayfa sırasında) dört ekranda kullanılır: E-33, E-13, E-18, E-19.
- **P5-2, P5-3, P5-4 (KK3–KK6; adım 10–11, 18, 56).** Logo ve site simgesi yüklemesi (E-43) ve kurumsal içerik görseli yüklemesi (E-41) ürün formununki gibi "Görsel yüklendi" der; "Satışı yeniden aç" (E-44, UC-166) "Kaydedildi" bildirimiyle döner (`NoticeRoutes` + `07` 6.3.1 `Saved` satırına UC-166).
- **P5-8 (KK12; adım 17).** E-35 kupon tablosunda tutar ile "TL" bölünmez: `DisplayFormat.UnbrokenAmount` (sayı ile TL arasında bölünmez boşluk; metin aynı).
- **P5-9 (KK13; adım 44).** E-37 kupon satırı vitrindeki gibi eksi işaretli.
- **P5-10 (KK14; adım 37; K-1672).** Kargosuz siparişte (teslim edilmiş fiziksel kalem ya da iade ulaşma kaydı yok) teslim tarihi düzeltmesi sunulmaz — işlem kataloğu artık yazıcının (UC-148) kabul ettiği koşulu kullanır; sunulduğunda alan kayıtlı tarihle dolu ve etiketi kalemleri adlar ("Teslim tarihi (Kupa, Tabak)").
- **P5-11 (KK15).** E-47 yasal metin önizlemesi `rich-text` sınıfıyla liste madde işaretli (vitrindeki gibi).
- **E-41 ek düzeltme (KK16'nın görüntü denetiminde bulundu; T534'ten beri).** Şube formunun "Görsel" grubu küçük resmin 8rem kutusuna sıkışıyordu; görsel yüklenince alt metin, dosya alanı ve "Görseli yükle" grubun dışına, "Kaydet"in altına taşıyordu. Grup form sütunu genişliğinde, yalnız küçük resim 8rem; kuralı kalmayan `content-form__branch-image` sınıfı işaretlemeden ve CSS'ten kalktı (nöbetçi sınıf testi). Yardımcı kabulü (sahip yerine).

## Etkilenen Modüller / Dosyalar

- Ortak altyapı: `Infrastructure/DisplayFormat.cs`, `Infrastructure/Notices/NoticeRoutes.cs`, `Infrastructure/Validation/FieldLabelCatalog.cs`, `FieldMessageCatalog.cs`, `FieldTargets.cs`, `HandlerFieldRulesAttribute.cs` (yeni), `ValidationPageFilter.cs`
- Ordering modülü: `Modules/Ordering/OrderOperationCatalog.cs` (yalnız teslim tarihi düzeltmesinin sunulma koşulu)
- Müşteri ekranları: `Pages/Orders/AfterSalesScreenModels.cs`, `OrderScreenModels.cs`, `OrderScreenTexts.cs`, `_DefectClaimScreen.cshtml`, `_WithdrawalScreen.cshtml`, `Pages/Storefront/Checkout.cshtml(.cs)`
- Panel: `Brand.cshtml.cs`, `ContentForm.cshtml.cs`, `_ContentFormBody.cshtml`, `Coupons.cshtml.cs`, `FirmIdentity.cshtml.cs`, `OrderDetail.cshtml`, `OrderDetail.Corrections.cs`, `_OrderDetailCorrections.cshtml`, `_ProductFormBody.cshtml`, `Pages/Shared/_LegalTextSection.cshtml`, `wwwroot/css/admin.css`
- Testler: Unit `FieldLabelRuleTests`, `FieldLabelRules`, `ViolationSamples/ModelBinding/Models.cs`, `PanelSuccessNoticeTests.T612`, `DisplayFormatTests`, `OrderOperationCatalogTests`; Integration `AfterSalesScreenTests.T612`, `CheckoutPageTests.T612`, `ProductFormPageTests.T612`, `OrderDetailPageTests.T612`, `LegalTextPageTests.T612`, `FieldValidationTests`, `ErrorSummaryOrder` (yeni ortak denetim); tarayıcı `WideTableTests.T612`, `BranchImageLayoutTests` (yeni)
- Belgeler: `07` 6.3.1 (`Saved` satırına UC-166), `11` T612 kabul kriteri 4 ve KK14 (K-1672), `PRODUCT_DISCOVERY_STATUS.md` (K-1672), `IMPLEMENTATION_STATUS.md` (T612 satırı), `STATUS_CHANGELOG.d/T612.md`, `DEFERRED_BACKLOG.d/T612.md` (D-2026, D-2027)

## Para, stok, durum kuralı değişmedi (KK19)

- `OrderOperationCatalog.cs`: yalnız teslim tarihi düzeltmesinin **sunulma** koşulu, yazıcının (UC-148, `02` 3.20.11) zaten kabul ettiği koşula indirildi (teslim edilmiş fiziksel kalem ya da iade ulaşma kaydı); yazıcı, durum geçişi, para ve stok aynı (K-1672).
- `AfterSalesScreenModels.cs`: cayma ve ayıp talebinde yalnız hataların **birlikte gösterilmesi**; yazım çağrıları aynı, kapalı/adet değişti yanıtlarının sırası korundu (`WithoutAnIban_TheClosedAndTheChangedQuantityAnswers_StayAsTheyWere_P5_7`).
- `Checkout.cshtml.cs`: yalnız hata özetinin sırası (`FormOrder`); sipariş yazımı ve tutar hesabı değişmedi.
- `Coupons.cshtml.cs`, `DisplayFormat.cs`: gösterim (bölünmez boşluk); kupon kuralı değişmedi. `FirmIdentity.cshtml.cs`: yalnız dönüş adresine `NoticeCode.Saved`.

## 04/07 taraması

Değişen metin ve kuralı anan yerler grep'lendi (`en az bir seçim`, `eksik seçim`, `boş olamaz`, `Görsel yüklendi`, UC-166, 9.16.8, 6.3.16.3, 2.3.2, 9.9.31, 7.1.9.1, 7.1.10.1): `04` 5.17.12 ve 7.1.8.1 "eksik seçim alan mesajıdır" yeni metinle uyumlu; 7.1.9.1, 7.1.10.1 "Alan mesajı" genel; 2.3.2 "hatalar birlikte, formun başında özet" uygulamanın kendisi; 9.9.5 "açık olmayan işlem gösterilmez" P5-10'u kapsar; 2.12.1.5 / 2.3.1.4 kısa süreli bildirimi genel söyler, 9.16.8 bildirim metni saymaz. `07` 6.3.1 tek değişen satırdı (UC-166, bu PR'da). Başka güncelleme gerekmedi.

## Kabul Kriterleri Kontrolü (öz denetim)

Kırmızı = düzeltme yokken (tur notları: `helper-state/.../impl/T612/devir.md` ve yardımcı ilerleme kaydı); yeşil = dal head'i.

| KK | Durum | Kanıt |
|---|---|---|
| KK1 P5-1 model özelliği adı yok (tarama) | ✓ | `FieldLabelRuleTests.Application_EveryInputAndQueryField_HasAVisibleName` (bütün `Pages` modelleri, müşteri formları dahil; ilk koşu 14 ihlal kırmızı → yeşil); ayrı ihlal örneği `Sample_FieldWithoutAVisibleName_IsReported_AndTheLabeledOneIsQuiet` (`Choices` adsız salt okunur liste, `Tags` adı kendi özellik adı — iki ihlal; `[DisplayName("Notlar")]` sessiz); `DisplayNameThatIsAnIdentifier_IsNoVisibleName` (5 satır) |
| KK2 P5-1 boş cayma seçimi sade metin | ✓ | `AfterSalesScreenTests.TheWithdrawalWithoutAChoiceAndWithoutAnIban_ShowsBothErrorsTogether_InPlainTurkish_P5_1_P5_7`; `FieldValidationTests.Post_WithoutAnyItemRow_Is422WithTheRequiredMessage` ("Kalemler için en az bir seçim yapın.") |
| KK3 P5-2 logo ve simge bildirimi | ✓ | `Brand.cshtml.cs` yükleme işleyicisi; `PanelSuccessNoticeTests.EveryPanelImageUpload_TellsImageUploaded_P5_2_P5_3` (kırmızı → yeşil); görüntü `impl/T612/goruntu/E-43-marka-logo-{390,768,1280}.png` |
| KK4 P5-3 kurumsal içerik görsel bildirimi | ✓ | `ContentForm.cshtml.cs`; aynı test; `E-41-kurumsal-*.png`, `E-41-sube-gorsel-*.png` |
| KK5 P5-4 "Satışı yeniden aç" bildirimi | ✓ | `PanelSuccessNoticeTests.TheSalesReopening_RedirectsWithTheSavedNotice_AndHasItsRow_P5_4`; `NoticeRoutes` UC-166 → UC-99; `07` 6.3.1; `E-44-satis-ac-*.png` |
| KK6 P5-2…P5-4 var olan bildirim testinde | ✓ | var olan `PanelSuccessNoticeTests` sınıfının parçası (`PanelSuccessNoticeTests.T612.cs`); yükleme işleyicileri bildirimle keşfedilir (liste değil, 3 işleyici); taramanın ihlal örneği `TheUploadScan_FindsAnUploadWithoutItsNotice` |
| KK7 P5-5 E-33 hata özeti başta | ✓ | `ProductFormPageTests.ARefusedSave_ShowsTheErrorSummaryAtTheHeadOfTheForm_BeforeThePublishState_P5_5` (kırmızı → yeşil); `E-33-urun-hata-*.png` |
| KK8 P5-6 E-13 alan sırası | ✓ | `CheckoutPageTests.TheConfirmationWithEmptyFields_ListsTheErrorsInThePagesOrder_P5_6` (kırmızı → yeşil; ödeme yöntemi grubu kimliği dahil); `E-13-odeme-hata-*.png`, `E-13-odeme-*.png` |
| KK9 P5-7 cayma hataları birlikte | ✓ | `AfterSalesScreenTests.TheWithdrawalWithoutAChoiceAndWithoutAnIban_…_P5_1_P5_7`, `TheWithdrawalWithoutAChoiceAndAMalformedIban_ShowsBothErrorsTogether_P5_7`; koşul testi `WithoutAnIban_TheClosedAndTheChangedQuantityAnswers_StayAsTheyWere_P5_7`; `E-18-cayma-hata-*.png` |
| KK10 P5-7 ayıp talebi hataları birlikte | ✓ | `AfterSalesScreenTests.TheDefectClaimWithoutAnItemAndWithoutADescription_ShowsBothErrorsTogether_P5_7`; `E-19-ayip-hata-*.png` |
| KK11 P5-5…P5-7 ortak test | ✓ | `ErrorSummaryOrder.AssertAtHeadInFieldOrder` — E-33, E-13, E-18 (iki test), E-19 aynı denetimden geçer (özet başta, bütün hatalı alanlar, sayfa sırası) |
| KK12 P5-8 tutar ve birim | ✓ | `WideTableTests.TheCouponTable_NeverSplitsAnAmountFromItsUnit_T612_P58_KK12` (üç motor × iki yol; kırmızı → yeşil 6/6); `DisplayFormatTests.UnbrokenAmount_IsTheAmount_WithANoBreakSpaceBeforeTL_T612`; `E-35-kuponlar-*.png` |
| KK13 P5-9 kupon eksi işareti | ✓ | `OrderDetailPageTests.TheCouponRow_CarriesTheMinusSign_AsTheStorefrontDoes_T612_P59_KK13` (kırmızı → yeşil); `E-37-siparis-kupon-*.png` |
| KK14 P5-10 (K-1672) | ✓ | sunulmaz: `OrderDetailPageTests.AnOrderWithoutADeliveredPhysicalItem_DrawsNoEmptyDeliveryDateForm_T612_P510_KK14`, `OrderOperationCatalogTests.CorrectDeliveryDate_NeedsADeliveredPhysicalItem_NotADigitalOrServiceOne_1_11_25_T612`; dolu ve kalemli: `TheDeliveryDateField_NamesThePhysicalItems_AndOpensWithTheirDate_T612_P510_KK14`; `E-37-siparis-teslim-*.png` ("Teslim tarihi (Kupa, Tabak)", 05.12.2026), `E-37-siparis-dijital-*.png` |
| KK15 P5-11 liste işareti | ✓ | `LegalTextPageTests.ThePreview_DrawsTheListsWithTheirMarks_T612_P511_KK15` (kırmızı → yeşil); `E-47-yasal-*.png` |
| KK16 390/768/1280 görüntü | ✓ | on ekran (E-13, E-18, E-19, E-33, E-35, E-37, E-41, E-43, E-44, E-47) üç genişlikte `helper-state/shopfolio/impl/T612/goruntu/` (45 dosya); taşma 0; devirde bakılmayan 21 görüntünün hepsine devam 6'da bakıldı (liste ve bulgular "Görüntü bakışı (devam 6)"), T612'nin bozduğu şey yok, düzeltme gerekmedi; E-13 sorusu betik etkisi, kanıt "E-13 ödeme yöntemi sorusu" |
| KK17 önce kırmızı test | ✓ | her davranış bulgusunda (P5-1 tarama 14 ihlal; P5-2…P5-11 testleri; E-41 `BranchImageLayoutTests` 6/6 kırmızı "taşan 53 px; dar grup True") kırmızı koşu düzeltmeden önce, tur notlarında |
| KK18 nöbetçi ve geniş tablo yeşil | ✓ | `StyledClassScanTests` 19/19; `WideTableTests` + `BranchImageLayoutTests` üç motor × iki yol 36/36 |
| KK19 para, stok, durum değişmedi | ✓ | yukarıdaki bölüm |
| KK20 K-1670, K-1671 | ✓ | gözlemlere (K-1670 listesi) dokunulmadı; K-1671 doğrulama biçimi ana oturumun; T612 dışı iki gözlem kayıtta: kenar çubuğu D-2026, E-33 boş kayıtta tek hata D-2027 |

## Test Sonuçları

- Unit TAM: 8520/8520 (devam 2; devam 4'te bir koşu 8519/8520 — kararsız bir test, adı çıktıda kesik; ikinci koşu 8520/8520, aynı ikili; yardımcı kabulü, CI TAM'ı koşar).
- Integration: devam 1'de dokunulan sınıflar 57 + 173 + 136; devam 2'de değişen sayfaların sınıfları 190/190.
- Tarayıcı: `WideTableTests.T612` 6/6; `BranchImageLayoutTests` + `WideTableTests` 36/36; `StyledClassScanTests` 19/19.
- Erişilebilirlik firefox `audit` Scripted 1/1; Scriptless iki kez "Page crashed" (makine yükü, 21 konteyner; Firefox çökmesi, denetim sonucu değil) — son tur aşağıda.

## Görüntüler

Yol: `C:/Users/teknodeveloper/.claude/helper-state/shopfolio/impl/T612/goruntu/`. Bakılan ve sorun görülmeyen (devam 3–4): E-19-ayip-hata 1280/390, E-37-siparis-teslim 1280, E-37-siparis-kupon 390, E-47-yasal 1280, E-41-sube-gorsel (düzeltme sonrası), E-13, E-33, E-35, E-43, E-44 (devam 3, kısmen). Kalan bakış sonuçları "Son koşular" bölümünde.

## ⚠ Kararlar (sahip yerine, yardımcı)

1. Boş liste metni katalogda tek kalıp (`SelectionRequiredPattern`); kod `FieldRequired` kalır.
2. `[HandlerFieldRules]` yalnız işaretli işleyicilerde (cayma, ayıp talebi); öteki formlar bağlama hatasında hemen döner.
3. Panel liste adları `FieldLabelCatalog`'a eklendi (tarama bütün modelleri kapsadığı için).
4. Cayma'da IBAN zorunluluk denetimi öne alındı; koşul: kapalı/adet değişti yanıtı değişmez — `WithoutAnIban_TheClosedAndTheChangedQuantityAnswers_StayAsTheyWere_P5_7`.
5. "Tek kalemi kapanmış + IBAN istenen" durum kurulamıyor (IBAN ilk beyanda kayda geçer); ek test istenmedi.
6. Ödeme yöntemi grubuna kimlik (özet bağlantısının hedefi) ve cayma/ayıp özetlerinin alan sırası KK8/KK11 kanıtında.
7. P5-10 sapması: kargosuz siparişte düzeltme sunulmaz — plan düzeltmesi ve K-1672 bu PR'da.
8. E-41 şube "Görsel" grubu: görüntü denetiminde bulunan ek düzeltme (T534'ten beri), yardımcı kabulü; `BranchImageLayoutTests` kırmızı (6/6, taşan 53 px) → yeşil.
9. Unit 8519 → tekrar 8520 kabul (kararsız test, CI TAM koşar).
10. Panel kenar çubuğunun tam sayfa görüntüde kesilmesi T612 öncesi → D-2026 (F6 kapısı).
11. Firefox "Page crashed": bir kez yeniden, sürerse yalnız panel sipariş detayı Scriptless tek başına; o da çökerse ⚠ (tarayıcı çökmesi) — PR'ı bekletmez.

## Known Limitations / Follow-up

- D-2026 (kenar çubuğu, F6 faz kapısı).
- D-2027 (E-33 boş kayıtta yalnız "Tip" hatası; T612 öncesi, F6 faz kapısı).

## Son koşular (PR sonrası)

Head `37305f7d` ikilisiyle (soğuk restore + build temiz), test DB Postgres 17 `track_commit_timestamp=on`:

| Koşu | Sonuç |
|---|---|
| Erişilebilirlik firefox `audit` Scriptless (önceki iki çökmenin yeniden koşusu) | 1/1 yeşil, 328 sn, çökme yok |
| Erişilebilirlik firefox `scan` Scripted (`AccessibilityScanTests` + `AccessibilityCriteriaTests`) | 6/6 yeşil, 282 sn |
| Erişilebilirlik firefox `scan` Scriptless | 6/6 yeşil, 265 sn |
| Değişen sayfaların tarayıcı testleri chromium iki yol: `ValidationStateTests` (hata özeti, cayma/ayıp, ödeme adımı, ürün formu, panel formları), `DefectClaimFieldTests`, `FourthDemoCheckoutTests` (ödeme adımı, kupon), `EnterKeyTests`, `BrandColourObservationTests` (marka), `NarrowClassTests` (panel sipariş, kupon, yasal metin, içerik, satış kapısı dar sınıf) | 143/143 yeşil, 164 sn |

Erişilebilirlik `audit` Scripted 1/1 devam 4'te. Sayfa tarayıcı testlerinin firefox/webkit payı CI "8. E2E"de.

Görüntü bakışı (bu tur): E-37-siparis-dijital 1280 — dijital + kargolanmamış fiziksel kalemli siparişte "Düzeltmeler"de teslim tarihi formu yok (K-1672 beklentisi), taşma yok; E-41-sube-yeni 390 — "Görsel" grubu sütun genişliğinde, "Kaydet" grubun altında; E-13-odeme-hata 390 — özet formun başında, 13 hata sayfa sırasında (iletişim → teslimat → fatura → ödeme yöntemi → onay kutuları), alan mesajları sade. Gözlem (T612 dışı, T611 ⚠ ile aynı ortam etkisi): ödeme yöntemi grubunda tek seçenek "Havale" işaretli görünürken özet "Ödeme yöntemi boş olamaz" diyor — görüntü betiği boş form gönderiyor, sayfa tek seçeneği yeniden işaretli çiziyor; davranış değişikliği T612'de yok, düzeltilmedi. Devirdeki öteki bakılmayan görüntüler (E-19 768; E-37 teslim 390/768, kupon 768/1280; E-47 390/768; E-13 GET; E-41-kurumsal; E-18/E-43 390+768; E-35 768/1280; E-33 768/1280) bu turda bakılmadı (bütçe) — devam 6'da bakıldı, aşağıda.

## Görüntü bakışı (devam 6)

Devirdeki listenin 21 görüntüsünün hepsine Read ile bakıldı (taşma, üst üste binme, kesik metin, sıra, P5 karşılığı):

| Görüntü | P5 karşılığı / bulgu |
|---|---|
| E-19-ayip-hata 768 | özet formun başında, alan altında aynı sade mesaj (P5-5/P5-7); sorun yok |
| E-37-siparis-teslim 390, 768 | "Teslim tarihi (Kupa, Tabak)" alanı 05.12.2026 ile dolu (P5-10); sorun yok |
| E-37-siparis-kupon 768, 1280 | kargolu sipariş, teslim tarihi formu dolu ve kalemli; sorun yok. 1280'de kenar çubuğu "Yasal metinler"de kesik — tam sayfa çekimin etkisi (`admin.css` `.panel-menu__list` `position: sticky; max-height: 100vh; overflow-y: auto`, T552), D-2026 |
| E-47-yasal 390, 768 | önizleme okunur, taşma yok (P5-11 liste maddeleri sözleşme metninde); sorun yok |
| E-13-odeme 390, 768, 1280 | alan sırası iletişim → teslimat → fatura → ödeme yöntemi → özet → onay; 1280'de özet sağ sütunda. 768'de alttaki "Ödenecek toplam" şeridi "Sipariş özeti" başlığını örtüyor — `.checkout__bar` `position: sticky; bottom: 0` (T611), tam sayfa çekimde ilk pencerenin altında (900 px) duruyor; gerçek ekranda pencerenin altında kayar. T612 dışı, çekim etkisi |
| E-41-kurumsal 390, 768, 1280 | liste kartları, rozetler ve "Yeni" düğmeleri düzgün; 1280'de kenar çubuğu kesiği (D-2026) |
| E-18-cayma-hata 390, 768 | özet "Cayılacak ürünler için en az bir seçim yapın." sade metin (P5-1), formun başında; sorun yok |
| E-43-marka-logo 390, 768 | "Görsel yüklendi" bildirimi görünür (P5-2). Bildirim 390'da "Logoyu yükle"nin altına, 768'de "Site simgesi" başlığının yanına düşüyor — kısa süreli bildirim `components.css` `.message--short-lived` `position: fixed` (04 2.3.1.4), tam sayfa çekimde ilk pencerenin altında; çekim etkisi |
| E-35-kuponlar 768, 1280 | "50 TL", "500 TL" bölünmeden (P5-8); 768 kart, 1280 tablo; sorun yok |
| E-33-urun-hata 768, 1280 | özet formun başında, yayın durumundan önce (P5-5); sorun yok. Gözlem (T612 öncesi, T612 `_ProductFormBody.cshtml`'de yalnız özetin yerini değiştirdi): boş kayıtta özet yalnız "Ürün tipi boş olamaz." diyor; ürün adı ve üretim yeri de boş ve zorunlu — D-2027 |

T612'nin bozduğu bir şey görülmedi; düzeltme ve yeniden çekim gerekmedi.

## E-13 ödeme yöntemi sorusu (devam 6)

Soru: hata görüntüsünde tek seçenek "Havale" işaretli görünürken özet "Ödeme yöntemi boş olamaz" diyor. Sonuç: **görüntü betiğinin etkisi**, uygulama hatası değil.

- Alanı değiştiren adım: `impl/T612/cek.sh` `PLACE` adımı `#checkout-form input[type=checkbox],#checkout-form input[type=radio]` hepsini `checked=false` yapıp gönderiyor — ödeme yöntemi radyosu da boşalıyor, istek `PaymentMethod` taşımıyor; işleyici (`Checkout.cshtml.cs` `input.PaymentMethod is null` → `FieldRequired`) doğru olarak "boş" diyor. Yeniden çizimde `ChosenMethod` seçilebilir tek yöntemi varsayılan alıyor (`DefaultMethod()`), radyo işaretli çiziliyor; sonraki gönderim yöntemi taşır.
- Ölçüm (kart ayarsız, tek yöntem Havale; `impl/T612/e13-kanit.sh`, görüntüler `impl/T612/kanit/e13-*-390.png`; onay kutuları işaretsiz, sipariş oluşmadı):

| Yol | Gönderimden önce | Gönderilen `PaymentMethod` | Özette ödeme yöntemi hatası |
|---|---|---|---|
| betikli (cek.sh `PLACE`, her kutu ve radyo boşaltılır) | Havale işaretli | yok | var |
| (a) yöntem seçilmeden (yalnız ödeme radyosu betikle boşaltılır) | Havale işaretli | yok | var |
| (b) betiksiz, "Havale" seçili | Havale işaretli | `BankTransfer` | yok (yalnız onay kutusu hataları) |

- (a) gerçek kullanıcıda oluşmaz: sayfa tek yöntemi baştan işaretli açar, işaretli radyo kullanıcı tarafından boşaltılamaz. T612'nin bu alandaki değişikliği yalnız `fieldset`'e kimlik (`id="PaymentMethod"`, özet bağlantısının hedefi); gönderim ve seçim mantığı `git diff origin/main` ile aynı. Düzeltme gerekmedi.

## Doğrulama — tur 1 (2026-12-06)

- **Durum:** ✓ PASS — bulgu yok; 1 K-notu backlog'a (D-2028). Doğrulanan uç `85b8c0ad` (main `9213b715` dalda, birleştirme gerekmedi). Dal CI run `47673338141` (head `85b8c0ad`, tek seferlik okuma): Lint, Build, Unit, Integration, Contract, Migration, Paketleme, E2E ana akış (blocking) ve CI Gate pass; E2E (advisory) okuma anında sürüyordu (sonuç yok; yeni tarayıcı testleri yerelde üç motor iki yol yeşil). Ana dal son üç tamamlanmış run: `47650602216` Publish success, `47641799560` Publish success, `47641799490` CI cancelled (yalnız E2E advisory işi sonraki push'la kesildi; öteki işler ve CI Gate success).
- **Kabul kriterleri ve KK1–KK20:** hepsi ✓. P5-1: tarama bütün `IFormInput`/`IQueryModel` modellerini, salt okunur listeleri ve iki ad özniteliğini (`Display`, `DisplayName`) kapsıyor; kendim bir müşteri formuna (`SubmitDefectClaimInput`) adsız salt okunur liste ve adı kendi tanımlayıcısı olan liste ekledim → `Application_EveryInputAndQueryField_HasAVisibleName` iki ihlalle kırmızı; ayrı ihlal örneği (`UnlabeledFieldInput.Choices`, `.Tags`) var; dışlama yalnız tek CamelCase sözcük ve kendi adı. P5-7: `[HandlerFieldRules]` yalnız UC-43 ve UC-45 işleyicilerinde; geçici testlerle bağlama hatasıyla çalışan işleyicide kayıt yazılmadığını gördüm (seçili kalem + biçimsiz IBAN + `Confirmed=true` → 422, cayma kaydı 0; bozuk adet + biçimsiz IBAN → 422 iki hata; ayıpta seçili kalem + boş açıklama → 422, talep 0; yabancı kalem + biçimsiz IBAN → 404). Cayma'da IBAN sırası: `WithoutAnIban_TheClosedAndTheChangedQuantityAnswers_StayAsTheyWere_P5_7` ve yabancı kalem/biçimsiz IBAN denetimlerini main'in `AfterSalesScreenModels.cs`'iyle de koştum: üçü aynı (303 `QuantityExceedsOpen` ×2, 303 `OperationClosed`, kayıt 0, durumlar Shipped/Preparing). P5-10 (K-1672): sunulma koşulu (`OrderOperationCatalog`), yazıcının yeniden denetimi (`CorrectDeliveryDateAsync`: katalog kararı + teslim edilmiş fiziksel kalem) ve formun çizim koşulu (`DeliveryDateItemNames`) aynı; iade ulaşma kaydında işlem açık kalır, yalnız ulaşma formu çizilir; `03` 1.11.25 "teslim işaretinden sonra" ve `02` 3.20.11 (firmanın girdiği fiziksel teslim tarihi) ile uyumlu; karışık siparişte (iptal edilmiş fiziksel + teslim edilmiş hizmet, 2026-LPQA8C; kargolanmamış fiziksel + dijital, 2026-MD8RMJ) yazıcının zaten reddettiği boş form artık çizilmiyor, kaybolan geçerli düzeltme yok.
- **Ekranda demo adımları (yerel parça B, kendi betiğimle 390/768/1280):** adım 41 cayma seçimsiz → "Cayılacak ürünler için en az bir seçim yapın." (özet başta); adım 42 ayıp boş → özet başta iki hata (ürün, açıklama); adım 31 ödeme adımı → özet sayfa sırasında (fatura adresi alanları, ödeme yöntemi, onay kutuları); adım 16 ürün formu → özet yan sütundan ve formdan önce (1280'de yan sütun yapışkan; odak hatalı alana kaydırınca aşağıda görünüyor, kaydırmasız konumu formun yanında); adım 10–11 logo yükleme ve adım 18 şube görseli → "Görsel yüklendi"; şube "Görsel" grubu üç genişlikte alanlarını taşıyor (galeri ve ilgili ürünler grupları gibi sütun genişliğinde); adım 56 kapat → yeniden aç → "Kaydedildi"; adım 17 kupon tablosu 1280'de "Sabit tutar · / 50 TL" (tutar ile TL bir satırda); adım 44 "Kupon (HOSGELDIN10) -102 TL"; adım 37 kargolu siparişte "Teslim tarihi (Kupa, Tabak)" kayıtlı tarihle dolu, kargosuz ve karışık siparişte form yok; P5-11 önizlemede liste işaretli (`disc`). 390'da yatay taşma yok.
- **Kırmızı–yeşil (kendim, `src` geçici bozma → geri alma):** Unit 3 kırmızı (P5-2/P5-3 yükleme taraması, P5-4, P5-10 katalog); Integration T612 testlerinin 10'u da kırmızı (P5-1 metin, P5-7 cayma ve ayıp, IBAN denetimini öne alınca `StayAsTheyWere` 422'ye döndü, P5-5, P5-6, P5-9, P5-10 ×2, P5-11); tarayıcı chromium iki yol 4 kırmızı (P5-8 1280'de "50 TL (iki satır)", E-41 "taşan 53 px; dar grup"). Başarı bildirimi testi yükleme işleyicilerini koddan buluyor (3 işleyici); "Satışı yeniden aç" adıyla sabitlenmiş, `NoticeRoutes` satırıyla birlikte.
- **Değişen var olan test beklentileri:** `FieldValidationTests` iade kalemleri "Kalemler boş olamaz." → "Kalemler için en az bir seçim yapın." — kural değişikliği (boş liste eksik seçimdir; `04` 5.17.12, 7.1.8.1); `FieldLabelRuleTests` örnek beklentisine iki yeni ihlal eklendi (genişleme, gevşeme yok); `WideTableTests` yalnız `partial`. Uydurma beklenti yok.
- **Para, stok, durum:** cayma ve ayıp yazım yolları, ödeme adımının sipariş yolu ve tutar hesabı değişmedi; panel kupon satırı yalnız gösterim işareti. Var olan para testleri değişmeden yeşil (AfterSales, Checkout, OrderDetail sınıfları; CI Integration TAM).
- **Testler:** restore; build `-warnaserror` 0/0; format (dalın 33 `.cs`) temiz; Unit 8520/8520; Integration AfterSales + Checkout + ProductForm + LegalText + FieldValidation + Coupons 222/222, OrderDetail 130/130, ContentPanel + HomeAndFirm + Branding + SalesGate 119/119; `WideTableTests` + `BranchImageLayoutTests` üç motor iki yol 36/36; `StyledClassScanTests` Unit içinde yeşil; erişilebilirlik firefox audit 1/1 · 1/1, scan 6/6 · 6/6; `12_matris_denetle --kapsam 1-77` hata 0. Task'ın `12` satırı yok (KP'siz demo task'ı; `11 §7.1` 07:§6.3 izlenebilirlik satırı faz kapısında dolar); `Durum` hücresi değişmedi.
- **Backlog:** D-2026 ve D-2027 doğru ertelenmiş — D-2027 (E-33 boş yeni üründe tek hata) demo adımı 16'nın bulgusu değil; KK9/KK10 P5-7'yi E-18/E-19'a bağlıyor; T612 öncesi davranış.
- **Yapım raporu karşılaştırması:** uyumlu; öz denetim tablosu (KK1–KK20) kanıtlı.
- **K-notları:** D-2028 (UC-40 kalem iptalinde seçimsiz + biçimsiz IBAN gönderiminde yalnız IBAN hatası çıkıyor; `04` 5.17.12 "hatalar birlikte"; T612 öncesi, P5-7'nin kapsamı dışında).
