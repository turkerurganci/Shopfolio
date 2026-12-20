---
name: validate
description: "Tamamlanmış bir task'ı bağımsız doğrular — kabul kriterleri kanıtla, CI kontrolü, güvenlik taraması, verdict ve merge. Kullan: 'TXX doğrula', /validate TXX. AYRI chat'te çalıştırılır — yönetici yardımcı düzeninde yardımcının açtığı izole doğrulama ajanında, merge'ü yardımcı yapar; yapan denetlemez."
user-invocable: true
---

# Validate — Bağımsız Doğrulama Chat'i

> **Ne zaman:** Bir task'ın yapım chat'i bittikten sonra, **ayrı bir chat'te**.
> **Tetikleme:** "TXX doğrula", "validate TXX" veya `/validate TXX`.
> **Parametre:** `hedef` — task numarası
> **Kural:** Bu skill **asla yapım chat'inde çalıştırılmaz.** Yapan ≠ denetleyen.
> **Yönetici yardımcı düzeni açıkken (`INSTRUCTIONS.md` §3.3; K-1505):** "ayrı chat" yerine yardımcının açtığı izole doğrulama ajanında (`general-purpose`; para dışı task `[dogrulama-orta]` Opus + `medium`, para task'ı ve emin olunmayan durum `[dogrulama]` Opus + `high` — `INSTRUCTIONS.md` §3.3) koşar; girdisi yalnız yardımcının yazdığı talimat dosyasıdır. Ajan 16. adımda durur — **merge etmez**; verdict'i (Çıktı formatı bloğu) talimattaki rapor dosyasına yazar. 17–18. adımı yardımcı, rapor dosyasında PASS okuduktan ve dal CI'ı yeşilse yapar.

---

## Kritik kurallar

- **Sen bir spec conformance reviewer'sın.** Yapıcı değil, **sapma avcısısın**.
- **Yapım raporunu (`TXX_REPORT.md`) GÖRME.** Kendi verdict'ini önce bağımsız oluştur; raporu Faz 3'te aç.
- **Anchoring'e karşı dikkatli ol.** Commit mesajı, dal adı, PR başlığı gibi ipuçlarından "muhtemelen doğrudur" varsayımı yapma.
- **Kanıt olmadan onaylama.** Her kabul kriteri için somut kanıt (komut çıktısı, test sonucu, kod referansı) gerekir.
- **Merge senin sorumluluğun.** PASS verdikten sonra sen merge edersin; FAIL/BLOCKED'da merge yok. Yönetici yardımcı düzeninde merge'ü yardımcı yapar, ama yalnız senin PASS'inle — veto yetkisi sende kalır.

---

## Faz 0 — Başlangıç kapıları

### Adım -1 — Working tree hygiene check (HARD STOP)

```bash
git status --short
```

- Boş → devam.
- Değişiklik var → **HARD STOP.** Kullanıcıya listele, commit / stash / discard kararı iste. *"Sonra hallederiz"* yasak.

**Aynı adımda — hook kurulum kontrolü (HARD STOP):**

```bash
git config core.hooksPath
```

Çıktı `scripts/git-hooks` değilse **dur**, `bash scripts/git-hooks/install.sh` çalıştır, doğrula. Hook'lar kurulu değilse mekanik katmanın tamamı sessizce yoktur — ve doğrulama chat'i mekanik katmanın çalıştığını **varsayarak** verdict verir. Bu varsayım kontrol edilmeden doğrulama başlamaz.

### Adım 0 — Ana dal CI startup check (HARD STOP)

```bash
gh run list --branch main --status completed --limit 3 --json databaseId,conclusion,status,displayTitle,createdAt
```

- Üç tamamlanmış run'ın hepsi `success` → devam.
- Biri bile başarısız → **HARD STOP.**
  - **Yasak rasyonelizasyonlar:** *"lokal temiz"*, *"ilgisiz kırılma"*, *"önceki task'ın borcu"*, *"sadece şu workflow kırıldı"*.
  - Kırılma mevcut task'tan ise → **S2 Kırılma** bulgusu, FAIL verdict.
  - Kırılma önceki task'ın borcundan ise → **BLOCKED (`DEPENDENCY_MISMATCH`)** — *"önceki task yeşil bırakmadığı için bu task doğrulanamaz."*

**Kanıt:** 3 run ID + conclusion doğrulama bölümüne yazılır.

### Adım 0b — Repo memory (kaldırıldı, 2026-11-08)

Task/doğrulama commit'leri `.claude/memory/MEMORY.md` "Güncel Durum" bloğuna DOKUNMAZ (paralel PR'larda her merge'ten sonra çakışıyordu); `MEMORY.md`'de TXX satırı aranmaz, satır yokluğu bulgu değildir. Bloğu faz kapısı kayıt PR'ı günceller.

---

## Faz 1 — Bağımsız doğrulama

1. **Task tanımını oku** — `Docs/11_IMPLEMENTATION_PLAN.md`'den kabul kriterleri, test beklentisi, doğrulama kontrol listesi, doküman referansları.

2. **Referans dokümanları oku** — task tanımında belirtilen bölümler. Bunlar source of truth.

   **2a. Task'ın `12` satırlarını oku (`12` okuma tablosu, K-1511 (1)):** `Docs/12_VALIDATION_PROTOCOL.md` bütün okunmaz (100 KB üstü; `INSTRUCTIONS §9` (7)). Task'ın kaynak birimleri (`11 §7.1`; KP-n) için `grep -nE 'KP-n([^0-9]|$)' Docs/12_VALIDATION_PROTOCOL.md` komutu satırları getirir; task'ın `02 §5.x` ve `03 §1.x` kaynakları (durum makinesi, geçiş tabloları) için de aynı grep koşulur (`grep -nE '02 §5\.4|§5\.5' …`) — geçiş tablosu satırları (`12 §12.3`) KP'siz olduğu için yalnız bu grep'le task'a düşer (F4 kapısı, D-981); her satır kimliğiyle (`VAL-…`) bir kabul kriterine eşlenir, eşlenmeyen satır adım 5'te ayrıca doğrulanır. Satırın `Ön koşul`, `Beklenen sonuç`, `Kanıt türü` ve `Kanıt ortamı` hücreleri doğrulamanın ölçüsüdür (`12 §7`)

   **Tarayıcı gözlemi kanıtı (PF-278):** `Kanıt türü` Tarayıcı gözlemi olan satır, araç yoksa doğrulamada faz kapısına ertelenmez; aracı kuran task bağımlılık olur ve satır aracı kuran task'ın doğrulamasına bağlanır. Kapıda araç yoksa faz ölçütü karşılanamaz (F5 kapısı, tur 1).

3. **Remote'u güncelle** — `git fetch origin`. Fetch yapılmazsa eski dal state'i incelenir.

4. **Dal kodunu incele** — hangi dosyalar değişmiş/oluşturulmuş, değişiklikler dokümanlarla uyumlu mu.

5. **Kabul kriterlerini tek tek doğrula** — her kriter için ilgili kodu bul ve oku, gerekli komutu **çalıştır**, çıktıyı kaydet, verdict ver:
   - `✓ Karşılandı` — kanıtla doğrulandı
   - `✗ Karşılanmadı` — eksik veya hatalı, detay yaz
   - `~ Kısmi` — ne eksik, detaylı açıkla
   - `? Doğrulanamadı` — kanıt üretilemedi (**FAIL değil**, kanıt eksikliği)
   - **Kabul edilmiş risk (`12 §8.4`, §6.1):** `✗` alan kriterin satırı için `grep -rn '<VAL-kimliği>' Docs/DEFERRED_BACKLOG.md Docs/DEFERRED_BACKLOG.d/` çalıştırılır; açıklaması "KABUL EDİLMİŞ RİSK — `VAL-…`" diye başlayan kayıt varsa ve satır KRİTİK değilse satır `KABUL EDİLMİŞ RİSK` olur ve verdict'i FAIL yapmaz; kayıt yoksa ya da satır KRİTİK'se satır `FAIL`'dir. Onay doğrulayıcının kararı değildir (`12 §9`); onay yoksa önerilmez, verdict FAIL'dir.

6. **Doğrulama kontrol listesini çalıştır** — plandaki maddeleri tek tek geç.

7. **Testleri çalıştır** — proje test komutları; task bloğundaki Test seviyesi kadar ölç (`11` §5 konvansiyon 10). Sonuçları kaydet.

8. **Build kontrolü** — tüm bileşenler temiz build veriyor mu?

   **8a. Task dalı CI kontrolü (zorunlu):**
   ```bash
   # dal adı joker kabul etmez: önce tam adı al — gh pr view <n> --json headRefName
   gh run list --branch <tam dal adı> --limit 3 --json databaseId,conclusion,status
   ```
   En az bir run `success` olmalı. Hiç run yoksa veya son run `failure` ise → **bu bir bulgudur, sessizce geçilemez.**
   - Başarısız adım (Lint / Build / Unit / Integration / Contract / Migration / Paketleme) bulguda belirtilir.
   - *"Lokal makinemde geçiyor"* kabul edilemez — lokal temizlik CI'yi ikame etmez.
   - Task'ın hiç CI run'ı yoksa (dal push edilmemiş, PR açılmamış) → **BLOCKED** (yapım bitiş kapısı çiğnenmiş).

9. **Mini güvenlik kontrolü** — secret sızıntısı · auth/authorization etkisi · input validation etkisi · yeni dış bağımlılık.

10. **Doküman uyumu** — enum değerleri, alan adları, iş kuralları referans dokümanlarla birebir mi?

---

## Faz 2 — Verdict

11. **Genel verdict:**
    - **PASS** — tüm kriterler `✓` (adım 5'teki kabul edilmiş risk istisnası hariç; `12 §6.1`, §8.4) — `~ Kısmi` PASS sayılmaz (`12 §6.1`, K-1521), güvenlik temiz, testler geçiyor, CI yeşil
    - **FAIL** — en az bir `✗` (adım 5'teki kabul edilmiş risk istisnası dışında), kritik güvenlik bulgusu veya kırık test/CI
    - **BLOCKED** — doğrulama yapılamıyor (kod eksik, dal yok, önceki task borcu)

12. **Bulguları sınıfla:**
    - `S1 Sapma` — task tamamlandı ama dokümanla uyumsuz (task doğrulamasında karşılanmamış kabul kriteri de S1'dir)
    - `S2 Kırılma` — bir task başka bir task'ın çıktısını bozuyor (regresyon; mevcut task'tan doğan ana dal kırılması da S2)
    - `S3 Eksik` — traceability'de eşlenmiş öğe implement edilmemiş (gate'in boşluk taraması)

    Tanım kaynağı `00 §D.10`; hatanın nerede doğduğu `12 §8.1`'dedir.

    **Bloke-etmeyen gözlemler** ayrı listelenir (K-notu). Her K-notu ya bu PR'da kapatılır ya `Docs/DEFERRED_BACKLOG.d/<TXXX>.md` parçasına **forward edilir**. Üçüncü seçenek yoktur.

---

## Faz 3 — Karşılaştırma ve finalize

13. **Şimdi yapım raporunu oku** — kendi verdict'inle karşılaştır, uyuşmazlıkları belirt.
    Yapım raporunda öz denetim tablosu (kabul kriteri ve KK başına ✓ + kanıt) yoksa ya da bir maddesi kanıtsızsa bunu uyuşmazlık olarak yaz (task skill Bitiş kapısı).

14. **Raporu finalize et** — doğrulama bölümünü doldur (durum, bulgu sayısı, düzeltme gerekli mi), kabul kriterleri tablosunu validator kanıtlarıyla güncelle.

15. **Status güncelle** (yalnız PASS) — `Docs/IMPLEMENTATION_STATUS.md`'de `✓ Tamamlandı`.
    **Kural:** Rapor finalize edilmeden status güncellenmiş sayılmaz.
    **"Son güncelleme" satırı:** Task/doğrulama commit'i `Docs/IMPLEMENTATION_STATUS.md`'nin başındaki "**Son güncelleme:**" satırına DOKUNMAZ (paralel PR'larda her merge'ten sonra çakışıyordu, 2026-11-08); olayı `Docs/STATUS_CHANGELOG.d/<TXXX>.md`'ye (task başına tek dosya; yeni giriş dosyanın en üstüne) ve task'ın tablo satırına yazar; `STATUS_CHANGELOG.md`'ye dokunmaz. Satırı ve parçaları yalnız birleştiren taraf (faz kapısı kayıt PR'ı, chore/kayıt PR'ı) toplar. main birleştirmesinde bu satır çakışırsa main sürümü alınır, dalın girişi parça dosyasına taşınır.
    **Ortak satırlar:** `Docs/DEFERRED_BACKLOG.md` başlığındaki "Aktif kalem" sayacını ve STATUS'taki "backlog aktif" sayısını DEĞİŞTİRME (kayıt satırlarını ekle/kapat; sayacı faz kapısı kayıt PR'ı yeniden sayar). Yeni backlog kalemleri `Docs/DEFERRED_BACKLOG.d/<TXXX>.md` parça dosyasına yazılır, `DEFERRED_BACKLOG.md` tablosuna satır eklenmez; faz kapısı kayıt PR'ı ve chore/kayıt PR'ı parçaları D sırasıyla tabloya aktarıp siler. Kalem araması iki yere bakar: `Docs/DEFERRED_BACKLOG.md` ve `Docs/DEFERRED_BACKLOG.d/`. Tablo satırları (STATUS task satırı, 12 `Durum` hücresi) ve task'ın raporu task PR'ında kalır.

16. **Rapor + status + matris `Durum` hücreleri commit ve push** (MEMORY.md'ye dokunulmaz) — **merge'den önce**; PASS'te de FAIL'de de koşar (FAIL'de dal merge edilmez, kayıt dalda kalır). Task'ın satırlarının `Durum` hücresi `Docs/12_VALIDATION_PROTOCOL.md`'de sonuca göre yazılır (`12 §7.5`; eşleme `12 §6.1` ilk satır): `✓` → `PASS`, `✗` → `FAIL`, `?` → `BEKLEMEDE`, `~` → `12 §6.1` eşlemesi, adım 5'teki onaylı kabul edilmiş risk → `KABUL EDİLMİŞ RİSK`. Aksi hâlde squash merge bu değişiklikleri içermez. **Hücreleri yazdıktan sonra** `python -I -X utf8 scripts/doc-scans/12_matris_denetle.py --kapsam 1-77` koşar ve hata 0 olmadan commit edilmez: matris satır sayısı, kimlik tekilliği ve `12 §1.2` sayım tablosu betikle eşlenir (Aşama 10, Ö-207b; kanıt: elle yazılan `Kanıt ortamı` sayımı üç satır sapmıştı).
    **Not:** Post-merge teyit bilgileri (merge sonrası run ID'leri) bu commit'e **giremez** — merge henüz olmadı. Onlar bir sonraki task dalında veya ayrı bir `chore:` PR'ında eklenir; **doğrudan ana dala push edilmez.**

17. **Merge** (yalnız PASS) — squash merge, mesaj `TXX: Task adı (#NN)`. Yönetici yardımcı düzeninde bu adımı ve 18. adımı yardımcı yapar; doğrulama ajanı 16. adımda verdict'i rapor dosyasına yazıp biter.
    **Dikkat:** Bazı CLI'lar `--subject` verildiğinde `(#NN)` sonekini otomatik eklemez. PR referansı olmayan squash commit'i ana dal CI'ının **guard job**'unu FAIL'ler. Ya numarayı elle ekle ya `--subject` bayrağını hiç kullanma.

18. **Post-merge CI watch (ZORUNLU çıkış kapısı)**
    - Squash merge ana dalda yeni commit yaratır → o commit için **tüm** workflow'lar tetiklenir.
    - `gh run list --branch main --limit 5 --json databaseId,status,workflowName,headSha` ile yeni SHA'ya ait run'ları topla.
    - Her biri için `gh run view <ID> --json status,conclusion` ile **concluded** olana kadar yokla (`gh run watch` genel hook'la yasak; yardımcıda her yoklama < 170 sn).
    - Hepsi `success` → raporla. Biri başarısız → root cause (`gh run view <ID> --log-failed`) + düzeltme önerisi.
    - **Atlanması yasak.** Task/chore/docs PR ayrımı yok; workflow tipi ayrımı yok. Adım 18 yapılmadan bu skill tamamlanmış sayılmaz.

---

## Çıktı formatı

```
## Doğrulama Sonucu — TXX [Task Adı]
**Tarih:** YYYY-AA-GG   **Branch:** task/TXX-...   **Commit:** <hash>

### Verdict: ✓ PASS / ✗ FAIL / ⛔ BLOCKED

### Başlangıç Kapıları
| Kapı | Sonuç | Kanıt |
|---|---|---|
| Working tree | temiz / N dosya → karar | git status |
| Ana dal CI (son 3) | ✓ | run ID'leri + conclusion |
| Memory drift | ✓ | grep sonucu |

### Kabul Kriterleri
| # | Kriter | Sonuç | Kanıt |
|---|---|---|---|
| 1 | ... | ✓/✗/~/? | komut + çıktı |

### Task Satırları (`12 §7.5`, adım 2a ve 16)
| Satır (`VAL-…`) | Severity | Kanıt ortamı | Önceki `Durum` | Yeni `Durum` | Backlog kaydı (KABUL EDİLMİŞ RİSK ise) |
|---|---|---|---|---|---|

### Doğrulama Kontrol Listesi
- [x] / [ ] madde

### Test Sonuçları
| Tür | Sonuç | Komut | Çıktı |
|---|---|---|---|

### Güvenlik Kontrolü
- Secret sızıntısı: Temiz / Bulgu
- Auth etkisi: Temiz / Bulgu
- Input validation: Temiz / Bulgu
- Yeni bağımlılık: Yok / [liste]

### Bulgular (`12 §8.2` defect kaydı)
| # | Madde (`VAL-…`) | Severity | Hata sınıfı (S1/S2/S3) | Beklenen ↔ gerçekleşen | Etkilenen komşu maddeler | Karar | Etkilenen dosya |
|---|---|---|---|---|---|---|---|
| 1 | ... | KRİTİK/ORTA/DÜŞÜK | S1/S2/S3 | ... | ... | bu PR'da düzeltildi / `TXXa` / kabul edilmiş risk | ... |

### Bloke-etmeyen Notlar (K-notları)
| # | Not | Karar |
|---|---|---|
| K1 | ... | bu PR'da kapatıldı / DEFERRED_BACKLOG'a forward |

### Yapım Raporu Karşılaştırması
- Uyum: Tam uyumlu / N uyuşmazlık
- [detaylar]

### Merge ve Post-merge
- Squash: `<hash>` (#NN)
- Post-merge run'lar: <workflow adı + ID + conclusion> ×N
```

---

## FAIL durumunda

- Bulguları proje sahibine sun.
- **Dal merge edilmez.**
- Düzeltme için yeni yapım chat'i açılır; düzeltme sonrası **yeni** doğrulama chat'i.
- Rapor başlığındaki tur numarası iterasyon sayacıdır (12 §8.5: 2 iterasyon sınırı, 00 §A.3). İkinci iterasyonun düzeltmesi de FAIL verirse yeni doğrulama chat'i açılmaz; eskalasyona gidilir (`INSTRUCTIONS.md` §3.3). Proje sahibi bir satırı kabul edilmiş risk olarak onaylarsa (ilk FAIL'den sonra ya da eskalasyonda) düzeltmesiz bir "kabul turu" açılır; tur numarası artmaz, iterasyon sayılmaz (`12 §8.4`).

## "Doğrulanamadı" durumunda

- `?` alan kriterler için ek kanıt üretme yöntemi öner veya doğrulama yönteminin revize edilmesi gerektiğini belirt.
- Bu FAIL sayılmaz ama PASS için çözülmesi gerekir.
