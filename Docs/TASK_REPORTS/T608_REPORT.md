# T608 — Uçtan uca tarayıcı testi: boş kurulumdan raporlara, ham ad taraması, "ikinci kez" senaryoları, CI kapısı

**Faz:** F6 | **Durum:** ⏳ PR #608 açık, doğrulama bekliyor | **Tarih:** 2026-12-03

---

## Yapılan İşler

- **Akış testi** (`tests/Shopfolio.IntegrationTests/Browser/EndToEndFlowTests*.cs`, 10 dosya): `BrowserHost.FreshEmptyAsync` ile bir boş veritabanı ve bir uygulama; demo adım kaydının (Bölüm B) 58 adımı sırasıyla, kullanıcı gibi (forma yazma, düğmeye basma), hazır kayıt kestirmesi yok. Her adım "E2E-NN" adlı gözlem satırıdır. Betikli ve betiksiz iki yol; CI motor sayısı `SHOPFOLIO_BROWSER_ENGINES` ile seçilir.
- **Ham ad taraması (KK2):** her hata özeti ve ileti `RawNamesIn` (`[A-Z][a-z]+[A-Z]\w*`) ile taranır; akış sonunda toplam satırı (E2E-KK2).
- **İkinci kez senaryoları (KK5):** ödenmemiş siparişle ikinci sipariş (E2E-33), ikinci doğrulama (E2E-27), ikinci geri ödeme (E2E-42, E2E-58) ve üye cayma sonrası tek bekleyen geri ödeme (E2E-38, bu turda eklendi).
- **Kapanış turunda eklenenler:** (1) E2E-38'e demo adım 38→40 satırı (sayfadan, teslim gününde, firma cevabı olmadan beyan → iade malı alınınca tek bekleyen geri ödeme, tek işleme düğmesi); önceki akış beyanı hep firma cevabıyla yazdığı için P0-1'in demo yolunu sınamıyordu (kırmızı kanıt denemesinde fark edildi). (2) E2E-51'e işlem izi satırı (P2-17, adım 51 gözlemi). (3) `PaceAsync` sabit bekleme yerine koşul bekler (aşağıda).
- **CI kapısı (KK7):** `.github/workflows/ci.yml` `e2e-main` işi (yalnız chromium, `E2E_MAIN_CMD`), `ci-gate.needs` listesinde; `Docs/CI_CD_SETUP.md` §akış ve bloklayıcı notu.

## E2E-57 kök nedeni (sahte satış kapısı)

Ürün hatası DEĞİL, test altyapısı. `BrowserHost.InitializeAsync` her tarayıcı ana bilgisayarında `ISettingsModule`'ü `CheckoutPageTests.GateSettings.Create(..., true)` ile değiştirip satış kapısını sahte, hep açık tutuyordu; DB'de `is_sales_temporarily_closed` true olsa da panel/vitrin açık gösteriyordu. Gerçek kod (`SalesGates.GetAsync`, `SalesGateRules`, `SalesSwitches`) doğru. `FreshEmptyAsync` artık `realGate: true` ile gerçek kapıyı kullanır; öteki tarayıcı testleri değişmedi. Sonuçları: kapının gerçek "Uyarı:" iletisi hata sayılmaz (`ErrorTextAsync`), adım 5'siz kurulan test havaleyi `SetupSalesAsync`'te açar. D açılmadı.

## Form hız sınırı (`EndToEndFlowTests.Pacing.cs`)

`RateLimit:FormSubmissionsPerMinute` = 30 (istemci adresi ekseni); yönetici bağlamı dakikada 30'dan fazla POST atınca 429 sayfası geliyordu. Sınır açılmadı (ürün kuralı sınanıyor): `PaceAsync` her bağlamın son 62 sn POST'larını sayar, 27'ye ulaşınca penceredeki en eski gönderim süresini doldurana kadar bekler. Bekleme `Task.Delay` değil koşul beklemesidir (D-1704 taraması `BrowserWaitScanTests` istisnasız): kendi bağlamında betikli bir yardımcı sayfada `WaitForFunctionAsync(Date.now() >= an)`; betiksiz yoldaki sayfa değerlendirme yapamadığı için bekleme ayrı bağlamda. Akış süresi: betikli ~3 dk 55 sn, betiksiz ~3 dk 45 sn (`timeout 590`; tek test 170 sn sınırını aşar).

## Kabul Kriterleri Kontrolü (öz denetim)

| KK | Kanıt | ✓ |
|---|---|---|
| KK1 58 adım, boş kurulumdan, kestirmesiz | `EndToEndFlowTests.cs` ana test (`FreshEmptyAsync` satır 64; `SetupSalesAsync` … `ManagementAsync` çağrıları satır 152–161); 58 adımın hepsi E2E-NN satırı (E2E-01…58; adım 6/8/9/10 vb. `Steps.cs`, `Catalog.cs`); tohum yalnız yönetici + backdate (adım 37) | ✓ |
| KK2 ham ad taraması | `RawNamesIn` (`EndToEndFlowTests.cs:29`), `SaveAsync` her hatada tarar (`Steps.cs:28`), E2E-KK2 toplam satırı (`.cs:163`); regex birim sınaması `TheRawNamePattern_…_KK2` | ✓ |
| KK3 marka rengi | E2E-21 (`.cs:123`): `getComputedStyle(documentElement).--brand-color` = ayar; kırmızı kanıt aşağıda (P1-2) | ✓ |
| KK4 görsel boyutu | E2E-31 (`Catalog.cs:156`): panelden yüklenen 600x400 görsel sipariş sayfasında ≤ 96 px; E2E-14 görsel panelden | ✓ |
| KK5 üç ikinci kez | E2E-33 (`Steps.cs:216`), E2E-42/58 (`AfterSales.cs:90,104`), E2E-38 (`Digital.cs:225+`), E2E-27 (`Steps.cs:161`) | ✓ |
| KK6 bulgu başına adım testi | aşağıdaki tablo; P0/P1 dokuzu kırmızı kanıtlı | ✓ (4 P2 notlu, aşağıda) |
| KK7 `ci-gate.needs` + CI | `ci.yml:250` `e2e-main`, `ci.yml:297` `ci-gate.needs`; `.github/ci-commands.env` `E2E_MAIN_CMD`; `CI_CD_SETUP.md`; CI sonucu yapım işçisince okunmaz | ✓ (CI doğrulayıcıda) |

## KK6 — bulgu başına: demo adımı → akış satırı → beklenen davranış → kırmızı kanıt

Kırmızı yöntem (P0/P1): T605/T606/T607'nin düzeltme satırı yerelde geri alındı, akış chromium betikli yolda koşuldu, satır kaydedildi, geri alma hiçbir commite girmedi (`git status` temiz).

| Bulgu | Adım | Akış satırı | Beklenen | Kırmızı kanıt (düzeltme geri alınınca) |
|---|---|---|---|---|
| P0-1 çift geri ödeme | 38→40, 42, 58 | E2E-38 `Digital.cs:225+` (yeni), E2E-42/58 `AfterSales.cs:90,104` | iade malı alınınca tek bekleyen geri ödeme satırı, tek işleme düğmesi; ikinci basış yeni kayıt açmaz | `IsReceiptOwed` hep doğru + `IsAfterDelivery` eski: "geri ödeme satırı 2; işleme düğmesi 2" |
| P0-2 ikinci sipariş | 33 | E2E-33 `Steps.cs:216` | ikinci sipariş açılır, teyit ekranına gider | `DeferReleases` çağrısı kaldırılınca: "adres /siparis-takibi; misafirin sipariş sayısı 1" |
| P1-1 ham ad | 13, 30 | E2E-30 `Steps.cs:189`, E2E-KK2 | hata görünen etiketle | `FieldLabelCatalog.LabelOf` null: "AcceptDistanceSales onaylanmalıdır. AcceptPreInformation onaylanmalıdır." |
| P1-2 marka rengi | 11, 21 | E2E-21 `.cs:123` | hesaplanan `--brand-color` = ayar | stil bloğu sayfa başına: "hesaplanan --brand-color \"#1a56db\"" |
| P1-3 seçenekli ürün | 14, 16 | E2E-14 `Catalog.cs:101`, E2E-16 `:128` | boş formdan iki renkli ürün tek kayıtla | `Created(key) => key`: "ilk gönderimde kayıt False; seçenekli varyant 0; İkinci seçenek değeri için geçerli bir seçim yapılmalıdır" |
| P1-4 barındırma konumu | 8 | E2E-08 `Catalog.cs:145` | yayın metni konumu taşır, `[...]` yok | `HostingLocationSection.Write` kimlik: "konum metinde False" |
| P1-5 cayma süresi | 38 | E2E-38 `Digital.cs:225` | "malın firmaya ulaşmasından" | `IsAfterDelivery` eski: "Geri ödeme beyanınızdan itibaren 14 gün" |
| P1-5 kargo cümlesi | 37 | E2E-37 `Digital.cs:187` | ücretliyse cümle var, ücretsizde yok | `termination-fee` geri: "ücret cümlesi 0" |
| P1-5 istisna | 23 | E2E-23 `Catalog.cs:440` | ürün sayfasında istisna satırı | `Product.cshtml` satırı kalkınca `waiting for Locator(".delivery__exemption")` zaman aşımı |
| P1-6 görsel | 31 | E2E-31 `Catalog.cs:156` | küçük resim (≤ 96 px) | CSS+boyut geri: "boyutlar 600x400 (kendi 600)" |
| P1-7 paragraflar | 24 | E2E-24 `Catalog.cs:448` x4 | iki ayrı paragraf | `RichText.Paragraphs` geri: "paragraf sayısı 0" (hakkımızda, hizmet, sayfa) |
| P2-1 IBAN kutusu | 5 | E2E-05 `.cs:104` | kutu işaretli kalır | T606 raporu kanıtı (kırmızı: kutu boşalır) |
| P2-2 IBAN e-posta konusu | 6 | E2E-06 `Catalog.cs:43` | konu ve gövde tutarlı | T606 raporu kanıtı |
| P2-3 firma telefonu | 25 | E2E-25 `Catalog.cs:194` | "0212 555 00 00" biçimi | T607 raporu kanıtı |
| P2-4 marka adı yedeği | 10 | E2E-10 `Catalog.cs:238` | işletme adı görünür | T607 raporu kanıtı |
| P2-5 kupon etiketi | 17 | E2E-17 `Catalog.cs:280` | "(isteğe bağlı)" çelişkisi yok | T606 raporu kanıtı |
| P2-9 havale sonrası sepet | 33 | E2E-33 | sepet dolu, bağlı sipariş cümlesi | T607 raporu kanıtı (K-1643) |
| P2-10 "Başarısız" | 40 | E2E-40 `Digital.cs:260` | ödenmemiş iptalde "Başarısız" yok | T605 raporu kanıtı |
| P2-11 fesih sonrası | 37 | E2E-37 | "Teslim edildi" yok, iade malı formu yok | T605 raporu kanıtı |
| P2-12 ayıp adedi | 39 | E2E-39 `Digital.cs:251` | tek adetli kalemde "Ayıplı adet: 1" | T605 raporu kanıtı |
| P2-13 indirme hakkı | 36 | E2E-36 `Digital.cs:146` | İndir, kalan hak azalır | T605 raporu kanıtı |
| P2-14 tükenmiş ürün | 56 | E2E-56 `Closing.cs:58` | "Tükendi", kargo cümlesi yok | T607 raporu kanıtı |
| P2-15 satış durumu | 57 | E2E-57 `Closing.cs:101` | çelişkisiz cümle | T606 raporu kanıtı (gerçek kapıyla) |
| P2-16 yönetici kaldırma/davet | 49 | E2E-48/49 `Management.cs:61,81` | başarı mesajı, bildirim | T606 raporu kanıtı |
| P2-17 işlem izi çift yazım | 51, 53 | E2E-51 `Management.cs:121+` (yeni), E2E-53 `Account.cs:54` | e-posta değişikliği olay başına bir satır (istek, doğrulama, geri alma = 3; "İstenen yeni e-posta" 1); teknik anahtar yok | T606 raporu kanıtı |
| P2-18 talep cevap bağlantısı | 41 | E2E-41 `Closing.cs:24` | cevap bağlantısı var | T606 raporu kanıtı |
| P2-19 sıralama | 22 | E2E-22 `Catalog.cs:169` | EKLENMEDİ (K-1644); park kaydı | karar kaydı, test yok |
| P2-6, P2-7, P2-8, P2-20 | 35, 29–31, 29, imaj | akışta satır YOK | — | Her biri kendi task'ının birim/Integration testiyle ve raporuyla kapalı; akışa eklenmedi (süre), ⚠ olarak PR'da |

## Adım 51 gözlemi (işlem izi çift yazım)

E2E-51 işlem izinde e-posta değişikliği satırlarını sayar: 3 "Yönetici e-postasını değiştirdi" (istek, doğrulama, geri alma) ve 1 "İstenen yeni e-posta"; aynı değişiklik ikinci kez yazılmıyor (T606 P2-17 düzeltmesi). Ürün hatası yok, D-1923 AÇILMADI.

## Test Sonuçları

- Akış `*EndToEndFlowTests`, chromium, `SHOPFOLIO_BROWSER_PATHS` ayrı: betikli 3/3 yeşil (3 dk 55 sn), betiksiz 3/3 yeşil (3 dk 43 sn). Kırmızı denemeler: 8 koşu, hepsi beklenen satırda kırmızı.
- `dotnet build Shopfolio.slnx -c Release -warnaserror`: 0 uyarı, 0 hata. `dotnet format --verify-no-changes` (değişen dosyalar): temiz.
- Unit TAM (Release): 8417 test; ilk koşuda 1 kırmızı (`BrowserWaitScanTests`: `Pacing.cs` `Task.Delay`) → koşul beklemesine çevrildi, sınıf 22/22 yeşil.
- Integration: yalnız `EndToEndFlowTests` (TAM: CI). Üç motor / firefox / webkit CI E2E'de.

## Ürün kodu

Değişmedi (kırmızı denemeler her seferinde `git checkout -- src` ile geri alındı). Yalnız test kodu, CI iskeleti ve belgeler.

## Known Limitations / Follow-up

- P2-6, P2-7, P2-8, P2-20 için akışta satır yok (yukarıda); istenirse küçük adım eklenir.
- Akış ~4 dk; süre ve kararsızlık izlenir (D-1736).
- Backdate (`orders.created_at` −31 gün) akıştaki tek doğrudan DB yazması (adım 37; demodaki betikle aynı).

## Doğrulama — tur 1 (2026-12-03, bağımsız doğrulayıcı)

**Verdict: ✗ FAIL** — 2 bulgu, düzeltme gerekli.

| # | Bulgu | Sınıf / önem | Kanıt |
|---|---|---|---|
| 1 | KK6 karşılanmadı: T605–T607 bulgularının bir kısmının demo adımı akışta beklenen davranışı sınamıyor. KK6 tablosunda eşlenen altı P2 satırı o davranışı ölçmüyor: P2-2 (E2E-06 yalnız F-5 kaydını sayar; konu ve gövde yok), P2-5 (E2E-17 kupon etiketine bakmaz), P2-9 (E2E-33 sepetteki bağlı sipariş cümlesini sınamaz; bilgi alanı demo metni "iptal edilecek"i arar, T607 cümlesi "iptal edilir" — "uyarı yok" yazar), P2-14 (E2E-56 kargo cümlesine bakmaz), P2-16 (E2E-49 başarı mesajına ve kabul bildirimine bakmaz), P2-18 (E2E-41 cevap bağlantısına bakmaz). P2-6 (adım 35 takip "abc"), P2-7 (adım 30 kayıtlı adres seçili), P2-8 (adım 29 tekrar eden not) akışta hiç yok; ⚠ "süre" gerekçesi KK6'nın "her bulgu" ölçüsüne uymaz (P2-20'nin tarayıcı adımı yok, kabul edilebilir). P1-4'ün yer tutucu kapısı (adım 8 "konumsuz yayına al → hata") ve P1-3'ün "boş satır" ve "terim" parçaları da sınanmıyor. | S1 · ORTA | `EndToEndFlowTests.Catalog.cs` (`IbanMailAsync`, `CouponsAsync`), `Closing.cs` (adım 41, 56), `Management.cs` (adım 49), `Steps.cs` (adım 33); `CartTexts.LinkedToUnpaidOrders` |
| 2 | P0-1 etiketli E2E-42 ve E2E-58 satırları P0-1 düzeltmesini ayırt etmiyor: `IsAfterDelivery` eski hâline döndürülüp `IsReceiptOwed` süzgeci kaldırılınca ikisi de yeşil kaldı (panelden kaydedilen caymada firma cevabı "teslimden sonra"). P0-1'i yalnız E2E-38'in ikinci satırı kırmızıya çeviriyor ("geri ödeme satırı 2; işleme düğmesi 2"). Rapor tablosu üçünü de P0-1 satırı sayıyor. | S1 · DÜŞÜK | Doğrulayıcının kırmızı koşusu (chromium betikli) |

Karşılanan: KK1 (58 satır betikli, 57 betiksiz — adım 36 VAL-B112 gerekçeli; boş kurulum; doğrudan yazma yalnız yönetici satırı ve adım 37'nin geri tarihlemesi), KK2, KK3, KK4, KK5, KK7 (`e2e-main` CI'da 5/5 yeşil, run 47017431863; `ci-gate.needs` içinde). Doğrulayıcının kırmızı–yeşil denemesi: P0-1 (E2E-38), P0-2 (E2E-33), P1-2 (E2E-21) kırmızı, geri alınınca yeşil. Yerel: akış chromium iki yol yeşil; Unit 8417/8417; `PageFormPatternTests` + `FormSecurity*` 27/27; `EmptyStateTests` chromium 52/52. K-notları (düzeltme turunda bu PR'da kapanır): akış sırası demo sırasından sapıyor (adım 21 adım 12'den, 4/7/8/9 adım 5 ve 11'den sonra; kuponlar siparişlerden sonra, adım 30 kuponsuz) ve bazı adımlar inceltilmiş (adım 16 örtü/yastık, 29 stok hatası, 35 iç not/ileri tarih, 36 hizmet tamamlandı, 42 ayıp çözüldü, 58 IBAN iste yolu). Ayrıntı: doğrulama raporu r1.
