# T614 — Görsel giydirme sonrası üç küçük görünüş notu

**Faz:** F6 | **Durum:** ⏳ Devam ediyor (yapım bitti, doğrulama bekliyor) | **Tarih:** 2026-12-15

> Taslağı yapım işçisi doldurdu; doğrulama chat'i finalize eder. Kanıt klasörü: `Docs/TASK_REPORTS/T614/` (görüntü dosyaları depoya girmez; yerleri aşağıda).

## Yapılan İşler

- **Not 1 (panel kartında etiketsiz sayı):** `PanelTableColumn`'a `ShowsLabel` eklendi; birincil sütunun etiketi kartta ve orta sınıf satırında ikincil hücre gibi (`Başlık: değer`) çizilir (`panel-table__cell--labelled`, `admin.css`). Geniş sınıfta tablo başlığı söyler, etiket çizilmez (değişmedi). Boş hücre etiket çizmez (`data-empty`; dijital ürünün stoku). Etiketlenen: Ürünler/Stok, Siparişler/Tarih, İşlem izi/Tarih ve saat. Önce 11 tablonun liste × sütun envanteri çıkarıldı (`T614/not1-liste-sutun-envanteri.md`).
- **Not 3 (ikilenen ödeme başlığı):** `Checkout.cshtml` kutu başlığı (legend) `u-visually-hidden`; bölüm başlığı (h2) ekranda, grubun erişilebilir adı "Ödeme yöntemi" aynı. 28 legend'in taraması tek ikileme buldu (`T614/not3-legend-taramasi.md`).
- **Not 2 (kategori hapı başlığı):** `Index.cshtml` hapların üstüne görünür "Kategoriler" `<h3>`; liste adı aynı başlığa `aria-labelledby` ile bağlı (eski `aria-label` yerine; erişilebilir ad "Kategoriler" aynı). `storefront.css` grup ve başlık stili. Tek ve çok kategori hâli görüntülendi.
- Metin karşılaştırması: `T614/metin-karsilastirmasi.md` (değişen görünür metin yalnız bu beş yer).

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
| KK1 envanter: bütün listeler | ✓ | 5 bileşen kullanıcısı + 6 elle yazılmış tablo, hepsi envanterde |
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

## Doğrulama

| Alan | Sonuç |
|---|---|
| Doğrulama durumu | ✗ FAIL — tur 1 (2026-12-20, head `1decbd9a`) |
| Bulgu sayısı | 1 (S1, DÜŞÜK): kriter 1 `~ Kısmi` — kurumsal içerik listesinin (E-41, `Panel/ContentList.cshtml:73`) duyuru kartında tarih aralığı ("04.12.2026 – 04.01.2027") etiketsiz; liste envanterde yok |
| Düzeltme gerekli mi | Evet — duyuru kartının tarih aralığı etiketiyle okunur; envantere kurumsal içerik listesi (yedi grubun satırları) eklenir |
| Bloke-etmeyen not (K) sayısı | 1 (K1 → D-2041) |

## Altyapı Değişiklikleri

- **Şema/migration:** Yok
- **Config / ortam değişkeni:** Yok
- **Paketleme / dağıtım:** Yok
- **Yeni bağımlılık:** Yok

## Commit & PR

- **Branch:** `task/T614-uc-gorunus-notu`
- **Commit:** `e4d91f76` (iş), `d17c0633` (öz denetim ve rapor)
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
- **Görüntü yolu:** `C:/Users/teknodeveloper/.claude/helper-state/shopfolio/impl/T614/goruntu/{once,sonra}/`.
