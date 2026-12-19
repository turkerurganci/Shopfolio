# T614 — Görsel giydirme sonrası üç küçük görünüş notu

**Faz:** F6 | **Durum:** ⏳ Devam ediyor (yapım bitti, doğrulama bekliyor) | **Tarih:** 2026-12-15

> Taslağı yapım işçisi doldurdu; doğrulama chat'i finalize eder. Kanıt klasörü: `Docs/TASK_REPORTS/T614/` (görüntü dosyaları depoya girmez; yerleri aşağıda).

## Yapılan İşler

- **Not 1 (panel kartında etiketsiz sayı):** `PanelTableColumn`'a `ShowsLabel` eklendi; birincil sütunun etiketi kartta ve orta sınıf satırında ikincil hücre gibi (`Başlık: değer`) çizilir (`panel-table__cell--labelled`, `admin.css`). Geniş sınıfta tablo başlığı söyler, etiket çizilmez (değişmedi). Boş hücre etiket çizmez (`data-empty`; dijital ürünün stoku). Etiketlenen: Ürünler/Stok, Siparişler/Tarih, İşlem izi/Tarih ve saat. Önce 11 tablonun liste × sütun envanteri çıkarıldı (`T614/not1-liste-sutun-envanteri.md`).
- **Not 3 (ikilenen ödeme başlığı):** `Checkout.cshtml` kutu başlığı (legend) `u-visually-hidden`; bölüm başlığı (h2) ekranda, grubun erişilebilir adı "Ödeme yöntemi" aynı. 28 legend'in taraması tek ikileme buldu (`T614/not3-legend-taramasi.md`).
- **Not 2 (kategori hapı başlığı):** `Index.cshtml` hapların üstüne görünür "Kategoriler" `<h3>`; liste adı aynı başlığa `aria-labelledby` ile bağlı (eski `aria-label` yerine; erişilebilir ad "Kategoriler" aynı). `storefront.css` grup ve başlık stili. Tek ve çok kategori hâli görüntülendi.
- Metin karşılaştırması: `T614/metin-karsilastirmasi.md` (değişen görünür metin yalnız bu yedi yer; 6–7 düzeltme 1).
- **Düzeltme 1 (doğrulama tur 1, Bulgu 1):** kurumsal içerik listesinin duyuru kartında tarih aralığı "Tarih aralığı: 04.12.2026 – 04.01.2027" diye etiketli (`ContentList.cshtml`, `ContentListModel.DatesLabel`); envanter ortak bileşenden değil `Panel/**/*.cshtml` sayfalarından yeniden çıkarıldı (`not1-liste-sutun-envanteri.md` "Düzeltme 1" bölümü; ~20 liste/parça) ve bir yer daha buldu: panel ana sayfasındaki "Müşteriden beklenenler" satırında çıplak istek tarihi, "İstek tarihi: …" olarak etiketlendi (`_AwaitingCustomerList.cshtml`). Integration testleri: `ContentPanelPageTests.T614.cs` (duyuru kartı), `ComponentMarkupTests` (istek tarihi etiketi; örnek satırlara tarih verildi).

## Etkilenen Modüller / Dosyalar

`Pages/Lists/ListModels.cs`, `Pages/Shared/_PanelTable.cshtml`, `Pages/Panel/{Products,Orders,AuditTrail}.cshtml.cs`, `Pages/Storefront/Checkout.cshtml`, `Pages/Index.cshtml`, `wwwroot/css/{admin,storefront}.css`; testler: `StyledClassScanTests` (yeni sınıf listesi), `CheckoutPageTests.T614.cs`, `StorefrontHomeAndCategoryTests`, `ProductListPageTests`, `OrderListPageTests`. Backlog `DEFERRED_BACKLOG.d/T614.md` (D-2039), olay `STATUS_CHANGELOG.d/T614.md`.

## Kabul Kriterleri Kontrolü

| # | Kriter | Sonuç | Kanıt |
|---|---|---|---|
| 1 | Not 1: dar/orta kartta kendini anlatmayan hücre etiketli; liste × sütun envanteri | ✓ | `T614/not1-liste-sutun-envanteri.md`; `ListModels.cs` `ShowsLabel`, `Products.cshtml.cs:120`, `Orders.cshtml.cs:132`, `AuditTrail.cshtml.cs:57`; `admin.css` `--labelled::before`; görüntü `goruntu/sonra/panel/panel-{urunler,siparisler,islem-izi}-{390,768}.png` |
| 2 | Not 2: kategori hapları görünür başlıkla, erişilebilir ad korunur; tek/çok kategori | ✓ | `Index.cshtml:65-76`; test `TheCategoryLinks_StandUnderAVisibleTitle_…_T614` (1 ve 2 kategori); görüntü `goruntu/sonra/ana-tek/`, `ana-cok/` home-{390,768,1280}.png |
| 3 | Not 3: ödemede "Ödeme yöntemi" iki kez görünmez, radyo grubu adı korunur | ✓ | `Checkout.cshtml:131`; test `ThePaymentMethodBoxTitle_IsForReadersOnly_…_T614`; DOM ölçümü: legend kutusu 16×1 px (görünmez), `PaymentMethod` fieldset'inde radyo "Havale"; görüntü `goruntu/sonra/odeme/odeme-{390,768,1280}.png` |
| 4 | Not 3 tarama: öteki formlarda ikileme taranır, bulunan her yer düzelir, liste rapora | ✓ | `T614/not3-legend-taramasi.md` (28 legend; yalnız ödeme adımı ikilemeli) |
| 5 | Her değişen ekran 390/768/1280 görüntü, her görüntüye bakıldı | ✓ | `goruntu/{once,sonra}/` — panel ürünler/siparişler/işlem izi/talepler/kuponlar × 3, ana sayfa tek ve çok kategori × 3, ödeme × 3; hepsi `Read` ile görüldü (talepler ve kuponlar değişmedi: önce/sonra aynı yükseklik, 390 görüldü) |
| 6 | Nöbetçi sınıf, dar/geniş tablo, erişilebilirlik testleri yeşil | ✓ (hafif seviye) | `StyledClassScanTests` 19/19 tek başına (`data-empty` sonrası) ve Unit TAM 8520/8520 ✓; `NarrowClassTests` 36/36 ✓, `WideTableTests` 30/30 ✓ (üç motor, iki yol); erişilebilirlik firefox Scripted `--filter-class "*Accessibility*"` 39/39 ✓ (14 dk 17 sn); firefox Scriptless ve chromium/webkit erişilebilirlik koşulmadı (seviye dışı) |
| 7 | Metin testleri yalnız değişen üç yer dışında yeşil | ✓ | Unit TAM 8520/8520; ilgili Integration sınıfları 228/228; mevcut hiçbir metin beklentisi değiştirilmedi; `T614/metin-karsilastirmasi.md` |
| 8 | Para/stok/durum kuralı, akış, davranış değişmez | ✓ | diff yalnız görünüş/etiket dosyaları; işleyici, doğrulama, JS, veri değişmedi |
| 9 | Doğrulama Opus medium (doğrulayıcı işi) | — | yapım işçisi başlatmaz |

### Öz denetim (bitiş kapısı 2)

| Madde (kabul kriteri / KK) | Sonuç | Kanıt (dosya:satır, test adı) |
|---|---|---|
| KK1 not 1 etiket | ✓ | `_PanelTable.cshtml:23` (`data-empty`), `admin.css` `td.panel-table__cell--labelled::before` (3 yer: kart/orta, geniş içinde `content: none`, sipariş 10 sütunlu tablonun orta sınıf kuralı); `OrderListPageTests` (Tarih `--labelled`, başka sütun değil); `ProductListPageTests.TheStockCell_ShowsItsLabel_AndAnEmptyOneMarksItselfEmpty_T614` |
| KK1 envanter: bütün listeler | ✓ (düzeltme 1'de yeniden) | 5 bileşen kullanıcısı + 6 elle yazılmış tablo + `Pages/Panel/**/*.cshtml` ve `Shared` parçalarından grep ile çıkan kart/satır listeleri (kurumsal içerik yedi grup, kategori ağacı, yasal metinler, bekleyen işler, müşteriden beklenenler, e-posta ulaşmadı, sipariş ayrıntısı listeleri…); hepsi `not1-liste-sutun-envanteri.md` "Düzeltme 1" bölümünde |
| KK1 geniş sınıf etiket çizmez | ✓ | görüntü `sonra/panel/panel-islem-izi-1280.png`, `panel-urunler-1280.png`; `NarrowClassTests`/`WideTableTests` yeşil |
| KK2 başlık, ad korunur, tek/çok | ✓ | `StorefrontHomeAndCategoryTests` theory (1, 2); görüntüler |
| KK3 ikileme kalkar, ad korunur | ✓ | `CheckoutPageTests.T614.cs`; DOM ölçümü (`goruntu/dom.js`) |
| KK4 tarama | ✓ | `not3-legend-taramasi.md` |
| KK5 görüntüler | ✓ | yukarıdaki satır 5; 390'da tek sütun, taşma yok (`scrollWidth` = 390 / 753 / 1265 hepsinde) |
| KK6 testler | ✓ | `StyledClassScanTests` 19/19; `NarrowClassTests` 36/36, `WideTableTests` 30/30 (üç motor, iki yol); `AccessibilityAuditTests/ScanTests/CriteriaTests` firefox Scripted 39/39 (KK2 testi dahil, aşağıdaki not) — seviye "hafif" |
| Test beklentisi (Unit, Integration, E2E) | ✓ (hafif) | Unit TAM, ilgili Integration sınıfları, değişen yerin tarayıcı testleri; tam E2E yerelde koşulmaz (CI advisory) |
| `09 §25` ilgili satırlar | ✓ | yeni adlar İngilizce, yeni `@media` yok (`git diff … -- wwwroot/css` içinde 0), davranış/JS/veri/şema dosyası diff'te yok |
| Güvenlik taraması | ✓ | diff yalnız görünüş (işaretleme, CSS, bir kayıt alanı `ShowsLabel`); girdi, kimlik, sır, yeni bağımlılık yok; yeni etiketler sabit metin (kullanıcı verisi değil) |
| KK7 metin | ✓ | `metin-karsilastirmasi.md` |
| KK8 kural değişmedi | ✓ | `git diff --stat` |
| Yeni adlar İngilizce | ✓ | `ShowsLabel`, `--labelled`, `data-empty`, `home-showcase__categories-group/-title`, test adları |
| `09 §25` / `§16.1` (iki genişlik sınırı, yeni CSS) | ✓ | yeni CSS'te `@media` yok; mevcut 768/1024 kapsayıcı kuralları genişletildi |

## Test Sonuçları

| Tür | Sonuç | Komut | Çıktı özeti |
|---|---|---|---|
| Unit | ✓ 8520/8520 | `dotnet test tests/Shopfolio.UnitTests --no-build` | 5 dk 22 sn (yeni tarama sınıfı listesi dahil) |
| Integration (ilgili sınıflar) | ✓ 228/228 + 5 yeni | `dotnet test --project …IntegrationTests --no-build --filter-not-trait "Browser=true" --filter-class AuditTrailPageTests/CheckoutPageTests/CouponsPageTests/ListComponentPageTests/ListPagingTests/ListPatternPageTests/OrderListPageTests/ProductListPageTests/RequestsPageTests/StorefrontHomeAndCategoryTests/HomeAndFirmPageTests/PendingCountersAndListsTests` | ilk koşuda 2 kırmızı (ek öznitelik `data-label="…">` kalıbını ve `AssertRow`'u bozmuştu; öznitelik `class`tan sonra, `data-label`dan önce yazıldı) → yeniden 228/228 |
| Tarayıcı | ✓ | `NarrowClassTests` 36/36, `WideTableTests` 30/30 (chromium+firefox+webkit, iki yol) | |
| Tarayıcı (erişilebilirlik, firefox Scripted) | ✓ 39/39 | `SHOPFOLIO_BROWSER_ENGINES=firefox SHOPFOLIO_BROWSER_PATHS=scripted dotnet test --project tests/Shopfolio.IntegrationTests --no-build --filter-class "*Accessibility*"` | 14 dk 17 sn; KK2 testi (`EveryScreenOfTheInventory_HasAResultUnderEachOfTheFiveHeadings_InTheWay_KK2`) dahil yeşil |
| `StyledClassScanTests` (tek başına) | ✓ 19/19 | `dotnet test --project tests/Shopfolio.UnitTests --no-build --filter-class "*StyledClassScanTests"` | |

**Test seviyesi: hafif** (sahip kararı 2026-12-20): Unit + değişen yerin Integration testleri + değişen sayfanın tek motorda tarayıcı testi. **Koşulmayanlar (seviye dışı):** tam E2E (`EndToEndFlowTests`), değişen sayfaların üç motor sınıf koşuları, erişilebilirlik firefox Scriptless ve chromium/webkit; CI advisory E2E bunları koşar.

**KK2 testinin ilk kırmızısı (nedeni):** ilk devirde `--filter-class "*Accessibility*"` firefox Scripted koşusunda KK2 testi kırmızı görünmüştü; çıktı süzüldüğü için neden okunamamıştı. Şimdi (T614 head `e4d91f76`) iki ölçü: (1) testin tek başına koşusunda test geçti (1/1), ama koşu "Test Collection Cleanup Failure" ile kırmızı bitti: `BrowserHost.DisposeAsync`, kayıt tamlık denetiminde "535 not measured" dedi — tek metot süzmesi kriter kaydının geri kalanını ölçmediği için (denetim tasarım gereği; test kodu değil); (2) tüm erişilebilirlik sınıfları firefox Scripted 39/39 yeşil. Kırmızının T614 ile ilgisi görülmedi (değişen sayfalarda odaklanabilir öğe değişmedi; tam koşu yeşil); ilk kırmızının tam nedeni ölçülmedi — yük altında koşunun kesilmesi/kayıt tamlığı bu tahmine uyar (tahmin). origin/main karşılaştırması gerekmedi (koşu yeşil).
| `dotnet format` (değişen .cs, `--include`) | ✓ | `--verify-no-changes` | çıktı boş |

## Düzeltme 1 — testler ve öz denetim (bitiş kapısı 2, yeniden)

Seviye: hafif (sahip 2026-12-20). Dal `task/T614-uc-gorunus-notu`; yerel Postgres `t614f-pg` (postgres:18, `track_commit_timestamp=on`, 2 CPU, 2 GB, 55390).

| Tür | Sonuç | Komut | Not |
|---|---|---|---|
| Unit TAM | ✓ 8520/8520 | `dotnet test tests/Shopfolio.UnitTests --no-build` | 2 dk 48 sn |
| `StyledClassScanTests` | ✓ 19/19 | `--filter-class "*StyledClassScanTests"` | yeni CSS sınıfı yok |
| Integration (değişen yer + T614 sınıfları) | ✓ 191/191 | `--filter-not-trait Browser=true`, sınıflar: ContentPanelPageTests, ComponentMarkupTests, PanelHomeAndVerificationPagesTests, PanelHomeTests, CheckoutPageTests, OrderListPageTests, ProductListPageTests, StorefrontHomeAndCategoryTests, AuditTrailPageTests | 1 dk 37 sn; iki yeni/genişleyen test dahil |
| Tarayıcı `NarrowClassTests` | ✓ 6/6 | chromium, Scripted (`SHOPFOLIO_BROWSER_ENGINES=chromium SHOPFOLIO_BROWSER_PATHS=scripted`) | 21 sn |
| `dotnet format` (değişen 4 `.cs`) | ✓ | `--verify-no-changes --include …` | çıkış 0 |

Görüntü: `goruntu/duzeltme1/panel-kurumsal-icerik-{390,768,1280}.png` (hepsine `Read` ile bakıldı: duyuru kartında "Tarih aralığı: 04.12.2026 – 04.01.2027", yatay taşma yok, scrollWidth = clientWidth: 390/753/1265); önceki hâl `goruntu/duzeltme1/once/` (tur 1 doğrulamasında çekilen, etiketsiz). Müşteriden beklenenler satırı yerel çekim verisinde yok (bekleyen IBAN siparişi yok), etiket bileşen sayfası testiyle doğrulandı; ek: o satırın görüntüsü alınamadı.

| Kabul kriteri / kontrol listesi | Sonuç | Kanıt |
|---|---|---|
| 1 Not 1 bütün panel listeleri, envanter | ✓ | `not1-liste-sutun-envanteri.md` "Düzeltme 1" (sayfa dosyalarından grep); `ContentList.cshtml:73`, `_AwaitingCustomerList.cshtml:25`; testler `TheAnnouncementCard_SaysWhatItsDateRangeIs_T614`, `TheAwaitingCustomerList_…` |
| 2 Not 2 kategori hapı başlığı | ✓ | değişmedi; `StorefrontHomeAndCategoryTests` yeşil (191 içinde) |
| 3 Not 3 ödeme başlığı | ✓ | değişmedi; `CheckoutPageTests` yeşil |
| 4 Not 3 tarama | ✓ | değişmedi; `not3-legend-taramasi.md` |
| 5 Değişen ekran × 3 genişlik görüntü | ✓ | yukarıdaki görüntü satırı (kurumsal içerik 390/768/1280, bakıldı) |
| 6 Nöbetçi sınıf, tablo, erişilebilirlik | ✓ (hafif) | `StyledClassScanTests` 19/19, Unit TAM; `NarrowClassTests` chromium Scripted 6/6; tablo/erişilebilirlik koşuları bu turda değişmeyen koda dokunmadı (önceki tur: Wide 30/30, erişilebilirlik 39/39) |
| 7 Metin: yalnız not 1–3 için değişir | ✓ | `metin-karsilastirmasi.md` 6–7 (yalnız iki etiket); Unit TAM, Integration yeşil |
| 8 Para, stok, durum, akış, davranış aynı | ✓ | diff: iki `.cshtml` etiket metni, bir `const`, üç test dosyası, belgeler; işleyici/JS/veri/şema yok; `git diff -- '*.css'` boş |
| 9 Doğrulama Opus medium | — | yapım işçisi başlatmaz |
| Liste: Not 1 envanteri / kart | ✓ | yukarıdaki 1 ve 5 |
| Liste: Not 2, Not 3, tarama, üç genişlik, testler, metin, `09 §25` | ✓ | yukarıdaki 2–8; yeni adlar İngilizce (`DatesLabel`, test adı); yeni `@media` yok; güvenlik: etiketler sabit metin, kullanıcı verisi yok |
| `impl/sik-fail-nedenleri.md` son satırı ("Bütün X" envanteri sayfa dosyalarından, bileşenden değil) | ✓ | bu turda tam o yöntemle yapıldı |

## Doğrulama

| Alan | Sonuç |
|---|---|
| Doğrulama durumu | ✓ PASS — tur 2 (2026-12-20, head `8cd822bf`); tur 1 ✗ FAIL (head `1decbd9a`) |
| Bulgu sayısı | Tur 2: 0. Tur 1'in bulgusu (kurumsal içerik duyuru kartında etiketsiz tarih aralığı) düzeldi: çekimde "Tarih aralığı: 04.12.2026 – 04.01.2027" (390/768/1280), test `TheAnnouncementCard_SaysWhatItsDateRangeIs_T614` yeşil. Düzeltmenin eklediği "İstek tarihi:" etiketi (panel ana sayfası, Müşteriden beklenenler) K-1679 kapsamında: not 1 etiketi, `04` 9.3.6'nın "isteğin sebebi ve tarihi" sözüyle aynı. |
| Düzeltme gerekli mi | Hayır |
| Bloke-etmeyen not (K) sayısı | Tur 1: 1 (K1 → D-2041). Tur 2: 1 (K1 → D-2042: sipariş ayrıntısı başlığındaki tarih ve geçmiş satırları envanterde yok; liste kartı değil) |
| Validator kanıtları (tur 2) | Unit TAM 8520/8520; Integration ilgili sınıflar 182/182; firefox Scripted `NarrowClassTests` + `WideTableTests` 11/11, erişilebilirlik 39/39 (audit 1, scan 6, Cluster/Record/States 32); format temiz; dal CI run 50549104873 yeşil (E2E advisory dışında); kendi çekimlerim origin/main ve PR head, 390/768/1280, taşma yok; not 1 ve not 3 taraması kodda tekrarlandı (28 legend, tek ikileme ödeme adımında) |

## Altyapı Değişiklikleri

- **Şema/migration:** Yok
- **Config / ortam değişkeni:** Yok
- **Paketleme / dağıtım:** Yok
- **Yeni bağımlılık:** Yok

## Commit & PR

- **Branch:** `task/T614-uc-gorunus-notu`
- **Commit:** `e4d91f76` (iş), `d17c0633` (öz denetim ve rapor) , `23c26084` (düzeltme 1)
- **PR:** #627
- **CI:** işçi izlemez (yardımcı izler)
- **Post-merge run'lar:** *(doğrulayıcı doldurur)*

## Dış Varsayımlar

Dış varsayım: yok (yalnız görünüş; plan tier/paket/API varsayımı yok). Görüntü ortamı yerel (`impl/T611/ortam`, parça A).

## Known Limitations / Follow-up

| # | Kalem | Backlog ID | Neden ertelendi |
|---|---|---|---|
| 1 | Sipariş listesi orta sınıf satırında "Tarih:" etiketi tek satır tutuyor (768 px'te tarih 3 satır) | D-2039 | okunur, taşma yok; ölçü karşılanıyor, yalnız yükseklik |

## Notlar

- **Working tree (Adım -1):** temiz; `core.hooksPath` = `C:\projects\Shopfolio\scripts\git-hooks`.
- **Ana dal CI startup (Adım 0):** tamamlanmış son üç run success: `49454556030` (#622), `49440526988` (#621), `48891083976` (#618); `49454556097` (E2E advisory) sürüyor, iptal edilmiş ikisi (`49440526880`, `48891084072`) advisory E2E.
- **Ara aracın sapması:** `shots.js` olarak `C:/projects/Shopfolio-demo-bulgulari/araclar/shots.js` yerine ortam klasöründeki https'e ve parça portuna uyarlanmış `impl/T611/ortam/shots.js` kullanıldı (aynı araç; talimatın OKU.md'si).
- **Çekim yan etkisi:** tam sayfa çekimde ödeme sayfasının yapışkan özeti ve ekran dışı panel görselleri (`loading="lazy"`) çekimde üst üste/boş görünür; kusur değil (talimat ve T613 bakışı ile aynı).
- **Repo memory (bitiş kapısı 9):** `MEMORY.md`'ye dokunulmadı. T613'ün merge kaydı (squash `f8c55f02`, post-merge run'lar) bu dalda dolduruldu.
- **Görüntü yolu:** `C:/Users/teknodeveloper/.claude/helper-state/shopfolio/impl/T614/goruntu/{once,sonra}/`.  Düzeltme 1: `goruntu/duzeltme1/`.
