# T608 — Uçtan uca tarayıcı testi: boş kurulumdan raporlara, ham ad taraması, "ikinci kez" senaryoları, CI kapısı

**Faz:** F6 | **Durum:** ✓ Doğrulama tur 2 PASS, merge bekliyor (PR #608) | **Tarih:** 2026-12-03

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
| KK6 bulgu başına adım testi | "Düzeltme 1" bölümündeki öz denetim tablosu: tablonun her "Beklenen" hücresi için akışta onu ölçen satır `grep -n` ile gösterilir; P0/P1 ve eklenen P2 satırları düzeltme geri alınınca kırmızı | ✓ (P2-20 gerekçeli, aşağıda) |
| KK7 `ci-gate.needs` + CI | `ci.yml:250` `e2e-main`, `ci.yml:297` `ci-gate.needs`; `.github/ci-commands.env` `E2E_MAIN_CMD`; `CI_CD_SETUP.md`; CI sonucu yapım işçisince okunmaz | ✓ (CI doğrulayıcıda) |

## KK6 — bulgu başına: demo adımı → akış satırı → beklenen davranış → kırmızı kanıt

Kırmızı yöntem (P0/P1): T605/T606/T607'nin düzeltme satırı yerelde geri alındı, akış chromium betikli yolda koşuldu, satır kaydedildi, geri alma hiçbir commite girmedi (`git status` temiz).

| Bulgu | Adım | Akış satırı | Beklenen | Kırmızı kanıt (düzeltme geri alınınca) |
|---|---|---|---|---|
| P0-1 çift geri ödeme | 38→40, 42, 58 | E2E-38 `Digital.cs:241` ve E2E-58 IBAN yolu `AfterSales.cs:166,184` AYIRT EDER; E2E-42 `AfterSales.cs:111` ve E2E-58 eski satırı `:125` ayırt ETMEZ (düzeltme geri alınınca yeşil kalır) | iade malı alınınca tek bekleyen geri ödeme satırı, tek işleme düğmesi; işlenince toplam 1 geri ödeme | `IsAfterDelivery` eski (`== true`) + `PendingWork` `IsReceiptOwed` süzgeci kalktı: E2E-38 ve E2E-58 IBAN yolu "geri ödeme satırı 2; işleme düğmesi 2" (IBAN yolu ayrıca "kalan bekleyen 1"); E2E-42 ve eski E2E-58 yeşil kaldı |
| P0-2 ikinci sipariş | 33 | E2E-33 `Steps.cs:216` | ikinci sipariş açılır, teyit ekranına gider | `DeferReleases` çağrısı kaldırılınca: "adres /siparis-takibi; misafirin sipariş sayısı 1" |
| P1-1 ham ad | 13, 30 | E2E-30 `Steps.cs:189`, E2E-KK2 | hata görünen etiketle | `FieldLabelCatalog.LabelOf` null: "AcceptDistanceSales onaylanmalıdır. AcceptPreInformation onaylanmalıdır." |
| P1-2 marka rengi | 11, 21 | E2E-21 `.cs:123` | hesaplanan `--brand-color` = ayar | stil bloğu sayfa başına: "hesaplanan --brand-color \"#1a56db\"" |
| P1-3 seçenekli ürün, boş satır, terim | 14, 15, 16 | E2E-14 `Catalog.cs` seçenekli ürün, E2E-16 tip değişimi, E2E-14 `Steps.cs:92` (görselden sonra seçenek satırı sayısı artmaz), E2E-15 `Steps.cs:100` (yayın koşulu "en az bir yayındaki varyant") | boş formdan iki renkli ürün tek kayıtla; yükleme boş seçenek satırı büyütmez; eksik koşul "varyant" der | `Created(key) => key`: "ilk gönderimde kayıt False; seçenekli varyant 0"; `OmitBlankOptions` (yükleme yolu) kalktı: "seçenek satırı önce 1; sonra 2"; `ConditionName` "seçenek": "\"varyant\" koşulu False; \"seçenek\" koşulu True" |
| P1-4 barındırma konumu, yer tutucu kapısı | 8 | E2E-08 `Catalog.cs` (yayındaki metin konumu taşır), `Steps.cs:290` (yer tutucu kalmış metin yayına alınmaz), `Steps.cs:298` (konumsuz yayın hata verir) | yayın metni konumu taşır, `[...]` yok; köşeli yer tutucu ve konumsuz metin yayına alınmaz | `HostingLocationSection.Write` kimlik: "konum metinde False"; `UnfilledPlaceholders` hep false: "hata []; yayında sürüm 1" (konumsuz satır bu bozmada zincirleme kırmızı: önceki yayın nedeniyle konum boşaltılamaz) |
| P1-5 cayma süresi | 38 | E2E-38 `Digital.cs:225` | "malın firmaya ulaşmasından" | `IsAfterDelivery` eski: "Geri ödeme beyanınızdan itibaren 14 gün" |
| P1-5 kargo cümlesi | 37 | E2E-37 `Digital.cs:187` | ücretliyse cümle var, ücretsizde yok | `termination-fee` geri: "ücret cümlesi 0" |
| P1-5 istisna | 23 | E2E-23 `Catalog.cs:440` | ürün sayfasında istisna satırı | `Product.cshtml` satırı kalkınca `waiting for Locator(".delivery__exemption")` zaman aşımı |
| P1-6 görsel | 31 | E2E-31 `Catalog.cs:156` | küçük resim (≤ 96 px) | CSS+boyut geri: "boyutlar 600x400 (kendi 600)" |
| P1-7 paragraflar | 24 | E2E-24 `Catalog.cs:448` x4 | iki ayrı paragraf | `RichText.Paragraphs` geri: "paragraf sayısı 0" (hakkımızda, hizmet, sayfa) |
| P2-1 IBAN kutusu | 5 | E2E-05 `.cs:104` | kutu işaretli kalır | T606 raporu kanıtı (kırmızı: kutu boşalır) |
| P2-2 IBAN e-posta konusu | 6 | E2E-06 `Catalog.cs:62` | satırdaki kaydedilmiş F-5 değerlerinden şablonla konu ve gövde kurulur; ikisi de "girildi" der | konu sabit "değiştirildi": "konu [Havale IBAN'ı değiştirildi]; gövde [... girildi ...]" |
| P2-3 firma telefonu | 25 | E2E-25 `Catalog.cs:194` | "0212 555 00 00" biçimi | T607 raporu kanıtı |
| P2-4 marka adı yedeği | 10 | E2E-10 `Catalog.cs:238` | işletme adı görünür | T607 raporu kanıtı |
| P2-5 kupon etiketi | 17 | E2E-17 `Catalog.cs:282` | etiket "Asgari sepet tutarı", "zorunlu (isteğe bağlı)" çelişkisi yok, ipucu cümlesi var | etiket "Asgari sepet tutarı — sabit tutarlı kuponda zorunlu": "çelişki True" |
| P2-9 havale sonrası sepet | 33 | E2E-33 `Steps.cs:220` (sepet), `:232` (ödeme adımı) | sepet dolu; `CartTexts.LinkedToUnpaidOrders` cümlesi; ödeme adımında "Bu sepet, ödemesi beklenen … bu onay o siparişi iptal edecek." | cümleler kapatıldı: "bağlı sipariş cümlesi False", "ödeme adımı cümlesi False" |
| P2-10 "Başarısız" | 40 | E2E-40 `Digital.cs:260` | ödenmemiş iptalde "Başarısız" yok | T605 raporu kanıtı |
| P2-11 fesih sonrası | 37 | E2E-37 | "Teslim edildi" yok, iade malı formu yok | T605 raporu kanıtı |
| P2-12 ayıp adedi | 39 | E2E-39 `Digital.cs:251` | tek adetli kalemde "Ayıplı adet: 1" | T605 raporu kanıtı |
| P2-13 indirme hakkı | 36 | E2E-36 `Digital.cs:146` | İndir, kalan hak azalır | T605 raporu kanıtı |
| P2-14 tükenmiş ürün | 56 | E2E-56 `Closing.cs:67` | "Tükendi"; stoklu iken yazan "N iş günü içinde kargoya verilir" tükenmişte yok | `soldOut` kolu kalktı: "kargo cümlesi stoklu True, tükenmiş True" |
| P2-15 satış durumu | 57 | E2E-57 `Closing.cs:101` | çelişkisiz cümle | T606 raporu kanıtı (gerçek kapıyla) |
| P2-16 yönetici kaldırma/davet | 49 | E2E-49 `Management.cs:87` (kabul bildirimi), `:141` (kaldırma mesajı) | kabulde sahibe ve yeni hesaba F-6 kaydı; kaldırınca "Yönetici kaldırıldı" | bildirim ve `notice=AdminRemoved` kalktı: "sahibe bildirim 0; kabul bildirimi toplam 0", "sayfa Yönetici kaldırıldı False" |
| P2-17 işlem izi çift yazım | 51, 53 | E2E-51 `Management.cs:121+` (yeni), E2E-53 `Account.cs:54` | e-posta değişikliği olay başına bir satır (istek, doğrulama, geri alma = 3; "İstenen yeni e-posta" 1); teknik anahtar yok | T606 raporu kanıtı |
| P2-18 talep cevap bağlantısı | 41 | E2E-41 `Closing.cs:35` | `mailto:` bağlantısı gönderenin adresine, konu talep konusu, yazı "E-posta ile cevapla" | `RequestDetail.cshtml` bağlantısı kalktı: "bağlantı [bağlantı yok]" |
| P2-19 sıralama | 22 | E2E-22 `Catalog.cs:169` | EKLENMEDİ (K-1644); park kaydı | karar kaydı, test yok |
| P2-6, P2-7, P2-8 | 35, 30, 29-33 | E2E-35 `AfterSales.cs:62` (takip "abc"), E2E-30 `Account.cs:63` (kayıtlı adres seçili), E2E-33 `Steps.cs:220` (not bir kez) | "abc" reddedilir, kargolanmaz, müşteriye bildirim gitmez; kayıtlı adres seçili, "Yeni adres" değil; adet formlarının notu sayfada bir kez | P2-6 rakam şartı kalktı: "sipariş durumu Shipped; müşteri bildirimi 1"; P2-7 `selectedBookId` kalktı: "Yeni adres seçili True"; P2-8 `changeNoticeShown` kalktı: "değişiklik notu 2" |
| P2-20 imaj libgssapi | — | akışta satır YOK | — | Gerekçe: uygulama imajı yerelde derlenmez ve akış test ana bilgisayarında koşar (imaj değil `WebApplicationFactory`); `create-admin` CLI imajda koşar, tarayıcı adımı yoktur. T606 raporundaki imaj kanıtı geçerli (doğrulayıcı da kabul etti) |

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

- P2-20 için akışta satır yok (yukarıda, gerekçeli). P2-6, P2-7, P2-8 satırları Düzeltme 1'de eklendi (doğrulama tur 2 düzeltmesi: bu madde ilk sürümde dördünü de "satır yok" diyordu).
- Akış ~4 dk; süre ve kararsızlık izlenir (D-1736).
- Backdate (`orders.created_at` −31 gün) akıştaki tek doğrudan DB yazması (adım 37; demodaki betikle aynı).

## Doğrulama — tur 1 (2026-12-03, bağımsız doğrulayıcı)

**Verdict: ✗ FAIL** — 2 bulgu, düzeltme gerekli.

| # | Bulgu | Sınıf / önem | Kanıt |
|---|---|---|---|
| 1 | KK6 karşılanmadı: T605–T607 bulgularının bir kısmının demo adımı akışta beklenen davranışı sınamıyor. KK6 tablosunda eşlenen altı P2 satırı o davranışı ölçmüyor: P2-2 (E2E-06 yalnız F-5 kaydını sayar; konu ve gövde yok), P2-5 (E2E-17 kupon etiketine bakmaz), P2-9 (E2E-33 sepetteki bağlı sipariş cümlesini sınamaz; bilgi alanı demo metni "iptal edilecek"i arar, T607 cümlesi "iptal edilir" — "uyarı yok" yazar), P2-14 (E2E-56 kargo cümlesine bakmaz), P2-16 (E2E-49 başarı mesajına ve kabul bildirimine bakmaz), P2-18 (E2E-41 cevap bağlantısına bakmaz). P2-6 (adım 35 takip "abc"), P2-7 (adım 30 kayıtlı adres seçili), P2-8 (adım 29 tekrar eden not) akışta hiç yok; ⚠ "süre" gerekçesi KK6'nın "her bulgu" ölçüsüne uymaz (P2-20'nin tarayıcı adımı yok, kabul edilebilir). P1-4'ün yer tutucu kapısı (adım 8 "konumsuz yayına al → hata") ve P1-3'ün "boş satır" ve "terim" parçaları da sınanmıyor. | S1 · ORTA | `EndToEndFlowTests.Catalog.cs` (`IbanMailAsync`, `CouponsAsync`), `Closing.cs` (adım 41, 56), `Management.cs` (adım 49), `Steps.cs` (adım 33); `CartTexts.LinkedToUnpaidOrders` |
| 2 | P0-1 etiketli E2E-42 ve E2E-58 satırları P0-1 düzeltmesini ayırt etmiyor: `IsAfterDelivery` eski hâline döndürülüp `IsReceiptOwed` süzgeci kaldırılınca ikisi de yeşil kaldı (panelden kaydedilen caymada firma cevabı "teslimden sonra"). P0-1'i yalnız E2E-38'in ikinci satırı kırmızıya çeviriyor ("geri ödeme satırı 2; işleme düğmesi 2"). Rapor tablosu üçünü de P0-1 satırı sayıyor. | S1 · DÜŞÜK | Doğrulayıcının kırmızı koşusu (chromium betikli) |

Karşılanan: KK1 (58 satır betikli, 57 betiksiz — adım 36 VAL-B112 gerekçeli; boş kurulum; doğrudan yazma yalnız yönetici satırı ve adım 37'nin geri tarihlemesi), KK2, KK3, KK4, KK5, KK7 (`e2e-main` CI'da 5/5 yeşil, run 47017431863; `ci-gate.needs` içinde). Doğrulayıcının kırmızı–yeşil denemesi: P0-1 (E2E-38), P0-2 (E2E-33), P1-2 (E2E-21) kırmızı, geri alınınca yeşil. Yerel: akış chromium iki yol yeşil; Unit 8417/8417; `PageFormPatternTests` + `FormSecurity*` 27/27; `EmptyStateTests` chromium 52/52. K-notları (düzeltme turunda bu PR'da kapanır): akış sırası demo sırasından sapıyor (adım 21 adım 12'den, 4/7/8/9 adım 5 ve 11'den sonra; kuponlar siparişlerden sonra, adım 30 kuponsuz) ve bazı adımlar inceltilmiş (adım 16 örtü/yastık, 29 stok hatası, 35 iç not/ileri tarih, 36 hizmet tamamlandı, 42 ayıp çözüldü, 58 IBAN iste yolu). Ayrıntı: doğrulama raporu r1.

## Düzeltme 1 (2026-12-03, doğrulama tur 1 sonrası)

Doğrulama tur 1 ✗ FAIL: Bulgu 1 (KK6, ORTA), Bulgu 2 (KK6/KK5, DÜŞÜK), K1, K2. Ürün kodu değişmedi; yalnız `EndToEndFlowTests*.cs`, rapor ve kayıt dosyaları.

### Öz denetim: bulgu → değişiklik → kanıt

| Bulgu / madde | Değişiklik | Kanıt (satır = `grep -n`; kırmızı = düzeltme geri alınınca) | ✓ |
|---|---|---|---|
| B1 P2-2 | E2E-06: F-5 satırının `event_values` değeri `CompanyNoticeTemplates.Compose` ile kurulur; konu ve gövde karşılaştırılır | `Catalog.cs:62`; kırmızı: "konu [Havale IBAN'ı değiştirildi]; gövde [… girildi …]" | ✓ |
| B1 P2-5 | E2E-17: kupon formunun etiket ve ipucu metni | `Catalog.cs:282`; kırmızı: "çelişki True" | ✓ |
| B1 P2-9 | E2E-33: sepet cümlesi koddaki `CartTexts.LinkedToUnpaidOrders` ile, ödeme adımı cümlesi `Checkout.cshtml` cümlesiyle eşleşir; eski "iptal edilecek" bilgi alanı kalktı | `Steps.cs:220`, `:232`; kırmızı: "bağlı sipariş cümlesi False", "ödeme adımı cümlesi False" | ✓ |
| B1 P2-8 | E2E-33: iki kalemli sepette `.change-notice` tam 1 | `Steps.cs:220`; kırmızı: "değişiklik notu 2" | ✓ |
| B1 P2-14 | E2E-56: stoklu sayfada kargo cümlesi var (kontrol), tükenmişte yok | `Closing.cs:67`; kırmızı: "kargo cümlesi stoklu True, tükenmiş True" | ✓ |
| B1 P2-16 | E2E-49: kabulde sahibe ve yeni hesaba F-6 kaydı; kaldırınca "Yönetici kaldırıldı" | `Management.cs:87`, `:141`; kırmızı: "sahibe bildirim 0; kabul bildirimi toplam 0", "Yönetici kaldırıldı False" | ✓ |
| B1 P2-18 | E2E-41: talep ayrıntısında `a.request-detail__reply` bağlantısı | `Closing.cs:35`; kırmızı: "bağlantı [bağlantı yok]" | ✓ |
| B1 P2-6 | Adım 35: iç not, takip "abc" (reddedilir, kargolanmaz, bildirim eklenmez), ileri tarihli teslim hatası, sonra doğru takip ve bugün | `AfterSales.cs:54` (not), `:62` (abc), `:71` (ileri tarih); kırmızı: "sipariş durumu Shipped; müşteri bildirimi 1" | ✓ |
| B1 P2-7 | Adım 30 (üye Ayşe, adres defterinde adres var): ödeme adımında seçili adres var, "Yeni adres" seçili değil | `Account.cs:63`; kırmızı: "seçili adres seçeneği 1 (değer boş); Yeni adres seçili True" | ✓ |
| B1 P1-3 boş satır | E2E-14: görsel yükleme formu yeniden çizince seçenek satırı sayısı artmaz | `Steps.cs:92`; kırmızı: "seçenek satırı önce 1; sonra 2" (Kupa ve Tabak) | ✓ |
| B1 P1-3 terim | E2E-15: varyantı yayınlanmamış ürünü yayına alma reddedilir, koşul "en az bir yayındaki varyant" | `Steps.cs:100`; kırmızı: "\"varyant\" koşulu False; \"seçenek\" koşulu True" | ✓ |
| B1 P1-4 yer tutucu kapısı | Adım 8: `[İletişim bilgisi]` kalmış metin yayına alınmaz; konumsuz metin yayına alınmaz | `Steps.cs:290`, `:298`; kırmızı: "hata []; yayında sürüm 1" | ✓ |
| B1 P2-20 | Tarayıcı adımı yok; raporda gerekçeyle kalır (KK6 tablosu son satır) | rapor | ✓ (gerekçeli) |
| B2 | KK6 tablosunda P0-1 satırı yalnız E2E-38 ve yeni E2E-58 IBAN yolunu ayırt edici sayar; E2E-42 ve eski E2E-58 "ayırt etmez" yazıldı, etiketlerinden "P0-1" kalktı. Adım 58 yolu eklendi: müşteri sayfadan cayar (IBAN'lı, teslim günü, firma cevabı yok), firma iade malını alır, tek satır ve tek düğme, müşteriye ikinci IBAN sorulmaz, işlenince toplam 1 | `AfterSales.cs:166`, `:184`; kırmızı (P0-1 bozuldu): "geri ödeme satırı 2; işleme düğmesi 2", "kalan bekleyen 1"; aynı bozmada E2E-42 ve eski E2E-58 yeşil | ✓ |
| K1 | Kuponlar siparişlerden önce (`CouponsAsync` ana sıraya `CatalogueAsync`'ten sonra, `Customers`'tan önce); adım 30 kuponla (üye, kayıtlı adres, HOSGELDIN10 uygulanır, "-15 TL"); adım 29 stok hatası ("Bu adette stok yok" satırda); adım 35 iç not ve ileri tarih hatası | `EndToEndFlowTests.cs:154`, `Account.cs:53,68`, `AfterSales.cs:54,71` | ✓ kısmen (aşağıda) |
| K2 | `Day()` `BrowserSeed.TurkeyToday` | `Catalog.cs` `Day` | ✓ |

K1'in kalanı (gerekçeli): adım 30'da kuponlu sipariş verilmez, kupon ödeme adımında uygulanıp indirim satırı gözlenir. Üyenin siparişi, akışın sonraki adımında (46 hesap silme) hesabı engelleyebilirdi ve akışın geri kalanındaki sipariş sayılarını değiştirirdi. Adım 16 (örtü indirim, yastık stok 1), adım 36 (hizmet tamamlandı), adım 42 (ayıp çözüldü) ve adım 21 renk okumasının adım 12'den sonra gelmesi değişmedi: sırayı tümden değiştirmek ürün/kategori/sipariş bağımlılıklarını kırardı; her adımın satırı var.

### Kırmızı kanıtı (üç bozma koşusu, chromium betikli; bozmalar `git checkout -- src` ile geri alındı, commit'e girmedi, `git status` temiz)

1. Koşu A: P2-5, P2-6, P2-8, P2-9, P1-3 (boş satır, terim), P1-4 birlikte bozuldu; yukarıdaki satırlar kırmızı. P2-6 bozukken "abc" kabul edildiği için akış sonraki adımda durdu (bu satırın kırmızı olması amaçtı; öteki bozmalar ayrı koşuya alındı).
2. Koşu B: P2-2, P2-7, P2-8, P2-9, P2-14, P2-16, P2-18 ve P0-1 (eski `IsAfterDelivery` + süzgeç kalktı) birlikte bozuldu; E2E-06, E2E-30, E2E-33, E2E-38 (iki satır), E2E-41, E2E-49 (iki satır), E2E-56 kırmızı. Yeni E2E-58 satırı bu koşuda ilk tasarımıyla (firma kaydı) kırmızı olmadı; tasarım müşteri sayfası beyanına çevrildi.
3. Koşu C: yalnız P0-1 bozuldu; E2E-38 (2 satır) ve yeni E2E-58 (2 satır) kırmızı; E2E-42 ve eski E2E-58 satırı YEŞİL.

### Test sonuçları

- Akış `*EndToEndFlowTests` chromium, `SHOPFOLIO_BROWSER_PATHS` ayrı komutlarda: betikli 3/3 yeşil (0 kırmızı satır), betiksiz 3/3 yeşil (113 yeşil satır, 0 kırmızı). Süre ~4 dk her biri (`timeout 590`).
- `dotnet build` (Integration ve Unit) `-warnaserror`: 0 uyarı, 0 hata. `dotnet format --verify-no-changes` (değişen 8 dosya): rc 0.
- Unit: Consistency ad alanı 701/701, `BrowserWaitScanTests` 22/22. Integration: `AccessibilityClusterTests` 11/11. TAM: CI.
- Yeni bekleme yok: sabit bekleme eklenmedi; yeni adımlar koşul beklemesini (`PaceAsync`, `NavigateAsync`) kullanır.

## Doğrulama — tur 2 (2026-12-03, bağımsız doğrulayıcı)

**Verdict: ✓ PASS** — bulgu yok; 2 K-notu backlog'a (D-1930, D-1931).

- Tur 1 bulguları kapandı: B1 (KK6) — eklenen satırlar beklenen davranışı ölçüyor; B2 — adım 58 P0-1 yolu (müşteri sayfasından IBAN'lı cayma) eklendi, E2E-42/58 eski satırlarından P0-1 etiketi kalktı; K2 (`Day()` `TurkeyToday`) kapandı; K1 kısmen (kalan kısım D-1930).
- KK1: chromium betikli 58/58 adım, 115 satır, 0 kırmızı (4 dk 50 sn); betiksiz 57/58 (adım 36 VAL-B112 gerekçeli), 113 satır, 0 kırmızı (4 dk 45 sn). Firefox betikli de yerelde yeşil (5 dk 05 sn).
- Kırmızı–yeşil (doğrulayıcının kendi bozmaları, `src` geri alındı): koşu A — P0-2 (`DeferReleases` ertelemez) → E2E-33 "adres /siparis-takibi; misafirin sipariş sayısı 1"; P2-9 (sepet cümlesi kalktı) → E2E-33 "bağlı sipariş cümlesi False"; P1-2 (stil bloğu CSS'ten önce) → E2E-21 `"#1a56db"`. Koşu B — P0-1 (`IsAfterDelivery` `== true` + `IsReceiptOwed` süzgeci etkisiz) → E2E-38 "geri ödeme satırı 2; işleme düğmesi 2", E2E-58 IBAN yolu "geri ödeme satırı 2; işleme düğmesi 2" ve "kalan bekleyen 1"; P2-6 (sayfanın takip numarası denetimi etkisiz) → E2E-35 hata cümlesi farklı (modülün genel reddi), kırmızı.
- K-notları: D-1930 (akış sırası demo sırasından sapar; adım 16/30/36/42 inceltmeleri — hiçbir bulgunun beklenen davranışı bunlara bağlı değil), D-1931 (gözlem metnindeki iki `@"s+"` kalıbı, `Account.cs` yorumunda "sipariş verilir" denmesi). Bu bölümdeki "Known Limitations" maddesi düzeltildi (P2-6/7/8 satırları artık var).
- CI run 47032025665: Lint, Build, Unit, Integration, Contract, Migration, Paketleme, "8. E2E ana akış (blocking)" (total 5, failed 0), CI Gate pass; "8. E2E (advisory)" okuma anında koşuyordu.
