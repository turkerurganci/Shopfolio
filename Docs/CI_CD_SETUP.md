# Shopfolio — CI/CD Setup Kılavuzu

**Son güncelleme:** 2026-11-03 (T04, T06, T09 değişiklikleri; F0 gate hijyeni D-23 (c))

> Workflow dosyaları sürüm kontrolündedir; **repo ayarları, secret'lar ve dal koruma kuralları platform arayüzünden/API'sinden manuel yapılır.** Bu doküman o manuel kısmın kaydıdır.

---

## 1. Workflow envanteri

| Dosya | Ne yapar | Tetikleyici |
|---|---|---|
| `.github/workflows/ci.yml` | 0. Guard → 1. Lint → 2. Build → 3. Unit → 4. Integration → 5. Contract → 6. Migration dry-run → 7. Paketleme → 8. E2E (advisory; 6 matris işi: motor × yol) → 8. E2E ana akış (bloklayıcı) → **CI Gate** | `pull_request` (**base filtresi yok**) + `push` (main) |
| `.github/workflows/publish.yml` | Ana dala merge sonrası ve sürüm etiketinde imaj yayınlama; yama etiketinde (`YAMA > 0`) imajdan önce `patch-migration-check` işi göç eklenmişse yayını düşürür (`migration-fix: K-<no>` istisnası; ilk etikette koşmaz) | `push` (main) + `push` etiketi `vX.Y.Z` + manuel |
| `.github/ci-commands.env` | Teknoloji-spesifik komutlar (SETUP.md §4) | — |
| `.github/ci-run.sh` | Adım çalıştırıcı + eksik komut kapısı | — |
| `.github/pull_request_template.md` | PR şablonu | PR açılınca |

### Job bağımlılıkları

```
lint → build → { unit, integration, contract, migration-dry-run, package, e2e (6 matris işi: motor × yol), e2e-main }
guard (yalnız push) ─┐
                     ├─► CI Gate  (tek toplu kapı — dal korumasında required)
tüm zorunlu job'lar ─┘
```

**E2E advisory'dir:** `continue-on-error` + `ci-gate.needs` dışında. T615 (K-1681) ile `e2e` işi tek iş olmaktan çıktı: `strategy.matrix` üç motor (`chromium`, `firefox`, `webkit`) × iki yol (`scripted`, `scriptless`) = altı paralel iş (iş adı `8. E2E (advisory) <motor> <yol>`, ör. `8. E2E (advisory) firefox scriptless`); `fail-fast: false` (biri takılsa ya da düşse öteki beşinin sonucu gelir), iş başına `timeout-minutes: 60` (hiçbiri 6 saate gitmez); motor ve yol testin okuduğu `SHOPFOLIO_BROWSER_ENGINES` ve `SHOPFOLIO_BROWSER_PATHS` ile seçilir (aşağıdaki tablo), her iş yalnız kendi motorunu kurar; görüntü artefaktı iş başına ayrı adla yüklenir (`browser-observations-<motor>-<yol>`). Altı iş de advisory kalır (`continue-on-error`, `ci-gate.needs` dışı). Buna karşılık E2E **harness kodu** lint/build adımlarında bloke-edicidir — harness çürümez, yalnız çalıştırma advisory'dir.

**E2E ana akış bloklayıcıdır (T608, KK7):** `e2e-main` işi (`E2E_MAIN_CMD`) boş kurulumdan raporlara uçtan uca akışı (`EndToEndFlowTests`) yalnız chromium'da koşar ve `ci-gate.needs` içindedir; kırılınca merge durur. Aynı sınıf `e2e` (advisory) işlerinde üç motorda da koşmaya devam eder. Gerekçe: tek motor iş süresini ve kararsızlığı sınırlar, motorlar arası fark advisory'de görünür; firefox/webkit bloklayıcı yapılırsa Firefox'un yük altındaki çökmesi (D-1736) merge'ü yanlış durdurur. İş ayni şablonla (`ci-run.sh` + `ci-commands.env` anahtarı + `ci-gate.needs`; §5 son madde) eklenmiştir; mevcut adımların adı ve sırası değişmedi.

**Test ortamı değişkenleri (T604, tek yer):** entegrasyon ve tarayıcı testlerinin okuduğu ortam değişkenleri aşağıdadır; başka yerde (ör. `.github/ci-commands.env` yorumu) bu tabloya atıf yapılır, ikinci liste tutulmaz.

| Değişken | Anlam | Boşsa |
|---|---|---|
| `SHOPFOLIO_TEST_DATABASE` | PostgreSQL 18 yönetici bağlantı dizesi (testler şablon veritabanı kurar) | Integration ve tarayıcı testleri çalışmaz |
| `SHOPFOLIO_BROWSER_ENGINES` | Virgülle ayrılmış motor adları (`chromium`, `firefox`, `webkit`) | Üç motor |
| `SHOPFOLIO_BROWSER_PATHS` | Virgülle ayrılmış yollar (`Scripted`, `Scriptless`); uzun bir motor geçişi iki çağrıda koşulur; CI'ın advisory E2E işleri (T615) motor ve yolu bu iki değişkenle seçer | İki yol |
| `SHOPFOLIO_BROWSER_CLUSTER` | Erişilebilirlik geçişinin kümesi: `audit` ya da `scan` (D-1736); küme yalnız kendi sınıflarını ve kendi ölçüt kaydı bölümlerini denetler, `SHOPFOLIO_BROWSER_OUT` altında kendi klasörüne yazar; bilinmeyen ad hatadır | Tüm geçiş (küme yok) |
| `SHOPFOLIO_BROWSER_OUT` | Gözlem ve ölçüt kaydı çıktı klasörü | Geçici klasörde `shopfolio-browser-observations` |
| `SHOPFOLIO_BROWSER_EXECUTABLES` | Bir motorun ikinci sürümü için çalıştırılabilir dosya: `chromium=<yol>\|firefox=<yol>` (D-1709) | Playwright'ın getirdiği sürüm |
| `SHOPFOLIO_TEST_BUNDLE_BUILD_TIMEOUT_SECONDS` | Göç demetinin derleme süre sınırı, saniye (D-1678) | 300 (5 dk); geçersiz değer de varsayılana düşer |

---

## 2. Eksik komut kapısı (önemli)

`.github/ci-commands.env` içindeki `SETUP_COMPLETE` bayrağı:

| Değer | Boş komut davranışı |
|---|---|
| `false` (kurulum dönemi) | ⚠ Uyarı + adım atlanır |
| `true` (kurulum bitti) | ✗ **FAIL** |

**Neden:** Hiçbir şey çalıştırmayan yeşil bir pipeline, bu playbook'un önlemek için var olduğu "yanıltıcı yeşil CI" defektinin ta kendisidir. Bir katman bu projede gerçekten yoksa komut yerine `NOT_APPLICABLE` yazılır — böylece "yok" kararı **açık** olur, sessiz kalmaz.

---

## 3. İlk kurulum adımları

### 3.1 Repo ayarları

- Actions izinleri: yayınlama workflow'u kullanılacaksa yazma izni açılır
- Fork PR'larının workflow çalıştırması: **kapalı** (secret sızıntısı önlemi)
- Merge stratejisi: **yalnız squash** · merge commit ve rebase kapalı
- PR başlığı/açıklaması varsayılan commit mesajı olarak kullanılır
- Merge sonrası dal otomatik silinir

**Uygulanan ayarlar (kurulum, 2026-08-11):**

```
$ gh repo edit turkerurganci/Shopfolio --enable-squash-merge \
    --enable-merge-commit=false --enable-rebase-merge=false --delete-branch-on-merge
$ gh repo view turkerurganci/Shopfolio --json squashMergeAllowed,mergeCommitAllowed,rebaseMergeAllowed,deleteBranchOnMerge
{"deleteBranchOnMerge":true,"mergeCommitAllowed":false,"rebaseMergeAllowed":false,"squashMergeAllowed":true}

$ gh api -X PUT repos/turkerurganci/Shopfolio/actions/permissions/fork-pr-contributor-approval \
    -f approval_policy=all_external_contributors
$ gh api repos/turkerurganci/Shopfolio/actions/permissions/fork-pr-contributor-approval
{"approval_policy":"all_external_contributors"}
```

> Fork PR onayı varsayılan olarak `first_time_contributors` geliyordu — repo public olduğu için bu, tanıdık olmayan her katkıcının workflow'u **otomatik** çalıştırabilmesi demekti. `all_external_contributors` ile dış katkıcıların tamamı manuel onaya bağlandı.
>
> Yayınlama yazma izni: `publish.yml`'in iş akışı düzeyindeki `packages: write` izni T04'ten beri iş akışındadır (deponun varsayılan iş akışı izni `read` kalır; izin iş akışında verilir). `PUBLISH_CMD` T06'da doldu; ilk sürüm etiketi T603'tedir (D-40 (a); T09 yerel referans kurulumda etiket basılmaz).

### 3.2 Secret'lar

| Secret | Ne için | Hangi task'ta gerekli olur |
|---|---|---|

### 3.3 Dal koruma rejimi

> **SETUP.md §3'te seçilen rejim buraya yazılır.**

**Seçenek A — Discipline-only** (platform dal koruması yok/ücretli):
- Lokal `scripts/git-hooks/` (3 katman)
- CI `0. Guard` job'u (server-side görünür uyarı)
- Manuel disiplin: her task → dal → PR → CI yeşil → validator PASS → squash merge
- Bu rejimin sınırı: **hook kurulmamış bir klonda koruma yoktur.** `install.sh` onboarding'in ilk adımıdır.

**Seçenek B — Sistem-enforced** (platform dal koruması aktif):

| Ayar | Değer | Gerekçe |
|---|---|---|
| PR zorunlu | ✅ | Direct push yasağı |
| Gerekli onay sayısı | **0** | Tek geliştirici + **validator chat ikinci gözdür**; 1 yapılırsa akış tıkanır. İleride işbirlikçi gelirse tek komutla artırılır. |
| Status check zorunlu | ✅ `CI Gate` | Tek toplu kapı |
| Dal güncel olmalı (strict) | ✅ | Stale merge engeli |
| Doğrusal geçmiş | ✅ | Squash ile uyumlu |
| Force push / silme | ❌ | Geçmiş koruması |

> **Not:** Sistem-enforced rejimde bile hook'lar **kalır** — bundled-PR ve kırık-CI kontrolleri platform korumasında yoktur.

> **Dış varsayım uyarısı:** Dal koruma özelliğinin mevcut plan/görünürlük kombinasyonunda kullanılabilir olduğu **kurulumda kanıtla doğrulanır** (00 §F.3). Bir referans projede bu varsayım implementasyon ortasında 403 ile çöktü ve rejim değişikliğine yol açtı.

---

#### Seçilen rejim: **B — Sistem-enforced** · karar 2026-08-11 (SETUP.md §3)

**Ön-uçuş kanıtı** — plan/görünürlük kombinasyonu ruleset'i destekliyor mu:

```
$ gh repo view turkerurganci/Shopfolio --json visibility,isPrivate,defaultBranchRef
{"defaultBranchRef":{"name":"main"},"isPrivate":false,"visibility":"PUBLIC"}

$ gh api repos/turkerurganci/Shopfolio/rulesets
[]                          <- HTTP 200. 403 YOK: endpoint bu repo icin erisilebilir.
```

**Uygulama kanıtı** — ruleset oluşturuldu ve geri okundu:

```
$ gh api -X POST repos/turkerurganci/Shopfolio/rulesets --input ruleset-main.json
id: 20666567 | name: "main protection (Rejim B)" | target: branch | enforcement: active

$ gh api repos/turkerurganci/Shopfolio/rulesets/20666567
enforcement    : active
bypass_actors  : 0 adet
rules          : deletion, non_fast_forward, required_linear_history,
                 pull_request, required_status_checks
required check : CI Gate   (strict: true)
onay sayisi    : 0
```

| Ayar | Beklenen (§3.3 tablosu) | Gerçekleşen |
|---|---|---|
| PR zorunlu | ✅ | `pull_request` kuralı aktif |
| Gerekli onay sayısı | 0 | 0 |
| Status check zorunlu | `CI Gate` | `CI Gate` |
| Dal güncel olmalı (strict) | ✅ | `strict: true` |
| Doğrusal geçmiş | ✅ | `required_linear_history` |
| Force push / silme | ❌ | `non_fast_forward` + `deletion` |

**Korunan dal:** `main` (`~DEFAULT_BRANCH` koşuluyla — dal yeniden adlandırılırsa koruma birlikte taşınır).

**`bypass_actors` bilinçli olarak boş:** repo sahibi dâhil kimse muaf değil. Admin muafiyeti bırakmak, Rejim B'yi kâğıt üstünde bırakır — hook'u bypass edebilen kişi sunucu tarafını da bypass edebilirdi.

**Hook'lar kaldırılmadı:** Layer 2 (kırık CI üstüne push) ve Layer 3 (bundled PR) kontrollerinin ruleset'te karşılığı yoktur; ikisi yalnız lokal hook'ta yaşar. Her yeni klonda `bash scripts/git-hooks/install.sh` çalıştırılmalıdır.

### 3.4 İmaj paketlerinin görünürlüğü (ilk yayından sonra, bir kez)

İmajlar GitHub Container Registry'ye `publish.yml` ile gider (`05 §8.2.5`, MK-11). Beklenen: sunucuların kimlik bilgisi olmadan çekebilmesi için paketler **açık** olmalıdır; açık paket yeniden özel yapılamaz (repo özel yapılırsa yeni paket adları ve salt okuma çekme belirteci gerekir — `05 §8.2.5`; K-981).

**Gözlem (T09 doğrulama tur 1, 2026-11-03):** `05 §8.2.5`'in ve T06 dış varsayımının "ilk yayın paketi özel doğurur" dediği bilgim tarihlidir ve tutmuyor: üç paket (`shopfolio-app`, `shopfolio-database`, `shopfolio-backup`) anonim belirteçle çekilebiliyordu (`65250d8…` manifesti HTTP 200). Bu yüzden "her paketi açık yap" adımı gereksizdir; adım **görünürlüğü doğrulamaktır**. Görünürlük T09'da değiştirilmedi.

Adım (ilk ana dal yayını bittikten sonra, repo sahibi; Actions günlüğünde "Publish artifacts" işinin özeti üç paketin özetini yazar):

1. GitHub'da repo sahibinin hesabında **Packages** sekmesini aç; üç paket görünür: `shopfolio-app`, `shopfolio-database`, `shopfolio-backup`.
2. Her paketin görünürlüğüne bak (**Package settings → Danger Zone**). Public ise bir şey yapma; Private ise **Change visibility → Public** yap.
3. Doğrula, kimlik bilgisi olmayan bir makineden: `docker logout ghcr.io; docker pull ghcr.io/<sahip>/shopfolio-app:<tam commit kimliği>` (üç paket için).
4. Sonucu `DEPLOY_RUNBOOK` ya da ilgili task raporuna işle. Açılış gerçek sunucuya ilk inişte, T603'te yapılır (`DEFERRED_BACKLOG.md` D-40 (b); T09 yerel referans kurulumda koşar, paketlerin görünürlüğünü değiştirmez); önce açılırsa CI'ın geri alma sınaması (`migration-dry-run.sh` 4. bölüm) ilk sürüm etiketinden sonra önceki imajı çekebilir.

Not: paket `org.opencontainers.image.source` etiketiyle repoya bağlıdır (`scripts/ci/publish-images.sh`); `GITHUB_TOKEN` yalnız bu repoya bağlı paketlere yazabilir.

---

## 4. Operasyonel notlar

### 4.1 Çalışma süresi

| Job | Tahmini süre |
|---|---|

### 4.2 Test filtreleme

Ayrım proje ve özellik (trait) iledir; komutlar `.github/ci-commands.env`'dedir:

- **Lint:** `UnitTests` projesinde `Consistency=true` özellikli testler (`--filter-trait "Consistency=true"`; eşitlik denetimleri, `UnitTests/Consistency/`).
- **Unit:** aynı proje, `Consistency` özellikli testler dışarıda (`--filter-not-trait "Consistency=true"`); eşitlik denetimleri iki kez koşmaz.
- **Integration:** `IntegrationTests` projesi, filtresiz; gerçek PostgreSQL 18 (`SHOPFOLIO_TEST_DATABASE`). Dönüş denetimi testleri için hizmet konteyneri `track_commit_timestamp = on` ile yeniden başlatılır (ci.yml 4. iş; yerel veritabanı `-c track_commit_timestamp=on` ile açılır).
- **Contract:** `NOT_APPLICABLE` (`05 §8.3.8`).

### 4.3 Eşzamanlılık

Aynı ref'e hızlı art arda push atılırsa yeni run öncekini iptal eder. **İptal edilen run `failure` sayılmaz** — son tamamlanmış run'a bakılır (hook Layer 2 ve bitiş kapısı bu ayrımı yapar).

---

## 5. Bakım

- Workflow değişiklikleri normal PR akışıyla yapılır (`infra:` veya `chore:` prefix'i, ayrı PR).
- Action sürümleri major sürümde sabitlenir.
- Yeni bir test katmanı eklendiğinde: `ci.yml` job'u + `ci-commands.env` anahtarı + `ci-gate.needs` listesi **birlikte** güncellenir.

## 6. Follow-up

| # | Konu | Hangi task | Ne yapılacak |
|---|---|---|---|
