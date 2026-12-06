# T611 — Dördüncü demo bulguları: ekran yerleşimi, nöbetçi sınıf testi, Enter, başarı mesajları, ödeme adımı

**Faz:** F6 | **Durum:** ✓ Tamamlandı — doğrulama tur 7 PASS (2026-12-06; tur 1–6 ✗ FAIL) | **Tarih:** 2026-12-05

> Taslağı **yapım chat'i** doldurur; **doğrulama chat'i** finalize eder.
> Validator bu raporu **Faz 3'e kadar açmaz** (izolasyon kuralı).

Bulgu kaynağı `Docs/CHECKPOINT_REPORTS/DEMO_E2E_F6_4.md` (G1, P4-1…P4-12, §5 gözlemler — K-1662). İş beş yapım parçasında (A ortak parçalar ve nöbetçi test; B müşteri ödeme ve sipariş ekranları; C panel yerleşimi; D panel davranış bulguları; E hesap ve hafif müşteri ekranları) ve bir kapanış turunda (K) yapıldı; bu rapor bütün task'ı anlatır. Görüntüler: yardımcı durum klasörü `impl/T611/goruntu/{A,B,C,E,K}` (390/768/1280).

---

## Yapılan İşler

- **KK1 nöbetçi test.** `tests/Shopfolio.UnitTests/Architecture/StyledClassScan.cs` + `StyledClassScanTests.cs`: işaretlemede (görünüm, kod, betik) geçen her sınıfın, sayfanın yüklediği CSS'te boş olmayan bir kuralı vardır; kuralı gerekmeyen sınıf işaretlemeden kalktı, test/betik kancası olan sınıflar gerekçeli `Hooks` listesinde. Kırmızı başlangıç 335 bulgu / 297 ad; birleşik dalda yeşil.
- **KK2–KK9 ortak parçalar (A).** Sınıfsız gönder düğmesi tek kural (`button[type="submit"]:not([class])`), `button--danger`, form boşlukları, onay kutusu, tablolar (`IsOneLine`), altbilgi ve adres ayracı (`DisplayFormat.Address`), yasal liste, E-51/E-41, ipucu notu.
- **KK10–KK16 müşteri ekranları (B).** E-12, E-13 (geniş sınıfta özet sağda; dar/orta sınıfta başta katlanmış satır; işlem rehberi listesi), E-14, E-16, E-17, E-18, E-19.
- **KK17–KK20 panel ekranları (C) ve hafif ekranlar (A, C, E).** E-33 (kart tablolar, yan sütun solda — K-1665 (6)), E-37 (iki sütun, düzeltmeler kalemlerden sonra, dar sınıfta katlanan gruplar), E-36, E-43, E-25, E-26, E-27, E-15, E-10, E-20, SSS ve öteki ekranlar.
- **KK21–KK32 davranış bulguları (B, D, E).** P4-1 Enter (E-13 onay, kupon alanında "Uygula"; E-43 "Kaydet"), P4-2 boş ad 422, P4-3 "Kaydedildi" (E-37 bütün işleyiciler, E-47), P4-4 yeni adres alanları, P4-5 özet satırı, P4-6 düzeltme alanları dolu, P4-7 silme onayı ekranda, P4-8 marka metni, P4-9 telefon biçimi, P4-10 "sepetinizde", P4-11 iade satırı ürünü söyler, P4-12 E-47 durum bir kez.
- **Kapanış turu (K).** (1) 768 px'te üst çerçevenin "Ara" düğmesi harf harf kırılıyordu: düğme tek satır, alan esner (`storefront.css` `.site-search > .button`). (2) Birleşik dalda erişilebilirlik denetimi E-10 ve E-13'te 1.3.2/2.4.3 sonuçsuzdu (odak yukarı-sola sıçrıyordu): E-10'da şubeler formun satırının altından başlar (K-1668 (2); `04` 5.10.15); E-13 düzeltme 1'de çözüldü (aşağıda). (3) P4-9'un sonucu olan iki test beklentisi biçimli telefona çevrildi (aşağıda). (4) Belge sürüm notları. (5) Biçim düzeltmesi (`OrderDetailPageTests.T611.cs` boşluk).
- **Düzeltme 1 (E-13, yardımcı kararı).** Kapanış turu sekme sırasını özeti geniş sınıfta SOLA alıp `04` 5.13.32'yi değiştirerek çözmüştü; kabul edilmedi (demo bulgusunun ölçüsü "özet sağda ve görünür kalır"; ölçü belge uygulamaya uydurularak değiştirilmez). 5.13.32 main'deki cümlesine döndü. Tam özet işaretlemede ödeme yöntemi bölümünden sonra, onaydan önce tek kez durur: geniş sınıfta sağ sütun (yapışkan), sekme yöntemden sağa özete, oradan aşağı-sola onaya iner; dar/orta sınıfta onayın hemen üstünde tam hâliyle. Dar/orta sınıfın katlanmış satırı (kalem sayısı + ödenecek toplam) başta ayrı küçük bir bağlantıdır, tam özete götürür; yerinde açılmaz (sapma, K-1668 (1); kupon alanı iki kez çizilmez). `checkout.js`'teki katlama kaldırıldı (artık katlanan öğe yok); `FourthDemoCheckoutTests`'in özeti açan yardımcısı da kalktı. Kırmızı test: `CheckoutPageTests.TheSummary_FollowsTheSections_AndTheFoldedRowHeadsThem_T611_G1` ("katlanmış özet satırı bölümlerin başında değil").
- **Düzeltme 3 (doğrulama tur 2, yardımcı kararları; davranış kodu değişmedi).** (1) Bulgu 1: `FourthDemoCheckoutTests.TheCouponsAnswer_KeepsTheTypedValues_P41` geçersiz kodu her satırda taze bir sepette dener — üye artık ortak `Actor.ListedCustomer` değil, satırın kendi üyesi (tek kayıtlı adresli; `BrowserSeed.NewMemberWithAddressAsync`, `BrowserHost.ContextAsync(memberKey:)`), misafirin bağlamı zaten kendi sepetiyle açılır; bir satırın sepeti tek reddedilen kod sayar. L-6 (`ProductConstants.InvalidCouponAttemptsPerCart`) değişmedi. Sınıfın öteki testleri (`…_P44`, `EnterInAnAddressField…_P41`) listeli üyeyle geçersiz kod denemez; değişmedi. (2) Bulgu 2: `admin.css` `.admin-accounts__action { margin: 0; }` silindi, sınıf E-49'un üç formundan kalktı. Dalın eklediği tek bildirimli sıfırlama kuralları bir kez tarandı (yalnız sınıf seçicili, tek `margin`/`padding: 0` bildirimi × sınıfı taşıyan etiket): iki örnek daha — `.product-form__move { margin: 0; }` (`<form>` ve `.button`'lı `<button>`; ikisinin kenar boşluğu zaten 0) silindi, sınıf `EndToEndFlowTests`'in seçicisi (`form.product-form__move`) olduğundan gerekçeyle `Hooks`'ta; `.order-confirmation__form` (`<form>`) grup seçiciden ve işaretlemeden (`_ConfirmationScreen.cshtml`) kalktı.

## Etkilenen Modüller / Dosyalar

- Vitrin: `Checkout.cshtml(.cs)`, `PlaceOrderInput.cs`, `VariantSelection.cs`, `Cart.cshtml`, `Orders/*` (`_OrderPage`, işlem ekranları), `Account/Profile.cshtml`, `Tracking.cshtml`, `Contact.cshtml`, `Faq.cshtml`, `Shared/_IbanField`, `_CouponField`, `_Field`, `_AddressForm`, `_StorefrontHeader` (değişmedi; CSS)
- Panel: `OrderDetail*.cs(.cshtml)`, `Orders.cshtml.cs`, `Coupons.cshtml.cs`, `Brand.cshtml(.cs)`, `LegalTexts.cshtml.cs`, `AuditTrail.cshtml.cs`, `_ProductFormBody`, `_ContentFormBody`, `order-detail.js`, `AdminAccounts.cshtml` (düzeltme 3: sınıf kalktı)
- Ortak: `FieldModels.cs` (`Fields.Telephone`, `FormOwner`/`InForm`), `ListModels.cs`, `AuditTexts.cs`, `DisplayFormat.cs`, `NoticeRoutes.cs`; CSS `base.css`, `components.css`, `storefront.css`, `admin.css`
- Modüller: `Catalog/ProductSaves.cs`, `Ordering/Carts.cs`, `Ordering/Contracts/*` (metin ve sözleşme okuyucuları), `Administration/PanelRequestListService.cs`
- Belgeler: `02` v0.123, `03` v0.53, `04` v0.68, `07` v0.57; `PRODUCT_DISCOVERY_STATUS.md` (K-1665, K-1668; belge tablosu hücreleri); `IMPLEMENTATION_STATUS.md` (T611 satırı); `STATUS_CHANGELOG.d/T611.md`; `DEFERRED_BACKLOG.d/T610.md` (D-1947, D-1951 ✅)

## Para kuralı değişmedi

Ödeme, sipariş ve geri ödeme sayfalarında dokunulanlar yalnız **gösterim ve form yönlendirmesidir**; tutar, kupon hesabı, durum geçişi, stok, IBAN ve geri ödeme kuralları değişmedi, yeni yazma kuralı yok.

- `Checkout.cshtml(.cs)`, `PlaceOrderInput.cs`: özet yerleşimi ve satırı (adet ile tutar ayrı), işlem rehberi listesi, yeni adres alanlarının açılması, **kupon yolu** (düzeltme 2): kod alanı ve "Uygula" adımın tek formunda (`formaction=…ApplyCoupon`, main'deki gibi; ayrı kupon formu ve `Kept.*` kaldırıldı); Enter betikli yolda kupon alanında "Uygula"yı, öteki alanlarda onayı gönderir. `OnPostPlaceOrderAsync`'e eklenen dal yalnız yönlendirmedir: gönderilen kod boş değil ve gösterilen özette (`ReadFingerprint`) kupon payı yoksa sipariş servisi çağrılmaz, `OnPostApplyCouponAsync` ile ortak `ApplyCouponAsync` (aynı modül çağrısı, aynı doğrulama) çalışır; tutar hesaplamaz. Tutar, parmak izi/özet denetimi, onay kutuları ve sipariş servisi değişmedi.
- `OrderDetail*.cs`: işleyicilerin yazım çağrıları aynı; başarı yanıtı tek `OrderDetailModel.Saved(id)` (P4-3), düzeltme formları kayıtlı değerle açılır (P4-6).
- `_OrderPage`, `Orders/*` işlem ekranları: yalnız işaretleme sırası ve CSS.
- `Carts.cs`: yalnız ret metni ("sepetinizde"). `ProductSaves.cs`: adın tek zorunluluk denetimi (boş ad 422; yayındaki üründe yayın kapısı reddi korunur) — fiyat/stok yazımı değişmedi.

## Kabul Kriterleri Kontrolü (öz denetim)

Kırmızı = düzeltme yokken (parça devir notları ve bu tur); yeşil = birleşik son hâl (bu tur). Yerleşim satırlarında ölçü `04` Responsive notu + üç genişlikteki görüntü.

| KK | Bulgu / ekran | Kanıt (test ya da `04` maddesi + görüntü) | Kırmızı özeti | Dosya | Sonuç |
|---|---|---|---|---|---|
| KK1 | Nöbetçi | `StyledClassScanTests.EveryClassOfTheMarkup_HasARuleInASheetItsPageLoads_KK1` + ayırt edici örnekler (`AClassWithNoRule_IsAFinding…`, `ASheet_StylesTheClassesOfItsSelectors_NotOfAnEmptyRuleOrAComment_KK1`, `TheHookList_HoldsOnlyClassesThatAreUsedAndHaveNoRule_KK1`) | 335 bulgu / 297 ad (`nobetci-kirmizi-baslangic.txt`) | `StyledClassScan*.cs`, CSS, görünümler | ✓ Unit TAM 8508/8508 |
| KK2 | Düğmeler | E-45, E-46, E-13 1280/768/390 | sınıfsız gönder düğmesi kuralsız | `components.css` | ✓ |
| KK3 | Boşluk | kayıt formu 390/320/1280 | alanlar bitişik | `components.css`, `Register.cshtml` | ✓ |
| KK4 | Onay kutusu | E-45/E-46 il ızgarası | `field--check` kuralsız | `components.css`, `admin.css` | ✓ |
| KK5 | Tablolar | siparişler 1280/1024/768/390 | numara/tutar kırılıyor | `admin.css`, `ListModels.cs` (`IsOneLine`) | ✓ (⚠ 4) |
| KK6 | Altbilgi, adres | `DisplayFormatTests.Address_SeparatesTheDistrictFromTheProvince_T611KK6`; ürün/arama 1280/390/320 | ilçe ile il ayraçsız | `DisplayFormat.cs`, `storefront.css` | ✓ |
| KK7 | Yasal liste | aydınlatma 1280/390; E-13 rehberi `TheHowTheOrderIsPlacedText_IsABulletedListOfItsFourItems_T611` | düz paragraf | `components.css`, `Checkout.cshtml` | ✓ |
| KK8 | E-51, E-41 | satış özeti 1280/1024/390; E-41 1280 | özel aralık hep açık | `admin.css`, `_ContentFormBody` | ✓ |
| KK9 | İpucu notu | E-41 | rozet/ipucu kuralsız | `_ContentFormBody`, CSS | ✓ |
| KK10 | E-12 (5.12.18) | 390/768/1280 + 320 | — | `Cart.cshtml`, `storefront.css` | ✓ |
| KK11 | E-13 (5.13.32, main'deki cümle) | `CheckoutPageTests.TheSummary_FollowsTheSections_AndTheFoldedRowHeadsThem_T611_G1`; 320/390/768/1280 (`goruntu/K/odeme-*`): geniş sınıfta solda beş bölüm, sağda yapışkan özet; dar/orta başta katlanmış satır, onayın üstünde tam özet, altta toplam satırı; erişilebilirlik denetimi E-13 betikli/betiksiz | "katlanmış özet satırı bölümlerin başında değil"; birleşik dalda E-13 / 1.3.2, 2.4.3 sonuçsuz ("yukarı sıçrama 1: button -> button[name=LeaveTarget]") | `Checkout.cshtml`, `checkout.js`, `storefront.css` (K-1668 (1)) | ✓ (düzeltme 1) |
| KK12 | E-14 (5.14.11) | 390/768/1280 | — | `storefront.css` | ✓ |
| KK13 | E-16 (5.16.21) | 3 sipariş × 390/768/1280 | — | `_OrderPage.cshtml`, `storefront.css` | ✓ |
| KK14 | E-17 (5.17.15) | iptal + gecikme feshi 390/768/1280 | — | `storefront.css`, `components.css` | ✓ (⚠ 3) |
| KK15 | E-18 (5.18.15) | 390/768/1280 | — | aynı | ✓ |
| KK16 | E-19 (5.19.12) | 390/768/1280 | — | aynı | ✓ |
| KK17 | E-33 (9.5.24, 9.5) | 390/768 kart, 1280 tablo; yan sütun solda; audit E-33 ✓ | odak yukarı-sola sıçrıyordu | `_ProductFormBody`, `admin.css`, `04` 9.5 (K-1665 (6)) | ✓ |
| KK18 | E-37 (9.9.42, 9.9.5) | 1280 iki sütun, 768/390 tek sütun; dar sınıfta katlı | düzeltmeler kalemlerden önce; formlar bitişik | `OrderDetail.cshtml`, `order-detail.js`, `admin.css`, `04` (K-1665 (1)(2)) | ✓ |
| KK19 | Hafif ekranlar | E-31, E-06, E-10, E-15, E-26, E-45, E-46, E-49 üç genişlik; E-10 audit (bu tur) | E-10 / 1.3.2, 2.4.3 ("button -> a[href=maps…]") | `storefront.css`, `admin.css`, `04` 5.10.15 (K-1668) | ✓ |
| KK20 | Öteki ekranlar | E-03, E-20, E-25, E-27, E-30, E-35, E-36, E-41…E-44, E-51, E-52; bu tur ana sayfa (`_ProductCard`, `_HomeCardBlock`), ürün (`_ShareButton`), giriş, ödeme dönüşü 390/768/1280, yatay taşma yok | 768'de "Ara" harf harf (bu tur) | `storefront.css` | ✓ |
| KK21 | P4-1 (D-1951) | `EnterKeyTests.OnTheBrandForm_EnterSaves_AndUploadsNothing_D1951`, `FourthDemoCheckoutTests.EnterInAnAddressField_IsTheConfirmationsSend_AndInTheCouponFieldItApplies_P41`, `CheckoutPageTests.TheFormsFirstSubmitButton_IsTheConfirmationsSend_T611_P41`; düzeltme 2: `CheckoutPageTests.TheCodeFieldAndUygula_AreTheStepsOneForms_T611_P41` (üye/misafir), `…TheConfirmation_WithACodeNotYetApplied_AppliesIt_KeepsTheTypedValues_AndPlacesNoOrder_T611_P41` (geçerli/reddedilen; reddedilende alan `aria-invalid`, ileti alanın `aria-describedby`'ı), `…TheConfirmation_WithTheAppliedCode_PlacesTheOrderAsBefore_T611_P41`, `FourthDemoCheckoutTests.TheCouponsAnswer_KeepsTheTypedValues_P41` | "ret 1, ad yazılmadı"; Enter kuponu uygulamıyordu; düzeltme 2: "coupon-form" bulundu, onayda 422 ≠ 200, betiksiz Uygula/Enter sonrası adres ve e-posta boş | `Brand.cshtml`, `Checkout.cshtml(.cs)`, `FieldModels.cs`, `checkout.js` | ✓ chromium iki yol |
| KK22 | P4-2 (D-1947) | `ProductSavesTests.AnExistingProductsNameEmptied_…_D1947`, `ProductFormPageTests.SaveProduct_OfADraftWithItsNameEmptied_…_D1947` | DbUpdateException / 500 | `ProductSaves.cs` | ✓ |
| KK23 | P4-3 | `PanelSuccessNoticeTests` (`EveryPostHandler_HasItsSavedRow_ToItsScreen`, `TheScan_FindsAPlainRedirect…`), `OrderDetailPageTests.MarkShipped_ThenMarkDelivered_…_KK23`, `SaveInternalNote_…_KK23`, `ARefusedOperation_DrawsNoSavedNotice_…_KK23`, `LegalTextPageTests.APublication_ComesBackWithSaved_…_KK23` | 4/5 kırmızı | `OrderDetail*.cs`, `LegalTexts.cshtml.cs`, `NoticeRoutes.cs`, `07` 6.3.1 | ✓ |
| KK24 | P4-4 | `FourthDemoCheckoutTests.ASavedAddress_ClosesTheNewAddressFields_AndYeniAdresOpensThem_P44` | alanlar hep açık | `Checkout.cshtml`, `storefront.css` | ✓ |
| KK25 | P4-5 | `CheckoutPageTests.TheSummaryLine_SaysTheQuantityAndTheAmountApart_T611_P45` | adet ve tutar bitişik | `Checkout.cshtml` | ✓ |
| KK26 | P4-6 | `OrderDetailPageTests.TheCarrierAndDeliveryDateCorrections_OpenWithTheRecordedValues_T611_P46_KK26` | "Sub-string not found" | `OrderDetail.Corrections.cs` | ✓ |
| KK27 | P4-7 | `FourthDemoAccountTests.AfterTheReauthentication_TheDeletionStepIsOnTheScreen_P47` (390x844, 1280x720; iki yol) | "silme adımı ekran dışında" | `Profile.cshtml` | ✓ |
| KK28 | P4-8 | `ContentPanelPageTests.TheBrandNamesFallbackText_SaysTheBusinessName_…_P4_8` | alan adı yazıyordu | `Brand.cshtml(.cs)`, `04` 9.15.3, `07` eşleme | ✓ |
| KK29 | P4-9 | `FormComponentModelTests.ATelephoneField_ShowsTheNumberGrouped_…_P4_9` | "2125550000" | `FieldModels.cs` `Fields.Telephone` | ✓ |
| KK30 | P4-10 | `FourthDemoCustomerT611Tests.TheSecondAddOfADigitalVariant_SpeaksInTheSizVoice_T611_P410` (Unit) | "sepetinde" | `Carts.cs`, `02`, `03`, `04` | ✓ |
| KK31 | P4-11 | `AuditTrailPageTests.AnItemsRow_NamesTheItem_…_P4_11` | kimlik yazıyordu | `AuditTrail.cshtml.cs`, `AuditTexts.cs` | ✓ |
| KK32 | P4-12 | `LegalTextPageTests.ATextWithoutAPublishedVersion_SaysItOnceInItsSection_T611_P412_KK32` | "Assert.Single: 2 items" | `LegalTexts.cshtml.cs` | ✓ |
| KK33 | K-1662 | karar kaydı `PRODUCT_DISCOVERY_STATUS.md` K-1662; §5 gözlemlerine kod dokunmadı | — | — | ✓ kapsam dışı |

## Değişen var olan test beklentileri

1. `AccountAddressAndOrderHistoryPageTests.TheAddForm_…_KK2`: düzenleme formunda telefon `value="0532 123 45 67"` (P4-9: alan biçimli açılır; kayıt aynı numara). Davranış değişmedi.
2. `AccessibilityCriteriaTests.WhatTheVisitorTyped_IsKept…_VALA342`: dönüşte telefon alanı biçimli ("0532 123 45 67") — bu turdan önce "boşalan alan 1: ShippingPhone «0532 123 45 67»" diye kırmızıydı; değer kaybolmuyor, biçimleniyor.
3. `OrderDetailPageTests.Refunds.cs` `ProcessRefund_TwoCancellations…`: ikinci gönderimin `Location`'ı `Saved` bildirimi taşır (P4-3, C).
4. E-33 iki test satırı eşdeğer denetime çevrildi (K-1665 (3), C).
5. Düzeltme 4 (E-49, `04` 9.20.17): yönetici satırının işlemleri kartın menüsünde — `ConfirmWindowTests` E-49 ve `EndToEndFlowTests.Management` adım 49 önce menüyü (`summary`) açar; satır seçicisi `li` → `tr`. Kaldırma, onay penceresi ve sonuç beklentisi aynı.
6. Düzeltme 4 (E-49): davet formu listelerin üstünde, işleyicisinin ilk formu — `ValidationStateTests` E-49 yuvası `@1` → `@0` (aynı form).

## Test Sonuçları (kapanış turu, birleşik dal)

- **Unit TAM:** 8508 / 8508 ✓ (nöbetçi KK1 dahil).
- **Integration (TAM: CI):** `AccountAddressAndOrderHistoryPageTests`, `HomeAndFirmPageTests`, `PaymentAndShippingPagesTests`, `ContentPanelPageTests`, `ContactPageTests`, `CheckoutPageTests`, `FourthDemoCheckoutTests`, `FormComponentTests`, `FieldValidationTests`, `MemberRecordPageTests`, `ValidationStateTests`, `ProductSavesTests`, `ProductFormPageTests`, `AuditTrailPageTests` 462/462; `OrderPageTests`, `AfterSalesScreenTests`, `StateRolePageTests`, `DefectClaimFieldTests`, `WithdrawalDeclarationTests`, `AccountProfilePageTests`, `MyAccountPageTests`, `OrderTrackingPageTests`, `FaqPageTests`, `RegistrationPageTests`, `NotFoundPageTests`, `StorefrontHomeAndCategoryTests`, `StorefrontSearchAndProductTests`, `OrderListPageTests`, `ListComponentTests`, `LegalTextPageTests` 273/273; `OrderDetailPageTests` 58 + 69 = 127/127; `PageFormPatternTests`, `NarrowClassTests`, `EnterKeyTests` 49/49.
- **Tarayıcı (chromium):** erişilebilirlik kümesi (`AccessibilityAudit/Scan/Criteria/Record/Cluster/States`) betikli 39/39 ve betiksiz 39/39 (düzeltmeden önce betikli 37/39: VAL-A342 ve E-10/E-13 hücreleri); ana akış `EndToEndFlowTests` betikli 4/4, betiksiz 4/4; `FourthDemoAccountTests`, `ConfirmWindowTests`, `ScriptlessPathTests`, `OrderPageThumbnailObservationTests`, `ProductPageObservationTests`, `ScriptlessFlowTests` 74/74. firefox/webkit CI E2E'de; bu rapor "üç motor ✓" demez.
- **`dotnet format --verify-no-changes --include <dalın değiştirdiği 50 .cs>`:** temiz (bu turda bir boşluk düzeltildi).
- **Düzeltme 1 koşuları (chromium):** Unit TAM 8508/8508 (nöbetçi, `ConfirmationStepTests`, `FormSecurityTests` dahil); `CheckoutPageTests` 40/40 (yeni G1 testi dahil); `FourthDemoCheckoutTests`, `ScriptlessFlowTests`, `PageFormPatternTests` 59/59; `NarrowClassTests`, `EnterKeyTests` 22/22; erişilebilirlik kümesi betikli 37/39 + `AccessibilityStatesTests` tek başına 3/3, betiksiz 38/39 + `AccessibilityStatesTests` tek başına 3/3 (yük altında zaman aşımı; E-13 iki yolda ✓, "yukarı sıçrama 0; geri dönüş 0"); ana akış `EndToEndFlowTests` betikli 4/4, betiksiz 4/4; `dotnet format` değişen iki .cs temiz. Görüntü E-13 320/390/768/1280 yatay taşma yok.
- **Düzeltme 2 koşuları (chromium, uç 6fa0588d + bu tur):**

  | Koşu | Sonuç |
  |---|---|
  | Unit TAM, dört parça (Pages 666, Architecture 1974 — nöbetçi `StyledClassScanTests` dahil, Consistency 706, geri kalan 5162 — `ConfirmationStepTests`, `FormSecurityTests` dahil) | 8508/8508 ✓ |
  | `CheckoutPageTests` (güçlenen reddedilen kod testi dahil) | 45/45 ✓ |
  | `CheckoutPageTests` + `PageFormPatternTests` + `FormSecuritySamples` | 72/72 ✓ |
  | `FourthDemoCheckoutTests` (iki yol) | 6/6 ✓ |
  | `ScriptlessFlowTests` | 28/28 ✓ |
  | `EnterKeyTests` üç motor | 30/30 ✓ |
  | Erişilebilirlik kümesi betikli / betiksiz (ayrı çağrı) | 39/39 ✓ · 39/39 ✓ |
  | `EndToEndFlowTests` betikli (`SHOPFOLIO_BROWSER_PATHS=Scripted`, ayrı çağrı) | 4/4 ✓ (5 dk 35 sn) |
  | `EndToEndFlowTests` betiksiz (`SHOPFOLIO_BROWSER_PATHS=Scriptless`, ayrı çağrı) | 4/4 ✓ (4 dk 57 sn) |
  | `dotnet format --verify-no-changes` değişen .cs | temiz |
  | Görüntü E-13 `/odeme` 320/390/768/1280 + 390'da geçersiz kodla "Uygula" sonrası | taşma yok (scroll = client); 1280 özet sağda; reddedilen kod alanda, ret iletisi alanın yanında, hata özeti başta |

- **Düzeltme 2 öz denetimi:** KK21 ✓ (yukarıdaki satırın düzeltme 2 testleri yeşil; betiksiz Uygula/Enter/onayda adres ve misafir e-postası dolu, reddedilen kod alanın yanında) · KK11 ✓ (G1 testi 45/45 içinde; 1280 görüntüde özet sağda, dar/orta onayın üstünde) · KK24 ✓ (`…_P44` `FourthDemoCheckoutTests` 6/6 içinde) · KK25 ✓ (`…_P45` `CheckoutPageTests` 45/45 içinde) · "Para kuralı değişmedi" ✓ (PlaceOrder'a eklenen dal yalnız yönlendirme; tutar hesabı, `ReadFingerprint` denetimi, onay kutuları, sipariş servisi aynı; `TheConfirmation_WithTheAppliedCode_PlacesTheOrderAsBefore_T611_P41` uygulanmış kodla siparişi eskisi gibi veriyor).
- **Düzeltme 3 koşuları (uç 3ed7ae77 + bu tur; tarayıcı sınıfları CI "8. E2E" biçiminde: motor ve yol seçilmeden, üç motor iki yol tek `dotnet test` çağrısı):**

  | Koşu | Sonuç |
  |---|---|
  | `FourthDemoCheckoutTests` + `EnterKeyTests`, üç motor iki yol, tek çağrı | 48/48 ✓ (18 + 30; `TheCouponsAnswer…_P41` altı satırın hepsi yeşil) |
  | `FourthDemoAccountTests`, üç motor iki yol | 6/6 ✓ |
  | `CheckoutPageTests` + `AdminAccountsPageTests` (E-49) + `ProductFormPageTests` (`_ProductFormBody`); onay ekranı (`_ConfirmationScreen`) `CheckoutPageTests.Confirmation` içinde | 137/137 ✓ |
  | Erişilebilirlik kümesi (denetim + tarama + ölçütler) chromium betikli / betiksiz (ayrı çağrı) | 7/7 ✓ · 7/7 ✓ |
  | Unit TAM (nöbetçi `StyledClassScanTests` dahil) | 8508/8508 ✓ |
  | `dotnet format --verify-no-changes` değişen dört .cs | temiz |
  | Görüntü E-49 `/panel/yonetici-hesaplari` 390/1280 (`goruntu/K/e49-*.png`) | taşma yok (scroll = client); formlar ve düğmeler yerinde, görünüş değişmedi |

- **Düzeltme 3 öz denetimi:** KK1 ✓ (nöbetçi Unit TAM içinde yeşil; `.admin-accounts__action`, `.order-confirmation__form` işaretlemeden kalktı, `.product-form__move` gerekçeli kanca — `TheHookList_HoldsOnlyClassesThatAreUsedAndHaveNoRule_KK1` yeşil; dolgu kural kalmadı) · KK21 ✓ (`TheCouponsAnswer…_P41` ve `EnterInAnAddressField…_P41` üç motor iki yol tek çağrıda yeşil; L-6 değişmedi) · koşu tablosu ✓ (tarayıcı satırları CI'ın `E2E_CMD`'si gibi motor/yol kısıtı olmadan tek çağrı; yalnız erişilebilirlik kümesi chromium, her yol ayrı — talimat gereği).

## E-13 "Ödeme yöntemi" kutusu (ortam ölçümü)

Görüntü ortamında (aynı veri) ödeme adımı 1280'de "Ödeme yöntemi" kümesinde "Havale"yi gösteriyor (`goruntu/K/odeme-1280.png`); `company_settings` havaleyi açık sayıyor. Kart görünmez, çünkü yerel ortamda kart ödeme hattı (`ConditionalLine.CardPayment`) yapılandırılmamış. Bu T611'in gerilemesi değil: `ShownMethods`/`OpenMethods` ve `PaymentMethods.ListOpenAsync` dalda değişmedi; B'nin gördüğü boş küme bu turda yeniden üretilemedi (ortam/veri durumu).

## Altyapı Değişiklikleri

Yok (göç, CI, imaj değişmedi).

## Known Limitations / Follow-up

- **D-1947, D-1951:** `DEFERRED_BACKLOG.d/T610.md`'de ✅ (KK22, KK21 testleri yukarıda). Yeni D açılmadı (D-1966–D-1967 kullanılmadı).
- **K-1665** (C) ve **K-1668** (kapanış) `PRODUCT_DISCOVERY_STATUS.md`'de kayıtlı; K-1663, K-1664, K-1666, K-1667 kullanılmadı.
- Integration TAM ve üç motorlu E2E: CI.

## ⚠ Kararlar ve açık noktalar

1. **B ⚠1 düzeltildi (düzeltme 2, doğrulama tur 1 Bulgu 1; K-1668 (3)):** kupon "Uygula" ve kupon alanında Enter betiksiz yolda da yazılanları korur (ayrı kupon formu kaldırıldı). Kalan iki davranış var olan kurala uyar: kupon uygulanınca özet değiştiğinden onay kutuları sıfırlanır (`04` 2.12.7.3); reddedilen kod alanda dururken onay kodu yeniden dener (L-6 denemesi sayılır), sipariş vermez, ret iletisi alanın yanında görünür — müşteri alanı temizleyerek siparişi verir.
2. **`ConflictControls.Button` sınıfsız:** görünüş tek seçiciden (`button[type="submit"]:not([class])`; K-1665 (5)); var olan testler `<button type="submit">Kaydet</button>`'ı sabitliyor.
3. **E-17/E-18 kalem görseli yok:** model görsel taşımıyor; 5.17.15 "görsel ile ad" yalnız ad satırıyla karşılandı (sözleşme değişikliği gerekirdi).
4. **Sipariş listesi (E-36) 1024'te** alıcı sütunu dar (K-1665 (4)).
5. **E-33 yan sütun solda** (K-1665 (6)): işaretleme sırası dar sınıfın sırası olduğundan görsel sıra sekme sırasına uysun diye; `04` 9.5 güncellendi. **E-13 özet sağda kalır** (K-1668 (1), düzeltme 1): 5.13.32 değişmedi; dar/orta sınıfın katlanmış satırı yerinde açılmaz, tam özete götüren bağlantıdır (sapma).
6. **`04` 9.9.5 ve 9.5:** "Düzeltmeler" kalemlerden sonra (K-1665 (1)); 9.5 Bilgi hiyerarşisi yan sütun solda — K-1665 kaynak hücresine "9.5 Bilgi hiyerarşisi" eklendi.
7. **E-15 alan etiketleri "(zorunlu)" yazmıyor:** ortak `_Field` kullanılmıyor; var olan durum, değiştirilmedi (E ⚠4).
8. **`PanelTableColumn.IsOneLine`** yeni parametre (A).
9. **E-10 şubeler** geniş sınıfta formun satırının altından başlar (K-1668 (2)); kimlik bloğunun altında boşluk kalır.

## Doğrulama — tur 1 (2026-12-05)

- **Durum:** ✗ FAIL — 1 bulgu (S2, ORTA), düzeltme gerekli. Doğrulanan uç `ab3645f3` (main `6e58ebce` dalda, birleştirme gerekmedi); ayrıntı: doğrulama raporu (yardımcının `dogrulama-raporu-r1.md`).
- **Bulgu 1 (P4-1 kupon formu yolu; KK21; `04` 2.7.3.1, 5.13.15; WCAG 3.3.7, VAL-A342; ORTA):** betiksiz yolda ödeme adımında "Yeni adres" seçilip ad, ilçe ve açık adres yazıldıktan sonra kupon kodu "Uygula"yla gönderilince cevapta (`/odeme?handler=ApplyCoupon`) adres alanları boş, seçim kayıtlı adrese dönmüş; kod reddedildiğinde de aynı ("form içeriği korunur" çiğneniyor; yazılan bilgi yeniden isteniyor). Kupon alanında Enter de aynı formu gönderir. Betikli yolda değerler korunuyor (`checkout.js` `form` niteliğini kaldırıyor). Neden: kod alanı ve "Uygula" `form="coupon-form"` ile ayrı forma bağlı, o form yalnız sayfanın çizildiği andaki değerleri `Kept.*` olarak taşıyor. main'de "Uygula" ana formun `formaction`'lı düğmesiydi; betiksiz yolda da yazılanları gönderiyordu — gerileme. Yapım raporu ⚠ 1 bunu "kabul" diye yazıyor; ama belge değişmedi, karar kaydı ve `KABUL EDİLMİŞ RİSK` kaydı yok. Chromium betiksiz (CDP, betik kapalı) ve betikli denemeyle görüldü; kod okuması main'le karşılaştırıldı.
- **Kabul kriterleri:** 1–5 ✓, 6 ~ (Enter E-43'te ve E-13 adres alanında ✓; kupon yolunun betiksiz hâli Bulgu 1), 7–10 ✓. KK1–KK20 ✓, KK21 ~, KK22–KK33 ✓.
- **Kırmızı–yeşil:** nöbetçi (kuralsız sınıf → kırmızı); 14 davranış düzeltmesi (P4-1 iki yer, P4-2, P4-3 E-37 ve E-47, P4-4, P4-5, P4-6, P4-7, P4-8, P4-9, P4-10, P4-11, P4-12) geçici bozuldu → kendi testi kırmızı (Unit 4, Integration 12, tarayıcı 26 satır üç motor) → geri alındı.
- **Testler:** Unit 8508/8508 (Architecture ilk koşuda 1 kırmızı, ayrı koşuda 1974/1974 — yük altında; adı çıktıda kaybolduğu için belirlenemedi); build `-warnaserror` 0 uyarı; format (dalın 50 `.cs`) temiz; Integration dalın sınıfları 369/370 (`TwoTabs…_T509_KK10` yük altında 1 kez kırmızı, tek başına 3/3 → D-1968); yeni tarayıcı sınıfları üç motor 48/48; erişilebilirlik kümesi firefox betikli/betiksiz (denetim 1/1 + 1/1, tarama 6/6 + 6/6; E-10, E-13 1.3.2/2.4.3 ✓); ana akış chromium betikli 4/4, betiksiz 4/4; dal CI run `47504336772` zorunlu işler ve CI Gate yeşil, "8. E2E (advisory)" sürüyordu.
- **K-notları:** D-1968, D-1969, D-1970.

## Doğrulama — tur 2 (2026-12-05)

- **Durum:** ✗ FAIL — 2 bulgu (Bulgu 1 ORTA, Bulgu 2 DÜŞÜK; ikisi S1), düzeltme gerekli. Doğrulanan uç `6f0e1737` (main `6e58ebce` dalda, birleştirme gerekmedi). İkinci iterasyon: `12 §8.5` sınırı — eskalasyon (`INSTRUCTIONS.md` §3.3).
- **Tur 1 Bulgu 1 kapandı:** betiksiz yolda (chromium, betik kapalı) üye "Yeni adres" + ad/il/ilçe/açık adres/telefon, misafir e-posta + adres; kod geçersiz ve geçerli, "Uygula" ve kupon alanında Enter → sekiz denemenin hepsinde yazılanlar yerinde, reddedilen kod alanda ve ret iletisi alanın yanında, sipariş sayısı değişmedi (10 → 10). Pre-fix kaynakla (`ab3645f3`) yeni testler kırmızı, uçta yeşil.
- **Para:** onaydaki yeni dal yalnız gösterilen özette kupon payı yokken ve kod doluyken kuponu uygular, sipariş vermez; payı sıfır kupon "uygulanmış" çizilmez (`CouponOf`), döngü yok (geçici prob). Uygulanmış kupon varken farklı kod gönderilirse 422, sipariş yok, "özet değişti" (geçici prob). Uygulanmış kuponla sipariş eskisi gibi (test). Var olan para testleri değişmedi.
- **Bulgu 1 (ORTA, S1):** yeni `FourthDemoCheckoutTests.TheCouponsAnswer_KeepsTheTypedValues_P41` üç motor tek çağrıda (CI "8. E2E" ile aynı biçim) koşunca son iki satır kırmızı (firefox betikli ve betiksiz; üye, geçerli kod → "kupon reddi"). Neden: altı satırın her biri listeli üyenin ortak sepetinde bir geçersiz kod dener; L-6 sepet başına 15 dakikada 5 deneme — beşinci denemeden sonra geçerli kod da reddedilir. Yalnız betikli (3 satır) ya da tek motor yeşil. Yapım koşusu `FourthDemoCheckoutTests` için yalnız chromium.
- **Bulgu 2 (DÜŞÜK, S1; KK1):** `admin.css` `.admin-accounts__action { margin: 0; }` dalda eklendi; sınıf `<form>`'da ve standart modda formun kenar boşluğu zaten 0 — kural görünüşü değiştirmiyor, nöbetçiyi dolgu kuralla geçiyor (sınıf kalkmalı ya da gerekçeyle kanca listesine girmeli).
- **Kabul kriterleri:** 1 ~ (Bulgu 2), 2–5 ✓, 6 ✓ (betiksiz kupon yolu kapandı; tarayıcı testinin üç motorlu koşusu Bulgu 1), 7–10 ✓. KK1 ~, KK2–KK20 ✓, KK21 ~ (Bulgu 1), KK22–KK33 ✓.
- **Testler:** Unit 8508/8508; build `-warnaserror` 0 uyarı; format (dalın 50 `.cs`) temiz; Integration ilgili sınıflar 179/179 + 196/196; yeni tarayıcı sınıfları üç motor 52/54 (Bulgu 1); erişilebilirlik firefox her yol ayrı denetim 1/1 + 1/1, tarama 6/6 + 6/6; ana akış chromium 4/4 + 4/4; dal CI run `47544256799` zorunlu işler ve CI Gate yeşil, "8. E2E (advisory)" bekliyordu.
- **K-notları:** D-1977.

## Doğrulama — tur 3 (2026-12-05)

- **Durum:** ✗ FAIL — 2 bulgu (ikisi S1, ORTA), düzeltme gerekli. Doğrulanan uç `447a1106` (main `6e58ebce` dalda, birleştirme gerekmedi). Üçüncü tur: `12 §8.5` sınırı aşıldı — eskalasyon (`INSTRUCTIONS.md` §3.3).
- **Tur 2 bulguları kapandı:** Bulgu 1 — `FourthDemoCheckoutTests` + `FourthDemoAccountTests` + `EnterKeyTests` üç motor iki yol tek çağrıda 54/54, iki ayrı koşuda. Bulgu 2 — `.admin-accounts__action` ve `.order-confirmation__form` kural ve sınıfla kalktı, `.product-form__move` kuralı silindi ve kanca listesine gerekçeyle girdi (`EndToEndFlowTests` seçicisi); tek sınıflı sıfırlama taraması dalın eklediği örnek bulmadı (yalnız main'den `.sales-status__switch`), boş kural bloğu yok, kuralsız sınıf 14 = kanca listesi.
- **Tur 1 Bulgu 1 kapalı kaldı:** betiksiz yolda (chromium, betik kapalı) üye "Yeni adres" + ad/il/ilçe/açık adres/telefon, misafir e-posta + adres; geçersiz ve geçerli kod; "Uygula" ve kupon alanında Enter → sekiz denemenin sekizinde yazılanlar yerinde, sipariş sayısı 10 → 10. Betikli yolda Enter "Uygula"yı gönderiyor.
- **Bulgu 1 (ORTA, S1; KK20, kabul kriteri 5 "öteki: E-41"):** E-41 kaydın formu geniş sınıfta (1280) tek sütun; `04` 9.13.4 "geniş sınıfta alanlar solda, yayın durumu yan sütunda (9.5'in düzeni)" ister — yayın durumu bloğu formun üstünde duruyor, yan sütun yok (`admin.css`'te `.content-form__side` için geniş sınıf düzeni yok). Aynı ekranda "Galeriye yükle" ve "Ara" düğmeleri içerik genişliğinin tamamına yayılıyor (öteki düğmeler ve E-33'ün aynı düğmesi içerik genişliğinde). 320/768 düzeni (VAL-B050) uygun.
- **Bulgu 2 (ORTA, S1; KK19, kabul kriteri 5 "hafif: E-49"; VAL-B051'in ölçüsü):** E-49 `04` 9.20.17'ye uymuyor: geniş sınıfta "iki tablo alt alta" yerine hizasız satır listesi (ad ve e-posta sütun hizasında değil); dar sınıfta kart listesi yok, işlemler kartın menüsünde değil, davet formu listenin altında (9.20.17: "davet formu dar sınıfta listenin üstünde açılır").
- **Para:** onaydaki dal yalnız kod doluyken ve gösterilen özette kupon payı yokken kuponu uygular, sipariş vermez. Geçici prob: uygulanmış HOSGELDIN10 varken gizli kod alanı SABIT50'ye çevrilip kutular işaretli onaylanınca "özet değişti" + satır tutarı uyarıları, sipariş 10 → 10, yasal kutular sıfırlandı. Hiçbir Enter onay kutusu olmadan sipariş vermedi (E-13 ilçe alanında Enter → `PlaceOrder`, üç kutu hatası, değerler yerinde).
- **Kırmızı–yeşil:** nöbetçi (kuralsız + boş kurallı sınıf → `…_KK1` kırmızı, ikisi listelendi); P4-3 (E-47 yayınında `NoticeCode.Saved` kaldırıldı → `TheScreen_RedirectsOnlyWithTheSavedNotice(LegalTexts)` kırmızı); P4-1 marka (`DefaultSave.Button` kaldırıldı → `OnTheBrandForm…_D1951` iki yol + `TheDefaultButton…` kırmızı); onay kupon dalı kapatıldı → `TheConfirmation_WithACodeNotYetApplied…(valid: True)`, `TheCouponsAnswer…_P41` ve `EnterInAnAddressField…_P41` betiksiz kırmızı; P4-2 ad denetimi kapatıldı → `ProductSavesTests` 2 + `ProductFormPageTests…_D1947` kırmızı. Hepsi geri alındı.
- **Ekranda tekrar:** P4-1 adım 10–11 (marka adında Enter → `SaveBranding`, "Kaydedildi"), P4-2 adım 16 (taslak üründe ad boşaltılıp kaydedilince aynı ürünün formu, açıklama yerinde, ad alanında "Ürün adı boş olamaz.").
- **Testler:** Unit 8508/8508; build `-warnaserror` 0 uyarı; format (dalın 52 `.cs`) temiz; Integration ilgili sınıflar 179/179 + 196/196; yeni tarayıcı sınıfları üç motor iki yol tek çağrı 54/54 (×2); erişilebilirlik firefox her yol ayrı denetim 1/1 + 1/1, tarama 6/6 + 6/6; ana akış chromium 4/4 + 4/4; dal CI run `47553934300` zorunlu işler ve CI Gate yeşil, "8. E2E (advisory)" doğrulama anında sürüyordu.
- **Yapım raporu karşılaştırması:** öz denetimde KK19 (E-49 "üç genişlik") ve KK20 (E-41) ✓; görüntüde E-41 geniş sınıf ve E-49 tablo/kart düzeni `04`'e uymuyor (Bulgu 1, 2).
- **K-notları:** yok (D-1977 açık kalır).

## Düzeltme 4 (2026-12-06; doğrulama tur 3 Bulgu 1, 2 + bütün ekranların taraması)

Yardımcının kararı (eskalasyon): ölçü belgesi `04` değişmedi; ekranlar `04`'e getirildi. Para, stok ve durum kuralı değişmedi (yalnız işaretleme, CSS ve test seçicileri).

- **Bulgu 1 — E-41 kaydın formu (`04` 9.13.4, 9.13.17):** `_ContentFormBody` bütün içerik tiplerinde E-33'ün düzeninde: yan sütun ve form `.content-form` sarmalında, yan sütun işaretlemede formdan önce; geniş sınıfta yan sütun solda (18rem, yapışkan), alanlar yanında; dar ve orta sınıfta yan sütun başta. Kurallar E-33'ünkilerle ortak seçici listelerinde (`.product-form, .content-form`; `.product-form__side, .content-form__side`), ayrı kopya yok. Formun grupları (Görseller, Görsel, İlgili ürünler) E-33'ün çerçeveli bölüm görünüşünde; "Galeriye yükle", "Görseli yükle" ve "Ara" içerik genişliğinde (`align-self: flex-start`, E-33'ün kuralı). Yan sütunun yeri E-33 ile aynı (solda) → K-1665'e ek cümle gerekmedi.
- **Bulgu 2 — E-49 (`04` 9.20.17):** iki liste panel listesinin ortak tablo işaretlemesinde (`panel-table`, `04` 2.13.4): geniş sınıfta iki tablo alt alta (Yöneticiler: Ad · E-posta · İşlemler; Davetler: adres · gönderen · gönderim tarihi · son gün · işaret · işlemler); orta sınıfta e-posta ve gönderen (ikincil hücreler) satırın altında; dar sınıfta kart — yönetici kartı ad + e-posta, davet kartı adres, son gün, işaret (+ ikincil gönderen ve tarih); işlemler kartın menüsünde (E-34 düğüm menüsünün `<details>` kalıbı, `category-tree__actions`). Menü hücresi kartı kapatır: yeni ortak değiştirici `panel-table__cell--menu` (dar sınıfta sona, orta sınıftan itibaren satırda). Davet formu listelerin üstünde (her sınıfta; işaretleme sırası = sekme sırası). Bekleyen iki davetle çekildi. Eski `.admin-accounts__list/__row/__email…` kuralları kalktı. VAL-B051 hücresine dokunulmadı.
- **Tarama (zorunlu):** `04`'teki bütün ekranlar (E-01…E-54, E-48 yok; 54 çekim) 1280 ve 390'da çekildi, görüntülere bakıldı. Tablo: `impl/T611/ekran-taramasi.md` (ekran · Responsive notunun geniş/dar cümlesi · ✓/✗ · görüntü). Yatay taşma hiçbirinde yok. ✗ bulunanlar: E-41 formu 1280 (Bulgu 1), E-49 1280/390 (Bulgu 2), **E-41 listesi 390** (9.13.17: kart listesi, "yukarı"/"aşağı" kartın kendi menüsünde — açık düğmelerdi) → düzeltildi: dar sınıfta kayıt başına kart, orta sınıftan itibaren çizgili satır; "yukarı"/"aşağı" kartın `<details>` menüsünde. Kalan ✗ yok. E-24 parametresiz açılmaz (akış içinden; `FourthDemoAccountTests`); E-20/E-22'nin Google düğmesi yerel ortamda OAuth ayarı olmadığından çizilmiyor.
- **Görüntüler:** `impl/T611/goruntu/F4/` — `e41-form-{1280,390}`, `e41-liste-{1280,390}`, `e49-{1280,768,390}`, `tarama1280/sheet-01…14`, `tarama390/sheet-01…09`.

### Düzeltme 4 koşuları

| Koşu | Sonuç |
|---|---|
| `ContentPanelPageTests` + `AdminAccountsPageTests` | 76/76 |
| `ConfirmWindowTests` E-49 (chromium, iki yol) | 2/2 |
| Erişilebilirlik kümesi (`*.Accessibility*`) firefox betikli / betiksiz (ayrı çağrılar) | 39/39 · 39/39 (ilk betikli koşu 37/39: `ValidationStateTests` E-49 yuvası `@1` → `@0` güncellendi, "Değişen var olan test beklentileri" 6) |
| `NarrowClassTests` + `ValidationStateTests` + `EmptyStateTests` (chromium) | 175/175 |
| `FourthDemo*` + `EnterKeyTests` üç motor iki yol tek çağrı | 54/54 |
| `EndToEndFlowTests` chromium betikli / betiksiz (ayrı) | 4/4 · 4/4 |
| Unit TAM (nöbetçi `StyledClassScanTests` dahil) | 8508/8508 |
| `dotnet format --verify-no-changes` (değişen 3 `.cs`) | temiz |
| Integration TAM | CI |

### Düzeltme 4 öz denetimi

| Madde | Ölçü | Görülen | Sonuç |
|---|---|---|---|
| KK20 — E-41 formu | 9.13.4 geniş: alanlar + yan sütun (9.5 düzeni); 9.13.17 dar/orta: yan sütun başta, tek sütun | 1280 yan sütun solda, alanlar sağda, gruplar çerçeveli, düğmeler içerik genişliğinde; 390 yan sütun başta | ✓ `goruntu/F4/e41-form-1280.png`, `e41-form-390.png` |
| KK20 — E-41 listesi | 9.13.17 dar: kart; ad, rozet, işaret; yukarı/aşağı kartın menüsünde | 390 kart + "İşlemler — <ad>" menüsü; 1280 çizgili satırlar | ✓ `e41-liste-390.png`, `e41-liste-1280.png` |
| KK19 — E-49 | 9.20.17 geniş iki tablo; orta e-posta/gönderen altta; dar kart, işlemler menüde, form listenin üstünde | 1280 iki tablo başlıklı; 768 ikincil hücreler satır altında; 390 kartlar, menü kartın sonunda, form üstte | ✓ `e49-1280.png`, `e49-768.png`, `e49-390.png` |
| KK19/KK20 — öteki ekranlar | `ekran-taramasi.md` | 54 çekim; ✗ yalnız yukarıdaki üçü (düzeltildi) | ✓ `tarama1280/`, `tarama390/` |
| Sekme sırası / %200 | işaretleme sırası = görsel sıra; yakınlaştırma alt sınıfın düzeni | E-41 yan sütun işaretlemede önce ve solda; E-49 form önce ve üstte; tablolar `panel-table` (alt sınıfta kart) | ✓ |
| Nöbetçi / CSS kuralları | dolgu/etkisiz kural yok; satır içi stil ve yeni kütüphane yok; renk/boyut değişkenlerden | yeni sınıflar `admin-accounts__action` (menü formu aralığı, `category-tree__form` ile ortak kural), `panel-table__cell--menu` (sıra), `content-row__moves` (menü satırı); hepsi görünüşü değiştirir | ✓ Unit 8508/8508 |
| Yeni adlar İngilizce | sınıf/değiştirici adları | `content-form`, `admin-accounts__action`, `panel-table__cell--menu` | ✓ |

## Doğrulama — tur 4 (2026-12-06; TAM)

- **Durum:** ✗ FAIL — 2 bulgu (S2 ORTA, S1 ORTA), düzeltme gerekli. Doğrulanan uç `83cd2959` (main `6e58ebce` dalda, birleştirme gerekmedi).
- **Tur 3 bulguları kapandı:** Bulgu 1 — E-41 kaydın formu (hizmet, hakkımızda, şube, duyuru, SSS, genel sayfa, referans, yeni hizmet) 1280'de yan sütun solda ve alanlar yanında, 768/390/320'de yan sütun başta, tek sütun; "Galeriye yükle" ve "Ara" içerik genişliğinde; liste dar sınıfta kart, "yukarı"/"aşağı" kartın menüsünde. Bulgu 2 — E-49 (iki bekleyen davetle) 1280'de iki tablo alt alta, 768'de e-posta/gönderen/tarih satırın altında, 390'da kart listesi, işlemler kart menüsünde, davet formu listelerin üstünde.
- **Önceki turlar kapalı kaldı:** betiksiz yolda (chromium, betik kapalı) üye "Yeni adres" + adres, misafir e-posta + adres; `YOKBOYLEKOD` ve `HOSGELDIN10`; "Uygula" ve kupon alanında Enter → sekiz denemenin sekizinde yazılanlar ve seçim yerinde, geçersizde ret iletisi alanın yanında, geçerlide "-105 TL"/"-15 TL"; sipariş 10 → 10. Üç motorlu tarayıcı sınıfları (`FourthDemoCheckoutTests`, `FourthDemoAccountTests`, `EnterKeyTests`) tek çağrıda 54/54; etkisiz kural taraması temiz (dört sayfada boş kural bloğu 0, kanca listesi 14 ve gerekçeli).
- **Bulgu 1 (ORTA, S2; KK23, KK26; dal CI):** dal CI run `47569516487` "4. Integration test" kırmızı (4974'te 2), CI Gate kırmızı. Kırılan iki test bu task'ın: `OrderDetailPageTests.MarkShipped_ThenMarkDelivered_EachComesBackWithSaved_T611_P43_KK23` ve `…TheCarrierAndDeliveryDateCorrections_OpenWithTheRecordedValues_T611_P46_KK26` teslim tarihini `DateOnly.FromDateTime(DateTime.UtcNow)` ile gönderiyor; kargo tarihi Türkiye saatinin günüdür, Türkiye'de 00:00–03:00 (21:00–24:00 UTC) arası teslim tarihi kargo tarihinden bir gün önce düşer ve `MarkDelivered` 422 döner. Yerelde de iki koşuda kırmızı (00:38 TST); geçici olarak `TurkeyTime.DateOf(DateTimeOffset.UtcNow)` yazılınca 2/2 yeşil (geri alındı). Aynı sınıfın öteki testleri `TurkeyTime.DateOf` kullanıyor. Merge sonrası ana dalın o saatteki her koşusunu kırar.
- **Bulgu 2 (ORTA, S1; KK19 E-49, KK20 E-52; `04` 2.13.4 "Tablo hiçbir sınıfta yatay kaydırılmaz", 9.20.17):** dal geniş sınıf tablo hücresine `overflow-wrap: break-word` koydu (main `anywhere`); tabloda bu, sütunu en uzun sözcük kadar geniş tutar. E-49 davetler tablosunda e-posta iki kez (adres hücresi ve "İşlemler — <e-posta>" menü başlığı) ve iki tarih `nowrap` olunca tablo kabından taşar: 1024'te sayfa genişliği 1277 / görünür 1009 (268 px yatay kaydırma, "İşlemler" sütunu ekran dışında), 1100'de 1277 / 1085, 1280'de (kaydırma çubuklu) 1277 / 1265. E-52 işlem izi 1024'te 1102 / 1009 ("Kayıt" sütununda davet e-postası). Veri: `davetli.dogrulama@example.com` (29 karakter). Yapım taraması yalnız 1280/390'da ve kaydırma çubuksuz çekimle baktı.
- **Para:** onaydaki dal değişmedi (tur 3'teki gibi). Kendi probum (betiksiz): HOSGELDIN10 uygulanmışken gizli kod SABIT50'ye çevrilip üç kutu işaretli onaylanınca "Siparişinizin özeti değişti…" + dört satır ve toplam uyarısı, sipariş 10 → 10; kutular işaretli ve kod yazılıyken kupon alanında ya da "Yeni adres"in ilçe alanında Enter → kupon uygulandı, sipariş yok, yasal kutular sıfırlandı.
- **Ekranda tekrar:** P4-1 adım 10–11 (marka adında Enter → `?notice=Saved`, "Kaydedildi"); P4-2 adım 16 (taslağa alınmış ürünün adı boşaltılıp Enter → aynı ürünün formu, ad alanı `aria-invalid`, "Ürün adı boş olamaz."); P4-4/P4-5 (E-13 1280: kayıtlı adres seçiliyken yeni adres alanları kapalı, özet satırında "1 adet" ve tutar ayrı); P4-6 (E-37 düzeltmeler dolu: "Diğer" + "Yerel Kurye", TRK123456, 05.12.2026; düzeltmeler sol sütunun sonunda).
- **Kırmızı–yeşil (tek derleme, geri alındı):** kuralsız ve boş kurallı sınıf → `…_KK1` kırmızı, ikisi listelendi; `Saved(id)` bildirimsiz → `TheScreen_RedirectsOnlyWithTheSavedNotice(OrderDetail)` ve 14 `OrderDetailPageTests` kırmızı; onay kupon dalı kapalı → `TheConfirmation_WithACodeNotYetApplied…(valid: True)` ve betiksiz `TheCouponsAnswer…_P41`, `EnterInAnAddressField…_P41` kırmızı; P4-2 ad denetimi kapalı → `ProductSavesTests` 2 + `ProductFormPageTests…_D1947` kırmızı; marka `DefaultSave` kaldırıldı → `OnTheBrandForm…_D1951` ve `TheDefaultButton…_K1660` iki yol kırmızı.
- **Testler:** restore, build `-warnaserror` 0/0, format (dalın 55 `.cs`) temiz; Unit 8508/8508; Integration AdminAccounts+ContentPanel+CheckoutPage+LegalTextPage 147/147, OrderDetailPage+ProductFormPage+AuditTrailPage+AccountAddress…+ProductSaves 249/251 (2 = Bulgu 1); ConfirmWindow+ValidationState+NarrowClass chromium 141/141; erişilebilirlik firefox her yol ayrı denetim 1/1 + 1/1, tarama 6/6 + 6/6; ana akış chromium 4/4 + 4/4; kilitli restore çıkış 0.
- **Yapım raporu karşılaştırması:** 2 uyuşmazlık — düzeltme 4 "Yatay taşma hiçbirinde yok" ve "Integration TAM: CI" diyor; 1024'te ve kaydırma çubuklu 1280'de E-49 taşıyor (Bulgu 2), dal CI Integration kırmızı (Bulgu 1). Öteki maddeler (E-41, E-49 düzeni, değişen üç test seçicisi — menü önce açılır, davet formu ilk form `@0`) gerekçeli ve uyumlu.
- **K-notları:** D-1996 (`04` 9.13.4 "alanlar solda" cümlesi E-41'in yeni düzeniyle çelişiyor), D-1997 (E-49 "Son gün:" hücrede tekrar) → `DEFERRED_BACKLOG.d/T611.md`. D-1977 açık kalır.

## Düzeltme 5 (2026-12-06; doğrulama tur 4 Bulgu 1 ve 2, K-notları K1 ve K2, tablo taraması)

- **Bulgu 1 — saat bağımlı iki test (KK23, KK26):** `OrderDetailPageTests.T611.cs`'de `MarkShipped_ThenMarkDelivered_EachComesBackWithSaved_T611_P43_KK23` ve `TheCarrierAndDeliveryDateCorrections_OpenWithTheRecordedValues_T611_P46_KK26` teslim gününü `DateOnly.FromDateTime(DateTime.UtcNow)` yerine sınıfın öteki testleri gibi `TurkeyTime.DateOf(DateTimeOffset.UtcNow)` ile alır. Mantık: kargo günü Türkiye gününde kaydedilir; 21:00–24:00 UTC'de (Türkiye 00:00–03:00) UTC günü Türkiye gününden bir eksiktir, eski test teslimi kargodan bir gün önceye yazıyordu → `MarkDelivered` 422 ("Teslim tarihi siparişin kargoya verildiği günden önce olamaz"). Örnek: 21:30 UTC 5 Aralık = 6 Aralık 00:30 TST; kargo 6 Aralık, eski teslim 5 Aralık (red), yeni teslim 6 Aralık (kabul). Projede sayfa testlerine saat sağlayıcısı bağlanmadığından kanıt gerçek saatte alındı: **22:56 UTC (01:56 TST) düzeltme öncesi iki test kırmızı** ("Actual: Tuple (SeeOther, …, UnprocessableEntity, null)"), **23:01 UTC (02:01 TST) düzeltmeyle 5/5 yeşil**; `OrderDetailPageTests` tamamı 22:50 UTC'de 127/127. Tarama: dalın eklediği/değiştirdiği test satırlarında (`git diff -U0 origin/main...HEAD -- tests`) `UtcNow`'dan gün türeten başka yer yok — kalan iki yer (`AuditTrailPageTests` `OrderItem.Create(…, DateTimeOffset.UtcNow)`) yalnız zaman damgası, gün türetmez.
- **Bulgu 2 — panel tablolarının yatay taşması (KK5, KK19 E-49, KK20 E-52; `04` 2.13.4):** geniş sınıf hücresindeki `overflow-wrap: break-word` kalktı; hücre main'deki gibi `anywhere` (uzun e-posta, ad, kod hücre içinde kırılır; K-1665 (4)). Tek satır (`panel-table__cell--one-line`) yalnız numara, tutar ve tarih sütunlarında kalır: sipariş numarası, toplam, asgari sepet tutarı, fiyatlar, gönderim tarihi ve son gün. Serbest kodlar (E-35 kupon kodu, E-33 stok kodu) artık tek satır değil — 36 karakterlik kupon kodu 320'de, 43 karakterlik stok kodu her sınıfta sayfayı taşırıyordu. Başlıklar bütün sözcükle kalır; yedi ve daha çok sütunlu tablolar (E-33 varyant tablosu formun sütununda 1024'te 377 px; E-36) geniş sınıfta sıkı hücreli ve başlıkları da sözcük içinden kırılabilir. E-49 menü başlığı "İşlemler"; e-posta/ad `u-visually-hidden` içinde (erişilebilir ad "İşlemler — <e-posta>" değişmedi).
- **K2 (D-1997):** E-49 "Son gün: " ön eki `panel-table__cell-label` içinde; geniş sınıfta ekranda yok, yalnız ekran okuyucuya (sütun başlığı söyler; `ListSourceScanTests…KK9` hücre içeriğinin `display: none` ile silinmesini yasaklıyor), kartta ve orta sınıfın satırında görünür. D-1997 kapandı.
- **K1 (D-1996):** `04` 9.13.4 "geniş sınıfta yayın durumu solda yan sütunda, alanlar yanında — 9.5'in düzeni; yan sütun işaretlemede formdan önce gelir, görsel sıra sekme sırasıdır (K-1665 (6))"; K-1665 (6)'ya "E-41 kaydın formu da bu düzendedir"; v0.68 dipnotu ve STATUS `04` satırı 9.13.4'ü anar. Başka ölçü cümlesi değişmedi. D-1996 kapandı.
- **Tablo taraması:** `impl/T611/tablo-taramasi.md` — 13 yol (E-27, E-31, E-32, E-33 iki ürün, E-35, E-36, E-37 iki sipariş, E-38, E-40, E-49, E-51, E-52) × 320/390/768/1024/1280 + kaydırma çubuklu 1280; uzun veri (54–59 karakter e-postalar, 83 karakter ürün adı, 43 karakter stok kodu, 36 karakter kupon kodu). Önce taşan: E-49 1024/1280, E-52 1024, E-35 320 ve 1024, E-38 1024, E-33 varyant 320/390/1024/1280. Sonra hepsi 0 (sayfa scroll = client, hiçbir tablo kabını aşmıyor).
- **Kalıcı test:** `Browser/WideTableTests.WithALongEmailAddress_TheInvitationAndTrailTables_DoNotScrollSideways_KK5_E49_E52` — ekrandan 52+ karakterlik davet gönderir, 1024 ve 1280'de E-49 ve E-52'de sayfa taşması 0 ve tablo kabını aşmıyor. Dal ucu 4c90578b'de chromium iki yol kırmızı ("1024 px /panel/yonetici-hesaplari: sayfa yatay taşma [520 px] … admin-invitation-list 552", "/panel/islem-izi [245 px]", "1280 px … [264 px]"); düzeltmeyle üç motor iki yol 6/6.
- **Görüntüler:** `impl/T611/goruntu/F5/` — `once-e49-1024`, `e49-390`, `e49-1024`, `e49-1280-kaydirma-cubuklu`, `e52-1024`, `e33-varyant-1024`, `e35-320`.

### Düzeltme 5 koşuları

| Koşu | Sonuç |
|---|---|
| `OrderDetailPageTests` (22:50 UTC = 01:50 TST, kırmızı penceresinde) | 127/127 |
| İki T611 testi düzeltme öncesi / sonrası (22:56 / 23:01 UTC) | 2 kırmızı / 5/5 |
| `AdminAccountsPageTests` | 23/23 (son CSS'le yeniden: yeşil) |
| `AuditTrail*` + `CouponsPageTests` + `ProductFormPageTests` | 99/99 |
| Erişilebilirlik kümesi firefox, her yol ayrı, küme başına çağrı (`SHOPFOLIO_BROWSER_CLUSTER` audit / scan) | betikli denetim 1/1 + tarama/ölçütler 6/6; betiksiz 1/1 + 6/6 (tek çağrıda bütün `Accessibility*` 590 sn'yi aştı, iki kez kesildi) |
| `NarrowClassTests` + `ConfirmWindowTests` chromium | 30/30; son CSS'le `NarrowClassTests` üç motor 36/36 (bir önceki koşuda firefox betiksiz `TheAccountScreen…_D1456` bir kez kırmızı, müşteri ekranı, bu düzeltmeye değmiyor; tekrarında yeşil) |
| `FourthDemo*` + `EnterKeyTests` + `WideTableTests` üç motor iki yol tek çağrı | 60/60 |
| `WideTableTests` önce (4c90578b) / sonra | chromium 2 kırmızı / üç motor 6/6 |
| `EndToEndFlowTests` chromium betikli / betiksiz (ayrı) | 4/4 · 4/4 |
| Unit TAM | 8508/8508 (ilk koşuda `ListSourceScanTests.ThePanelTable_IsNeverScrolledSidewaysAndNoCellIsHidden_KK9` "Son gün" etiketinin `display: none`'ı yüzünden kırmızı → yalnız ekran okuyucuya kaldı; yeniden 8508/8508) |
| `dotnet format --verify-no-changes` (değişen 3 `.cs`) | temiz |
| Build | 0 uyarı, 0 hata |
| Integration TAM | CI |

### Düzeltme 5 öz denetimi

| Madde | Ölçü | Görülen | Sonuç |
|---|---|---|---|
| KK5 — tablolar | `04` 2.13.4 hiçbir sınıfta yatay kaydırma yok; uzun veri | 13 yol × 6 genişlik, taşma 0 (`tablo-taramasi.md`); `WideTableTests` 6/6 | ✓ `goruntu/F5/e49-1024.png`, `e52-1024.png`, `e33-varyant-1024.png`, `e35-320.png` |
| KK19 — E-49 | 9.20.17 düzen + taşma yok; menü başlığı e-postayı tekrarlamaz; "Son gün" geniş sınıfta tekrar etmez | 1024: davetler 689 px kapta, e-posta hücrede kırılıyor, menü "İşlemler"; 1280 kaydırma çubuklu 1265/1265; 390 kart, "Son gün: 9 Aralık 2026" kartta | ✓ `e49-1024.png`, `e49-1280-kaydirma-cubuklu.png`, `e49-390.png` (önce: `once-e49-1024.png`, 1449/1009) |
| KK20 — E-52 (ve E-41 belgesi) | taşma yok; 9.13.4 cümlesi E-41 düzeniyle aynı | E-52 1024 1009/1009, tablo kabın içinde; 9.13.4 ve K-1665 (6) hizalı | ✓ `e52-1024.png`; `04` 9.13.4 |
| KK23 — P4-3 testi | günün her saatinde aynı sonuç | 01:56 TST eski hâli kırmızı, 02:01 TST yeni hâli yeşil | ✓ `OrderDetailPageTests.T611.cs` |
| KK26 — P4-6 testi | aynı | aynı | ✓ `OrderDetailPageTests.T611.cs` |
| Para, stok, durum kuralı | değişmez | yalnız CSS, işaretleme (menü başlığı, etiket, tek satır sınıfı), iki test satırı | ✓ |
| Yeni adlar İngilizce | sınıf, test | `panel-table__cell-label`, `WideTableTests` | ✓ |

## Doğrulama — tur 5 (2026-12-06; TAM)

- **Durum:** ✗ FAIL — 1 bulgu (S2 ORTA), düzeltme gerekli. Doğrulanan uç `3fa025b3` (main `6e58ebce` dalda, birleştirme gerekmedi). Dal CI run `47588780037`: Lint, Build, Unit, Integration, Contract, Migration, Paketleme, E2E ana akış, CI Gate pass; E2E (advisory) pending.
- **Tur 4 bulguları:** Bulgu 1 kapandı — iki test teslim gününü `TurkeyTime.DateOf(DateTimeOffset.UtcNow)` ile alır (kargo günüyle aynı gün), dal CI Integration yeşil. Bulgu 2'nin taşma yanı kapandı — 24 panel yolu × 320/390/768/1024/1280 (1280 kaydırma çubuklu, 1265 px), 52 karakterlik ve 29 karakterlik davet e-postasıyla: sayfa taşması 0, hiçbir tablo kabını aşmıyor; 20 vitrin yolu × 5 genişlik taşma 0. K1 (D-1996) ve K2 (D-1997) kapandı (9.13.4 hizalı; "Son gün: " geniş sınıfta yalnız ekran okuyucuya).
- **Önceki turlar kapalı kaldı:** betiksiz kupon yolu sekiz denemede (üye "Yeni adres" + adres, misafir e-posta + adres; `YOKBOYLEKOD`/`HOSGELDIN10`; "Uygula" ve kupon alanında Enter) yazılanlar yerinde, geçersizde "Bu kupon kodu geçerli değil.", geçerlide "-105 TL"/"-15 TL", sipariş 10 → 10. Yeni tarayıcı sınıfları üç motor iki yol tek çağrıda 60/60. Boş kural bloğu 0; E-41/E-49 düzeni değişmedi.
- **Bulgu 1 (ORTA, S2; KK5, KK17 E-33, KK19/KK20 E-35, E-36, E-38, E-49, E-52; `DEMO_E2E_F6_4.md` §2 madde 4, adım 13–15, 17–19, 52):** düzeltme 5 geniş sınıf hücresini `overflow-wrap: anywhere`'e döndürdü, kupon kodu ve stok kodundan tek satırı kaldırdı, yedi sütunlu tabloda başlıkları da `anywhere` yaptı. `anywhere` sütunun en küçük genişliğini bir harfe indirdiği için tablo sütunları daralır ve kısa sözcükler ortadan kırılır — demonun kapattığımız bulgusu geri geldi. Kendi görüntülerim: E-35 1024 ve 1280'de "HOSGEL/DIN10", "HOSGELDIN1/0", "Geçe/rli", "Geçerl/i" (iki kısa kuponla); E-33 varyant tablosu 1024'te "Va/ry/an/t", "S/t/o/k", "Kır/mı/zı", "SK/U-/VA/ZO", düğmeler "Tasl/ağa al"; E-36 1024'te "Öde/me/yönt/emi", "Haval/e", "Öden/medi", "Bekliy/or"; E-52 1024'te "Yönetici hesapla/rı", "Yayın durum/u", "tamamlad/ı", "sahip@exampl/e.com"; E-38 1024'te sipariş numarası "2026-8VQMMX" kırık; E-49 1024'te menü "▶" ile "İşlemler" iki satır. Ölçüm (tablo hücresindeki iki satıra bölünen sözcük): 1024'te E-36 37, E-52 51, E-33 11, E-35 3, E-38 2; aynı ölçüm tur 4 ucunun `admin.css`'iyle (geçici) E-35 0, E-38 0, E-36 20, E-52 2 (ama 96 px taşma). `WideTableTests` yalnız taşmayı ölçer, kırılmayı ayırt etmez. Öneri: hücre `break-word` kalsın (sütun en uzun sözcük kadar), `anywhere` yalnız uzun serbest değer taşıyan hücrelerde (e-posta, kayıt adı) kalsın; tek satır sınıfı numara, tutar, tarih ve kısa kod/rozette kalsın; yedi sütunlu tablonun başlıkları sözcük ortasından kırılmasın; teste "kısa sözcük kırılmaz" ölçüsü eklensin (1024 ve 1280, E-33, E-35, E-36, E-38, E-52).
- **Para:** onaydaki kupon dalı değişmedi; dal yalnız kod doluyken ve gösterilen parmak izinde kupon payı yokken `ApplyCouponAsync`'e gider, sipariş vermez; uygulanmış kuponla sipariş eski denetimlerden (parmak izi, kutular, özet karşılaştırması) geçer. Betiksiz sekiz denemede sipariş 10 → 10. Var olan para testleri değişmeden yeşil.
- **Ekranda tekrar:** P4-1 adım 10–11 (marka adında Enter → `?notice=Saved`, "Kaydedildi"; formun ilk gönder düğmesi "Logoyu yükle" iken); P4-2 adım 16 (taslağa alınmış ürünün adı boşaltılıp Enter → `…?handler=SaveProduct`, h1 "Kase", ad `aria-invalid`, "Ürün adı boş olamaz."); G1 ekranları (E-12, E-13, E-14, E-16, E-17/18/19, E-33, E-37) 320/390/768/1024/1280 — düzen tur 4'teki gibi, taşma 0; E-33 1024 varyant tablosu Bulgu 1.
- **Kırmızı–yeşil (tek derleme, geri alındı):** kuralsız `val5-unstyled` ve boş kurallı `val5-empty` → `…_KK1` kırmızı, ikisi listelendi; `Saved(id)` bildirimsiz → `TheScreen_RedirectsOnlyWithTheSavedNotice(OrderDetail)` ve 14 `OrderDetailPageTests` kırmızı; onay kupon dalı kapalı → `TheConfirmation_WithACodeNotYetApplied…(valid: True)`, betiksiz `TheCouponsAnswer_KeepsTheTypedValues_P41` ve `EnterInAnAddressField…_P41` kırmızı; ad denetimi kapalı → `ProductSavesTests` 2 + `ProductFormPageTests…` kırmızı; `Brand.cshtml` varsayılan düğme silindi → `OnTheBrandForm_EnterSaves…_D1951` ve `TheDefaultButton…_K1660` kırmızı; `admin.css` tur 4 hâline döndü → `WideTableTests` kırmızı.
- **Testler:** restore, build `-warnaserror` 0/0, format (dalın 56 `.cs`) temiz; Unit 8508/8508; Integration OrderDetailPage+AuditTrailPage+AdminAccountsPage+ProductSaves+LegalTextPage 213/213, CheckoutPage+ContentPanelPage+ProductFormPage+AccountAddressAndOrderHistoryPage 185/185; WideTable+FourthDemoCheckout+FourthDemoAccount+EnterKey üç motor iki yol 60/60; ConfirmWindow+ValidationState+NarrowClass chromium 141/141; erişilebilirlik firefox her yol ayrı audit 1/1 + scan 6/6 (iki yol); `EndToEndFlowTests` chromium 4/4 · 4/4; `--locked-mode` restore çıkış 0.
- **Yapım raporu karşılaştırması:** 1 uyuşmazlık — düzeltme 5 öz denetimi KK5'i ✓ sayıyor ("13 yol × 6 genişlik, taşma 0"); tarama yalnız taşmayı ölçmüş, `e33-varyant-1024` ve E-35/E-36/E-52'de sözcük ortasından kırılmayı (demonun §2 madde 4 bulgusu) görmemiş. Öteki maddeler (TurkeyTime, D-1996, D-1997, test koşuları) uyumlu.
- **K-notları:** yok. D-1968, D-1969, D-1970, D-1977 açık kalır.

## Düzeltme 6 (2026-12-06; doğrulama tur 5 Bulgu 1 — taşma yok VE kısa sözcük kırılmaz)

- **Hücre kuralı (`admin.css`):** panel tablosu hücresi `overflow-wrap: break-word` (sütun en uzun sözcük kadar); harf arasından kırılma (`anywhere`) yalnız uzun serbest değer hücrelerinde — yeni hücre sınıfı `panel-table__cell--long-text` (`PanelTableColumn.IsLongText`; geniş tabloda `min-width: 9rem`, on sütunlu tabloda `6rem`). Long-text sütunlar: işlem izi Yönetici/Kayıt/Değerler, sipariş Alıcı/Kalemler, talep Talep ve E-posta/sipariş, ürün listesi Ürün, E-49 ad/e-posta/davet adresi/gönderen, satış özeti Ürün. Numara, tutar, tarih, sipariş/kupon/stok kodu, rozet ve durum tek satır (kupon "Kod" ve stok kodu yeniden tek satır; on sütunda rozet `white-space: normal` kalktı); başlıklardaki yedi sütun `anywhere` kuralı kalktı; menü etiketi ("▶ İşlemler") nowrap. `storefront.css`: E-27 başlık `overflow-wrap: normal` ("Toplam" kırılıyordu).
- **Orta düzene erken geçiş (yardımcı kararı 2; K-1665 (7), sapma — `04` cümleleri değişmez):** geniş tablo kuralları `@media (min-width: 1024px) { @container panel-list (min-width: 52rem) {…} }` içinde. Kap `.panel-body` (geniş sınıfta her zaman ≥ 63rem) ya da `:has(> .panel-table--late-wide)` (tablonun kendi tutucusu). `PanelTable.IsLateWide` → `panel-table--late-wide`: **E-33 varyant** (1024–1280 orta düzen; form sütunu dar), **E-35 kupon** ve **E-36 sipariş** (1024 ve 1100 orta düzen, 1280 tablo).
- **Kalıcı test:** `Browser/WideTableTests.WithLongData_ThePanelTables_NeitherScrollSideways_NorSplitAShortWord_AndAreCardsAt390_KK5_KK17_KK19_KK20` — uzun veri (56–59 kr. e-posta, 83 kr. ürün adı), E-33, E-35, E-36, E-38, E-49, E-52 ve E-27 1024, 1100 ve kaydırma çubuklu 1280'de: (a) yatay taşma 0, (b) uzun değer sınıfı dışındaki hücre ve başlıklarda iki satıra bölünen sözcük yok (Range `getClientRects`), menü etiketi tek satır, (c) 390'da kart (satır `table-row` değil). Önce (3bab580d, chromium iki yol) 2/2 kırmızı: E-33 "Varyant | Stok | kodu", E-35 "T551KUPON | Geçerli", E-36 "Ödeme | yöntemi", E-49 "[menü İşlemler]", E-52 "hesapları", E-27 "Toplam"; sonra yeşil.
- **Elle tarama:** `impl/T611/tablo-taramasi.md` "düzeltme 6" — 11 yol (E-27, E-32, E-33 iki ürün, E-35, E-36, E-38, E-40, E-49, E-51, E-52) × 320/390/768/1024/1100/1280 + kaydırma çubuklu 1280: sayfa scroll = client her satırda, hiçbir tablo kabını aşmıyor; kırık sözcük 0 — yalnız iki kabul ⚠ (aşağıda). Önce (3bab580d) 1024'te kırık: E-36 89, E-52 51, E-49 18, E-32 12, E-33 9–12, E-35 3, E-38 3. Olağan uzunlukta kodlar (≤ 20 kr.: `HOSGELDIN10`, `2026-8VQMMX`, sipariş numaraları, seed SKU) hiçbir genişlikte bölünmedi. Ham ölçüm `goruntu/F6/olcum/before.txt`, `after-son.txt`.
- **⚠ kabul (yardımcı kararı; K-1665 (7)):** (1) yapay ≥ 36 karakter kodlar — kupon `YILBASIKAMPANYASIOZELINDIRIMKODU2026` 320 kartta, stok kodu `SKU-VAZO-MAVISIRLIBUYUKBOYOZELSERI2026-01a2` 320/390 kartta ve 1024/1100 orta düzende — kendi genişliğinden dar satırda satır sonunda bölünür, taşma yok. (2) E-36 1280'de Alıcı sütunu (uzun değer sınıfı) dar; uzun ad ve e-posta harf arasından kırılır (`goruntu/F6/panel-siparisler-1280s.png`).
- **Görüntüler:** `impl/T611/goruntu/F6/` — ekran başına 390 · 1024 · 1280s (kuponlar 320 · 1100 · 1280s; E-27 `hesap-siparisler-{390,1100,1280}`). BAK: E-36 1280s, E-35 1100 (orta düzen), E-33 Vazo 1100, E-49 1024 — kısa sözcük, kod ve başlık kırığı yok, "▶ İşlemler" tek satır.

### Düzeltme 6 koşuları (son CSS — long-text `min-width` dahil — dal ucu db03b37b)

| Koşu | Sonuç |
|---|---|
| `WideTableTests` önce (3bab580d, chromium iki yol) | 2/2 kırmızı (yukarıda) |
| `WideTableTests` üç motor iki yol | 12/12 |
| `NarrowClassTests` üç motor iki yol | 36/36 |
| `FourthDemo*` + `EnterKeyTests` üç motor iki yol tek çağrı | 54/54 |
| Erişilebilirlik firefox, her yol ve küme ayrı (`SHOPFOLIO_BROWSER_CLUSTER` audit / scan) | betikli 1/1 + 6/6; betiksiz 1/1 + 6/6 |
| `ProductFormPageTests` + `CouponsPage*` + `OrderListPage*` + `AdminAccountsPageTests` + `AuditTrail*` (min-width öncesi; sunucu tarafı, CSS'ten etkilenmez) | 128/128 |
| `ProductListPage*` + `RequestsPage*` + `RequestsDefectClaim*` + `AuditTrail*` (aynı) | 61/61 |
| `EndToEndFlowTests` chromium betikli / betiksiz (ayrı) | 4/4 · 4/4 |
| Unit TAM | 8508/8508 |
| `dotnet format --verify-no-changes` (değişen 7 `.cs`) | temiz |
| Build | 0 uyarı, 0 hata |
| Integration TAM | CI |

### Düzeltme 6 öz denetimi

| Madde | Ölçü | Görülen | Sonuç |
|---|---|---|---|
| KK5 — panel tabloları | `04` 2.13.4: hiçbir sınıfta yatay kaydırma yok VE kısa sözcük, kod, başlık sözcük ortasından kırılmaz; uzun veri | 11 yol × 7 genişlik taşma 0, kırık 0 (yalnız ⚠1–⚠2 kabul); `WideTableTests` 12/12 | ✓ `goruntu/F6/panel-siparisler-1024.png`, `panel-siparisler-1280s.png`, `panel-talepler-1024.png`, `panel-urunler-1024.png` |
| KK17 — E-33 varyant tablosu | taşma yok; "Varyant", "Stok kodu", "Kırmızı", düğmeler bütün; 390 kart | 1024–1280 orta düzen (kap < 52rem), kırık 0; 43 kr. yapay stok kodu dar satırda bölünür (⚠1); Atölye Dersi 0/0 | ✓ `panel-urunler-01a24406-e3c6-76b4-8beb-4e5b81c27ec3-{390,1024,1280s}.png`, `panel-urunler-01a24407-41b3-7eb6-a28a-18921f551a0a-1024.png` |
| KK19 — E-35, E-36, E-38, E-49 | taşma yok; "HOSGELDIN10", "Geçerli", "Ödeme yöntemi", "2026-8VQMMX" bütün; "▶ İşlemler" tek satır | E-35/E-36 1024–1100 orta düzen, 1280 tablo; E-38 ve E-49 tablo; kırık 0; E-49 1024 e-posta yalnız long-text hücrede kırılıyor | ✓ `panel-kuponlar-{320,1100,1280s}.png`, `panel-siparisler-1280s.png`, `panel-talepler-1024.png`, `panel-yonetici-hesaplari-1024.png` |
| KK20 — E-52 (ve E-27 vitrin) | taşma yok; "Yönetici hesapları", "Yayın durumu" bütün | E-52 1024/1100/1280s tablo, kırık 0 (önce 51); E-27 ayşe 320–1280s 0/0, "Toplam" bütün | ✓ `panel-islem-izi-{390,1024,1280s}.png`, `hesap-siparisler-{390,1100,1280}.png` |
| Para, stok, durum kuralı | değişmez | yalnız CSS, sütun işaretleri (`IsLongText`, `IsLateWide`), test | ✓ |
| Yeni adlar İngilizce | sınıf, özellik, test | `panel-table__cell--long-text`, `panel-table--late-wide`, `IsLongText`, `IsLateWide`, `WithLongData_…` | ✓ |

## Doğrulama — tur 6 (2026-12-06; TAM)

- **Durum:** ✗ FAIL — 1 bulgu (S2 ORTA), düzeltme gerekli. Doğrulanan uç `d99ee663` (main `6e58ebce` dalda, birleştirme gerekmedi). Dal CI run `47609160933` (head `d99ee663`, tek seferlik okuma): Lint, Build, Unit, Contract, Migration, Paketleme pass; Integration, E2E ana akış, E2E (advisory) pending.
- **Tur 5 Bulgu 1 kısmen kapandı:** kısa sözcük, başlık ve bir harflik sütun kırılması bitti — E-33 varyant tablosu 1024–1280 orta düzende ("Varyant", "Stok kodu", "Kırmızı", düğmeler bütün), E-35 ve E-36 1024/1100 orta düzende, 1280 tablo; E-35 `HOSGELDIN10`, "Geçerli" bütün; E-49 "▶ İşlemler" tek satır; tablo taşması geri gelmedi (panel tablo yolları × 320/390/768/1024/1100/1280 + kaydırma çubuklu 1280, uzun veriyle: sayfa scroll = client, hiçbir tablo kabını aşmıyor). Kalan yanı Bulgu 1.
- **Bulgu 1 (ORTA, S2; KK5 E-36, E-38, E-52, KK20; `DEMO_E2E_F6_4.md` §2 madde 4, adım 52):** düzeltme 6 sipariş numarasını, olağan e-postaları ve stok kodlarını taşıyan sütunları `panel-table__cell--long-text` (harf arası kırılma) yaptı; bu sütunlar dar kaldığından demonun bulgusu sürüyor. Uzun değer eklenmemiş tohum veriyle (döküm baştan) ölçüldü ve görüldü: E-36 1280'de Alıcı sütununda olağan e-postalar ortadan kırık ("iban.iste@exam/ple.com", "veli.uye@examp/le.com", "ayse.musteri@e/xample.com"; 10 satırın 10'u); E-52 1024 ve 1100'de her satırda "sahip@example.c/om" (CSS yorumu "sahip@example.com stays whole" diyor); E-38 1024'te "Sipariş 2026-/8VQMMX" ve "ayse.musteri@exampl/e.com"; E-52 1280'de "SKU-ATÖLYE-/DERSI", "SKU-DESEN-/PAKETI". K-1665 (7) yalnız ≥ 36 karakterlik yapay kodların dar satırda bölünmesini ve E-36 1280'de uzun ad ve e-postayı kabul eder, "olağan uzunlukta kod (≤ 20 karakter) hiçbir genişlikte bölünmez" der. `WideTableTests` long-text hücrelerini ölçüm dışı bıraktığından yeşil kalıyor, bu kırığı ayırt etmiyor. Öneri: olağan değer (≤ ~30 kr. e-posta, sipariş numarası, SKU) long-text hücresinde de bütün kalsın, harf arası kırılma yalnız gerçekten uzun değere; sığmayan tablo o genişlikte orta düzende kalsın (K-1665 (7) eşiği); teste tohum veriyle E-36 1280, E-38 1024, E-52 1024/1100 için "long-text hücresinde olağan uzunlukta sözcük bölünmez" ölçüsü.
- **Öteki kriterler:** KK1 nöbetçi ayırt edici (geçici `val6-unstyled` + boş kurallı `val6-empty` → `EveryClassOfTheMarkup…_KK1` kırmızı, ikisi listelendi, geri alındı; boş kural bloğu 0; kanca listesi 14, gerekçeli). G1 E-12…E-19 üye 11 yol × 320/390/768/1024/1280 taşma 0; E-13 1280 solda beş bölüm, sağda özet (adet ve tutar ayrı), yeni adres alanları kapalı; 5.13.32 main cümlesinde. E-37 1280 düzeni 9.9.42'ye uygun. Öteki panel 16 yol × 5 genişlik taşma 0. Düzeltme 6 P4 davranışlarına, ödeme adımına ve para yoluna dokunmadı.
- **Testler:** restore, build `-warnaserror` 0/0, format (dalın 58 `.cs`) temiz; Unit 8508/8508; Integration CouponsPage+OrderListPage+AdminAccountsPage+AuditTrailPage+ProductFormPage+OrderDetailPage 255/255, CheckoutPage+LegalTextPage+ContentPanelPage+ProductSaves+AccountAddressAndOrderHistoryPage 171/171; WideTable+FourthDemoCheckout+FourthDemoAccount+EnterKey üç motor iki yol 66/66; erişilebilirlik firefox audit 1/1 · 1/1, scan 6/6 · 6/6; ana akış chromium 4/4 · 4/4.
- **Yapım raporu karşılaştırması:** 1 uyuşmazlık — düzeltme 6 öz denetimi KK19'da "2026-8VQMMX bütün" diyor ve kanıt olarak `goruntu/F6/panel-talepler-1024.png`'yi gösteriyor; o görüntüde "Sipariş 2026-/8VQMMX" iki satıra bölünmüş. Tarama long-text hücrelerini saymadığı için E-36 1280, E-52 1024/1100 e-posta kırığını görmemiş. Öteki maddeler uyumlu.
- **K-notları:** yok. D-1968, D-1969, D-1970, D-1977 açık kalır.

## Düzeltme 7 (2026-12-06; doğrulama tur 6 Bulgu 1 — olağan değerler tabloda bütün kalır)

- **Sorun:** düzeltme 6 e-posta, sipariş numarası ve kod sütunlarını harf arasından kırılabilen "uzun değer" sınıfına aldı; sütun dar kalınca olağan değerler de kırıldı (E-36 1280 "iban.iste@exam/ple.com", E-52 1024/1100 "sahip@example.c/om", E-38 1024 "Sipariş 2026-/8VQMMX"; demo §2 madde 4).
- **Değişiklik:** (1) Uzun değer hücresi önce `overflow-wrap: break-word`; harf arası kırılma yalnız 30 karakterden uzun, sütundan uzun değerde; sipariş numarası ve kod tek satır (`nowrap`; tireli/eğik çizgili kodda), olağan e-posta düz metin ve bölünmez (tireli e-posta tiresinde bölünebilir, harf arasından bölünmez). (2) Bu kuralla sığmayan tablo orta düzende kalır: genel eşik `@container panel-list (min-width: 52rem)` (rem; E-33 varyant, E-35, E-38, E-52, E-49 davet — 1024/1100 orta, 1280 tablo); E-36 için tablo başına ayrı sınıf `panel-table--orders` (`PanelTable.OwnClass` + `TableClasses`, `ListModels.cs`; `Orders.cshtml.cs`; `_PanelTable.cshtml`) ve kendi `@container panel-list (max-width: 66rem)` kuralı (`admin.css`; `:has(th:nth-child(10))` ile genel on sütun kurallarının özgüllüğünü karşılar): 1024/1100/1280 (+çubuk) orta düzen, 1440'tan tablo. Yazı boyutu değişmez (`em` ile ölçen çerçeve ve `PanelTable.IsExtraWide` kaldırıldı — yazı boyutu/yakınlaştırmaya kırılgandı). %200 yakınlaştırmada alt sınıfın düzeni. (3) `StyledClassScanTests.Expressions`'a `@Model.TableClasses` değerleri (nöbetçi yakaladı, düzeldi). `04` cümleleri değişmedi.
- **Karar kaydı:** K-1665 (4) (olağan e-posta bölünmez; > 30 kr. satır sonunda; tireli e-posta tiresinde) ve (7) (eşikler: genel 52rem; E-36 66rem; ⚠1–⚠2; elenen em hilesi) `PRODUCT_DISCOVERY_STATUS.md`.
- **Kalıcı test:** `Browser/WideTableTests.WithOrdinaryData_NoWordOfUpTo30Characters_SplitsInAnyCell_LongTextCellsIncluded_KK5_KK19_KK20` — tohum + olağan değerli veriyle E-33, E-35, E-36 (1280 + çubuk), E-38, E-49, E-52 1024/1100/1280: long-text hücreleri dahil ≤ 30 karakterlik sözcük bölünmez, taşma 0. Önce (dal ucu 578386e9, chromium iki yol) 2/2 kırmızı (`goruntu/F7/olcum/red-head.txt`); sonra üç motor iki yol yeşil.
- **Elle tarama (son kod a8e76cf1):** `impl/T611/tablo-taramasi.md` "düzeltme 7" — tohum: 10 panel yolu + E-27 + olağan davetli E-49 × 320/390/768/1024/1100/1280/1440 + 1280 çubuklu: taşma 0, ≤ 30 kr. kırık 0, olağan değer bölündü mü: hayır (`goruntu/F7/olcum-c/seed.txt`, `seed-e27.txt`, `seed-inv.txt`). Uzun veri (55–59 kr. e-posta, 83 kr. ürün adı, 43 kr. stok kodu, iki uzun davet): aynı yollar × sekiz genişlik taşma 0, kırık 0 (`long.txt`, `long-e27.txt`); > 30 kr. değer yalnız satır sonunda bölünür.
- **⚠ kabul (yardımcı kararı):** (1) E-38, E-52, E-49 davet tablosu eşikleri genel 52rem ile aynı olduğundan ayrı sınıf yok (kuralsız sınıf nöbetçiye takılır). (2) E-36 geri alma kuralı genel on sütun kurallarının özgüllüğüne bağlı; genel geniş blok değişirse güncellenir. (3) E-25 firefox betiksiz klavye testi (`NarrowClassTests`) bir koşuda kırmızıydı, tekrarda geçti; bilinen, bu işle ilgisiz. (4) Gözlem, kusur sayılmadı: E-36 1440 tablo düzeninde "Tarih" sütunu dardır, "5 Aralık 2026, 05:29" sözcükler arasından dört satıra iner (sözcük bütün, `goruntu/F7/panel-siparisler-1440.png`); karar 1 sözcük ortasından kırılmayı yasaklar, boşlukta sarmayı değil. Sahip isterse tarih için `nowrap` ayrı iştir.

### Düzeltme 7 koşuları (son kod — dal ucu a8e76cf1; devam turunda kod değişmedi)

| Koşu | Sonuç |
|---|---|
| `WideTableTests` olağan veri ölçüsü önce (578386e9, chromium iki yol) | 2/2 kırmızı |
| `WideTableTests` üç motor iki yol | 18/18 |
| `NarrowClassTests` üç motor iki yol | 35/36 → firefox tekrar 12/12 (E-25 firefox betiksiz klavye, bilinen, ilgisiz) |
| `FourthDemo*` + `EnterKeyTests` üç motor iki yol tek çağrı | 54/54 |
| Erişilebilirlik firefox, her yol ve küme ayrı (`SHOPFOLIO_BROWSER_CLUSTER` audit / scan) | audit betikli 1/1, betiksiz 1/1; scan betikli 6/6, betiksiz 6/6 |
| Sayfa Integration (OrderListPage*, RequestsPage*, RequestsDefectClaimTests, AuditTrail*, AdminAccountsPageTests, SalesSummary*, ProductListPage*, CouponsPage*) | 129/129 |
| `EndToEndFlowTests` chromium betikli / betiksiz (ayrı) | 4/4 · 4/4 |
| Unit TAM (nöbetçi `StyledClassScanTests` dahil) | 8508/8508 |
| `dotnet format --verify-no-changes` (değişen `.cs`) | temiz |
| Build | 0 uyarı, 0 hata |
| Integration TAM | CI |

### Düzeltme 7 öz denetimi

| Madde | Ölçü | Görülen | Sonuç |
|---|---|---|---|
| KK5 — panel tabloları | hiçbir sınıfta yatay taşma yok; ≤ 30 kr. değer (e-posta, sipariş no, kod, tutar, tarih) hiçbir genişlikte bölünmez; uzun veri | 12 yol (10 panel + E-27 + olağan davet) × 8 genişlik, tohum ve uzun veri: taşma 0, kırık 0; `WideTableTests` 18/18 | ✓ `goruntu/F7/panel-siparisler-1280s.png`, `panel-siparisler-1440.png`, `panel-siparisler-1024.png`, `panel-siparisler-uzun-1024.png` |
| KK17 — E-33 varyant tablosu | "Varyant", "Stok kodu", düğmeler bütün; taşma yok | Vazo ve Atölye Dersi 320–1440 + çubuklu: orta/kart düzen, 0/0; 43 kr. yapay stok kodu satır sonunda (kabul, > 30) | ✓ `goruntu/F7/olcum-c/seed.txt`, `long.txt` (görüntü: `goruntu/F7/panel-urunler-01a24406-e3c6-76b4-8beb-4e5b81c27ec3-1100.png`) |
| KK19 — E-35, E-36, E-38, E-49 | olağan e-posta, "2026-8VQMMX", "Ödeme yöntemi" bütün; "▶ İşlemler" tek satır | E-36 1024/1100/1280/1280s orta, 1440 tablo; E-38 ve E-49 davet 1024/1100 orta, 1280 tablo; kırık 0; olağan davet ve uzun davet görüldü | ✓ `panel-talepler-1024.png`, `panel-siparisler-1280s.png`, `panel-yonetici-hesaplari-davet-1024.png`, `-davet-1280s.png`, `-uzun-1024.png`, `-uzun-1280.png` |
| KK20 — E-52 (ve E-27 vitrin) | "sahip@example.com", SKU, "Yayın durumu" bütün; "Toplam" bütün | E-52 1024/1100 orta, 1280 tablo, 0/0 (önce kırık); E-27 ayşe 320–1440 + çubuklu 0/0, uzun ürün adı kendi sütununda | ✓ `panel-islem-izi-1100.png`, `hesap-siparisler-320.png`, `hesap-siparisler-1280s.png`, `hesap-siparisler-uzun-1024.png` |
| Para, stok, durum kuralı | değişmez | yalnız CSS, tablo sınıfı işaretleri, test | ✓ |
| Yeni adlar İngilizce | sınıf, özellik, test | `panel-table--orders`, `OwnClass`, `TableClasses`, `WithOrdinaryData_…` | ✓ |

### Düzeltme 7c (2026-12-06; önceki işçinin ⚠3'ü — tarih hücresi en çok iki satır)

- **Sorun:** E-36 1440 tablo düzeninde "Tarih" sütunu dardı; "5 Aralık 2026, 05:29" dört satıra iniyor, tarih parçası bölünüyordu.
- **Karar (yardımcı):** panel tablolarında tarih-saat hücresi en çok iki satır: tarih ("5 Aralık 2026,") ve saat ("05:29") ayrı tek satır öğeler (`nowrap`), aralarında satır kırılabilir; yalnız tarihli hücre ve tarih aralığı tarih başına tek satır. Eşikler değişmedi (E-36 66rem, ötekiler 52rem); K-1665 (7) tek cümleyle güncellendi.
- **Değişiklik:** `PanelCellText.OfMoments` (tek nokta; tarih ve saat parçalarını `panel-table__whole-word` ile işaretler, metin aynı kalır) + `PanelTableColumn.IsMoment`; E-36 "Tarih", E-52 "Tarih ve saat", E-38 "Açılış tarihi", E-35 "Geçerlilik aralığı" sütunlarında açıldı; E-40 bağlı siparişlerin tarih hücresi `one-line` oldu. Yeni CSS yok (var olan `panel-table__whole-word`).
- **Kalıcı ölçü:** `WideTableTests.WithOrdinaryData_ADateAndTimeCell_IsAtMostTwoLines_AndNeitherPartSplits_KK5_KK19_KK20` — E-35, E-36, E-38, E-49, E-52 × 1024/1100/1280/1280 çubuklu/1440/390: yalnız tarih-saat içeren hücre ≤ 2 satır (saat başına 2) ve tarih/saat parçaları bölünmez. Önce (dal ucu f4441729, chromium betikli) KIRMIZI: E-36 1024/1100/1440 ve E-52 1280/1280s/1440'ta "6 Aralık 2026, 11:23" 3 satır ve tarih bölünüyor; sonra yeşil.
- **Elle tarama:** `goruntu/F7/d-seed/{seed,seed-s,seed-e27}.txt` (probe `mom=hücre/en çok satır/bölünen`): 8 panel yolu (+ olağan davet) × 320/390/768/1024/1100/1280/1440 + 1280 çubuklu ve E-27: taşma 0, kırık 0, tarih hücresi en çok 2 satır, bölünen parça 0. Ayrıntı `impl/T611/tablo-taramasi.md` "düzeltme 7c".
- **⚠:** (1) E-52 "Değerler" sütunundaki serbest metin içindeki tarih ("Ulaşma tarihi: 5 Aralık 2026") tarih hücresi değildir; "Aralık / 2026" arasından satır kırabilir (kabul). (2) E-40 üye siparişleri ve E-27 tarih hücreleri tarih-saat değil yalnız tarihtir; tek satır.

### Düzeltme 7c koşuları (kod: bu commit)

| Koşu | Sonuç |
|---|---|
| Yeni tarih ölçüsü önce (f4441729, chromium betikli) | KIRMIZI (E-36 ve E-52) |
| `WideTableTests` üç motor iki yol | 24/24 |
| `NarrowClassTests` üç motor iki yol | 36/36 |
| Sayfa Integration (OrderListPage*, RequestsPage*) / (RequestsDefectClaimTests, AuditTrail*, AdminAccountsPageTests, CouponsPageTests, MemberRecordPageTests, SalesSummary*, ProductListPage*) | 25/25 · 121/121 |
| Erişilebilirlik firefox, her yol ve küme ayrı | audit betikli 1/1, betiksiz 1/1; scan betikli 6/6, betiksiz 6/6 |
| Unit TAM (nöbetçi dahil) | 8508/8508 |
| `dotnet format --verify-no-changes` (değişen `.cs`) | temiz |

### Düzeltme 7c öz denetimi

| Madde | Ölçü | Görülen | Sonuç |
|---|---|---|---|
| KK5 — panel tabloları | taşma 0; tarih-saat hücresi ≤ 2 satır, parça bölünmez | 8 yol × 8 genişlik + E-27: taşma 0, bölünen 0, en çok 2 satır; `WideTableTests` 24/24 | ✓ `goruntu/F7/tarih-siparisler-1440.png` (tarih üstte, saat altta), `tarih-islem-izi-1280.png`, `tarih-kuponlar-1280.png` ("4 Aralık 2026 –" / "4 Ocak 2027") |
| KK19 — E-35, E-36, E-38, E-49 | olağan değerler bütün; tarih ≤ 2 satır | E-36 1440 tablo, 1024–1280 orta; "5 Aralık 2026, 05:29" her yerde iki satır (768–1440), kartta tek satır; kırık 0 | ✓ `tarih-siparisler-1440.png`, `tarih-siparisler-390.png` (kart: tek satır) |
| KK20 — E-52 | tarih-saat ≤ 2 satır; "sahip@example.com" bütün | 1280 tablo: tarih üstte saat altta; 0/0 | ✓ `tarih-islem-izi-1280.png` |
| KK17 — E-33 | değişmedi | bu turda E-33'e dokunulmadı; `WideTableTests` yeşil | ✓ |
| Para, stok, durum kuralı | değişmez | yalnız görünüm işareti ve test | ✓ |
| Yeni adlar İngilizce | sınıf, özellik, test | `OfMoments`, `IsMoment`, `MomentProbe`, `WithOrdinaryData_ADateAndTimeCell_…` | ✓ |

## Doğrulama — tur 7 (2026-12-06; TAM)

- **Durum:** ✓ PASS — bulgu yok; 3 K-notu backlog'a (D-2023, D-2024, D-2025). Doğrulanan uç `516c85a7` (main `6e58ebce` dalda, birleştirme gerekmedi). Dal CI run `47631087733` (head `516c85a7`, tek seferlik okuma): Lint, Build, Unit, Integration, Contract, Migration, Paketleme, E2E ana akış (blocking) ve CI Gate pass; E2E (advisory) pending (bilinen D-1944). Ana dal son üç run: `47466763757` CI cancelled (yalnız advisory iş; öteki işler ve CI Gate success), `47466763765` ve `47456542884` Publish success.
- **Tur 6 Bulgu 1 ve tur 5 Bulgu 1 kapandı; tur 4 taşması geri gelmedi:** kendi ölçümüm (long-text hücreleri dahil, sözcük uzunluğuyla): tohum veriyle 10 panel tablo yolu (siparişler, işlem izi, talepler, kuponlar, yönetici hesapları, ürünler, üyeler, satış özeti, Vazo varyant tablosu, kurumsal içerik) × 320/390/768/1024/1100/1280/1440 + çubuklu 1280 ve E-27 × 320–1280: sayfa taşması 0, tablo kabını aşan 0, ≤ 30 karakterlik sözcük kırığı 0. Uzun veriyle (55–59 kr. e-posta, 46 kr. ad, 83 kr. ürün adı, 36 kr. kupon) E-35, E-36, E-38, E-49, E-51, E-52 aynı genişliklerde: taşma 0, kısa sözcük kırığı 0; yalnız > 30 kr. değerler satır sonunda bölünüyor (K-1665 (4), (7)). E-36 1280'de orta düzen (olağan e-postalar bütün, tarih "5 Aralık 2026, / 05:29" iki satır), 1440'ta tablo. Tarih-saat hücresi en çok iki satır.
- **Ekranlar (390/768/1280 görüntü, `04` Responsive notları):** E-12, E-13, E-14, E-16, E-17, E-18, E-19, E-33, E-37 uygun (E-13 1280 solda beş bölüm, sağda yapışkan özet, adet ve tutar ayrı; 768/390 katlanmış satır + onayın üstünde tam özet + alt toplam satırı; E-33 yan sütun solda; E-37 solda iş, sağda kayıt, düzeltmeler sol sütunun sonunda ve kayıttaki değerlerle dolu). Hafif/öteki örneklem: E-31, E-03, E-04, E-10, E-15, E-20, E-25, E-27, E-35, E-41, E-43, E-44, E-45, E-46, E-47, E-49, E-51 — taşma 0; E-49 davet formu üstte, işlemler satır/kart menüsünde; E-41 rozet bir kez. 320 px ve %200 yakınlaştırma (640 CSS px) tek sütun, taşma yok. Sekme sırası: yukarı sıçramalar yalnız sütun geçişlerinde (E-33/E-41 yan sütun → form, E-37 sol → sağ, E-13 yöntem → özet); erişilebilirlik denetimi geçiyor.
- **Kırmızı–yeşil (kendim, `src` geçici bozma → geri alma):** nöbetçi (kuralsız + boş kurallı sınıf → `EveryClassOfTheMarkup…_KK1` kırmızı, ikisi listelendi); Unit 4 kırmızı (P4-3 E-37 ve E-47 — test işleyicileri koddan buluyor —, P4-9, P4-10); Integration 23 kırmızı (P4-1 onay dalı, P4-2, P4-3, P4-6, P4-8, P4-11, P4-12); tarayıcı chromium iki yol 14 kırmızı (P4-1 E-43 Enter, P4-4, P4-7, düzeltme 7 olağan değer kırığı, düzeltme 7c tarih hücresi). Hepsi geri alındı; temiz derlemeyle yeşil.
- **Demo ekranda:** adım 10–11 (E-43 ad alanında Enter → "Kaydedildi", betikli ve betiksiz); adım 29–33 betiksiz kupon yolu üye ve misafir × geçerli/geçersiz × "Uygula"/Enter: yazılanlar (e-posta, yeni adres) yerinde, kupon uygulanıyor ya da yanında ret, sipariş 10 → 10.
- **Para:** dal yalnız onaya erken bir dal ekler (gösterilen özette kupon payı yokken gelen kod → `ApplyCouponAsync`, sipariş yok); parmak izi, kutular, özet karşılaştırması ve sipariş yolu değişmedi; uygulanmış kuponla farklı kod gönderilirse eski yol (modül yeni kodla hesaplar, özet karşılaştırması farklıysa reddeder). Var olan para testleri değişmedi (CheckoutPage 171'lik koşuda yeşil).
- **Testler:** restore; build `-warnaserror` 0/0; format (dalın 58 `.cs`) temiz; Unit 8508/8508; Integration 255/255 · 171/171; WideTable + FourthDemoCheckout + FourthDemoAccount + EnterKey üç motor iki yol 78/78; erişilebilirlik firefox audit 1/1 · 1/1, scan 6/6 · 6/6; ana akış chromium 4/4 · 4/4; `12_matris_denetle --kapsam 1-77` hata 0.
- **Yapım raporu karşılaştırması:** uyumlu; öz denetim tabloları (KK1–KK33, düzeltme 7 ve 7c) kanıtlı. Rapor 7c ⚠ (1)'de serbest metindeki tarihi kabul ediyor; E-36 "Süre" hücresinin 1440'ta 7–8 satıra inmesi raporda yok (K-notu D-2023).
- **K-notları:** D-2023 (E-36 Süre hücresi 1440'ta 7–8 satır, tarih satırlara bölünüyor; E-52 serbest metinde tutar boşlukta kırılıyor), D-2024 (üst bölüm arama alanı üye girişliyken 768 px'te 26 px; T611'den önce de daralıyordu), D-2025 (nöbetçinin `@column.CellClasses` listesinde long-text değeri yok). D-1968, D-1969, D-1970, D-1977 açık kalır.
