# T615 — CI advisory E2E'nin altı paralel işe bölünmesi (üç motor × betikli ve betiksiz yol)

**Faz:** F6 | **Durum:** ✓ Tamamlandı (doğrulama tur 1 PASS) | **Tarih:** 2026-12-20

> Taslağı yapım işçisi doldurdu; doğrulama chat'i finalize eder. Test seviyesi: hafif (K-1680) — tarayıcı testi ve E2E yerelde koşulmadı; asıl kanıt dalın CI koşusudur (altı işin sonucunu yardımcı okur).

## Yapılan İşler

- `.github/workflows/ci.yml` `e2e` işi (adı "8. E2E (advisory)") `strategy.matrix` ile `engine: [chromium, firefox, webkit]` × `path: [scripted, scriptless]` = altı paralel iş oldu; `fail-fast: false`, `timeout-minutes: 60`, `continue-on-error: true` kaldı, `ci-gate.needs` dışında.
- İş adı `8. E2E (advisory) ${{ matrix.engine }} ${{ matrix.path }}` (ör. `8. E2E (advisory) firefox scriptless`); artefakt adı `browser-observations-${{ matrix.engine }}-${{ matrix.path }}`.
- Motor ve yol, testin var olan ortam değişkenleriyle seçilir: iş `env` bloğunda `SHOPFOLIO_BROWSER_ENGINES` ve `SHOPFOLIO_BROWSER_PATHS` (`BrowserHost.cs` satır 49 ve 58 okur; test kodu değişmedi; yol karşılaştırması büyük/küçük harf duyarsız).
- `.github/ci-commands.env` `E2E_CMD`: `playwright.ps1 install --with-deps` artık yalnız işin motorunu kurar (`$SHOPFOLIO_BROWSER_ENGINES`; boşsa üç motor); erişilebilirlik kümeleri ve üç `dotnet test` çağrısı aynen kaldı. Yorum satırları güncellendi.
- `Docs/CI_CD_SETUP.md`: workflow tablosu, iş bağımlılıkları şeması, "E2E advisory'dir" paragrafı ve ortam değişkeni tablosu güncellendi.
- `e2e-main` (bloklayıcı) ve `ci-gate` değişmedi (yalnız `e2e-main` yorumuna "altı matris işi" notu).
- Kayıt: `STATUS_CHANGELOG.d/T615.md`, STATUS T615 satırı ⏳; "Son güncelleme" satırı, `STATUS_CHANGELOG.md` ve backlog sayacı dokunulmadı.

## Etkilenen Modüller / Dosyalar

- `.github/workflows/ci.yml`, `.github/ci-commands.env`, `Docs/CI_CD_SETUP.md`, `Docs/IMPLEMENTATION_STATUS.md` (T615 satırı), `Docs/STATUS_CHANGELOG.d/T615.md`, bu rapor. `.cs` değişmedi.

## Kabul Kriterleri Kontrolü

| # | Kriter | Sonuç | Kanıt |
|---|---|---|---|
| 1 | Altı paralel matris işi | ✓ (YAML); CI koşusu yardımcıda | `ci.yml:221` matrix, engine 3 × path 2 |
| 2 | `fail-fast: false`, `timeout-minutes` ≈ 60 | ✓ | `ci.yml:220`, `ci.yml:218` |
| 3 | `continue-on-error`, `ci-gate.needs` dışında | ✓ | `ci.yml:217`; `ci-gate.needs` `ci.yml:302-311` `e2e` yok |
| 4 | `e2e-main` ve `ci-gate` değişmez | ✓ | `git diff`: yalnız `e2e-main` üstündeki yorum satırı; iş ve `needs` aynı |
| 5 | İş adı motor ve yol | ✓ | `ci.yml:213` |
| 6 | Artefakt iş başına ayrı | ✓ | `ci.yml:251` |
| 7 | CI'da altı işin sonucu ayrı okunur | ✓ (doğrulayıcı) | run `50559136823` (head `074b8b61`): altı iş ayrı adla; chromium scripted `failure` 15 dk 23 sn, chromium scriptless `failure` 15 dk 21 sn, webkit scripted `failure` 25 dk 4 sn (advisory test kırmızısı, D-2046); firefox scripted/scriptless ve webkit scriptless 00:33Z'den beri sürüyor (60 dk sınırlı; D-2047). Günlükte `SHOPFOLIO_BROWSER_ENGINES`/`PATHS` ve test adlarında `(engine: "chromium", path: Scripted)` gibi doğru motor/yol |
| 8 | `CI_CD_SETUP.md` iş listesi | ✓ | `CI_CD_SETUP.md:13, 22, 28, 38` |
| 9 | Doğrulama Opus medium | ✓ (doğrulayıcı) | doğrulayıcı altı işin adını, sonucunu ve süresini `gh run view --json jobs` ve iş günlüklerinden okudu |

### Öz denetim (bitiş kapısı 2)

| Madde (kabul kriteri / KK) | Sonuç | Kanıt |
|---|---|---|
| KK1 matris 3 × 2, altı iş | ✓ | `ci.yml:221-224` (engine 3 değer, path 2 değer) |
| KK2 `fail-fast: false`, `timeout-minutes` | ✓ | `ci.yml:220`, `ci.yml:218` (60) |
| KK3 `continue-on-error`, kapı dışı | ✓ | `ci.yml:217`; `needs` listesi `ci.yml:302-311` |
| KK4 ana akış işi ve kapı aynı | ✓ | `e2e-main` işi `ci.yml:263-293` ve `ci-gate` gövdesi diff'te yok |
| KK5 iş adında motor ve yol | ✓ | `ci.yml:213` |
| KK6 iş başına ayrı artefakt adı | ✓ | `ci.yml:251` |
| KK7 CI'da altı işin adı/sonucu/süresi | ? | yardımcı `gh run view --json jobs` ile okur |
| KK8 `CI_CD_SETUP.md` iş listesi | ✓ | satır 13 (tablo), 22 (bağımlılık şeması), 28 (paragraf), 38 (değişken tablosu) |
| Aynı sayıyı/adı anan öteki yerler (sık FAIL 1) | ✓ | `grep "8. E2E (advisory)"`: `05 §8.3.11` ve `09` 2080/2180 ile `12` atıfları CI adımının genel adıdır (motor/iş sayısı anmaz), değişmedi; `ci-commands.env` yorumları güncellendi; `e2e-main` yorumu güncellendi |
| `E2E_CMD`'yi ayrıştıran testler (kümeler) | ✓ | `AccessibilityClusterTests` satır 148-153: `" \|\| rc=1;"` ile bölünür, `dotnet test` çağrı sayısı (3) ve filtre sınıfları aynı; kurulum parçası `dotnet test` içermez |
| Bekçi/tarama istisnası geniş (sık FAIL 3) | ✓ | tarama/bekçi istisnası eklenmedi |
| Advisory E2E son head sonucu (sık FAIL 128/132) | ? | bu task'ın konusu: sonucu CI'da yardımcı okur |

## Test Sonuçları

| Tür | Sonuç | Komut | Çıktı özeti |
|---|---|---|---|
| Unit (TAM) | ✓ | `dotnet test --project tests/Shopfolio.UnitTests/Shopfolio.UnitTests.csproj -c Release --no-build --filter-not-trait "Consistency=true"` | 7811 / 7811 geçti, 0 başarısız |
| Betik testleri | ✓ | `bash tests/scripts/run-script-tests.sh` | 4 dosya geçti |
| Integration / tarayıcı | — | hafif seviye (K-1680): yerelde koşulmadı | CI koşusu |
| Format | atlandı | `.cs` değişmedi | — |

## Doğrulama

| Alan | Sonuç |
|---|---|
| Doğrulama durumu | ✓ PASS — tur 1 (2026-12-20, head `074b8b61`) |
| Bulgu sayısı | 0 |
| Düzeltme gerekli mi | Hayır |
| Bloke-etmeyen not (K) sayısı | 2 (K1 → D-2046: advisory E2E'deki dört ürün testi kırmızısı; K2 → D-2047: D-1944 kapanış değerlendirmesi, firefox iki iş ve webkit scriptless sonucu) |
| Validator kanıtları | Unit TAM 8520/8520 (`--filter-not-trait Consistency=true` ile 7811 + Consistency 709 = 8520; yapım raporundaki 7811 süzgeç farkı); betik testleri 4/4; build `-warnaserror` 0 uyarı; dal CI run `50559136823`: zorunlu işler ve CI Gate yeşil, altı advisory iş ayrı adla, artefaktlar `browser-observations-<motor>-<yol>`; `e2e-main` ve `ci-gate` gövdesi diff'te değişmedi |

## Altyapı Değişiklikleri

- **Şema/migration:** Yok
- **Config / ortam değişkeni:** Var — CI işinde `SHOPFOLIO_BROWSER_ENGINES`, `SHOPFOLIO_BROWSER_PATHS` (var olan değişkenler)
- **Paketleme / dağıtım:** Yok
- **Yeni bağımlılık:** Yok

## Commit & PR

- **Branch:** `task/T615-ci-e2e-bolme`
- **Commit:** PR'da
- **PR:** #629
- **CI:** yardımcı izler
- **Post-merge run'lar:** *(validator doldurur)*

## Dış Varsayımlar

| # | Varsayım | Kanıt | Sonuç |
|---|---|---|---|
| 1 | Test iki ortam değişkenini okuyor, test kodu değişmeden motor/yol seçilir | `BrowserHost.cs:49` (`SHOPFOLIO_BROWSER_ENGINES`), `:58` (`SHOPFOLIO_BROWSER_PATHS`, `StringComparer.OrdinalIgnoreCase`) | ✓ |
| 2 | Altı işi aynı anda koşturan runner kapasitesi / dakika limiti | `gh repo view`: depo herkese açık (`isPrivate=false`), standart runner'lar herkese açık depoda ücretsiz | ✓ |
| 3 | Matris değeri iş adında ve artefakt adında kullanılabilir | GitHub Actions ifade söz dizimi (`matrix` bağlamı iş `name`, `env` ve `with` içinde geçerli) | ✓ (ilk CI koşusunda görülür) |
| 4 | Üç motor yerine tek motor kurulumu | `playwright.ps1 install --with-deps <motor>` (e2e-main'de `chromium` tek başına zaten kullanılıyor, `ci-commands.env` `E2E_MAIN_CMD`) | ✓ |

Ana dal CI başlangıç kontrolü: son tamamlanmış koşular `50555156250` success (T614), `49607995567` success, `49607995230` success; `50555156258` cancelled (aynı ref'te eşzamanlılık iptali, hata değil); plan PR'ının iki koşusu sürüyordu.

## Known Limitations / Follow-up

| # | Kalem | Backlog ID | Neden ertelendi |
|---|---|---|---|
| — | Yok | — | — |

## Notlar

- **Working tree (Adım -1):** temiz; `core.hooksPath=scripts/git-hooks`.
- **Ana dal CI startup (Adım 0):** yukarıda.
- **Repo memory (bitiş kapısı 9):** dokunulmadı.
- Erişilebilirlik kümelerine bölme (D-1736) korundu; artık motor başına koştuğundan Firefox için gerekli olup olmadığı CI sürelerine bakılarak sonra değerlendirilebilir (yeni kalem açılmadı).
