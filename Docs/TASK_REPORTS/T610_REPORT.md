# T610 — Üçüncü demo bulguları: kaydedilmemiş görsel, başarı mesajları, sipariş dili, e-posta metni, işlem izi

**Faz:** F6 | **Durum:** ✓ Tamamlandı (doğrulama tur 3 ✓ PASS; merge yardımcıda) | **Tarih:** 2026-12-05

> Taslağı **yapım chat'i** doldurur; **doğrulama chat'i** finalize eder.
> Validator bu raporu **Faz 3'e kadar açmaz** (izolasyon kuralı).

Bulgu kaynağı `Docs/CHECKPOINT_REPORTS/DEMO_E2E_F6_3.md` (Y2-kalan, P3-1…P3-8, tarayıcı (a)(b), K-1657). İş iki yapım parçasında (A: Y2-kalan, P3-1'in içerik parçası, iki tarayıcı senaryosu; B: P3-1…P3-8) ve bir kapanış turunda yapıldı; bu rapor bütün task'ı anlatır.

---

## Yapılan İşler

- **Y2-kalan (KK1; K-1658).** Kaydedilmemiş girdi varken (görsel yüklemenin cevabı, reddedilen kayıt; kurumsal içerikte ürün araması da) varyant satırının "Yayına al / Taslağa al / Arşive al"ı ve kurumsal içeriğin yan sütun geçişi de kaydetme formunun düğmesidir; girdiler önce kaydedilir, geçiş sonra yürür, yan sütunda not görünür. T609'daki ürün yan sütunu yolu üç yere genellendi: varyant `formaction=…?handler=SaveProduct&Input.VariantId=<id>` (`SaveProductInput.VariantId`; başka ürünün varyantı 404), içerik `SaveContentInput.PublishStatus`. Üç yolun tek yazımı `ProductFormModel.MoveAsync` / `ContentFormModel.MoveAnswerAsync`; metin ve kural `UnsavedEntries.cs`'te tek evde.
- **P3-1 (KK2).** "Kaydedildi" kurumsal içerik yayınında, "Ödendi işaretle", müşterinin gecikme feshi, "Müşteriden IBAN iste", müşterinin ayıp talebi ve firma iptalinde çıkar. Yeni kod yok; `07 §6.3.1` `Saved` satırına UC-41, UC-45, UC-123, UC-129, UC-134, UC-159 eklendi (`NoticeRoutes`).
- **P3-2 (KK3).** Ödeme kaydı yokken tutar satırı "Sipariş toplamı", varken "Ödenen toplam" (`PaymentApproval.IsApproved` tek kural evi; tutar aynı donmuş toplam).
- **P3-3 (KK4).** Söz kalkmış ve kargo bilgisi yoksa "Teslimat" bölümü başlığıyla birlikte çizilmez — panelde (`OrderDetailModel.ShowsDelivery`) ve müşteri sayfasında (`OrderPageModels.ShowsDelivery`).
- **P3-4 (KK5).** "İade malı bekleniyor: 1 adet" tek satır (işaret adedi taşır; başlık ve tekrar yok).
- **P3-5 (KK6).** Sepetin bütün cümleleri "siz" hitabında (`CartTexts`, `CartRules`; `04` 8.2.9, `02` §3.16.4–5, `03` 2.3.2, `06` §4.16).
- **P3-6 (KK7).** Geri almadan doğan şifre sıfırlama e-postası "sıfırlama istendi" ve "şifreniz değişmez" demez (`AccountEmailTemplates`; `08` §2.2.8).
- **P3-7 (KK8).** "Google girişi kaldırıldı" cümlesi yalnız gerçekten kaldırıldıysa çıkar; yeni sonuç kodu `EmailChangeRevertedGoogleRemoved` (`07 §6.3.2`).
- **P3-8 (KK9).** İşlem izinde telefon ve IBAN `DisplayFormat` ile okunur biçimde (`AuditTexts`).
- **Tarayıcı (KK10, KK11).** (a) yeni ürün: görsel, Kaydet yok, varyant ve ürün "Yayına al", vitrinde görsel (E2E-15); (b) kurumsal içerik: görsel, Kaydet yok, "Yayına al", vitrinde görsel (E2E-18) — ana akışta tek satır `UnsavedPictureOnEveryMoveAsync(run); // T610 (a), (b)`.
- **K-1657 (KK12).** Gözlemler (`DEMO_E2E_F6_3` §4) kapsam dışı; kayıtlı (`PRODUCT_DISCOVERY_STATUS.md` satır 1724). Bu task onlara dokunmadı.

## Etkilenen Modüller / Dosyalar

- Panel: `ProductForm.cshtml.cs`, `SaveProductInput.cs`, `UnsavedEntries.cs`, `_ProductFormBody.cshtml`, `ContentForm.cshtml.cs`, `_ContentFormBody.cshtml`, `OrderDetail.cshtml(.cs)`, `OrderDetail.ItemSteps.cs`, `OrderDetail.Refunds.cs`, `Shared/_PanelMarks.cshtml`
- Vitrin ve ortak: `Orders/OrderPageModels.cs`, `Orders/_OrderPage.cshtml`, `Orders/OrderScreenModels.cs`, `Orders/AfterSalesScreenModels.cs`, `Storefront/EmailRevert.cshtml.cs`, `Components/CartTexts.cs`, `Components/EmailRevertTexts.cs`, `Components/PanelMarks.cs`, `Components/AuditTexts.cs`, `Infrastructure/Notices/NoticeCode.cs`, `NoticeKind.cs`, `NoticeRoutes.cs`
- Modüller: `Ordering/CartRules.cs`, `Membership/EmailChanges.cs`, `Membership/Contracts/EmailChangeRecords.cs`, `Notifications/AccountEmailTemplates.cs`
- Testler: Unit `AccountEmailTemplateTests`, `AuditValueTextsTests`, `CartPageModelTests`, `EmailRevertLandingsTests`, `SecondDemoFormsT609Tests`, `NavigationInventory` + yeni `NoticeCode` kilit dosyası; Integration `ProductFormPageTests.T610`, `ContentPanelPageTests.T610`, `OrderDetailPageTests.T610`, `OrderOperationScreenTests.T610`, `AfterSalesScreenTests.T610`, `EmailRevertPageTests.T610`, `DrawnForms.cs`, `EndToEndFlowTests.T610A.cs`
- Belgeler: `02` v0.122, `03` v0.52, `04` v0.67, `06` v0.52, `07` v0.56, `08` v0.28 (sürüm notları ve gövde cümleleri), `PRODUCT_DISCOVERY_STATUS.md` (K-1658, K-1659; belge tablosu hücreleri), `IMPLEMENTATION_STATUS.md` (T610 satırı), `STATUS_CHANGELOG.d/T610.md`

## Para kuralı değişmedi

Sipariş ve geri ödeme sayfalarındaki değişiklikler yalnız **gösterimdir**; tutar, durum geçişi, stok, IBAN ve geri ödeme kuralları değişmedi, yeni yazma yolu yok.

- `OrderDetail.cshtml(.cs)`: tutar satırının adı (`TotalLabel`; tutar aynı donmuş toplam), teslimat bölümünün koşulu (`ShowsDelivery`), kısa ömürlü başarı mesajının okunması (`SuccessNotice`).
- `OrderDetail.ItemSteps.cs`, `OrderDetail.Refunds.cs`, `OrderScreenModels.cs`, `AfterSalesScreenModels.cs`: yazım çağrıları aynı; yalnız dönüş adresine `NoticeCode.Saved` parametresi eklendi (başarıda yönlendirme).
- `OrderPageModels.cs`, `_OrderPage.cshtml`: teslimat bölümü koşulu.
- Ordering modülünde yalnız `CartRules.cs` (sepetten çıkarılan kalem metni "siz"); `PaymentApproval` kuralı okunur, değişmedi.

## Kabul Kriterleri Kontrolü (öz denetim)

Kırmızı = düzeltme yokken (parça işçilerinin kaydı, devir notları); yeşil = son birleşik hâl.

| Bulgu | KK | Test | Kırmızı çıktı özeti | Düzeltme | Yeşil |
|---|---|---|---|---|---|
| Y2-kalan, reddedilen kayıt (düzeltme 2) | KK1 | `ProductFormPageTests.T610Refusals.cs`, `ContentPanelPageTests.T610Refusals.cs` | "Düzeltme 2" tablosu | `ProductForm.cshtml.cs`, `ContentForm.cshtml.cs` (`_sent`) | ✓ Integration |
| Y2-kalan adım 15 | KK1 | `ProductFormPageTests.AnUploadedImage_ThenTheVariantsMoveAndTheProductsMove_WithoutSave_IsKeptOnTheProduct_Y2Remaining`; `TheSaveFormsVariantMove_ForAVariantOfAnotherProduct_MovesNothing_Y2Remaining` | varyant geçişinden sonra galeri beklenen 1, gelen 0; başka ürünün varyantı beklenen NotFound, gelen 422 | `_ProductFormBody.cshtml:331`, `ProductForm.cshtml.cs`, `SaveProductInput.cs:73,109` | ✓ Integration |
| Y2-kalan adım 18 | KK1 | `ContentPanelPageTests.AnUploadedImage_PublishedWithoutSave_IsKeptOnTheAboutPage_…_Y2Remaining` | not bulunamadı (görsel 0) | `_ContentFormBody.cshtml:72-86`, `ContentForm.cshtml.cs`, `UnsavedEntries.cs` | ✓ Integration |
| P3-1 içerik | KK2 | `ContentPanelPageTests.ThePlainPublishMove_ComesBackWithSaved_P3_1` | "Kaydedildi" yok | `ContentForm.cshtml.cs:439,601`, `NoticeRoutes.cs:38` (UC-159) | ✓ Integration |
| P3-1 Ödendi işaretle | KK2 | `OrderDetailPageTests.MarkPaid_Confirmed_ComesBackWithSaved_AndThePageDrawsIt_T610_P31_KK2` | Location'da `?notice=Saved` yok | `OrderDetail.cshtml.cs` (`AnswerAsync(…, NoticeCode.Saved)`), `NoticeRoutes.cs` | ✓ Integration |
| P3-1 IBAN iste | KK2 | `OrderDetailPageTests.RequestRefundIban_ComesBackWithSaved_AndThePageDrawsIt_T610_P31_KK2` | aynı | `OrderDetail.Refunds.cs:206` | ✓ Integration |
| P3-1 firma iptali | KK2 | `OrderDetailPageTests.FirmCancellation_Confirmed_ComesBackWithSaved_AndThePageDrawsIt_T610_P31_KK2` | aynı | `OrderDetail.ItemSteps.cs:184` | ✓ Integration |
| P3-1 gecikme feshi | KK2 | `OrderOperationScreenTests.TheConfirmedTermination_ComesBackWithSaved_AndTheOrderPageDrawsIt_T610_P31_KK2` | aynı | `OrderScreenModels.cs` (`RunAsync(…, success)`), `NoticeRoutes.cs:20-21` (UC-41) | ✓ Integration |
| P3-1 ayıp talebi | KK2 | `AfterSalesScreenTests.TheSubmittedDefectClaim_ComesBackWithSaved_AndTheOrderPageDrawsIt_T610_P31_KK2` | aynı | `AfterSalesScreenModels.cs:661` (UC-45) | ✓ Integration |
| P3-2 | KK3 | `OrderDetailPageTests.TheAmountSection_NamesTheTotal_OrderTotalWhileNoPaymentIsRecorded_AndPaidTotalAfterThePayment_T610_P32_KK3` | "Sipariş toplamı" bulunamadı | `OrderDetail.cshtml.cs:219-222`, `OrderDetail.cshtml` | ✓ Integration |
| P3-3 panel | KK4 | `OrderDetailPageTests.ThePanel_AfterThePromiseIsGone_WithNothingToTellOfTheDelivery_DrawsNoEmptyDeliveryHeading_T610_P33_KK4` | boş "Teslimat" başlığı çizildi | `OrderDetail.cshtml.cs:210`, `OrderDetail.cshtml:232` | ✓ Integration |
| P3-3 müşteri | KK4 | `OrderOperationScreenTests.TheOrderPage_AfterTheTerminationTookThePromise_DrawsNoEmptyDeliveryHeading_ButBeforeItDoes_T610_P33_KK4` | boş başlık çizildi (fesihten sonra); fesihten önce başlık var | `OrderPageModels.cs:136`, `_OrderPage.cshtml:187` | ✓ Integration |
| P3-4 | KK5 | `OrderDetailPageTests.TheItem_AwaitingReturnedGoods_SaysItOnce_WithTheUnits_T610_P34_KK5` | beklenen 1 satır, gelen 2 | `PanelMarks.cs`, `_PanelMarks.cshtml` | ✓ Integration |
| P3-5 | KK6 | `SecondDemoFormsT609Tests.TheCartsOwnSentences_SpeakInTheSizVoice_T610_P35`; `CartPageModelTests` | "Sepetin boş." (sen kalıbı) | `CartTexts.cs`, `CartRules.cs` | ✓ Unit |
| P3-6 | KK7 | `AccountEmailTemplateTests.ThePasswordResetAfterARevert_DoesNotSayThePasswordStays_NorThatAResetWasAsked_AndThePlainResetStillDoes_T610_P36` | "şifreniz değişmez" vardı | `AccountEmailTemplates.cs` | ✓ Unit |
| P3-7 | KK8 | `EmailRevertLandingsTests.TheResult_TellsTheGoogleRemoval_OnlyWhenOneWasRemoved_T610_P37`; `EmailRevertPageTests.TheButton_OnAnAccountWithoutGoogle_TellsNoGoogleRemoval_T610_P37_KK8` | Google'sız hesapta Google cümlesi vardı | `EmailRevertTexts.cs`, `EmailRevert.cshtml.cs`, `EmailChanges.cs`, `EmailChangeRecords.cs`, `NoticeCode.cs` (+kilit dosyası), `NoticeKind.cs` | ✓ Unit, Integration |
| P3-8 | KK9 | `AuditValueTextsTests.TheTelephones_AndTheIban_ReadGroupedAsTheScreensWriteThem_T610_P38` | ham telefon "2125550000", IBAN boşluksuz | `AuditTexts.cs` (`PhoneNames`, `IbanNames`) | ✓ Unit |
| Tarayıcı (a) | KK10 | E2E-15 (`EndToEndFlowTests.T610A.cs`; ana akışta `UnsavedPictureOnEveryMoveAsync`, satır 162) | eski kodla chromium betikli: "varyant yayınından sonra görsel kaydı 0; görsel kaydı 0; vitrinde görsel 0" | Y2-kalan düzeltmesi | ✓ chromium betikli ve betiksiz (son hâl) |
| Tarayıcı (b) | KK11 | E2E-18 (aynı dosya) | eski kodla: "not False; görsel kaydı 0; vitrinde görsel 0; mesaj []" | aynı | ✓ chromium betikli ve betiksiz (son hâl) |
| K-1657 | KK12 | — (karar kaydı) | — | `PRODUCT_DISCOVERY_STATUS.md:1724`; gözlemlere (§4) kod/test dokunmadı | ✓ kayıtlı, kapsam dışı |

`09 §25` ilgili satırlar: PR gövdesinde.

## Test Sonuçları

- **Unit TAM (Release, kapanış turu, birleşik son hâl, belge değişiklikleri sonrası):** 8475 / 8475 ✓ (Consistency dahil). Build `-warnaserror`: 0 uyarı, 0 hata.
- **`dotnet format Shopfolio.slnx --no-restore --verify-no-changes --include <dalın değiştirdiği 42 .cs>`:** temiz.
- **Integration (kapanış turu, birleşik son hâl; TAM: CI):** `OneTimeValueTests`, `ProductFormPageTests`, `ContentPanelPageTests`, `PageFormPatternTests`, `EmailRevertPageTests`, `CartPageTests` 173/173; `OrderDetailPageTests`, `AfterSalesScreenTests`, `OrderOperationScreenTests`, `FrameLayoutTests` 175/175.
- **Tarayıcı (chromium, birleşik son hâl):** ana akış `TheFlow_FromAnEmptyInstallation` betikli ✓ (5 dk 28 sn) ve betiksiz ✓ (4 dk 54 sn). firefox/webkit CI E2E'de; bu rapor "üç motor ✓" demez.
- Kırmızı yöntem: düzeltme geçici geri çevrildi, test koşuldu, geri alındı; hiçbiri commit'e girmedi.

## Altyapı Değişiklikleri

Yok (göç, CI iskeleti, imaj değişmedi).

## Known Limitations / Follow-up

- D-1947…D-1952: açılmadı (`grep -rn "D-194[7-9]\|D-195[0-2]" Docs` bu rapordan başka yerde bulmaz; `DEFERRED_BACKLOG.d/T610.md` yok).
- **K-1658** (T610 A; ⚠ öneriyle) ve **K-1659** (T610 B; sahip yerine öneriyle) `PRODUCT_DISCOVERY_STATUS.md` satır 1725–1726'da kayıtlı. **K-1656, K-1657** önceden kayıtlı.
- Integration TAM ve üç motorlu E2E: CI.

## ⚠ Kararlar ve açık noktalar

1. **Varyant kimliği adreste (A).** Kaydetme ucunun adresi `&Input.VariantId=<id>` taşır; bir düğme tek ad-değer gönderdiğinden (`Input.PublishStatus`) gövdeye alternatif (birleşik değer ya da yeni uç) daha karmaşıktı.
2. **Ortak partial elendi (A).** Görünüm taramaları (`PageSourceScan`, Navigation) formun işleyicisini yazılı ister; düğmeler satır içi yazıldı, `VariantId` modelde.
3. **Hakkımızda senaryosu (b) (A).** Akış, yayındaki kaydı önce "Taslağa al" ile taslağa alır (demonun durumunu kurmak için), sonunda yine yayında.
4. **Tarayıcı kapsamı.** A son sürümde tarayıcı koşmadı, B birleşimden sonra TAM koşmadı; bu kapanış turu birleşik son hâlde ana akışı iki yolda koştu (yeşil).
5. **K-1659 sahip yerine öneriyle** alındı: `Saved` satırına altı uç, "Sipariş toplamı"/"Ödenen toplam" adı, sepet "siz", Google cümlesinin koşullu sonuç kodu.
6. **Sürüm notları** `02` v0.122, `03` v0.52, `04` v0.67, `06` v0.52, `07` v0.56, `08` v0.28; `04` başlık satırı v0.65'te kalmıştı (eski sapma), v0.67'ye hizalandı.

## Düzeltme 1 — CI Integration 500 (run 47283585137)

**Neden (kanıtlı): test kurulumu.** Test fabrikası dosya deposunun dizinlerini değiştirmiyordu; görsel yükleyen test üretim varsayılanına (`/var/lib/shopfolio/images`) yazıyordu. CI kullanıcısı bu dizini açamaz, yükleme 500 + form döner. Windows'ta aynı yol `C:\var\lib\shopfolio\images` olarak açıldığı için test yerelde geçiyordu. Ürün kodu değişmedi: imaj bu dizini hazırlar (`FileStorePathsConsistencyTests`).

| Adım | Sonuç |
|---|---|
| Kanıt | Aynı kod Linux'ta (SDK 10.0.400 konteyneri, Release, uid 1001, PostgreSQL 18) aynı satırda kırmızı: beklenen OK, gelen InternalServerError. Uygulama log'u: `UnexpectedOperationError`, `System.UnauthorizedAccessException`, yığın `Directory.CreateDirectory` |
| Düzeltme | `ShopfolioWebApplicationFactory.FilesDirectory`: her fabrikaya kendi geçici dizini (log ve dışa aktarma dizinleri gibi, silinmesi de onlarla aynı) |
| Kırmızı test | `ShopfolioWebApplicationFactoryTests.FileStore_OfATestHost_IsItsOwnTemporaryDirectory_NeverTheProductionOne`: dizin "/var/lib/shopfolio/images" idi |
| Yeşil | Yeni test ve düşen test aynı Linux ortamında geçti |
| Aynı kalıp | `WebApplicationFactory<Program>` türevi tek sınıftır; düzeltme bütün testleri kapsar. Kendi dizinini veren testler (`ProductFormPageTests`, `FileEndpointsHost`, `BrowserHost`) değişmedi |

Son hâl: Integration 10 sınıf 268/268 (`ContentPanelPageTests` TAM dahil; TAM: CI), Unit TAM 8475/8475, format temiz. CI'ın kendi istisna kaydı log'da yoktu; kanıt yukarıdaki yeniden üretimdir.

**Öz denetim:** KK1–KK12 karşılanıyor; `src` ve var olan testlerin beklentileri değişmedi (fark yalnız iki test dosyası ve kayıt). Tarayıcı senaryoları (KK10, KK11) bu turda yeniden koşulmadı; `BrowserHost` kendi dizinini kullanır.

## Doğrulama — tur 1 (2026-12-04)

- **Durum:** ✗ FAIL — 2 bulgu (ikisi S1; biri ORTA, biri DÜŞÜK), düzeltme gerekli. Doğrulanan uç `8360a389` (main `e3a966ed` dalda, birleştirme gerekmedi); ayrıntı: doğrulama raporu (yardımcının `dogrulama-raporu-r1.md`).
- **Bulgu 1 (Y2-kalan; KK1; K-1654, K-1658; ORTA):** ürün formunda görsel yüklenip fiyata "yuz seksen" yazılarak "Kaydet"e basılınca cevap 422 "Fiyat geçerli bir tutar olmalıdır…"; görsel formda durur, ama `#product-unsaved` notu yoktur ve yayın düğmeleri kendi formlarında çizilir. Varyant satırının "Yayına al"ına basılınca "Kaydedildi" görünür, varyant yayına girer, görsel kaybolur (`product_images` 3 → 3). Chromium betiksiz yolda görüldü, HTTP ile yeniden üretildi. Neden: `ProductForm.LoadSentFormAsync` (bağlama/doğrulama süzgecinin 422'si ve sahtecilik 400'ü) `HasUnsavedEntries`'i kurmaz; `ContentForm.LoadSentFormAsync` kurar.
- **Bulgu 2 (K-1658; DÜŞÜK):** `HasUnsavedEntries` reddedilen kayıtta (ürün, içerik), gönderilen formun yeniden çiziminde ve içerik ürün aramasında kapatılınca hiçbir test kırılmadı; yalnız yükleme yolu korunuyor.
- **Kabul kriterleri:** KK1 ✗ (yükleme yolu ✓, reddedilen kayıt yolu ✗); KK2–KK12 ✓.
- **Testler:** Unit 7774/7774 + Consistency 701/701; build `-warnaserror` ve format temiz; Integration (TAM: CI) 467/467; `EndToEndFlowTests` chromium betikli 4/4, betiksiz 4/4; dal CI run `47382812735` zorunlu işler ve CI Gate yeşil, "8. E2E (advisory)" son bakışta sürüyordu.
- **K-notları:** D-1947 (ORTA), D-1948, D-1949.

## Düzeltme 2 — doğrulama tur 1 bulguları (2026-12-04)

**Bulgu 1.** İki formun gösterdiği girdinin artık iki kaynağı var: kayıt (`_recorded`) ve gönderilen girdi (`_sent`). `Form` ve `HasUnsavedEntries` ikisi de buradan hesaplanır; formu gönderilen girdiyle çizip "kaydedilmemiş" saymayan bir yol yazılamaz. Kural iki formda aynıdır.

**Bulgu 2.** Her kol ayrı bozuldu: form gönderilen girdiyle çizilmeye devam etti, yalnız "kaydedilmemiş" sayılmadı. Her seferinde yalnız o kolun testi kırmızı oldu; bozmadan 14/14 yeşil.

Testler: A = `AFormDrawnAgainWithTheSentEntries_SaysTheyAreUnsaved_AndTheCorrectedMoveKeepsTheImage_K1658` (iki sınıfta da, parantezde kolu), B = `AMovePressedWhileAnInvalidValueStands_…_K1658`, C = `AnInvalidDate_KeepsTheTypedText_…_K1658`, D = `AfterAVersionConflict_…_K1654`.

| Yeniden çizim yolu | Ürün formu | Kurumsal içerik | Kaydedilmemiş mi | Kol bozulunca kırmızı |
|---|---|---|---|---|
| Doğrulama süzgecinin 422'si | geçersiz fiyat | geçersiz tarih (duyuru) | evet | ürün A(filter), B; içerik C |
| Sahtecilik denetiminin 400'ü | süzgeçle aynı satır | süzgeçle aynı satır | evet | A(forgery) |
| Sayfanın kendi 422'si | iki ana kategori | — | evet | A(page) |
| Modülün 422'si | ayrılmış adedin altına inen stok | uzun ad; yayındaki kaydın boşalan adı | evet | ürün A(module); içerik A(module), A(gate) |
| Görsel yükleme, kabul ve ret | 200, 422 | 200, 422 | evet | A(upload) |
| Ürün araması | — | 200 | evet | A(search) |
| Varyant ve seçenek satırı ekleme | tarayıcıda yapılır, sunucuya ara gönderim yok | — | — | — |
| Sürüm ya da gösterilen stok çakışması (409) | yazılanlar durur | yazılanlar durur | hayır | D |
| Beklenmeyen hata (500) | yüklemede form gönderilen girdiyle çizilir; kayıtta D-1947 (kapsam dışı) | aynı | yüklemede evet | test edilmedi |
| Reddedilen yayın geçişi, silme onayı | kayıtlı hâl çizilir | kayıtlı hâl çizilir | hayır | — |

Geçersiz değer dururken yayın düğmesine basmak (B, C): 422, durum değişmez, görsel ve yazılan metin formda kalır.

⚠ **409 "kaydedilmemiş" sayılmaz.** Form yazılanları gösterir, ama K-1654 çakışmayı kural dışı bırakır ve `07` §2.4.5'e göre tek gönderim düğmesi "Yine de kaydet"tir; yayın düğmesi kaydetseydi öteki yöneticinin değişikliğini sormadan ezerdi. Sonuç: çakışma ekranında "Yine de kaydet"e basmadan yayın düğmesine basan yönetici, formdaki kaydedilmemiş görseli kaybeder.

**Öz denetim — "bozunca yeşil kalan test" taraması (KK1–KK12):**

| KK | Sonuç |
|---|---|
| KK1 | Yukarıdaki tablo. Ayrıca `TheSaveFormsVariantMove_ForAVariantOfAnotherProduct_…` sahiplik denetimi bozulunca yeşil kalıyordu (404'ü sürüm farkı veriyordu); test verisi düzeltildi, artık kırmızı |
| KK4 | Müşteri sayfasında kargodaki siparişin "Teslimat" bölümünü silen bozma yeşil kalıyordu; `TheOrderPage_OfAShippedOrder_KeepsTheDeliverySectionWithTheTrackingNumber_T610_P33_KK4` eklendi, bozunca kırmızı. Panel tarafında aynı bozmayı `CorrectCarrier_OnAShippedOrder_…_KK3` yakalıyor |
| KK2, KK3, KK5–KK9 | Yeniden bozulmadı; testler diff ile okunarak karşılaştırıldı, boşluk görülmedi. Doğrulama tur 1 bu düzeltmeleri geri çevirmişti: Integration 13/14, Unit 3/4 kırmızı. Yeşil kalan iki testten Integration'daki KK1 satırındaki sahiplik testi olabilir (rapor ad vermiyor); Unit'teki belirlenmedi |
| KK10, KK11 | Ana akış tarayıcı testi (`TheFlow_FromAnEmptyInstallation`, adım `UnsavedPictureOnEveryMoveAsync`, `EndToEndFlowTests.cs:162`) bu turun son hâlinde chromium'da iki yolda ayrı çağrılarla koşuldu, ikisi de yeşil (aşağıda). Bu turda yeniden bozulmadı |
| KK12 | Kapsam dışı gözlemlere dokunulmadı |

**Son hâl:** Unit TAM 8475/8475 · Integration (TAM: CI) `ProductFormPageTests`, `ContentPanelPageTests`, `PageFormPatternTests`, `OrderOperationScreenTests`, `OrderDetailPageTests` tek çağrıda: 273/273 yeşil · ana akış E2E (`TheFlow_FromAnEmptyInstallation`, chromium, ayrı çağrılar): betikli 1/1, betiksiz 1/1 yeşil · build `-warnaserror` ve format temiz. Ürün kodu bu koşular sırasında değişmedi (head 7fa40571 üstüne yalnız rapor ve STATUS). Firefox ve webkit CI E2E'de.

## Doğrulama — tur 2 (2026-12-04)

- **Durum:** ✗ FAIL — 1 bulgu (S2, ORTA), düzeltme gerekli. Doğrulanan uç `912cf491` (main `e3a966ed` dalda, birleştirme gerekmedi); ayrıntı: doğrulama raporu (yardımcının `dogrulama-raporu-r2.md`).
- **Bulgu 1 (KK1; K-1658; `07 §5.2` "düz kayıtta boştur"; ORTA):** kurumsal içerik formu kaydedilmemiş girdi gösterirken tek satırlık bir alanda Enter'a basmak kaydı değil yayın geçişini gönderir. Yayındaki duyuruda bağlantıya "ornek.com/kampanya" yazıp Enter → 422; bağlantıyı düzeltip Enter → "Kaydedildi", duyuru taslakta. Taslak duyuruda aynı adımlar duyuruyu yayına alır. Hizmette ürün aramasından sonra arama kutusunda Enter hizmeti taslağa alır. Chromium, iki yol. Kaydetmenin reddi "kaydedilmemiş" sayılmayınca (T610 öncesinin davranışı) aynı adımlar yalnız kaydeder. Neden: `_ContentFormBody.cshtml`'de yan sütun formdan önce çizilir; `form="content-save"` taşıyan yayın düğmesi formun ilk gönderme düğmesi olur. Ürün formunda yan sütun formdan sonradır, sorun yok.
- **Tur 1 bulguları:** ikisi de kapandı (ekranda ve bozma denemeleriyle).
- **Kabul kriterleri:** KK1 ✗; KK2–KK12 ✓.
- **Testler:** Unit 7774/7774 + Consistency 701/701; build `-warnaserror` ve format temiz; Integration (TAM: CI) 420/420; `EndToEndFlowTests` chromium betikli 4/4, betiksiz 4/4; dal CI run `47414292060` zorunlu işler ve CI Gate yeşil, "8. E2E (advisory)" son bakışta sürüyordu.
- **K-notu:** D-1950.

---

## Düzeltme 3 — doğrulama tur 2 Bulgu 1 ve D-1950 (2026-12-05)

**Kural (K-1660).** Enter formun "Kaydet"idir (409 ekranında "Yine de kaydet"); yayın durumu yalnız yayın düğmesine basınca değişir. Ürün arama kutusunda Enter "Ara"dır.

**Neden.** Tarayıcı Enter'da formun sayfadaki ilk gönderme düğmesini kullanır; bu, içerikte yan sütunun yayın düğmesi, iki formda da galerisi olan kayıtta "Galeriye yükle"ydi.

**Çözüm.** İki form da bütün düğmelerinden önce aynı varsayılan düğmeyi çizer (`DefaultSave`). Düğme görünmez ama `display:none` değildir; Tab durağı değildir, ekran okuyucu okumaz. Yalnız DOM sırası yetmedi: yan sütunu taşımak yerleşimi değiştirir ve "Galeriye yükle"yi çözmez.

**Arama kutusu.** Betikli yolda tuşa basılan alan belirler (`common.js`, `enter-search`). Betiksiz yolda sunucu belirler: varsayılan düğme sayfanın çizdiği sözcüğü gönderir (`DrawnSearch`); kutudaki sözcük farklıysa Enter aramadır.

### Bulgu → test → kırmızı → yeşil

Kırmızı sütunu, ürün kodu değişmeden önceki koşudur (chromium, iki yol).

| Bulgu | Test | Kırmızı | Yeşil |
|---|---|---|---|
| Bulgu 1: içerikte Enter (açık kayıt, reddedilen kayıt, arama, görsel yükleme sonrası; yayında ve taslak) | `EnterKeyTests.OnTheContentForm_EnterSaves_AndTheStatusStays_K1660` | iki yolda da kırmızı | üç motor, iki yol |
| D-1950: ürün formunda Enter (açık, reddedilen kayıt, görsel yükleme sonrası; yayında ve taslak) | `EnterKeyTests.OnTheProductForm_EnterSaves_AndTheStatusesStay_K1660` | iki yolda da kırmızı | üç motor, iki yol |
| D-1950: arama kutusunda Enter | `EnterKeyTests.InTheProductSearch_EnterSearches_AndWritesNothing_K1660`; `ContentPanelPageTests.EnterAfterAnotherWordWasTyped_IsTheSearch_K1660` | tarayıcı testi iki yolda da kırmızı | üç motor, iki yol; Integration |
| İlk gönderme düğmesi kaydetmedir: 7 içerik tipi ve ürün × yeni, reddedilen yeni, kayıtlı, kaydedilmemiş, 409 | `ContentPanelPageTests` ve `ProductFormPageTests` `EnterIsTheSave_InEveryStateOfTheForm_K1660` | koşuldu, kırmızı | Integration |
| Düğme odaklanmaz, okunmaz, yer tutmaz (360, 768, 1280) | `EnterKeyTests.TheDefaultButton_IsNeitherFocusedNorReadNorSeen_K1660` | düğme yoktu | üç motor, iki yol |

İlk koşuda 22 testin 20'si kırmızıydı. Sonra test verisi düzeltildi: içerikte reddedilen kayıt uzun ad yerine boş adla, ürün yayın kapısını geçen kayıtla kuruldu; arama testinden ürün tohumu çıktı. Beklenen davranış değişmedi.

### KK1 — formu göndermenin bütün yolları (öz denetim)

| Yol | Sonuç | Kanıt |
|---|---|---|
| "Kaydet"e basmak | kaydeder, durum değişmez; arama kutusunda sözcük dursa da | `APressedButton_SavesWithAWordInTheSearchField_K1660`, ana akış |
| Yayın düğmesine basmak | önce kaydeder, sonra geçiş | `…T610Refusals.cs`, E2E-15, E2E-18 |
| Metin alanında Enter | kaydeder, durum değişmez | `EnterKeyTests` (ad, fiyat) |
| Sayı, tarih, onay kutusu gibi öteki alanlarda Enter | tarayıcı formu gönderiyorsa aynı ilk düğmeyi kullanır | `EnterIsTheSave_…` (düğme düzeyinde); bu alanlarda tuşa ayrıca basılmadı |
| Uzun metin alanında Enter | yeni satır; gönderim yok | HTML davranışı, denenmedi |
| Arama kutusunda Enter, betikli | her zaman arar | `InTheProductSearch_…` (aynı sözcük ikinci kez dahil) |
| Arama kutusunda Enter, betiksiz | sözcük değiştiyse arar; değişmediyse kaydeder, durum değişmez | `EnterAfterAnotherWordWasTyped_…` |
| 409 ekranında Enter | "Yine de kaydet" ile aynı istek | `EnterIsTheSave_…` |

### Komşu tarama — `form` niteliği ve birden çok gönderme düğmesi

| Yer | Enter neyi gönderir | Durum |
|---|---|---|
| `_ContentFormBody` yayın düğmesi (`form="content-save"`) | varsayılan düğme: kaydet | düzeltildi |
| `_ProductFormBody` yan sütun ve varyant satırı düğmeleri (`form="product-save"`) | varsayılan düğme: kaydet | düzeltildi |
| `Brand.cshtml` (Marka) | "Logoyu yükle" | T610'dan önce de böyle; D-1951 |
| `Checkout.cshtml` (ödeme adımı) | ziyaretçide ilk düğme "Giriş yap" (`Leave`) | koddan okundu, denenmedi; para sayfası, dokunulmadı; D-1951 |
| `_LegalTextSection`, `_OrderDetailItemSteps` | formun asıl işlemi ilk düğmedir | sorun yok |

`form="…"` ile başka forma bağlanan düğme yalnız ilk iki satırdadır.

### Son hâl

- Unit TAM 8475/8475 (Consistency dahil); build `-warnaserror` 0 uyarı; format temiz.
- Integration (TAM: CI): `ProductFormPage`, `ContentPanelPage`, `PageFormPattern`, `FormSecurity*`, `ForgeryRefusal*`, `FrameLayout`, `ConcurrentEdit`, `EnterKey` süzgeci 157/157.
- Erişilebilirlik ve yerleşim (chromium): `AccessibilityScan`, `AccessibilityCriteria`, `NarrowClass`, `ValidationState` 133/133.
- Ana akış, chromium, ayrı çağrılar: betikli ✓, betiksiz ✓. `EnterKeyTests` yerelde chromium, firefox ve webkit'te ✓.
- Migration değişmedi; yerel koşularda migration paketi bir önceki derlemenin paketinden kopyalandı.

**⚠ Sahip yerine karar (K-1660).** Betiksiz yolda sayfa Enter'a hangi alanda basıldığını bilemez. Aranmamış bir sözcük dururken başka alanda Enter'a basılırsa önce arama yapılır; girilenler formda kalır, "kaydedilmemiş" notu görünür.

## Doğrulama — tur 3 (2026-12-05)

- **Durum:** ✓ PASS — tam kapsam baştan; 0 bulgu, 1 K-notu. Doğrulanan uç `19f7d551` (main `e3a966ed` dalda, birleştirme gerekmedi); ayrıntı: doğrulama raporu (yardımcının `dogrulama-raporu-r3.md`).
- **Tur 2 Bulgu 1 kapandı:** duyuruda geçersiz bağlantı → Enter → 422, düzelt → Enter → "Kaydedildi"; yayındaki duyuru yayında, taslak duyuru taslakta kaldı (chromium, betikli ve betiksiz). D-1950 kapandı.

| KK | Sonuç | Doğrulayıcının kanıtı |
|---|---|---|
| KK1 | ✓ | Ürün ve varyant düğmesi: yükleme, 422, sahtecilik 400'ü sonrası; içerik: bunlar ve arama sonrası. Her birinde not görünür, görsel kayda bağlanır, geçiş olur (chromium, iki yol). 409 kural dışıdır (K-1654) |
| KK2 | ✓ | "Kaydedildi" altı işlemde de ekranda (18, 34, 38, 40, 42, 46) |
| KK3 | ✓ | Ödeme beklerken "Sipariş toplamı", ödendi işaretlenince "Ödenen toplam" |
| KK4 | ✓ | Akışın 892 sayfa kaydında yalnız başlığı olan bölüm yok; iptal edilen siparişte panelde ve müşteride "Teslimat" yok |
| KK5 | ✓ | Yalnız "İade malı bekleniyor: 1 adet" |
| KK6 | ✓ | "Sepetiniz boş." |
| KK7 | ✓ | E-posta metninin birim testi; bozunca kırmızı. Posta kutusunda ayrıca okunmadı |
| KK8 | ✓ | Google'sız hesapta cümle yok, Google'lı hesapta var (ikisi de ekranda) |
| KK9 | ✓ | "0212 555 00 00", "TR33 0006 1005 1978 6457 8413 26" |
| KK10, KK11 | ✓ | E2E-15 ve E2E-18, ana akışın içinde; yerelde ve CI'da chromium iki yol |
| KK12 | ✓ | Kapsam dışı gözlemlere dokunulmadı |

- **Kırmızı denemeler:** 35 bozmanın hepsinde ilgili test kırmızı; yeşil kalan test yok. Varyant satırı ve içerik düğmesi bozulunca ana akıştaki E2E-15 ve E2E-18 de kırmızı.
- **Testler:** Unit 7774/7774 + Consistency 701/701; build `-warnaserror` ve format temiz; Integration (TAM: CI) 473/473; `EndToEndFlowTests` chromium betikli 4/4, betiksiz 4/4; `EnterKeyTests` üç motor, iki yol 24/24. CI run `47431152378`: zorunlu işler ve CI Gate yeşil; "8. E2E (advisory)" sürüyor, sonucu okunmadı.
- **Yapım raporuyla uyum:** uyuşmazlık yok; öz denetim tablosu var ve kanıtlı.
- **K-notu:** D-1952.
