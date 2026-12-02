# T606 — Panel ve formlar: görünen etiketli mesajlar, seçenekli ürün, yasal metin yer tutucusu, panel küçükleri

**Faz:** F6 | **Durum:** ✗ FAIL (doğrulama tur 1) | **Tarih:** 2026-12-02

> Taslağı yapım chat'i doldurur; doğrulama chat'i finalize eder.

---

## Yapılan İşler

- **P1-1** `FieldLabelCatalog` (tek kural evi, `Infrastructure/Validation`): doğrulama mesajları alanın görünen etiketini yazar; bütün formlara ortak eşleme; Integration'da ham ad taraması (`RawFieldNameScan`, `[A-Z][a-z]+[A-Z]\w*`) hata özetinde boş; ödeme ekranının onay kutusu mesajları (AcceptDistanceSales, AcceptPreInformation) kapsamda. Mimari test `FieldLabelRuleTests`.
- **P1-1, P2-17** işlem izi değerleri okunur (`AuditTexts`, `AuditValueTextsTests`); yönetici e-posta isteği tek satır (`RequestedEmail` değeri; eski → yeni değişikliği doğrulama satırı taşır).
- **P1-3** `PendingOptionValueKey`: yazılmamış seçenek değeri forumdaki yeriyle adlanır, iki renkli ürün tek kayıtla açılır; tip alanları `data-js="type-only"` ile gönderimsiz değişir (`product-form.js`); küçük resim `<img class="product-form__thumb">`; görsel yükleme sonrası boş seçenek satırı büyümez (`OmitBlankOptions`); yayın eksiği "varyant" der.
- **P1-4** `HostingLocationSection`: konum, aydınlatma metninin kendi bölümüne yazılır; `[...]` yer tutucu varsa yayın 422 `UnfilledPlaceholder`.
- **P2-1, P2-2, P2-5, P2-15** IBAN hatasında "Havale/EFT açık" kutusu korunur; IBAN e-posta konusu ve gövdesi aynı fiili söyler; kupon etiketi ve satış durumu cümlesi çelişmez.
- **P2-6** takip numarası alan kuralı (`04` 7.3.2.20; `InvalidTrackingNumberAttribute`, tek kural evi `FieldRules`; ≤ 64, harf/rakam/boşluk/-//, en az bir rakam); `InvalidTrackingNumber` 422, müşteriye bağlantı gitmez.
- **P2-16** yönetici kaldırma 303 + `notice=AdminRemoved`; davet kabulünde F-6 bütün yöneticilere ve yeni hesaba. **P2-18** iletişim talebinde "E-posta ile cevapla" (mailto).
- **P2-20** `deploy/images/app/Dockerfile`'a `libgssapi-krb5-2`. Tam imaj yerelde derlenmedi: gerekçe — imaj derlemesi (paket indirme dahil) yapım işçisinin 45 dakikalık süre bütçesine sığmıyor ve yerel Docker ortak makinede paylaşılıyor; kanıt CI "7. Paketleme" işinin imaj derlemesi ve `create-admin` adımıdır (CI'ı yapım işçisi okumaz; doğrulayıcı okur).
- Belgeler: `02` §9.3.4 + F-6 tablo satırı, `04` 7.3.2.20, `07` §6.2.2 / §6.3.1 / 9.21.3, `08` §2.2.7; karar K-1648 (`PRODUCT_DISCOVERY_STATUS.md`).

## Etkilenen Modüller / Dosyaları

Administration, Catalog, Notifications, Ordering, Settings; `Infrastructure/Validation`, `Errors`, `Notices`; panel sayfaları (`ProductForm`, `OrderDetail`, `RequestDetail`, `AdminAccounts`, `Coupons`, `PaymentMethods`, `FirmIdentity`, `AuditTrail`); `product-form.js`, `admin.css`; Dockerfile.

## Kabul Kriterleri Kontrolü

| # | Kriter | Sonuç | Kanıt |
|---|---|---|---|
| 1 | P1-1 görünen etiket, ham ad yok | ✓ | `FieldLabelRuleTests`; `ProductFormPageTests.T606.cs` `…WithTheVisibleName_AndTheSummaryHoldsNoRawFieldName_T606_P11` |
| 2 | P1-1, P2-17 iz okunur, tek kayıt | ✓ | `AuditValueTextsTests`; `AdminEmailChanges.cs` iz satırı |
| 3 | P1-3 iki renkli ürün tek kayıt | ✓ | `…WithTwoColoursTypedOnTheSameForm_WritesOneProduct…_T606_P13` |
| 4 | P1-3 tip, küçük resim, boş satır, terim | ✓ | `TheProductFormHtml_DrawsTheStockAndFileFields…`, `UploadImage_OnTheNewForm_DrawsTheThumbnail…`, `TheGatesVariantCondition_SaysVariant…` |
| 5 | P1-4 konum + yer tutucu kapısı | ✓ | `LegalTextPageTests.T606.cs` (3 test) |
| 6 | P2-1, P2-2, P2-5 | ✓ | `PaymentAndShippingPagesTests`, `CouponsPageTests.T606.cs`, `CompanyNoticeTemplateTests` |
| 7 | P2-6, P2-15 | ✓ | `OrderDetailPageTests.T606.cs` (abc, ---, TR#1001 → 422, `DispatchRecords` 0); `T606FormRuleTests` |
| 8 | P2-16, P2-18 | ✓ | `AdminAccountsPageTests.T606.cs`, `RequestsPageTests.T606.cs` |
| 9 | P2-20 imaj | ~ | Dockerfile satırı var; imaj çıktısı CI "7. Paketleme"de (yerelde derlenmedi) |

### Öz denetim KK1–KK9 (baştan)

| Madde | Sonuç | Kanıt |
|---|---|---|
| KK1 ham ad taraması temiz (P1-1) | ✓ | `RawFieldNameScan.In(html)` boş; `FieldLabelRuleTests` bütün formlar |
| KK2 iz okunur, tek kayıt (P1-1, P2-17) | ✓ | `AuditValueTextsTests`; `AdminEmailChanges.cs:145` |
| KK3 iki renkli ürün tek kayıtta (P1-3) | ✓ | `ProductFormPageTests.T606.cs` ilk test |
| KK4 tip, küçük resim, boş satır, terim (P1-3) | ✓ | yukarıdaki üç test; boş satır: `Values[3]` / `Values[2]` yokluğu, değişinimle kırmızı (aşağıdaki tablo) |
| KK5 konum, yer tutucu kapısı (P1-4) | ✓ | `LegalTextPageTests.T606.cs`; `LegalTextTests` (konum bölümü eklendi, beklenen metin güncellendi) |
| KK6 IBAN kutusu, e-posta konusu, kupon (P2-1, 2, 5) | ✓ | ilgili sınıflar (aşağıda) |
| KK7 takip numarası, satış durumu (P2-6, P2-15) | ✓ | `OrderDetailPageTests.T606.cs`, `…Gate.cs` K799 testi ("long" kolu artık `InvalidTrackingNumber`) |
| KK8 kaldırma mesajı, davet bildirimi, cevap bağlantısı (P2-16, P2-18) | ✓ | `AdminAccountsPageTests.T606.cs`, `RequestsPageTests.T606.cs` |
| KK9 imaj çıktısında hata yok (P2-20) | ~ | paket öncesi 0, sonrası `libgssapi_krb5.so.2` (aşağıdaki tablo); tam imaj ve `create-admin` çıktısı CI "7. Paketleme" |

**Bulgu başına kırmızı kanıtı (değişinim):** her düzeltme src'de geçici bozuldu (Unit ve Integration ayrı birer derleme), ilgili testler koşuldu, `git checkout -- src` ile geri getirildi, yeniden koşuldu. Unit bozma: 13 kırık / 99 test; Integration bozma (ikinci koşu, testler güçlendirildikten sonra): 17 kırık / 22 test. Geri getirdikten sonra: Unit 99/99, Integration 22/22 yeşil.

| Bulgu | Geçici bozma (src) | Kırmızı olan test | Yeşil |
|---|---|---|---|
| P1-1 | `FieldLabelCatalog`'dan `AcceptPreInformation` çıkarıldı (Unit); `FieldTargets` katalog aramasını bıraktı (Integration); `AuditTexts.ValueNameOf` ham adı döndürdü | `FieldLabelRuleTests.Application_EveryInputAndQueryField_HasAVisibleName`, `AuditValueTextsTests.ARowWithKeysAndCodes_…`; `ProductFormPageTests…_T606_P11`, `CheckoutPageTests…T509_KK8` | ✓ |
| P2-17 | `AdminEmailChanges` iz satırı eski → yeni değişikliğe döndürüldü; `RequestedEmail` adı kaldırıldı | `MyAccountPageTests…T523_KK7`, `AuditValueTextsTests.TheRequestedAddress_IsAValueOfItsOwn_…` | ✓ |
| P1-3 (iki renk, tek kayıt) | `ProductSaves` bekleyen değer anahtarını gerçek anahtara çevirmedi (`Created(key) => key`) | `ProductFormPageTests.SaveNewProduct_WithTwoColoursTypedOnTheSameForm_…_T606_P13` | ✓ |
| P1-3 (anahtar yeniden numaralama) | `OmitBlankOptions` anahtarları yeniden numaralamadı | `T606FormRuleTests.OmittingBlankOptionRows_RenumbersThePendingKeysOfTheVariants` | ✓ |
| P1-3 (boş satır) | `OmitBlankOptions` çağrıları (kayıt ve görsel yükleme yolu) kaldırıldı | `SaveNewProduct_Refused_…NoBlankOptionRowGrows_T606_P13`, `UploadImage_OnTheNewForm_…LeavesNoBlankOptionRow_T606_P13`. İlk bozma koşusunda ikisi YEŞİL kaldı: `Options[2]` assert'i `OptionDimensionMax = 2` yüzünden ayırt etmiyordu; testler değer satırı (`Values[3]` / `Values[2]` yokluğu) ile güçlendirildi, ikinci koşuda kırmızı |
| P1-4 | `UnfilledPlaceholders` hep false; konum yazımı kapalı; Integration'da kapı ve görüntüleme adımı kapalı | `T606FormRuleTests.HostingLocation_*`, `Placeholders_LeftInAText_AreFound` (3 vaka); `LegalTextPageTests…_T606_P14` (genel metin + 2 yayın vakası) | ✓ |
| P2-1 | `IsBankTransferEnabledShown` bağlayıcının okuduğu değeri kullanmadı | `PaymentAndShippingPagesTests.ThePaymentSave_RefusesTransferWithoutIban_…_KK3` | ✓ |
| P2-2 | konu satırı sabit "değiştirildi" | `CompanyNoticeTemplateTests.F5_SaysTheSameVerbInTheSubjectAsInTheBody_T606_P22` | ✓ |
| P2-5 | kupon etiketi "— sabit tutarlı kuponda zorunlu"a döndürüldü | `CouponsPageTests.TheCouponForm_MinimumBasketLabel_…_T606_P25` (ilk koşuda yeşil kaldı: yalnız başka bir eki arıyordu; `Asgari sepet tutarı —`, `Yüzde —`, `Tutar —` yokluğuyla güçlendirildi) | ✓ |
| P2-6 | `IsTrackingNumber` rakam şartı kalktı (Unit); sayfa ve modül denetimi kapandı (Integration) | `T606FormRuleTests.TrackingNumber_WithoutADigit…("abc", "abcdefghij")`; `OrderDetailPageTests.MarkShipped_WithATrackingNumberThatIsNotOne_…_T606_P26` (abc, ---, TR#1001) | ✓ |
| P2-15 | `ClosureConditionName` eski ada döndürüldü | `ClosureConditionTextTests.TheClosureCondition_NameIsNotTheNegationOfItsOwnSentence` | ✓ |
| P2-16 | kaldırma yönlendirmesi bildirimsiz; davet kabulünde F-6 kuyruğa yazılmadı | `AdminAccountsPageTests.Removing_AnotherAdministrator_…_T606_P216`, `AcceptingAnInvitation_QueuesTheF6Notice…_T606_P216` | ✓ |
| P2-18 | `RequestDetail.cshtml`'den cevap bağlantısı çıkarıldı | `RequestsPageTests.TheDetail_CarriesTheReplyLink_…_T606_P218` | ✓ |
| P2-20 | (imaj) | Öncesi: `shopfolio-app:demo` (mevcut taban) içinde `ldconfig -p \| grep -c gssapi_krb5` → 0. Sonrası: Dockerfile'ın komutu (`apt-get install --no-install-recommends -y libgssapi-krb5-2`) aynı imajda koşulunca `libgssapi_krb5.so.2 (libc6,x86-64) => /lib/x86_64-linux-gnu/libgssapi_krb5.so.2`. Tam imaj derlemesi ve `create-admin` çıktısı CI "7. Paketleme" işinde | ✓ (paket) |

Bu turun testi güçlendirmeleri: `ProductFormPageTests.T606.cs` (iki test), `CouponsPageTests.T606.cs`; ürün koduna dokunulmadı.

## ⚠ Yönetici kabulü

1. Betiksiz ilk açılışta seçim kutusu ilk reddedilen gönderimden sonra çıkar; `07 §8.2` temel akışı korunuyor (iki gönderimde de kayıt tamamlanır) — D-1887.
2. Takip numarası kuralı: ≤ 64, harf/rakam/boşluk/-//, en az bir rakam (K-1648).
3. `ChangeAdminEmail` iz satırı: `07` 9.21.3 K-1648 ile hizalandı (istek satırı istenen adresi değer yazar; eski → yeni değişikliği doğrulama satırı taşır).
4. Var olan testlerde beklenen değer değişen davranışa hizalandı (davranış değişikliğinin kendisi): `AdminAccountsPageTests` kaldırma yönlendirmesi `?notice=AdminRemoved`; `OrderDetailPageTests.Gate` "long" kolu `InvalidTrackingNumber`; `LegalTextTests` konum bölümü metnin sonunda; `CompanyNoticeTemplateTests` kayıt sayısı 8. `[...]` kapısıyla kırılan eski aydınlatma ya da çerez testi çıkmadı (`LegalTextPageTests` eski testleri değişmeden yeşil); kapı gevşetilmedi.

## Test Sonuçları

| Tür | Sonuç | Komut | Çıktı özeti |
|---|---|---|---|
| Unit TAM | ✓ (düzeltmeden sonra) | `dotnet test --project tests/Shopfolio.UnitTests --no-build` | 8367 test, ilk koşuda 2 kırık (`ChunkedUploadScriptTests` — `product-form.js` `document.querySelector` yokluğunda patlıyordu; `CompanyNoticeTemplateTests` kayıt sayısı 7→8); ikisi düzeltildi, iki sınıf yeniden koşuldu 74/74. Önceki 7 kırığın (ErrorCodeConsistency, Navigation, FormField*) hepsi bu koşuda yeşil |
| Integration (süzgeçli, A) | ✓ 225/225 | `ProductFormPageTests`, `LegalTextPageTests`, `LegalTextTests`, `OrderDetailPageTests`, `AdminAccountsPageTests`, `AuditTrailPageTests` | tek çağrı, düzeltmeler ve güçlendirilen testlerden sonra bütünüyle yeniden koşuldu: 225 test, 0 kırık |
| Integration (süzgeçli, B) | ✓ 183/183 | `CheckoutPageTests`, `CouponsPageTests`, `PaymentAndShippingPagesTests`, `MyAccountPageTests`, `PageFormPatternTests`, `ForgeryProtectionTests`, `CompanyNoticeQueueTests`, `NotificationMapQueueTests` | tek çağrı, 183 test, 0 kırık (Postgres `t606-pg`, `track_commit_timestamp=on`) |
| Integration TAM | CI | — | TAM: CI |
| Integration (CI düzeltmesi 1) | ✓ 309/309 + 71/71 | `OrderCorrectionTests`, `ShipmentTransitionsTests`, `MembershipTests` (309); `NotificationMapQueue*`, `CompanyNoticeQueueTests`, `AdminAndAuditTablesTests`, `MainFlowTests`, `ModelRuleTests` (71) | iki çağrı, 0 kırık (Postgres `t606-pg`, `track_commit_timestamp=on`). Üçüncü çağrı (`AuditTrail*`, `OrderDetailPageTests`, `AdminAccountsPageTests` + `OrderCorrectionTests` + yukarıdakiler) 590 sn'de kesildi: 281 test koştu, 0 kırık (kesilme kaydı: çıkış 143); bu üç sınıf A koşusunda 225/225 geçmişti ve bu turda ürün koduna dokunulmadı |

## CI düzeltmesi 1

PR #607 CI Integration işi (job 143166850178) var olan dört testte kırmızıydı. Dördü de ürün hatası değil: test beklentisi üst belgenin yeni kuralının gerisinde kalmıştı. Ürün koduna dokunulmadı (Unit TAM gerekmedi).

### Spec gereği değişen test

| Test | Kırmızı kanıt (CI) | Neden | Belge atfı | Değişiklik |
|---|---|---|---|---|
| `OrderCorrectionTests.TheCarrierCorrection_TakesTheCaps_AndRefusesOneCharacterMore_T412_KK6` | `Assert.Null` beklenen null, gelen `InvalidInput` | Tavandaki takip numarası `new('T', 64)` rakam taşımıyor; yeni kural en az bir rakam ister. Tavan (64) değişmedi, T412 KK6 kabulü (tavanda kabul, bir fazlasında ret) korundu | `04` 7.3.2.20; `07` §6.2.2 `InvalidTrackingNumber`; `06` §4.17; K-1648 | tavan değeri `new('7', 64)` |
| `ShipmentTransitionsTests.S5_TakesTheTrackingNumberAndTheCompanyName_AtTheirCaps_AndRefusesOneCharacterMore_T412_KK6` | `Assert.False` gelen True (`IsRejected`) | Aynı neden | Aynı | tavan değeri `new('7', 64)` |
| `MembershipTests.Invitation_IsSentWithItsLinkEmailTrailRowAndF6_AndOpensTheAccountOnce_KK1_KK2` | beklenen 2, gelen 5 | Davet kabulü artık bütün yöneticilere (yeni hesap dahil) F-6 gönderir: 2 (davet) + 3 (kabul) = 5 | `02` 9.3.4 (F-6 satırı: davet gönderildi, kabul edildi, kaldırıldı); K-1648 P2-18 | `Equal(5, …)` ve yeni yöneticinin adresi alıcılar arasında |
| `MembershipTests.TheEmail_ChangesAfterTheReauthentication_WithTheNewAddressLink_TheRevertNotice_TheTrailRow_AndTheFirmContactUntouched_KK6` | `ORDER BY created_at DESC LIMIT 1` istek satırını da seçebiliyor; istek satırı artık eski adresi taşımaz | İstek satırı istenen adresi `RequestedEmail` değeri yazar, eski → yeni değişiklik doğrulama satırındadır | `07` 9.21.3 (UC-179 yan etkileri); K-1648 P2-17 | Sıralamaya bağlı tek satır yerine iki satırın biçimi ayrı sayılır: istek satırı (`RequestedEmail`, yeni adres, eski adres yok) ve doğrulama satırı (eski ve yeni adres) birer tane |

### Öz denetim (CI düzeltmesi 1)

| Madde | Sonuç | Kanıt |
|---|---|---|
| Test gevşetilmedi (sık FAIL 4) | ✓ | tavan 64 ve "bir fazlası reddedilir" kolları aynen; iz testi yalnız gevşemedi, iki satır için ayrı ve daha sıkı sayım var |
| Üst belge ölçü | ✓ | `04` 7.3.2.20, `07` 9.21.3, `02` 9.3.4 satırları kodla hizalı; belge değişmedi |
| Komşu sınıflar | ✓ | yukarıdaki Integration satırı |
| Biçim | ✓ | `dotnet format --include` üç dosyada temiz |

## Altyapı Değişiklikleri

- **Şema/migration:** Yok · **Config:** Yok · **Paketleme:** Var (`libgssapi-krb5-2`) · **Yeni bağımlılık:** Yok (imaja işletim sistemi paketi)

## Commit & PR

- **Branch:** `task/T606-panel-ve-formlar`

---

## Doğrulama — tur 1 (2026-12-02)

- **Durum:** ✗ FAIL — 2 bulgu (ikisi S2, ORTA), düzeltme gerekli. Doğrulanan uç `2e2a1e4b`; ayrıntı: doğrulama raporu (yardımcının `dogrulama-raporu-r1.md`).
- **Neden:** dal ucunun CI E2E (advisory) işi kırmızı (run 46801489221, job 143191990101); main'in aynı işi (run 46757775900) ve T607 dalı yeşil. İki kırılma da T606 değişikliğinden doğuyor ve yerelde (chromium, betiksiz) yeniden üretildi:
  1. **E-33, betiksiz hata hâli:** `OptionValueChoices` artık adı yazılmamış seçeneğin yazılmış değerlerini de sunuyor; `_ProductVariantEntry.cshtml` seçim kutusunun etiketini `entries.Options[o].Name`'den yazdığı için ad boşken kutunun erişilebilir adı yok — axe `select-name` (WCAG 4.1.2) `#product-variant-0-option-0`. `AccessibilityStatesTests.EveryFormAnswerWithAnError_HasNoViolationOfTheScan_InTheWay_KK1` chromium, firefox ve webkit betiksiz yolda kırmızı. (Betik aynı durumda "Seçenek" yedeğini yazıyor; sunucu yazmıyor.)
  2. **E-11, aydınlatma metni:** `HostingLocationSection.Write` kendi bölümü olmayan metnin sonuna `<h3>` başlığı ekliyor; sayfanın başlığı h1 olduğundan başlık sırası atlıyor ("başlık atlaması True", WCAG 1.3.1). `AccessibilityAuditTests.EveryScreenOfTheInventory_HasAResultUnderEachOfTheFiveHeadings_InTheWay_KK2` altı yolun hepsinde kırmızı (E-11 / 1.3.1, 1.3.3, 2.2.1, 2.2.2, 2.3.1, 2.4.2, 3.1.1 hücreleri sonuçsuz).
- **Kabul kriterleri:** 1–8 kodda, testte ve ekranda ✓ (demo adımları 5, 8, 13, 14, 15, 17, 35, 49, 53 chromium'da tekrarlandı); 9 `?` — paket son katmana kuruluyor (CI paketleme günlüğü), `create-admin` çıktısı gözlenmedi (D-1904).
- **Doğrulayıcı kanıtları (kırmızı–yeşil, kendi koşumu):** 17 geçici bozma tek derlemede (`git restore -- src` ile geri alındı): Unit 99 testten 9'u, Integration 22 testten 18'i kırmızı; her bozmanın hedef testi kırmızı, geri alınınca 99/99 ve 22/22 yeşil.
- **Yerel sınama:** build `-warnaserror` 0 uyarı; Unit TAM yeşil (Consistency, Architecture dahil); `dotnet format` (dalın 63 `.cs` dosyası) değişiklik yok; Integration süzgeçli 211 + 195 + 269 test yeşil; TAM: CI (yeşil).
- **Yapım raporu karşılaştırması:** öz denetim tablosu var; tarayıcı testleri (E2E) yapımda koşulmamış, "Test Sonuçları"nda E2E satırı yok — iki kırılma buradan kaçtı.

## Düzeltme 1 (2026-12-02)

Durum: TAMAM (düzeltme 1) — kod düzeltmeleri, KK9 kanıtı, chromium iki yol ve Integration koşuları bitti; firefox/webkit CI E2E işinde (burada "üç motor" iddiası yok).

- **Bulgu 1 (E-33 `select-name`):** `ProductFormModel.UnnamedOptionLabel` ("Seçenek") ve `OptionLabel(name)` tek kaynak; `_ProductVariantEntry.cshtml` etiketi bununla yazar, `product-form.js` yedeği formun `data-unnamed-option` özniteliğinden okur (iki yerde ayrı metin yok). Testler: `ProductFormPageTests.T606` `…OptionNameBlank_LabelsTheVariantRowsSelectWithTheScriptsFallback_T606_D1`, `TheOptionLabel_IsTheNameOrTheOneFallback_T606_D1`.
- **Bulgu 2 (E-11 başlık atlaması):** `HostingLocationSection.AddedHeadingLevel`: başlık yoksa h2; metinde h2 varsa h2; h2 yok ama daha derin başlık varsa o düzey (en çok h2'ye kadar yukarı). Test: `T606FormRuleTests.HostingLocation_AddedHeading_…` (5 durum: başlıksız, h2'li, yalnız h3, h1'li, öznitelikli h2) + var olan "bölümsüz metin" testi h2'ye hizalandı. Kırmızı: düzey sabit 3'e alınınca 5 test kırmızı; geri alınınca 26/26 yeşil.
- **KK9 (P2-20):** tam imaj derlemesi (`docker build -f deploy/images/app/Dockerfile`) iki kez 590 sn'yi aştı ve her seferinde Docker motorunu düşürdü (`--target build` ile parçalama da düştü); gerekçe + D-1904. Kanıt ince katmanla: öncesi `shopfolio-app:demo` (düzeltmesiz imaj) + geçici `t606-pg` Postgres'e karşı `admin status` (aynı sürücü bağlantısı) çıktısında `Cannot load library libgssapi_krb5.so.2` / `Error: libgssapi_krb5.so.2: cannot open shared object file` ve `ldconfig -p` 0; sonrası aynı imajın üstüne Dockerfile'ın birebir `apt-get install --no-install-recommends -y libgssapi-krb5-2` satırı (`t606-app:local`): aynı komutta hata yok. `create-admin` etkileşimli terminal ister (girdi yönlendirilemez); bu araçta TTY olmadığından o komut koşulamadı, sürücü yolu `status` ile aynıdır. Konteyner, ağ ve imaj adıyla silindi.
- **D-1903:** `12` VAL-A330 metni ve beklenen sonucu davet kabulünü anacak biçimde güncellendi; `✅ Çözüldü → T606`. D-1904 metni güncellendi (tam derleme hâlâ gözlenmedi).
- **Unit TAM:** 8372/8372 yeşil. `dotnet format --include` değişen dört `.cs`: değişiklik yok.
- **Tarayıcı (yerel, chromium; firefox/webkit CI'da):** `AccessibilityStatesTests` betiksiz 3/3 ve betikli 3/3 yeşil (ayrı çağrılar); `AccessibilityAuditTests` (`SHOPFOLIO_BROWSER_CLUSTER=audit`) iki yol birlikte 2/2 yeşil. Kırmızı kanıt: doğrulayıcı aynı iki testi düzeltmesiz uçta (`2e2a1e4b`) chromium betiksiz yerelde kırmızı gördü (States 3'ten 1 `select-name`, Audit 1/1 E-11 hücreleri). Bu turda düzeltmeyi geri alıp tarayıcıyı ikinci kez kırmızı koşmadım: ürün derlemesi her değiştiğinde migration paketi ~6 dk yeniden kuruluyor ve süre bütçesi (45 dk) yetmiyordu. Kırmızı kanıtı unit düzeyinde: başlık düzeyi sabit 3 → 5 `T606FormRuleTests` kırmızı; etiket yedeği geri alınınca `ProductFormPageTests` `…T606_D1` testleri kırmızı (önceki turda alındı).
- **Integration (TAM: CI):** `ProductFormPageTests`, `LegalText*`, `PageFormPatternTests` tek çağrıda 123 test; ilk koşuda 2 kırık, ikisi de `LegalTextTests` içindeki `AvrupaSection` beklenen metninin `<h3>` olmasından (satır 36). Yeni kural gereği (başlıksız metne eklenen başlık h2, sayfa h1'inden sonra düzey atlamaz; WCAG 1.3.1, `HostingLocationSection.AddedHeadingLevel`) sabit `<h2>` yapıldı; tam metin eşitliği korundu, test gevşetilmedi. Yeniden koşu: `LegalText*` 43/43 yeşil; öteki 80 test ilk koşuda yeşildi. Unit TAM 8372 yeşil (önceki tur). `dotnet format --include` temiz.
- **Öz denetim KK1–KK9 (baştan, düzeltme 1 sonrası):**

| KK (bulgu) | Durum | Kanıt |
|---|---|---|
| KK1 ham ad taraması (P1-1) | ✓ | `FieldLabelRuleTests`, `RawFieldNameScan`; bu turda dokunulmadı, Unit TAM yeşil |
| KK2 iz okunur, tek kayıt (P1-1, P2-17) | ✓ | `AuditValueTextsTests`; `MembershipTests`, `MyAccountPageTests` doğrulayıcı koşusunda 195/195 |
| KK3 iki renkli ürün tek kayıtta (P1-3) | ✓ | `ProductFormPageTests` (bu turda 123 testin içinde yeşil) |
| KK4 tip, küçük resim, boş satır, terim; E-33 etiket (P1-3) | ✓ | `…OptionNameBlank_LabelsTheVariantRowsSelectWithTheScriptsFallback_T606_D1`, `TheOptionLabel_IsTheNameOrTheOneFallback_T606_D1`; `AccessibilityStatesTests` chromium iki yol yeşil |
| KK5 konum, yer tutucu kapısı; E-11 başlık sırası (P1-4) | ✓ | `T606FormRuleTests.HostingLocation_AddedHeading_…` (5 durum), `LegalTextTests` h2'ye hizalı, `LegalTextPageTests.T606`; `AccessibilityAuditTests` chromium iki yol yeşil |
| KK6 IBAN kutusu, e-posta konusu, kupon (P2-1, P2-2, P2-5) | ✓ | dokunulmadı; doğrulayıcı koşusu yeşil |
| KK7 takip numarası, satış durumu (P2-6, P2-15) | ✓ | dokunulmadı; doğrulayıcı koşusu yeşil |
| KK8 kaldırma mesajı, davet bildirimi, cevap bağlantısı (P2-16, P2-18) | ✓ | dokunulmadı; doğrulayıcı koşusu yeşil |
| KK9 imaj çıktısında hata (P2-20) | ~ | ince katman kanıtı (yukarıda): öncesi `libgssapi_krb5.so.2` hatası, `apt-get` satırı sonrası yok; tam derleme ve `create-admin` çıktısı yönetici kararıyla D-1904'te |

## CI düzeltmesi 2 (2026-12-02)

Durum: TAMAM — main birleştirmesi (T607 #605 girdi) çözüldü, CI Integration kırmızısı (koşu 46830137540, 4857'den 1) kararsız test olarak düzeltildi.

- **1. main birleştirmesi:** `git merge origin/main` (rebase değil). Çakışan dosyalar yalnız belge: `02` (v0.120), `04` (v0.65), `07` (v0.54) sürüm satırlarında iki tarafın girişleri korundu (T606 girişi büyüğün bir üstü numarayla, T607'ninki aynen); `IMPLEMENTATION_STATUS.md` tablosunda T606 (dalın) ve T607 (main'in ✓ PASS) satırları; `PRODUCT_DISCOVERY_STATUS.md` karar tablosunda K-1648 (dal) ve K-1649 (main) birlikte. STATUS "Son güncelleme", `STATUS_CHANGELOG.md`, MEMORY, backlog sayacı main sürümünde. Kod çakışması yok (`LegalTexts.cs` ve `LegalTextTests.cs` otomatik birleşti). `git grep -nE "^(<{7}|>{7}) "` boş.
- **Birleştirmenin açtığı kırık (bulundu, düzeltildi):** T607'nin `LegalTextTests.TheFirmTelephone_IsGroupedInTheGeneratedTexts_AndInTheFilledPrivacyNotice_P23` testi doldurulmuş aydınlatma metnini `Assert.Equal("<p>0212 555 00 00</p>", …)` ile tam eşitlik okuyordu; T606'nın barındırma ve e-posta konum bölümü metnin sonuna eklendiği için kırmızı oldu. Test amacı (telefon gruplanmış yazılır) korunarak başlangıç eşitliğine (`StartsWith`) çevrildi ve ham `2125550000`'ın metinde bulunmadığı ayrıca doğrulanır (önceki test bunu yalnız tam eşitlikle dolaylı denetliyordu; şimdi tüm metinde açık). Davranış (T607) ve konum bölümü (T606) ikisi de korunur.
- **Kararsız test (CI):** `FormComponentTests.TheAddressForm_HasRecipient…_KK5` adres bölgesinin HTML'inin tamamında `postal|posta kodu|zip|tckn|kimlik` (büyük/küçük harf duyarsız) arıyordu; bölgenin içindeki antiforgery belirtecinin rastgele base64 değeri `…rDZiPfQ` "ZiP"i yakaladı. Ürün hatası değil. Düzeltme: yalnız `__RequestVerificationToken` gizli girdisi taramadan çıkarılır (`WithoutForgeryToken`); etiketler, alan adları, kimlikler ve öteki gizli alanlar taranmaya devam eder. Tarama dışlaması dar ve gerekçeli (sık FAIL 1).
- **Kırmızı kanıtı:** yeni birim biçimli test `TheForbiddenWordScan_IgnoresARandomForgeryToken_ButStillSeesAPostalCodeField_KK5` — belirteci "ZiP" içeren sahte HTML'de eski tarama (`Assert.Matches` ile gösterilir) yanlış eşleşir; dışlamalı tarama eşleşmez; aynı HTML'ye `Input.PostalCode` alanı ya da "Kimlik numarası" etiketi eklenince tarama yine yakalar (dışlama zayıflatmaz).
- **Aynı kalıp taraması:** `grep -rn "DoesNotMatch" tests/` — form HTML'inin tamamında yasak sözcük regex'i başka yok. Gözden geçirilenler: `MessageComponentTests` KK5 `\d` (yalnız ileti öğesi, belirteç kapsam dışı), `ListComponentPageTests` `TL|<form|…` (kart ızgarası, formsuz), `FormComponentTests` `required` / `readonly` (belirteçte rastgele 8 harf olasılığı yok ve alan bölgelerinde), `FrameLayoutTests` (`\sstyle=` vb. boşluk önekli). Aynı risk yok; ek düzeltme gerekmedi.
- **Koşulan (Postgres `t606-pg`, `track_commit_timestamp=on`, iş bitince `docker rm -fv`):** Integration `FormComponentTests` 19/19 (yeni test dahil), `LegalTextTests` + `LegalTextPageTests` + `CheckoutPageTests` (T607 dosyası dahil) + `CartPageTests` + `StorefrontFrameTests` + `StorefrontSearchAndProductTests` (T607 dosyaları dahil) + `PageFormPatternTests` + `PaymentAndShippingPagesTests` tek çağrıda 267 test, 1 kırık (yukarıdaki P23) → düzeltme sonrası `LegalTextTests` + `FormComponentTests` 39/39. Unit TAM 8398/8398. `dotnet format --include` iki `.cs`: değişiklik yok. Integration TAM: CI.
- **Öz denetim (değişen satırlar):** (1) Birleştirme sonrası kabul kriterleri: T606 KK1–KK9 koduna dokunulmadı; konum bölümü ve yer tutucu kapısı testleri (`LegalTextTests`, `LegalTextPageTests.T606`) yeşil; T607 sınıfları (`CheckoutPageTests.T607`, `CartPageTests.T607`, `StorefrontFrameTests.T607`, `StorefrontSearchAndProductTests.T607`, `StorefrontShowcaseT607Tests`, Unit TAM) yeşil. (2) Test düzeltmeleri amacı zayıflatmıyor: adres testi yalnız rastgele belirteci dışlar, posta kodu/TCKN alanı sınaması birim testle iki yönlü kanıtlı; telefon testi eşitliği başlangıç eşitliği + ham değerin yokluğuyla değiştirdi, gruplanmış biçim hâlâ zorunlu. (3) Tarayıcı (E2E) testleri bu turda koşmadı; dokunulmadı.

## Doğrulama — tur 2 (2026-12-02)

- **Durum:** ✓ PASS — bulgu yok, düzeltme gerekmez. Doğrulanan uç `5cabc336` (birleşik ağaç: main `f539eccf`, T607 #605); ayrıntı: doğrulama raporu (yardımcının `dogrulama-raporu-r2.md`).
- **Tur 1 bulguları kapandı:** (1) E-33 betiksiz hata hâlinde adı boş seçeneğin kutusu "Seçenek" etiketli (ekran: `label[for=product-variant-0-option-0]` = "Seçenek"); `OptionLabel` geri alınınca `AccessibilityStatesTests` chromium betiksiz ve `…T606_D1` kırmızı, geri gelince yeşil. (2) E-11 başlık atlaması yok; düzey sabit 3'e alınınca `AccessibilityAuditTests` iki yol kırmızı ("başlık atlaması True"), geri gelince yeşil. D-1903 kapalı (`12` VAL-A330 davet kabulünü anıyor).
- **Kabul kriterleri 1–9 ✓.** Ekranda (chromium, `BrowserHost`, geçici test sonra silindi): adım 13 boş form özeti "Ürün tipi boş olamaz.", ham ad 0; adım 14 betikli "Renk" + Mavi/Yeşil, iki varyant satırı seçenekleri "Seçiniz/Mavi/Yeşil", tek "Kaydet" → 1 ürün, `T606V-0=Mavi, T606V-1=Yeşil`; adım 15 Fiziksel stok görünür/dosya gizli, Dijital stok gizli/dosya görünür, Hizmet "Kontenjan"; adım 5 "IBAN geçerli bir IBAN olmalıdır.", kutu işaretli, değer korunmuş; adım 17 "Yüzde / Tutar / Asgari sepet tutarı (isteğe bağlı)" + ipuçları; adım 35 "abc" → özet, sipariş `Preparing`, takip no yok, onay adımına geçilmedi; "TR 123-456/7" + onay → `Shipped`; adım 41 `mailto:` "E-posta ile cevapla"; adım 8 şablon cümlesi "Frankfurt, Almanya" ile yer değişti, sayfada `[` yok; adım 49 onay → `?notice=AdminRemoved` "Yönetici kaldırıldı"; adım 53 işlem izinde ham ad 0. KK9: düzeltmesiz `shopfolio-app:demo` + `admin status` → `Cannot load library libgssapi_krb5.so.2`; aynı imaja Dockerfile'ın `apt-get` satırı uygulanınca hata yok; CI "7. Paketleme" Dockerfile'ı paketle derler. Kalan `create-admin` gözlemi D-1904 → T603.
- **Kırmızı–yeşil (doğrulayıcının kendi koşumu):** 12 geçici bozma tek derlemede (`git restore -- src`): Unit 8, Integration 16 hedef test kırmızı; tarayıcı iki test kırmızı; geri alınınca hepsi yeşil.
- **Değişen var olan testler:** `FormComponentTests` KK5 (rastgele antiforgery belirteci dışlandı, yasak sözcük taraması iki yönlü birim testle korunuyor) ve `LegalTextTests` P23 (T607 testi, T606'nın konum bölümüyle `StartsWith` + ham değer yokluğu) gerekçeli; `02 §3.33.2` ile tutarlı.
- **Yerel sınama:** build `-warnaserror` 0 uyarı; `dotnet format --include` (dalın 64 `.cs`) temiz; Unit TAM 8398/8398; betik testleri 4/4; Integration süzgeçli 263 + 205 + 269 yeşil (TAM: CI); tarayıcı chromium: Audit 2/2, States + ValidationState 117/117, ScriptlessFlow + BrandColour + ProductPage 44/44, ScriptlessPath 10/10. CI run 46932434487 bütün işler yeşil, E2E üç motor (6 + 30 + 784, 0 kırık).
- **K-notu:** D-1915 — başlıksız metne eklenen `<h2>` konum başlığı görüntülemede kapalı biçim kümesi (yalnız `h3`) yüzünden düşer, düz metin satırı olur; konum yazılıyor, ihlal yok (F6 faz kapısı).
- **Yapım raporu karşılaştırması:** uyumlu; tek fark KK9 — yapım `~`, doğrulayıcı aynı yöntemle kanıtı yeniden üretip `✓` saydı.
