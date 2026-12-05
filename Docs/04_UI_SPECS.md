# Shopfolio — UI Specifications

**Versiyon: v0.68** | **Bağımlılıklar:** `02_PRODUCT_REQUIREMENTS.md`, `03_USER_FLOWS.md`, `10_MVP_SCOPE.md` | **Son güncelleme:** 2026-12-05

> **Aşama:** 3 — UI/UX Tasarım · **Rol:** Senior Product Designer / UX Architect
> **Traceability zorunlu: EVET** — §1 tamamlanmadan §4'e (ekran envanteri) geçilmez.
> **Düzey:** Wireframe — bilgi mimarisi ve etkileşim odaklı, pixel-perfect değil.

> **Aşama 1'den park edilen girdiler** — kaynak: [`PRODUCT_DISCOVERY_STATUS.md`](PRODUCT_DISCOVERY_STATUS.md) §2, mekanizma: K-36.
> Bu satırlar **talimattır, karar değildir** — bağlayıcı olan kaynak karardır; bu aşamada karara bağlanacak olan, talimatın nasıl uygulanacağıdır.
>
> - **K-06 · K-97 · Aktör envanteri:** Ekran × rol matrisi dört aktör üzerinden kurulur — ziyaretçi · misafir alıcı · üye müşteri · firma yöneticisi (`02 §1.3`). Yönetim tarafı **tek roldür** (çoklu kullanıcı, aynı yetki). Misafir alıcıyı K-97 ekledi ve K-06'nın *"üyeliksiz sipariş kararına bağlıdır"* diye açık bıraktığı envanteri kapattı; satır Aşama 2'nin çakışma taramasında hizalandı (2026-10-04).
> - **K-14 · K-574 · Firma kimlik bilgileri:** Firma tipine göre değişen zorunlu kimlik seti ve — firma ETBİS doğrulama bilgisini girdiyse — doğrulama bandı sitede **sürekli erişilebilir** olur; alan boşsa band görünmez (K-574). **Tam yerleşim bu dokümanın kararıdır** — hangi bilgi hangi ekranda ve hangi alanda görünecek. *Workshop'ta karara bağlandı (2026-10-04): K-747 — tam set her vitrin sayfasının altbilgisinde ve İletişim sayfasında, band bloğun yanında; yazımı 2.2.5, 3.1.21 ve 5.10.3'tedir.*
> - **K-27 · Ana sayfa kompozisyonu:** İki hazır düzen tasarlanır — **tanıtım öncelikli** ve **mağaza öncelikli**. Taban kural: her iki düzende de kurumsal tanıtım ile ürün vitrini ana sayfada **birlikte** bulunur; değişen yalnız ağırlık ve sıradır. Serbest sayfa kurgusu (page builder) kapsam dışıdır. *Workshop'ta karara bağlandı (2026-10-04): K-753 (blokların sırası), K-754 (ürün vitrininin içeriği), K-755 (kayıt sayıları); yazımı §5'tedir.*

> **Aşama 2'den park edilen girdiler** — kaynak: [`PRODUCT_DISCOVERY_STATUS.md`](PRODUCT_DISCOVERY_STATUS.md) §2, mekanizma: K-36 (yeri: §8.3 AK0-04).
> Bu satırlar **talimattır, karar değildir** — bağlayıcı olan kaynak karardır; bu aşamada karara bağlanacak olan, talimatın nasıl uygulanacağıdır.
>
> - **Dizin — Aşama 2 kararlarının bu dokümana devirleri:** karar kaydında K-647…K-718'in etki sütunlarında bu dokümanı gösteren otuz beş atıf (otuz beş karar) ve Kullanıcı Akışları'nın (`03`) gövdesinde bu dokümana iş bırakan cümleler [`CHECKPOINT_REPORTS/PHASE2_CONFLICT_SCAN.md`](CHECKPOINT_REPORTS/PHASE2_CONFLICT_SCAN.md) §6'dadır; etki sütununda yalnız doküman numarası taşıyan sekiz atfın işinin adını dizin verir. Bir iş yalnız `03`'ün gövdesinde yaşar, karar satırı yoktur: yeniden gönderilebilen e-postaların kapsamı ve firma bildirimlerinin "e-posta ulaşmadı" işaretinin biçimi (`03 §7.1.37`, §8.9.2, §10.1.2.2) — *workshop'ta karara bağlandı (2026-10-04): K-759, K-760, K-761; yazımı §2 ve §9'dadır*. Devir taraması (`checklists/document-stage.md` §4) buradan başlar; devrin evi karar satırıdır, dizin onu ikinci kez kaydetmez. Aşama 1'in dizini: `PHASE1_CONFLICT_SCAN.md` §6.

> **Yazım durumu (K-28, K-30, K-432; karar kaydı §10.1):** doküman UI/UX tasarım aşamasının **tek yazım turunda**, beş oturumda yazıldı — **yazım turu tamamlandı.** Girdi karar kaydı, bu dokümanın şablonu ve üst dokümanlardır — workshop'un sohbet geçmişi değil.
> - **1. oturum (2026-10-04, v0.6):** yazım konvansiyonları ve alt bölüm haritası (blok UI0; K-762, K-763) · §2 ortak bileşen kütüphanesi — tasarım tabanı ve yirmi bileşen (blok UI2) · §3 navigasyon haritası (blok UI3) · §4 ekran envanteri — 53 ekran, bir düşen kimlik (blok UI4; K-764). Yazımın bulduğu beş ekran kurgusu boşluğu karara bağlandı (K-765…K-769); üst dokümana dönen karar yoktur. §1 aynı PR'da envanterle hizalandı: E-48'in sekiz satırı E-44'e taşındı, altı satır E-38'i aldı (§1.1.2, §1.2).
> - **2. oturum** — iki parçaya bölündü (K-778). **2a (2026-10-04, v0.7):** §5.1…§5.15 — müşteri tarafının ilk on beş ekranı (E-01…E-15: vitrin, içerik, sepet, ödeme adımı, sipariş teyit ekranı, sipariş takibi girişi; blok UI5); 1a'nın 119 matris satırı tam metinle okundu ve on üç satır düzeldi (§1.2); yazımın bulduğu dokuz boşluk karara bağlandı (K-770…K-778), biri Ürün Gereksinimleri'ne ve MVP Kapsamı'na geri beslendi (K-774; §1.3). **2b (2026-10-04, v0.8):** §5.16…§5.28 — müşteri tarafının kalan on üç ekranı (E-16…E-28: sipariş sayfası, iptal ve gecikme feshi, cayma beyanı, ayıp talebi, üyelik ve hesap ekranları); §5 tamamlandı. 1a'nın 378 matris satırının tamamı yazım turunda tam metinle okundu; bu oturumda yirmi beş satır düzeldi (§1.2). Yazımın bulduğu sekiz boşluk karara bağlandı (K-779…K-786), biri Ürün Gereksinimleri'ne geri beslendi (K-786; §1.3). **Kısmi adet kararı (2026-10-04, v0.9):** proje sahibinin kararıyla iptal, cayma ve iadede müşteri adedi birden büyük kalemin kaç adedini işleme sokacağını seçer (K-787); açtığı detaylar K-788…K-795'tir. Ürün Gereksinimleri v0.60'a, Kullanıcı Akışları v0.16'ya, MVP Kapsamı v0.41'e ve Proje Vizyonu v0.33'e geri beslendi (§1.3). Bu dokümanda: adet alanı OB-12'nin varyantıdır (2.12.1.8 — yeni bileşen açılmadı) · E-16, E-17, E-18 ve E-19'un tanımları (5.16.5, 5.17.4–5.17.6, 5.17.8, 5.17.12, 5.18.4, 5.18.6, 5.18.7, 5.18.9, 5.18.12, 5.19.3, 5.19.4, 5.19.9) · §4'ün E-17, E-18, E-19 satırları. §3'ün geçişleri değişmedi; panelin adet yüzü (E-37) 3. oturumundur. Matrisin satır sayısı değişmedi (1.193). **3. oturum (2026-10-04, v0.10):** §9.1…§9.9 — panelin ilk dokuz ekranı (E-29…E-37: panel girişi ve şifre sıfırlama, davet kabulü, panel ana sayfası, ürün listesi ve ürün formu, kategori ağacı, kuponlar, sipariş listesi ve sipariş ayrıntısı; blok UI9); dokuz ekranın Kullanıcı Akışları'ndaki 364 kaynak satırı tam metinle okundu ve on bir matris satırı düzeldi (§1.2); yazımın bulduğu on iki boşluk karara bağlandı (K-797…K-808), üçü Ürün Gereksinimleri'ne ve Kullanıcı Akışları'na geri beslendi (K-805, K-806, K-808; §1.3). §3.4'e üç geçiş girdi (3.4.18…3.4.20); §2'nin "Kullanıldığı ekranlar" listeleri ve iki geçici hedefi madde numarasına çevrildi. **4. oturum (2026-10-04, v0.11):** §9.10…§9.25 — panelin kalan on altı ekranı (E-38…E-47, E-49…E-54: talepler ve iletişim talebi ayrıntısı, üye kaydı görünümü, kurumsal içerik, ana sayfa ve menü, marka, dört ayar ekranı, yönetici hesapları ve yöneticinin kendi hesabı, satış özeti, işlem izi, dışa aktarma, yönetici hesabının doğrulama ekranları; blok UI9); **§9 tamamlandı.** On altı ekranın 225 kaynak satırı okundu — Kullanıcı Akışları'nın ve MVP Kapsamı'nın satırları tam metinle — ve on sekiz matris satırı düzeldi (§1.2). 3. oturumun bir değiştirme betiğinin bozduğu altı satır — §2'nin beşi, §5.1'in Kaynak satırı — önceki sürümden ve 3. oturumun kaydındaki niyetten onarıldı. Yazımın bulduğu on beş boşluk karara bağlandı (K-809…K-823), üçü Ürün Gereksinimleri'ne geri beslendi (K-813, K-818, K-821; §1.3). §3.4'e iki geçiş girdi (3.4.21, 3.4.22); §2'nin "Kullanıldığı ekranlar" listeleri ve 9.2.5'in geçici hedefi güncellendi. **5. oturum (2026-10-04, v0.12):** §6 durum × rol matrisi — 53 ekranın her biri bir blok, 282 satır; sipariş sayfası (6.2.16) ve sipariş ayrıntısı (6.3.9) iki ekseni, kalemin kaydını ve `03 §1.11`'in kırk bir işleminin aralığını taşır (blok UI6) · §7 form ve validasyon envanteri — 42 form, 164 alan satırı; alan türlerinin ortak kuralları ve dokuz deneme limitinin formlardaki karşılığı 7.3'te (blok UI7) · §8 lokalizasyon etkileri — tek dil, Türkçenin biçimleri, uzun metnin yerleşimi (blok UI8). Ekran tanımlarının, §2'nin ve §5 ile §9'un girişlerinin doksan üç geçici hedefi madde numarasına çevrildi; alt bölüm haritası değişmedi. Çapraz denetim betikle koştu: §2'nin "Kullanıldığı ekranlar" listeleri ekran tanımlarıyla iki yönlü karşılaştırıldı ve altı bileşenin listesi düzeldi; §3'ün geçişleri ekranların giriş ve çıkış maddeleriyle iki yönlü karşılaştırıldı ve on üç ekranın ilk maddesi tamamlandı; atıf taramasında yeni metinde çözülmeyen atıf kalmadı; §1.2'nin sayıları değişmedi. Matrisin bulduğu dört eksik varyant ve yazımın bulduğu iki biçim boşluğu karara bağlandı (K-824…K-829); biri Kullanıcı Akışları'na geri beslendi (K-826; §1.3). **Yazım turu tamamlandı;** sıradaki adım kalite döngüsüdür — audit, deep review, cross-review.
>
> **Kalite döngüsü — audit ve deep review (2026-10-04, v0.13; K-431):** dokuz mercek iki dalgada (beş + dört) ve iki şüpheci; 109 bulgu — 74'ü uygulandı, 27'si iki şüphecinin önerisinden küçük olanıyla kısmen uygulandı, 8'i uygulanmadı (`Docs/AUDIT_REPORTS/04_AUDIT.md`, `04_DEEP_REVIEW.md`). On yedi karar (K-830…K-846; §1.3), altısı Ürün Gereksinimleri v0.63'e, ikisi ayrıca Kullanıcı Akışları v0.19'a geri beslendi. Sayılar: §3 123 geçiş (3.3.38, 3.3.39 girdi) · §6 283 satır (6.2.14.5 girdi) · §7 165 alan satırı (7.1.12.4 girdi) · matris 1.193 satır — iki satırın ekran hücresinden E-16 çıktı (§1.2). Sıradaki adım cross-review'dır.
>
> **Kalite döngüsü — cross-review 1. tur (2026-10-04, v0.14; K-847, K-848):** Codex CLI (`gpt-5.6-terra`), ciddiyet ölçüsüyle 1. turdan (K-847); girdi yalnız doküman ve şablonu. Tek parça çağrı `SONUÇ: TEMİZ` döndü; aynı istemle dört parçalı kontrol koşumu (K-848) dört bulgu getirdi — üçü KISMİ ve uygulandı, biri RET. Düzeltmeler iki yerin metnini hizalar: §1.1'in "Ekran" sütunu tanımı `02`'nin toplu satırlarını anar (§1.1.6, §1.1.9) · 2.13.2 sipariş listesinin bekleyen iş ve işaret süzgecini sayar (9.8.4) · 2.5.4 yeniden gönderimi müşteri bildirimleriyle sınırlar ve davetin yolunu yeni davet diye yazar (9.20.9). Yeni ürün kuralı yok; üst dokümana dönen karar yok. Rapor `Docs/CROSS_REVIEW_REPORTS/04_CROSS_REVIEW.md`. Sıradaki adım cross-review'ın 2. turudur.
>
> **Kalite döngüsü — cross-review 2. tur (2026-10-04, v0.15):** aynı istem ve iki koşum (K-847, K-848). Tek parça çağrı iki bulgu, parçalar 1 · 0 · 0 · 1 bulgu getirdi — ikisi KABUL, ikisi KISMİ, dördü de uygulandı. Düzeltmeler iki yerin metnini hizalar: §1.1.10'un `03 §7.1.37` satırı yeniden gönderimin firma bildirimlerini kapsamadığını yazar (2.5.4) · 6.3.1.2 ve 6.3.1.4 limit aşılınca girişin ve sıfırlama isteğinin engel kalkınca açıldığını yazar (7.3.3) · 9.9.18 "teslim edilemedi" işaretinin S11'e hangi koşulda geçtiğini yazar (`03 §8.2.7`) · 6.2.16.9 ve 6.2.16.10 "İptal edildi + Kısmen geri ödendi"nin bekleyen ve kalıcı hâlini ayırır (`03 §1.4.1` h; `02 §7.2.9`). Yeni ürün kuralı yok; üst dokümana dönen karar yok. Rapor `Docs/CROSS_REVIEW_REPORTS/04_CROSS_REVIEW_R2.md`. Sıradaki adım cross-review'ın 3. turudur.
>
> **Kalite döngüsü — cross-review 3. ve 4. tur (2026-10-04, v0.16):** aynı istem ve iki koşum (K-847, K-848). 3. turun iki bulgusu reddedildi ve doküman değişmedi (`04_CROSS_REVIEW_R3.md`). 4. turda tek parça çağrı bir, parçalar 1 · 0 · 1 · 2 bulgu getirdi — ikisi KABUL, biri KISMİ ve uygulandı, ikisi RET. Düzeltmeler iki yerin metnini hizalar: 2.12.3.1 kart hattında IBAN alanının tek istisnasını — sağlayıcıda gerçekleşmeyen kart iadesinde firmanın açtığı havale yolunu — yazar (2.12.3.2, 5.16.12; K-569) · konvansiyon 4 birincil düğmenin ekran başına en çok bir olduğunu yazar (§2.1.3; birincil düğmesi olmayan ekranlar) · 9.19.3 aydınlatma taslağının alıcı gruplarını kategori olarak zaten andığını yazar (`02 §3.1.5`). Yeni ürün kuralı yok; üst dokümana dönen karar yok. Rapor `Docs/CROSS_REVIEW_REPORTS/04_CROSS_REVIEW_R4.md`. Sıradaki adım cross-review'ın 5. turudur.
>
> **Kalite döngüsü — cross-review 5. tur ve etki yansıtma (2026-10-05, v0.17; K-849):** aynı istem ve iki koşum (K-847, K-848). Dört parça `SONUÇ: TEMİZ` döndü; tek parça çağrı bir bulgu getirdi ve reddedildi — 5.18.6'nın geri ödeme süresinin başlangıcı, 3. turun reddedilen bulgusunun dönüşü (K-491, K-721). Kabul edilen bulgu olmadığı için döngü K-849'un çıkış kuralıyla bu turda kapandı: **cross-review TEMİZ — beş turda.** Doküman bu turda değişmedi; değişiklikler etki yansıtmanındır: 5.4.10, 6.2.4.6 ve §1.1'in `03 §3.2.1.9` satırı daha önce alınmış dijital varyantın uyarısını `02 §3.12.9`'un tam metniyle yazar (K-236; audit'in IC-14 ve EKRAN-M-2 izi — Ürün Gereksinimleri v0.64, Kullanıcı Akışları v0.20, MVP Kapsamı v0.42 de hizalandı; §1.3) · Kaynak satırları (K-652'nin ikinci betiği, §2–§9): on üç yerde gövdede anılan Aşama 3 kararı Kaynak'a eklendi — 2.6, 6.1, 6.3.1.2, 6.3.3.5, 6.3.9.1, 6.3.9.27, 6.3.16.5, §7.2, §7.3, 8.2.9, 8.2.10, §9.5, §9.9. Rapor `Docs/CROSS_REVIEW_REPORTS/04_CROSS_REVIEW_R5.md`.
>
> **Aşama kapanışı — çakışma taraması (2026-10-05, v0.18; K-437'nin 3. adımı):** açık kalem yok; dokümanlar arası taramanın bulguları düzeltildi. Bir karar — **K-850:** veri toplayan girişlerin kapısına çerez politikasının yayını da girer (2.8.3, 5.10.12, 5.11.9, 5.20.10, 9.3.4, 9.10.11, 9.19.7, 9.19.10) — ve bu dokümanda şu hizalamalar: 5.28.3, 6.2.28.1, 9.25.2, §4.1 E-28 ve §4.2 E-54 (geri alma düğmesi — K-839) · 7.1.5.9 (K-833) · 3.1.19 (K-770) · 5.18.10, 5.19.6 (B-9'un kalemleri ve adetleri — K-790) · 6.2.16.24 (ayıp talebi — K-830) · §1.1'in sekiz F-1…F-4 satırı (K-760) ve altı özet hücresi — KP-14, `03 §8.1.1`, §8.8.2, §8.9.1, §9.3.6, §9.3.7 —, §1.2'nin E-31 sayısı (67 → 75). Geri besleme ve iç hizalamaların tablosu §1.3'tedir. Rapor `Docs/CHECKPOINT_REPORTS/PHASE3_CONFLICT_SCAN.md`. Sıradaki adım Aşama 3'ün checkpoint'idir.
>
> **Aşama kapanışı — checkpoint (2026-10-05, v0.19; K-437'nin 4. adımı; K-849'un devri):** iki salt okuma merceği özet cümle ile ekran tanımının ayrıştığı kalıbı dokümanın tamamında aradı — müşteri ve panel tarafı; kırk üç iç tutarlılık bulgusu düzeltildi: §2'nin bileşen kuralları ve kapalı listeleri (2.1.2, 2.1.4, 2.2.1, 2.2.2, 2.3.1.3, 2.4.2, 2.4.3, 2.5.1, 2.5.3.1, 2.5.6, 2.6.3, 2.6.4, 2.6.5, 2.7.1.2, 2.7.3.3, 2.8.3, 2.10.1, 2.12.2.2, 2.12.4, 2.12.7.5, 2.13.3, bileşen tablosu OB-06), ekranların giriş ve çıkışı ile §3 (3.3.12, 3.5.9, yeni 3.4.23; 5.1.1, 5.2.1, 5.15.1, 5.16.1, 5.19.1, 5.26.1, 5.27.1, 9.21.1, 9.25.1), §4'ün amaç cümleleri (E-28, E-36), §6 (yeni 6.2.13.14 ve 6.3.16.6; 6.1.3, 6.1.5.1, 6.2.16.9, 6.3.1.1–6.3.1.3, 6.3.16.1, 6.3.16.3, 6.3.19.1, 6.3.19.3) ve ekranların kendi maddeleri (5.4.16, 5.12.6, 5.14.9, 5.16.5, 5.16.12, 5.19.2, 7.1.7.1, 9.9.36, 9.22 ve §3.2'nin kapanış notu). Bir karar — **K-851:** içerik liste sayfası (E-07) sayfa başına 24 kayıt (2.13.3, 5.7.3). Matrisin `03 §3.2.1.8`–§3.2.1.9 satırlarından E-12 çıktı — iki uyarı ürün sayfasında sepete eklerken görünür, sepette görünmez (§1.2'de E-12 46 → 44). Yansıma kaçakları: §1.1'in otuz üç özeti (K-787, K-791, K-793, K-794, K-796, K-759…K-761, K-808, K-826, K-831, K-850), `02 §5.9` satırına müşterinin son adımı (K-732; §1.2'de E-17, E-18, E-25), 9.16.3 ve 9.19.3 (K-850). Kaynak satırları (betik 2): on iki yerde on dokuz atıf tamamlandı. Sayılar: §3 124 geçiş · §6 285 satır · §7 165 alan satırı. Geri besleme tablosu §1.3'te. Rapor `Docs/CHECKPOINT_REPORTS/CP03_PHASE3_CHECKPOINT.md`. Sıradaki adım Aşama 3'ün öğrenim terfisidir.
>
> **Aşama 3 kapanışı — arşiv işareti (2026-10-05, v0.20 — K-437'nin 6. adımı):** doküman **✓ Tamamlandı**; kapanış sürümü budur. Bu sürümde yalnız başlık notu ve dosya sonu dipnotu değişti — ekran tanımları ve tablolar v0.19 ile aynıdır. Öğrenim terfisi (K-852) ve `00` v1.0.5 (K-853) bu dokümana dokunmadı; sorulmadan kaydedilen kırk ⚠ karar proje sahibine gösterildi, itiraz yok (K-854). Karar kaydında Aşama 3'ün kayıtları salt okunurdur; bu dokümanın dayandığı Aşama 3 kararlarının otoriter kaynağı artık bu doküman ve geri beslendiği Ürün Gereksinimleri, Kullanıcı Akışları, MVP Kapsamı ve Proje Vizyonu'dur (`PRODUCT_DISCOVERY_STATUS.md` başlık notu; K-647, K-652). Sonraki aşamalara devir: `PRODUCT_DISCOVERY_STATUS.md` §11.

> **Aşama 4 — Teknik Mimari workshop'unun 2. oturumunun geri beslemesi (2026-10-16, v0.21 — K-652, K-857):** iki karar bu dokümana işlendi; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-904:** e-postayla gelen bağlantının açılması işlem yapmaz — E-21'in ve E-54'ün yeni adres iniş ekranının geçerli hâlinde önce doğrulama adımı ve işlemin adını taşıyan tek düğme gelir (E-28'in K-839 kalıbı): 5.21.2, 5.21.3, 5.21.7, 5.21.9, 9.25.2, 9.25.4, 9.25.8, matrisin 6.2.21.1, 6.2.21.5 ve 6.3.25.3 satırları ve 6.2.21'in giriş cümlesi, §3'ün 3.5.4 satırı, §1.1.2'nin ve §4.1–§4.2'nin E-21 ve E-54 satırları, §1.1'in `03 §9.1.4` ve §9.3.5 satırlarının özeti, 5.21 ve 9.25'in Kaynak satırları. **K-888 (proje sahibinin kararı):** §1.1'in KP-75 ve `02 §3.34.8` satırlarının özeti sıfır kayıp kuralının tek istisnasını anar. Matrisin satır sayısı ve dağılımı değişmedi (1.193). Geri besleme tablosu karar kaydının §12.4'ündedir.

> **Aşama 4 — Teknik Mimari workshop'unun 3. oturumunun geri beslemesi (2026-10-16, v0.22 — K-652, K-857):** bir karar bu dokümana işlendi; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-916:** §1.1'in `03 §4.1.42` satırının özeti sistem kayıtlarının imhasını da anar — Z-40 giriş kaydıyla birlikte sistem kayıtlarını kapsar (`02 §4.2`). Ekran değişmez: kayıtlar panelde görünmez (K-687). Matrisin satır sayısı ve dağılımı değişmedi (1.193). Geri besleme tablosu karar kaydının §12.4'ündedir.

> **Aşama 4 — Teknik Mimari'nin kalite döngüsünün geri beslemesi (2026-10-16, v0.23 — K-652, K-857):** iki karar ve bir kararın yansıması bu dokümana işlendi; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-939:** §1.1'in KP-75 ve `02 §3.34.8` satırlarının özeti — bir dakika aktarım çalışırken geçerlidir; aktarım durmuşken pencere aktarımın durduğu ana kadar uzar (kalan risk). Ekran değişmez. **K-940:** yeni panel işareti "geri ödeme sonucu bekleniyor" — 2.5.3.7 (işaretler "yedi"), 9.8.5, 9.9.4 ("beş işaret"), 6.3.9.30; sipariş ayrıntısında işaretin uyarısının altında "Gerçekleşmedi olarak işaretle" — onay istemez (2.4.2), işlem izine yazılır, sorguyu durdurur (9.9.24; 6.3.9.19 ve 6.3.9.8, 6.3.9.10'un işlem listeleri); işaretten sonra gelen başarılı sonucun ödeme kaydındaki kalıcı uyarısı (9.9.8); ana sayfanın uyarısı ve sayacı (2.5.5, 9.3.3, 9.3.5, 3.4.3, 6.3.3.5); bütçe (9.9.35); sonuç beklenirken yanlış iptal düzeltilmez (9.9.31, 6.3.9.10 — `02 §10.4.6`). §1.1'e `03 §1.7.3.7` satırı girdi ve dokuz satırın özeti hizalandı; matris 1.194 satırdır — 1.031 eşlendi · 163 ekran dışı (§1.1.1, §1.2). **K-885'in yansıması:** 9.5.23, 6.3.5.1 ve 7.2.4.7 — yeni ürünün formunda stok kodu alanı boştur ve ad girilince sistemin önerisiyle dolar; ad boşken öneri gelmez. Geri besleme tablosu Teknik Mimari'nin başlık notundadır (K-857).
>
> **Aşama 4 — Teknik Mimari'nin kalite döngüsünün çok kritik sorusu: elektronik ticaret kayıtlarının on yıllık saklaması (2026-10-17, v0.24 — K-652, K-857):** proje sahibinin kararı bu dokümana yansıdı; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-951:** 9.9.12 — sipariş ayrıntısının e-posta geçmişi gönderim kaydının süresince (Z-43) durur; ödemesi hiç alınmamış siparişte üç yıldan sonra satırların adresi boştur. Ekranın düzeni ve matrisin satırları değişmez — `03` 4.1.32, 4.1.37 ve 4.1.39'un özetleri sürenin değerini taşımaz. Geri besleme tablosu Teknik Mimari'nin başlık notundadır (K-857).
>
> **Aşama 4 — Teknik Mimari'nin kalite döngüsünün geri beslemesi: Google ile yeniden doğrulamanın tazeliği (2026-10-17, v0.25 — K-652, K-857):** bir karar bu dokümana işlendi; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-968:** Google ile yeniden doğrulama yalnız yeniden doğrulamanın başlatıldığı andan sonraki bir Google girişini kabul eder — Google'da açık oturum varsa akış şifre sormadan döner ve bu dönüş yeniden doğrulama sayılmaz. 5.24.7 Google ile doğrulamanın tutmadığı hâli yazar — giriş taze değil ya da Google'ın verdiği e-posta hesabınkiyle eşleşmiyor (Teknik Mimari `05 §6.1.5`'in var olan kuralı) —: ekran sebebini söyler, Google'da yeniden giriş yapıp tekrar denemenin ve şifre belirlemenin yolunu gösterir; matrisin 6.2.24.5 satırı bu hâli kapsar, §5.24'ün ve §6.2'nin Kaynak satırları K-968'i anar. Matrisin satır sayısı ve dağılımı değişmedi — `03 §9.2.6` ve §10.1.3.2'nin özetleri tazeliği taşımaz. Geri besleme tablosu Teknik Mimari'nin başlık notundadır (K-857).
>
> **Aşama 4 — Teknik Mimari'nin etki yansıtması: Kaynak satırları (2026-10-17, v0.26 — `cross-review` skill'i Faz 5 madde 4):** Teknik Mimari'nin cross-review'ı kapanırken Kaynak satırı betiği bu dokümanda gövdede anılan ama bölümün Kaynak satırında olmayan üç Aşama 4 atfı buldu — §3.4 (K-940, 3.4'ün tablosundaki kart iadesi uyarıları), §3.5 (K-904, doğrulama bağlantısının açılması) ve §6.3 (K-904, matrisin doğrulama bağlantısı satırı); üç Kaynak satırı tamamlandı. Kural ve metin değişmedi; ✓ durumu korunur, kalite döngüsü yeniden açılmaz.
>
> **Aşama 4 — Teknik mimari aşamasının kapanışının çakışma taramasının geri beslemesi (2026-10-17, v0.27 — K-652, K-857):** karar yok; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-904'ün yansıması:** izlenebilirlik matrisinin `03 §9.1.5` satırının özeti — doğrulanmamış kaydın silinmesinin koşulu bağlantının açılmaması değil hesabın doğrulanmamasıdır (Kullanıcı Akışları v0.27). Rapor `CHECKPOINT_REPORTS/PHASE4_CONFLICT_SCAN.md`; geri besleme tablosu Teknik Mimari'nin başlık notundadır.
>
> **Aşama 4 — Teknik mimari aşamasının kapanışının checkpoint'i (2026-10-17, v0.28 — K-437'nin 4. adımı; K-652):** karar yok; var olan kararların eski kalan yüzleri hizalandı; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-904'ün yansıması:** doğrulama bağlantısının iniş ekranında (E-21) ve yöneticinin yeni adres doğrulamasında (E-54) düğme sürerken ikinci kez basılamaz ve sonucu belirsiz kalırsa ekran "işlem yapılmadı" demez — bağlantı yeniden açılınca sonucu söyler (5.21.12, 9.25.11; 2.7.3.3'ün sayımı ve istisnaları); §2.7'nin ve §4'ün Kaynak satırları K-904'ü alır. **K-839'un yansıması:** §1.1.2'nin E-28 satırı — değişiklik tek düğmeyle geri alınır, yeni şifre sıfırlama bağlantısıyla kurulur (§4.1'in satırıyla aynı). **K-940'ın yansıması:** matrisin `03 §2.8.4.3` ve §8.3.3.5 satırlarının özeti — sonucu bilinmeyen kart iadesinde yeniden deneme ve havale yolu sonuç gelene ya da yöneticinin "gerçekleşmedi" işaretine kadar kapalıdır. **K-968'in yansıması:** 5.24.7 — Google ile doğrulama, girişin anı eski olduğunda da hiç verilmediğinde de tutmaz. Matrisin satır sayısı ve dağılımı değişmedi. Rapor `CHECKPOINT_REPORTS/CP04_PHASE4_CHECKPOINT.md`; geri besleme tablosu Teknik Mimari'nin başlık notundadır.
>
> **Aşama 5 — Veri modeli aşamasının izlenebilirlik matrisinin geri beslemesi (2026-10-17, v0.29 — matrisin 2b oturumu; K-652, K-994):** bir kararın yansıması; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-1008 (GAP-13, (2) — ⚠ öneriyle kaydedildi):** adres düzeltmesinde eski ve yeni adres siparişin adres geçmişinde durur (`02 §10.4.2`) — E-37'nin (8). bölümü geçmişi adreslerin altında gösterir (9.9.10), adres düzeltmesinin sonucu geçmişin satırıdır (9.9.31), geçmiş boşken görünmez (9.9.40) ve müşteri sayfasında yoktur (5.16.10). K-1006 (sözlüğün on üç terimi) ve K-1007 (donmanın iki istisnası) ekranların metnini değiştirmedi — işaretlerin ve kayıtların adları sözlükle aynıdır. Matrisin satır sayısı değişmedi (1.193). Geri besleme tablosu Veri Modeli'nin `06 §1.3`'ündedir (K-994).
>
> **Aşama 5 — Veri modeli aşamasının workshop'unun geri beslemesi (2026-10-17, v0.30 — workshop 1; K-652, K-994):** üç kararın yansıması; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-1013:** 7.3.2.9 — yüzde alanları en çok iki ondalık taşır (tek ölçek yüzdedir); KDV oranı ve varsayılanı sıfır ya da büyük, %100'den küçüktür — aralık yazılı değildi. **K-1016 (⚠ öneriyle kaydedildi):** 8.2.10 — kimlik karşılaştırması (e-posta, kupon kodu, stok kodu) Türkçe dönüşüm kuralını kullanmaz, "I", "İ", "ı" ve "i" aynı harf sayılır; stok kodunun tekilliği de harf ayrımsızdır (`02 §3.3.4`). **K-1018 (⚠ öneriyle kaydedildi):** 7.2.4.13 — ölçü biriminin listesi `02 §3.8.5`'tedir; net miktar en çok üç ondalıklıdır. Ekranların yapısı ve matrisin satır sayısı değişmedi (1.193). Geri besleme tablosu Veri Modeli'nin `06 §1.3`'ündedir (K-994).

> **Aşama 5 — Veri modeli aşamasının workshop'unun 2. oturumunun geri beslemesi (2026-10-17, v0.31 — workshop 2; K-652, K-994):** dört kararın yansıması; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-1019 (proje sahibinin kararı) ve K-1020 (öneriyle kaydedildi):** 7.2.4.13, 9.5.5, 9.5.6, 9.5.21 — ölçü birimi ürün formunun fiyat etiketi bölümünde, net miktar varyant tablosunun sütunudur; birim seçiliyse her varyantın net miktarı zorunludur; 5.4.4 — birim fiyat seçilen varyantınkidir. **K-1023 (öneriyle kaydedildi):** 7.2.4.12, 9.5.6 — üretim yeri ülke listesinden seçilir; 2.12.5.3 — tarih aralığının sınırları. **K-1027 (⚠ öneriyle kaydedildi):** 5.16.9, 9.9.13 — iki belge müşterinin onay anındaki adını, adresini ve e-postasını gösterir; 9.19.4, 6.3.19.3 — üretilen metnin sürümü ürünle gelen şablon değişince de artar. Ekranların yapısı ve matrisin satır sayısı değişmedi. Geri besleme tablosu Veri Modeli'nin `06 §1.3`'ündedir (K-994).

> **Aşama 5 — Veri modeli aşamasının kalite döngüsünün audit'inin geri beslemesi (2026-10-18, v0.32 — audit; K-652, K-994):** beş kararın yansıması; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-1075 (⚠ öneriyle kaydedildi):** 2.12.3.1, 2.12.3.2, 5.16.4, 5.16.12, 9.9.24 — iptal edilmiş siparişe geç gelen ödemenin kart iadesi gerçekleşmeyip firma havale yolunu açtığında IBAN alanı sipariş sayfasının müşteriden beklenen bölgesinde, sipariş düzeyinde açılır — geri ödeme kaleme bağlı değildir (`02 §6.2.16`, §7.2.8). **K-1080 (⚠ öneriyle kaydedildi):** 5.21.8 — yeni adres o arada doğrulanmış başka bir hesabın adresi olmuşsa bağlantı geçersizdir ve ekran adresin başka bir hesaba ait olduğunu söyler; adresi tutan doğrulanmamış bekleyen kayıt doğrulamayı durdurmaz (`02 §3.13.14`). **K-1085 (öneriyle kaydedildi):** 9.2.4 — adres davetten sonra bir yönetici hesabının adresi olmuşsa davet geçersizdir ve hesap açılmaz (`02 §10.2.6`). **K-1095 (⚠ öneriyle kaydedildi):** 9.9.11, 6.3.9.9 — siparişin kişisel verisi imha edilmişse iç not alanı kapalıdır; not imha edilene kadar yazılır (`02 §10.4.7`). **K-1103 (öneriyle kaydedildi):** 9.13.4 — içeriğe bağlanan ürünler formda seçim sırasıyla listelenir ve vitrinde bu sırayla görünür; ayrıca sıralanmaz (`06 §4.53`). §2.12'nin, §5.16'nın, §5.21'in, §6.3'ün, §9.2'nin, §9.9'un ve §9.13'ün Kaynak satırlarına atıflar eklendi. Geri besleme tablosu Veri Modeli'nin `06 §1.3`'ündedir (K-994).

> **Aşama 5 — Veri modeli aşamasının kalite döngüsünün deep review'ının geri beslemesi (2026-10-18, v0.33 — deep review; K-652, K-994):** kararların yansıması; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-1105 (⚠ öneriyle kaydedildi):** 9.9.22 — kalemde açık "mal dönmedi" kapanışı varsa tutar bazlı geri ödemenin formunda kapanış da seçilir ve geri ödeme ona bağlanır (`02 §10.4.9`). **K-1108 (öneriyle kaydedildi):** 2.5.3.4, 2.6.2 ve 9.3.6 — "IBAN bekleniyor" listesinde iptal edilmiş siparişe geç gelen ödemenin geri ödemesi sipariş satırıyla görünür, kalemin adı yerine "geç gelen ödemenin geri ödemesi" yazar ve süre sayacı olmayan satırlar arasında sayılır (`02 §7.2.8`, §10.6.1). **K-1117 (⚠ öneriyle kaydedildi):** 5.25.6 — hesaba bağlanmış Google girişi e-posta değişikliğinin doğrulanmasında da sistemce kalkar (`02 §3.13.7`, §3.13.14). §5.25'in, §9.3'ün ve §9.9'un Kaynak satırlarına atıf eklendi. Geri besleme tablosu Veri Modeli'nin `06 §1.3`'ündedir (K-994).

> **Aşama 5 — Veri modeli aşamasının etki yansıtmasının geri beslemesi (2026-10-18, v0.34 — etki yansıtma; K-652, K-994):** iki notun yazımı ve kararların atlanmış yüzleri; ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-1130 (öneriyle kaydedildi):** yeni 2.12.8.7 ve 7.3.2.18 — bir günden uzun açık tutulan form gecelik imhada silinmiş yüklemeyle kaydedilmez; alan mesajı yeniden yüklemeyi ister, girdiler korunur (K-1100) · 9.11.3, 9.11.8, 6.3.11.1 — yeniden açılmış Açık talepte son kapatılış tarihi ve sürenin ondan işlediği görünür; yeniden açma süreyi durdurmaz (K-1099) · 6.3.2.2, 9.2.9, 9.20.4 ve matrisin `03 §1.10.7` satırı — davet kabuldeki adres çakışmasıyla da geçersizleşir (K-1085) · 6.3.9'un girişi, 9.9.38 ve matrisin `03 §1.11.27` satırı — iç not siparişin kişisel verisi imha edilene kadar (K-1095) · matrisin yanlış iptal düzeltmesi iki satırı — varyantı silinmiş kalem ayırma istemez (K-1091) · 7.2.13.2 — kapanışın seçimi (K-1105) · 9.9.4, 9.9.21 — geç gelen ödemenin geri ödemesi siparişte durur (K-1075) · 2.12.1.8 — adet alanının varsayılanı o işleme açık adettir (K-1077). **K-1131 (öneriyle kaydedildi):** 9.9.21 — geç gelen ödemenin geri ödemesinde "havale gerçekleşmedi" siparişi "IBAN bekleniyor"a döndürür. §2.12.8'in, §7.2'nin, §9.9'un (kapanmamış parantez düzeltildi) ve §9.11'in Kaynak satırlarına atıf eklendi. Geri besleme tablosu Veri Modeli'nin `06 §1.3`'ündedir (K-994).

> **Aşama 5 — Veri modeli aşamasının çakışma taramasının geri beslemesi (2026-10-18, v0.35 — çakışma taraması; K-652, K-994):** ✓ durumu korunur, kalite döngüsü yeniden açılmaz. **K-1134 (⚠ öneriyle kaydedildi):** 5.25.11 ve 6.2.25.5 — e-posta değişikliği isteği anındaki denetim yalnız doğrulanmış müşteri hesabını sayar; adresi tutan doğrulanmamış bekleyen kayıt isteği durdurmaz. Geri besleme tablosu Veri Modeli'nin `06 §1.3`'ündedir (K-994).

> **Aşama 5 — Veri modeli aşamasının checkpoint'inin geri beslemesi (2026-10-18, v0.36 — checkpoint; K-652, K-994):** ✓ korunur, kalite döngüsü yeniden açılmaz. **K-1077:** 5.17.4, 6.2.17.4, 9.9.20 — gecikme feshi işleme açık adetlere düşer. **K-1075, K-1108:** 3.5.3 (B-14), 6.2.16.18 ve matrisin `03 §1.7.3.4`, `03 §1.11.31` satırları — kalemsiz istekte IBAN alanı ve işaret siparişte. **K-791:** matrisin `03 §1.4.4.4` satırı — kupon hakkı iptal ya da iadeyle döner. Rapor `CHECKPOINT_REPORTS/CP05_PHASE5_CHECKPOINT.md`.

> **Aşama 6 — API tasarımı aşamasının yazım turunun 3a oturumunun geri beslemesi (2026-10-18, v0.37 — yazım 3a; K-652, K-1147):** bir kararın yansıması; ✓ korunur, kalite döngüsü yeniden açılmaz. **K-1192:** 9.11.12 ve 6.3.11.3 — saklama süresinin sonunda imha edilen iletişim talebinin adresi panelde var olmayan kaydın yanıtını alır: "sayfa bulunamadı" (E-06), yöneticinin tarayıcısında şeritle (2.9.1, 3.5.13; K-1164 (3)); ekran ayrı bir "talep bulunmadı" hâli göstermez — sunucu imha edilmiş talebi hiç olmamış talepten ayırmaz.

> **Aşama 6 — API tasarımı aşamasının kalite döngüsünün audit'inin geri beslemesi (2026-10-19, v0.38; K-652):** iki kararın yansıması; ✓ korunur, kalite döngüsü yeniden açılmaz. **K-1200:** 5.12.15 ve 6.2.12.6 — teyit ekranından ödeme sağlayıcısına bağlanılamadığı için sepete dönen müşteri de daha sonra denemesi gerektiğini sepetin başında bir kez görür; K-1183'ün işareti bu dönüşü de kapsar. **K-1201:** 9.9.23 ve 7.2.13.3 — IBAN isteğinde yönetici yalnız kalemi seçer; isteğin sebebi formdan alınmaz, sunucu yöneticinin isteği olarak yazar. §5.12 ve §9.9'un Kaynak satırları K-1200 ve K-1201'i taşır. Geri besleme tablosu API Tasarımı'nın §1.3'ündedir.

> **Aşama 6 — API tasarımı aşamasının kalite döngüsünün deep review'unun geri beslemesi (2026-10-19, v0.39; K-652):** altı kararın yansıması; ✓ korunur, kalite döngüsü yeniden açılmaz. **K-1208:** 5.27.7 ve 2.13.3 — `returnUrl` yalnız panelin listelerinden kayda giden bağlantıda; vitrinde sipariş geçmişinden sipariş sayfasına dönüş yoktur. **K-1209:** 3.3.39, 5.14.1, 5.14.10, 6.2.14.5 — teyit ekranının sipariş değiştikten sonra yeniden açılışı ve vitrinden kalkmış kalemin adedi. **K-1210 (⚠ öneriyle kaydedildi):** 5.28.3 ve yeni 6.2.28.3 — eski adres başka hesaba geçtiyse geri alma reddedilir. **K-1213 (⚠ öneriyle kaydedildi):** 9.24.3 (1) — dışa aktarma yalnız ödemesi tamamlanmış siparişler. **K-1214:** 7.3.1, 7.3.2.8 — metin alanı kırpma ve tutar alanlarının üst sınırı. **K-1215:** 9.22.3 (1), 9.13.11, 9.18.9 — satış özeti dönemleri, üretilen metin sürümü ve yeni kaydın sırası. İlgili bölümlerin Kaynak satırları anılan kararları taşır. Geri besleme tablosu API Tasarımı'nın §1.3'ündedir.
> **Aşama 6 — API tasarımı aşamasının etki yansıtmasının geri beslemesi (2026-10-28, v0.40; K-652, K-1226):** yalnız Kaynak satırları; ✓ korunur, kalite döngüsü yeniden açılmaz ve gövdeye dokunulmadı. Gövdede anılıp bölüm sonunun Kaynak satırında bulunmayan 13 karar atfı on Kaynak satırına eklendi (K-1164, K-1192, K-1209, K-1210, K-1213, K-1215). Geri besleme tablosu API Tasarımı'nın §1.3'ündedir.
> **Aşama 6 — API tasarımı aşamasının çakışma taramasının geri beslemesi (2026-10-28, v0.41; K-652, K-1227):** 9.25.5'e üçüncü hâl — eski adres başka bir yönetici hesabına geçtiyse geri alma uygulanmaz (K-1210, K-1218); 6.3.25.4'ün hâl hücresi ve 9.25.5'in Kaynak satırı; 6.3.24.2'nin boş hâli dosyanın kümesine hizalandı (K-1213). ✓ korunur, kalite döngüsü yeniden açılmaz. Geri besleme tablosu API Tasarımı'nın §1.3'ündedir.
> **Aşama 6 — API tasarımı aşamasının checkpoint'inin geri beslemesi (2026-10-28, v0.42; K-652, K-1229):** bir karar ve bir bulgunun yansıması; ✓ korunur, kalite döngüsü yeniden açılmaz. **K-1229 (⚠ öneriyle kaydedildi):** 5.13.20 ve 6.2.13.10 — onay anında fiziksel kalemli sepetin toplamı asgari tutarın altına düşerse sipariş oluşmaz ve müşteri sepete döner; eksik tutarı sepet gösterir. **K-1200:** 6.2.12.7 — "sağlayıcıya erişilemedi" hâlinin hücresi, sepete dönüşün bir kez söylenen mesajının 6.2.12.6'da olduğunu anar. Geri besleme tablosu API Tasarımı'nın §1.3'ündedir.

**Yazım konvansiyonları (K-726, K-762).** Bu on beş madde §2–§9'un bütün yazım oturumlarını bağlar; "konvansiyon n" diye anılır.

1. **Bu doküman kural koymaz.** Ürün Gereksinimleri'nin (`02`) kurallarını ve Kullanıcı Akışları'nın (`03`) adımlarını ekranlara çevirir; `02`, `03` ya da `10 §2`'nin saymadığı bir yetenek ekrana girmez. Ekran yazılırken doğan ihtiyaç bir **boşluktur:** uydurulmaz, karar kaydında bir K satırıyla karara bağlanır; ürün kuralı doğuruyorsa aynı PR'da üst dokümana yazılır ve §1.3'ün geri besleme tablosuna satır girer (K-652, K-726). Ekranın kendi kurgusu — yer, sıra, gruplama, geçiş — bu dokümanın kararıdır ve üst dokümana dönmez. `02`'nin bir kuralın "biçimini, metnini ya da ekrandaki yerini `04`'e bırakan" her cümlesi burada karşılık bulur (`02 §3` girişi).
2. **Ekran kimliği `E-nn`'dir** (K-725): §4'ün envanterinde verilir; §1, §3, §5, §6, §7 ve §9 aynı kimliği kullanır. Kimlik yeniden numaralanmaz — matrisin satırları ona bağlıdır; düşen kimlik §4.3'te "düştü → nereye" diye kalır ve yeniden verilmez. Ekranın adı §4'teki addır ve metinde tırnaksız yazılır. Bir kimlik, aynı amacı paylaşan kısa bir ekran dizisini kapsayabilir (E-23, E-29, E-54); dizinin adımları ekran tanımının "Bilgi hiyerarşisi" alanında ayrı ayrı yazılır.
3. **Ekran tanımının başlığı ve yeri.** Müşteri tarafının ekranları §5'te, panelin ekranları §9'da, aynı şablonla yazılır (K-724). Başlık `### 5.n E-nn — Ad` ya da `### 9.n E-nn — Ad` biçimindedir; `n` aşağıdaki alt bölüm haritasında sabittir. Şablonun `S<NN>` kimliği kullanılmaz.
4. **Ekran tanımının sekiz alanı** şablonun sırasıyla ve şu biçimde doldurulur:
   - **Aktör · Giriş noktası · Çıkış noktaları** — aktör konvansiyon 7'nin adlarından; giriş ve çıkış §3'ün geçiş satırlarına atıfla yazılır (`§3.3.11`), geçiş yeniden anlatılmaz.
   - **Kullanıcı buraya geldiğinde ilk ne görmeli** — tek cümle: ekranın birincil bilgisi ve birincil eylemi. Ekran başına en çok bir birincil düğme vardır; olmayan ekran bunu yazar (§2.1.3).
   - **Bilgi hiyerarşisi** — yukarıdan aşağıya numaralı bölgeler; vitrinde dar sınıfın sırasıyla, panelde geniş sınıfın düzeniyle yazılır (§2.1.2). Çerçeve (§2.2) yeniden yazılmaz; yalnız ekrana özgü farkı yazılır.
   - **Aksiyonlar** — her aksiyon bir madde: ne yapılır · hangi akış adımı (`03 §n.m.k`) · açık olduğu koşul (`03 §1.11.k`) · onay isteyip istemediği (OB-04) · sonucun hangi mesaj yerinde söylendiği (OB-03).
   - **Validasyonlar** — alan · kuralın kimliği (`02 §…`, P-, L-) · mesajın yeri; alan envanterinin tamamı §7'dedir.
   - **Durum × rol varyantları** — ekranın durumla ve aktörle değişen parçaları; tam matris §6'dadır ve durum adları konvansiyon 8'e uyar.
   - **Boş / yükleniyor / hata durumları** — kalıp OB-07'dir; burada yalnız ekrana özgü boş hâl ve ekrana özgü hata yazılır.
   - **Responsive notları** — yalnız fark: **dar · orta · geniş** (§2.1.1); bir sınıfta gizlenen içerik ya da işlev yoktur (§2.1.2).
   Her ekran tanımı bir *Kaynak* satırıyla kapanır (konvansiyon 11).
5. **Satır ve alt madde kimliği bölüm numaralıdır** (Kullanıcı Akışları'nın kalıbı — K-669): bir alt bölümün kuralı ya da tablo satırı `n.m.k` diye numaralanır ve dışarıdan `04 §n.m.k` diye anılır — §3.3'ün on birinci geçişi `04 §3.3.11`, E-13'ün tanımındaki yedinci madde `04 §5.13.7`. Ekran tanımında maddeler alan fark etmeksizin ekran içinde artan tek bir sırayla numaralanır. §1'in matris satırları kaynağın kimliğini, §4'ün envanter satırları ekran kimliğini taşır; onlara ayrıca numara verilmez.
6. **Ortak bileşenin kimliği `OB-nn`'dir** ("OB" = ortak bileşen; K-762): §2'nin tablosunda verilir ve bileşenin kuralları kendi alt bölümünde `2.n.k` diye numaralanır. Ekran tanımı bileşene `OB-04 onay` ya da `§2.4.3` diye atıf yapar ve bileşenin kuralını **yinelemez** — yalnız hangi varyantı kullandığını ve ekrana özgü farkını yazar. Matrisin "ortak bileşen: *ad*" değerleri (§1.1.2) §2'nin tablosunun "Matris adı" sütunuyla bileşen kimliğine bağlanır; matrisin hücreleri değişmez.
7. **Aktör adları `02 §1.3` ile birebirdir:** ziyaretçi · misafir alıcı · üye müşteri · firma yöneticisi. Tablolarda Kullanıcı Akışları'nın kısa adları kullanılır (`03 §0.3.2`; K-700, K-702): **Ziyaretçi** · **Misafir alıcı** · **Üye** · **Müşteri** (misafir alıcı ya da üye) · **Yönetici** · **Kullanıcı** (hesabı henüz açılmamış ya da hesabına giremeyen kişi — doğrulama, sıfırlama, davet ve geri alma bağlantısını açan) · **Sistem**. "Firma" satıcının kendisidir; ekran aktörü değildir. Yönetim tarafı tek roldür (`02 §1.3`); panel ekranlarında rol varyantı yoktur.
8. **Durum, terim ve işaret adları `02` ile birebirdir** (`02 §1.2`, §5; `03 §1`; K-17) ve şablondan değil kaynaktan alınır; eş anlamlı kullanılmaz, kod karşılığı yazılmaz. Sevkiyat ekseni — Sipariş durumu: Alındı · Hazırlanıyor · Kargoya verildi · Teslim edildi · Teslim edilemedi · İptal edildi (`02 §5.4`). Ödeme ekseni — Ödeme durumu: Bekliyor · Ödendi · Başarısız · Kısmen geri ödendi · Geri ödendi (`02 §5.5`). Yayın durumu: Taslak · Yayında · Arşiv — kurumsal içerikte yalnız Taslak ve Yayında (`02 §5.1`, §5.2). Ayıp talebi: Açık · Çözüldü (`02 §5.10`). İletişim talebi: Açık · Kapatıldı (`02 §5.13`). İki eksen birlikte `Alındı + Bekliyor` diye, geçiş kimliğiyle (`S5`, `Ö1`), kalem kaydı adıyla yazılır (`03 §0.3.5`). Panel işaretleri `02`'deki tırnaklı biçimiyle yazılır: "e-posta ulaşmadı" (`03 §1.7.3`).
9. **Arayüz metni.** Tırnak içindeki metin kaynağın ya da kararın verdiği metindir ve birebir yazılır ("Siparişi onayla — ödeme yükümlülüğü doğar", "Panele dön"). Kaynağın metnini vermediği öğe tırnaksız, işleviyle anlatılır (güncel hâli gösteren düğme). Düğme ya da etiket olarak kullanılan kaynak metni büyük harfle başlar; gerisi birebirdir. Bu doküman kaynakta olmayan bir metni tırnak içinde yazmaz; `02`'nin nihai metnini bu dokümana bıraktığı öğeler adıyla sayılır ve ekranının yazımında karara bağlanır.
10. **`02`, `03` ve `10`'un kimlikleri olduğu gibi kullanılır** (K-532; `03 §0.3.3`): S1…S11, Ö1…Ö5, B-1…B-16, F-1…F-6, Z-, L-, P-, H-, KP-, KD-, ÖK-, SK-. **Değer yazılmaz, kimlik yazılır** (`03 §0.5.3`): süre, limit, tutar ve parametre değerleri `02 §4`, §8.2 ve §11'de yaşar. İstisna bu dokümanın kendi tasarım sabitleridir — genişlik sınıflarının sınırları, ana sayfa bloklarının kayıt sayıları, liste sayfasının boyu —; evleri burasıdır ve değerleriyle yazılır.
11. **Atıf ve Kaynak.** Önsüz `§` bu dokümanı gösterir; başka dokümana atıf numarasıyla yazılır (`02 §7.3.4`, `03 §2.4.8`, `10 §2` KP-12). Bir hücrede ya da cümlede `0X §` ile başlayan dizideki sonraki önsüz `§`'ler o dokümanı gösterir; dizi ` · `, `;`, parantezin kapanışı ya da cümle sonuyla biter (K-701). Her alt bölüm ve her ekran tanımı bir *Kaynak* satırıyla kapanır; tablo satırı Kaynak sütunu taşır. Kaynak önce dokümandır: Aşama 1 ve 2'nin kararları `02`, `03` ve `10` atfıyla gösterilir; **Aşama 3'ün kararları** (K-723 ve sonrası) K numarasıyla, üst dokümana döndüğü yerde `02 §…` ile birlikte yazılır. Devir dizinlerinin bu dokümana bıraktığı işi kapatan alt bölüm, devreden kararı Kaynak satırında "devir:" diye anar; doküman atfının yanında ek olarak anılan Aşama 1 ve 2 kararı "devir:" önekini taşımaz.
12. **Kural ayrıntısı evinde kalır.** Ekran ve bileşen bir kurala dayanıyorsa kuralın koşullarını kopyalamaz; ne gösterdiğini bir cümleyle yazar ve kurala bölüm numarasıyla işaret eder (`checklists/document-stage.md` §4).
13. **Geçici hedef hücre.** Yazılmamış bir bölüme bağlanan hücre hedef alt bölümü ve oturumunu taşır — "§5.25 (2. oturum)" —; o bölümü yazan oturum hücreyi aynı PR'da madde numarasına çevirir (K-682'nin kalıbı). Alt bölüm haritasını değiştirmek zorunda kalan oturum tabloyu ve ona atıf yapan satırları aynı PR'da günceller (K-670'in kalıbı).
14. **"Yoktur" ve belirsiz ifade.** Ürünün bilinçli olarak sunmadığı öğe ilgili ekranda tek cümleyle ve `02` ya da `10 §3` atfıyla "yoktur" diye anılır; boş bırakılmaz. "Muhtemelen", "belki", "gereksinime göre" yazılmaz (`GUARDRAILS §5`).
15. **Düzey ve dışarıda kalanlar.** Düzey wireframe'dir: bilgi mimarisi, yerleşim ve etkileşim. Renk değeri, yazı tipi, piksel ölçüsü, teknoloji, API ve veri modeli yazılmaz (`GUARDRAILS §1`); "ortak bileşen" tekrar eden bir arayüz kalıbının tanımıdır, bir yazılım paketi değildir. E-postanın metni ve şablonu Entegrasyon Spesifikasyonu'nun (`08`) işidir; burada yalnız e-postanın ekranda bıraktığı iz yazılır. Bu dokümanın şablonunda açık kararlar bölümü yoktur: açık kalan **detay** karar kaydının §4'ünde A-19'dan sürer; sonraki aşamaya bırakılan talimat hedef dokümanın "Aşama 3'ten park edilen girdiler" bloğuna yazılır (K-36, K-37).

**Alt bölüm haritası (K-763).** Şablonun §1…§9 numaraları değişmez; alt düzey aşağıdaki tabloyla sabittir. §1'in haritası §1'in başındadır (K-728). Ekran tanımlarının alt bölüm numarası kimlik sırasını izler: §5.n = E-n (n = 1…28); §9.n = E-(n+28) (n = 1…19), E-48 düştüğü için ardından §9.20 = E-49 … §9.25 = E-54.

| Bölüm | Alt bölümler | Plan konuları | Oturum |
|---|---|---|---|
| Başlık notu | Yazım durumu · yazım konvansiyonları (1–15) · alt bölüm haritası | UI0-01…UI0-05 | 1 ✓ |
| §2 Ortak bileşen kütüphanesi | 2.1 Tasarım tabanı · 2.2 Çerçeve · 2.3 Mesaj · 2.4 Onay · 2.5 Rozet ve işaretler · 2.6 Sayaç ve süre göstergeleri · 2.7 Boş, yükleniyor ve hata hâlleri · 2.8 Satış kapalı hâli · 2.9 "Taslak" bandı ve yönetici şeridi · 2.10 Eşzamanlı düzenleme uyarısı · 2.11 Ürün kartı · 2.12 Form bileşenleri (2.12.1–2.12.8) · 2.13 Liste ve tablo | UI2-01…UI2-08 | 1 ✓ |
| §3 Navigasyon haritası | 3.1 Vitrinin gezinme iskeleti · 3.2 Panelin gezinme iskeleti · 3.3 Müşteri tarafının geçişleri · 3.4 Panelin geçişleri · 3.5 Sitenin dışından girişler · 3.6 Girişten ve çıkıştan dönüş · 3.7 Panel ile vitrin arasındaki geçişler | UI3-01…UI3-05 | 1 ✓ |
| §4 Ekran envanteri | 4.1 Müşteri tarafının ekranları · 4.2 Panelin ekranları · 4.3 Aday listeden envantere farklar ve düşen kimlik · 4.4 Ekran olmayan yüzeyler | UI4-01…UI4-03 | 1 ✓ |
| §5 Ekran tanımları — müşteri tarafı | 5.1 E-01 Ana sayfa · 5.2 E-02 Kategori sayfası · 5.3 E-03 Arama sonuçları · 5.4 E-04 Ürün sayfası · 5.5 E-05 Arşivlenmiş ürün sayfası · 5.6 E-06 "Sayfa bulunamadı" sayfası · 5.7 E-07 İçerik liste sayfası · 5.8 E-08 İçerik sayfası · 5.9 E-09 Sık sorulan sorular sayfası · 5.10 E-10 İletişim sayfası ve formu · 5.11 E-11 Yasal metin sayfası · 5.12 E-12 Sepet · 5.13 E-13 Ödeme adımı · 5.14 E-14 Sipariş teyit ve bekleme ekranı · 5.15 E-15 Sipariş takibi girişi | UI5-01…UI5-07 | 2a ✓ |
| | 5.16 E-16 Sipariş sayfası · 5.17 E-17 İptal ve gecikme feshi ekranı · 5.18 E-18 Cayma beyanı ekranı · 5.19 E-19 Ayıp talebi ekranı · 5.20 E-20 Kayıt ekranı · 5.21 E-21 Doğrulama bağlantısının iniş ekranı · 5.22 E-22 Müşteri girişi · 5.23 E-23 Şifre sıfırlama ekranları · 5.24 E-24 Yeniden doğrulama ekranı · 5.25 E-25 Hesap — profil ve güvenlik · 5.26 E-26 Adres defteri · 5.27 E-27 Sipariş geçmişi · 5.28 E-28 E-posta değişikliğini geri alma ekranı | UI5-07…UI5-10 | 2b ✓ |
| §6 Durum × Rol matrisi | 6.1 Kapsam ve okunuş — durum taşıyan ekranlar · 6.2 Müşteri tarafı · 6.3 Panel | UI6-01…UI6-03 | 5 ✓ |
| §7 Form ve validasyon envanteri | 7.1 Müşteri tarafının formları · 7.2 Panelin formları · 7.3 Ortak alan kuralları | UI7-01…UI7-03 | 5 ✓ |
| §8 Lokalizasyon etkileri | 8.1 Tek dil ve dil seçiminin yokluğu · 8.2 Türkçenin biçimleri — tarih, sayı, para · 8.3 Metin uzunluğunun yerleşime etkisi | UI8-01 | 5 ✓ |
| §9 Yönetim (admin) ekranları | 9.1 E-29 Panel girişi ve şifre sıfırlama · 9.2 E-30 Yönetici daveti kabul ekranı · 9.3 E-31 Panel ana sayfası · 9.4 E-32 Ürün listesi · 9.5 E-33 Ürün formu · 9.6 E-34 Kategori ağacı · 9.7 E-35 Kuponlar · 9.8 E-36 Sipariş listesi · 9.9 E-37 Sipariş ayrıntısı | UI9-01…UI9-06, UI9-12 | 3 ✓ |
| | 9.10 E-38 Talepler · 9.11 E-39 İletişim talebi ayrıntısı · 9.12 E-40 Üye kaydı görünümü · 9.13 E-41 Kurumsal içerik · 9.14 E-42 Ana sayfa ve menü · 9.15 E-43 Marka · 9.16 E-44 Firma kimliği ve satış · 9.17 E-45 Ödeme yöntemleri · 9.18 E-46 Kargo, süreler ve varsayılanlar · 9.19 E-47 Yasal metinler · 9.20 E-49 Yönetici hesapları · 9.21 E-50 Yöneticinin kendi hesabı · 9.22 E-51 Satış özeti · 9.23 E-52 İşlem izi · 9.24 E-53 Dışa aktarma · 9.25 E-54 Yönetici hesabının doğrulama ekranları | UI9-07…UI9-12 | 4 ✓ |

Yazım sırası §2 → §3 → §4 → §5 → §9 → §6 → §7 → §8'dir (K-724). §6, §7 ve §8 tablodaki planla kuruldu; alt bölümlerin içindeki blokların numaralanışı 6.1.1'de ve §7'nin girişindedir.

---

## 1. Traceability Matrix (ÖNCE BU)

> **Ne yazılır:** `02` gereksinimleri + `03` akış adımları → ekran eşlemesi. İleri ve geri izlenebilirlik.
> Eşlenmeyen kaynak madde = **GAP**. GAP'ler proje sahibine sunulur, karar alınır, **sonra** ekran tanımlarına geçilir.

**Alt bölüm haritası (K-728).** Matris üç oturumda kuruldu: **1a** (2026-10-04) envanteri, aday ekran listesini ve müşteri tarafının ileri izlenebilirliğini yazdı; **1b** (2026-10-04) firma tarafını ve kalanı yazdı — ileri izlenebilirlik 1.193 satırla tamamdır; **2** (2026-10-04) geri izlenebilirliği, gerekçesiz ekleme listesini ve GAP kararlarını yazdı — **matris tamamdır** (K-738, K-739). Şablonun §1.1, §1.2 ve §1.3 numaraları değişmez; alt düzey aşağıdaki tabloyla sabittir. Bir oturum bir alt bölümü bölmek ya da birleştirmek zorunda kalırsa bu tabloyu ve ona atıf yapan satırları aynı PR'da günceller (K-670'in kalıbı).

| Alt bölüm | İçerik | Oturum | Durum |
|---|---|---|---|
| §1.1.1 | Kaynak envanteri ve sayım — aile × bölüm, betik komutları | 1a | ✓ |
| §1.1.2 | Aday ekran listesi (`E-nn`) ve ekran dışı değer kümesi | 1a; 1b bir aday (E-54) ve dört ortak bileşen adı ekledi; 2 aday eklemedi, geri izlenebilirliğin önerilerini yazdı | ✓ (54 aday — 53 ekran, 1 ayar; nihai envanter §4'te — E-48 düştü → E-44, v0.6) |
| §1.1.3 | MVP Kapsamı — `10 §2` KP satırları, tamamı (77) | 1a | ✓ |
| §1.1.4 | Kullanıcı Akışları — müşteri tarafı: `03 §1.6.1`, §1.11.1–§1.11.14, §2, §3.1–§3.4, §4, §5, §6.1–§6.2, §9 (378 satır) | 1a | ✓ |
| §1.1.5 | Ürün Gereksinimleri — kural düzeyi, vitrin ve site: `02 §3.27`–§3.30, §3.32–§3.34, §12.4 ve `04`'e iş bırakan cümleler (87 satır) | 1a | ✓ |
| §1.1.6 | Ürün Gereksinimleri — alt bölüm düzeyi (97 alt bölümün 79'u; panel alt bölümleri §1.1.9'da) | 1a | ✓ |
| §1.1.7 | Devir dizinleri ve park satırları — müşteri tarafı (59 satır) | 1a | ✓ |
| §1.1.8 | Kullanıcı Akışları — firma tarafı ve kalan: `03 §1`'in kalan satırları, §3.5, §6.3, §7, §8, §10 (416 satır — biri Teknik Mimari'nin kalite döngüsünün geri beslemesinden, v0.23) | 1b | ✓ |
| §1.1.9 | Ürün Gereksinimleri — panel tarafı: `02 §3.31`, §3.3.4, §10.1, §10.6, §10.8 kural düzeyinde (14 satır); 18 panel alt bölümü | 1b | ✓ |
| §1.1.10 | Devir dizinleri — panel tarafı (Aşama 1: 45, Aşama 2: 17, gövde: 4) | 1b | ✓ |
| §1.1.11 | GAP adayları — karara bağlandı → §1.3 | 1a açtı (GA-1…GA-7); 1b ekledi (GA-8…GA-12); 2 doğruladı ve karara bağladı | ✓ (10 doğrulandı, 2 düştü) |
| §1.2 | Geri izlenebilirlik (ekran → kaynak); gerekçesiz ekleme listesi; örneklem doğrulaması | 2 | ✓ |
| §1.3 | Boşluklar (GAP) ve kararlar; geri besleme satırları (K-726) | 2 | ✓ (11 GAP) |

### 1.1 İleri izlenebilirlik (kaynak → ekran)

Her satır dört sütun taşır: **Kaynak ID · Kaynak özeti · Ekran · Durum**. "Ekran" sütununun değer kümesi §1.1.2'dedir; tek istisna `02`'nin toplu satırlarıdır — alt bölüm ve kural düzeyindeki satır, adımları ya da kuralları matriste ayrıca satır taşıyorsa ekranı yinelemez, o satırları gösterir (*akış dizini*, *kural düzeyinde*, *süre düzeyinde* — §1.1.6, §1.1.9) ve "eşlendi" durumunu gösterdiği satırların eşlemesinden alır. "Durum" üç değerden biridir: **eşlendi** (en az bir aday ekran ya da ortak bileşen), **ekran dışı** (§1.1.2'nin adıyla yazılmış ekran dışı değerlerinden biri — GAP değildir), **GAP adayı** (1a ve 1b'nin işaretiydi; 2. oturum hepsini karara bağladı ve matriste bu değeri taşıyan satır kalmadı). Bir boşluğun dokunduğu satır "Ekran" hücresinin sonunda boşluğun numarasını taşır — `(GAP-n)`, §1.3. Atıflar K-669 ve K-701'in okunuşuyla yazılır.

#### 1.1.1 Kaynak envanteri ve sayım

Birim K-727'dir; taraf ayrımı ve toplu satırlar K-730'dadır. Sayımlar `02` v0.55, `03` v0.13 ve `10` v0.37 üzerinde, 2026-10-04'te alındı; 2. oturumun geri beslemesinden sonra (`02` v0.56, `03` v0.14, `10` v0.38) betikler yeniden koşuldu ve aile sayıları değişmedi — geri besleme yeni satır ve yeni kural numarası eklemedi. Tek fark `02`'de `04`'ü anan satır sayısıdır: 21 iş bırakan satıra geri beslemenin sekiz atfı eklendi (altı Kaynak satırı, başlık notu, dipnot — hepsi `04 §1.3`'ü gösterir, iş bırakmaz) ve betik 29 döner; workshop'un (v0.57) ve yazım turunun 2a (v0.58) ve 2b (v0.59) oturumlarının geri beslemeleri sayıyı aynı türden atıflarla 33'e, 34'e ve 35'e çıkardı. Kısmi adet kararının geri beslemesi (v0.60; K-787…K-794) aynı türden atıflarla sayıyı 38'e çıkardı ve `02 §7`'ye iki kural numarası ekledi (§7.1.6, §7.1.7 — kalın numaralı kural 438); §7 kural düzeyinde matrise girmez, kuralın ekran yüzü `03`'ün satırlarıyla eşlenmiştir. Yazım turunun 3. oturumunun geri beslemesi (v0.61; K-805, K-806) sayıyı başlık notuyla 39'a çıkardı ve kural numarası eklemedi — `02 §3.4.1` ve §3.10.5'e birer cümle girdi; `03`'e (v0.17) satır eklenmedi. Yazım turunun 4. oturumunun geri beslemesi (v0.62; K-813, K-818, K-821) sayıyı başlık notuyla 40'a çıkardı ve kural numarası eklemedi — `02 §3.11.6`, §3.28.1 ve §10.6.2'ye birer cümle girdi. `02 §6`'ya ve `03`'e satır eklenmedi — `03`'ün yeni kuralı 1.7.4 bir paragraftır, tablo satırı değildir; matrisin aile sayıları değişmedi. Teknik Mimari'nin kalite döngüsünün geri beslemesi (`03` v0.25, bu doküman v0.23; K-940) `03 §1.7.3`'e bir satır ekledi — 1.7.3.7, "geri ödeme sonucu bekleniyor" işareti — ve matrise §1.1.8'de bir satır girdi: `03`'ün numaralı satırları 794, 1b 514, toplam 1.194'tür; aşağıdaki tablo, bölüm bazındaki sayım ve §1.1.8'in başlığı bu sürümle yenilendi. Firmanın "gerçekleşmedi" işaretleme işlemi `03`'ün var olan satırlarına (1.11.32, 8.3.3.4) girdi, satır eklemedi.

| Aile | Betiğin saydığı | 1a | 1b | Matrise girmeyen |
|---|---|---|---|---|
| `10 §2` KP satırları | 77 | 77 | — | — |
| `03` numaralı satırlar (`n.m.k` ve daha derin) | 794 | 378 | 416 | `03 §11`'in 45 satırı (`n.m` biçimli; `02`'ye geri besleme tablosu) |
| `02` kuralları — kural düzeyi (K-727'nin saydığı bölümler ve `04`'e iş bırakan cümleler) | 101 | 87 | 14 | `02 §1.1`'in `04`'ü anan gerekçe cümlesi (iş bırakmaz; §1.1.6'nın `02 §1.1` satırında) |
| `02` alt bölümleri — alt bölüm düzeyi | 97 | 79 | 18 | — |
| Aşama 1 devir dizini — `04` | 80 | 35 | 45 | — |
| Aşama 2 devir dizini — `04` | 35 | 18 | 17 | — |
| `03`'ün gövdesinde `04`'e iş bırakan cümleler | 7 | 3 | 4 | — |
| `04` park satırları | 3 | 3 | — | Aşama 2 dizin satırı (dizinin kendisine işaret eder) |
| **Toplam** | **1.194** | **680** | **514** | |

**`03` — bölüm bazında** (794): §1 99 (§1.4 13 · §1.5 7 · §1.6 12 · §1.7 18 · §1.10 8 · §1.11 41) · §2 99 · §3 147 (§3.1 6 · §3.2 28 · §3.3 36 · §3.4 17 · §3.5 60) · §4 59 (§4.1 47 · §4.2 12) · §5 33 · §6 52 (§6.1 22 · §6.2 21 · §6.3 9) · §7 131 (§7.1 54 · §7.2 30 · §7.3 47) · §8 106 · §9 35 · §10 33. **1a:** §1.6.1 8 + §1.11.1–§1.11.14 14 + §2 99 + §3.1–§3.4 87 + §4 59 + §5 33 + §6.1–§6.2 43 + §9 35 = 378. **1b:** §1'in kalanı 77 + §3.5 60 + §6.3 9 + §7 131 + §8 106 + §10 33 = 416.

**`02` — kural envanteri.** Kalın numaralı kural (`**n.m.k `) 436'dır: §3 257 · §4 5 · §5 18 · §6 6 · §7 42 · §8 28 · §9 10 · §10 42 · §12 28; `02 §6`'nın numaralı tablo satırı 141'dir ve her biri `03 §3`'ün bir satırının kaynağıdır (`03 §3` girişi). Öteki kimlik aileleri: B- 16 · F- 6 · Z- 47 · L- 9 · P- 49 · H- 4 · S 11 · Ö 5 — `03`'ün satırları üzerinden eşlenir (Z- → `03 §4.1`, L- → `03 §6.1.1`, B- ve F- → `03 §7`). **Kural düzeyinde matrise giren 101 satır:** `02 §3.27`–§3.34 76 kural (§3.27 28 · §3.28 6 · §3.29 6 · §3.30 7 · §3.31 2 · §3.32 10 · §3.33 9 · §3.34 8) + §10.1 5 + §10.6 3 + §10.8 2 + §12.4 1 = 87; bu bölümlerin dışında `04`'e iş bırakan 10 kural (§3.1.4, §3.3.4, §3.9.2, §3.13.3, §3.16.4, §3.19.5, §3.20.1, §3.24.1, §3.24.2, §3.24.6) ve kural numarası taşımayan 4 cümle (§3 girişi, §6 girişi, §10.6.3'ün "sıfır payda" maddesi, §11'in "envantere girmeyenler" notu). `02`'de `04`'ü anan satır 21'dir: 16'sı kural (6'sı sayılan bölümlerin içinde: §3.27.25, §3.28.3, §3.28.4, §3.29.5, §3.34.1, §10.6.2), 5'i kural dışı cümle. Aşama 1 dizininin §6.2'sindeki `04` hedefli 21 gövde cümlesi bu 21 satırın kendisidir ve matrise **bir kez**, `02` kimliğiyle girer. **1a:** 74 + 1 + 9 kural + 3 cümle = 87. **1b:** §3.31 2 + §10.1 5 + §10.6 3 + §10.8 2 + §3.3.4 + §10.6.3'ün "sıfır payda" maddesi = 14. `02 §1.1`'in gerekçe cümlesi `04`'ü anar ama iş bırakmaz; ayrı satır olmaz.

**Betik komutları** (Git Bash; depo kökünden). Sayımlar yukarıdaki sayılarla aynı çıkmalıdır:

```sh
# 10 §2 — KP satırları (77)
grep -cE '^\| KP-[0-9]+ ' Docs/10_MVP_SCOPE.md
# 03 — numaralı satırlar, üst bölüm ve alt bölüm bazında (794; {2,} §11'in n.m satırlarını dışarıda bırakır)
grep -oE '^\| [0-9]+(\.[0-9]+){2,} \|' Docs/03_USER_FLOWS.md \
  | awk '{split($2,a,"."); c[a[1]]++; d[a[1]"."a[2]]++} END{for(k in c) print "S"k, c[k]; for(k in d) print k, d[k]}' | sort -V
# 03 — yinelenen satır kimliği (boş dönmeli)
grep -oE '^\| [0-9]+(\.[0-9]+){2,} \|' Docs/03_USER_FLOWS.md | sort | uniq -d
# 02 — kalın numaralı kurallar, üst bölüm bazında (436) ve K-727'nin bölümleri
grep -oE '^\*\*[0-9]+\.[0-9]+\.[0-9]+ ' Docs/02_PRODUCT_REQUIREMENTS.md | tr -d '*' \
  | awk -F. '{c[$1]++; d[$1"."$2]++} END{for(k in c) print "S"k, c[k]; for(k in d) print k, d[k]}' | sort -V
# 02 — §6'nın numaralı tablo satırları (141) ve alt bölüm başlıkları (97)
grep -cE '^\| [0-9]+\.[0-9]+\.[0-9]+ \|' Docs/02_PRODUCT_REQUIREMENTS.md
grep -cE '^### [0-9]+\.[0-9]+ ' Docs/02_PRODUCT_REQUIREMENTS.md
# 02 — `04`'ü anan satırlar (v0.55'te 21; v0.56'da 29, v0.57'de 33, v0.58'de 34, v0.59'da 35, v0.60'ta 38, v0.61'de 39, v0.62'de 40 — artış `04 §1.3`'e geri besleme atfıdır, iş bırakmaz)
grep -cE '`04[` ]|`04_' Docs/02_PRODUCT_REQUIREMENTS.md
# bu dokümanın matris satırları — aile bazında sayım ve yinelenen kaynak kimliği (boş dönmeli)
awk -F'|' '/^#### 1\.1\./{s=$0} /^\| (`0[23] §|KP-|K-[0-9]|Park )/{c[s]++} END{for(k in c) print c[k], k}' Docs/04_UI_SPECS.md | sort -k3 -V
awk -F'|' '/^#### 1\.1\.([3-9]|10)/{s=substr($0,6,6)} /^\| (`0[23] §|KP-|K-[0-9]|Park )/{print s $2}' Docs/04_UI_SPECS.md | sort | uniq -d
```

**Kapsama denetimi (1b, 2026-10-04).** Beklenen kimlik kümesi kaynaklardan, matrisin kimlikleri bu dokümandan betikle çıkarıldı ve `comm` ile karşılaştırıldı: `03`'ün 793 satır kimliği §1.1.4 ve §1.1.8'de birer kez durur (eksik 0, fazla 0, yinelenen 0); `02`'nin 97 alt bölümü §1.1.6 ve §1.1.9'da birer kez durur; §1.1.10'un 62 kararı önceki sürümün bu alt bölüme yazdığı K listesiyle birebirdir. Aile bazında sayım 77 + 378 + 87 + 79 + 59 + 415 + 32 + 66 = **1.193**'tür. Durum dağılımı: 1a 680 satır — 592 eşlendi · 74 ekran dışı · 14 GAP adayı; 1b 513 satır — 410 eşlendi · 94 ekran dışı · 9 GAP adayı; toplam 1.002 eşlendi · 168 ekran dışı · 23 GAP adayı.

**Durum dağılımı — 2. oturumdan sonra (2026-10-04).** 1.193 satır: **1.026 eşlendi · 167 ekran dışı · 0 GAP adayı** — 1a 680 satır: 608 eşlendi · 72 ekran dışı; 1b 513 satır: 418 eşlendi · 95 ekran dışı. Değişim üç yerden gelir: (1) 23 GAP adayı satırı karara bağlandı ya da düştü — 22'si "eşlendi", biri (`03 §10.3.1`) "ekran dışı" oldu (§1.1.11, §1.3); (2) örneklem doğrulaması 1a'nın 20 satırına eksik kalan ekranı ekledi ve ikisinin durumu "ekran dışı"ndan "eşlendi"ye döndü (`03 §2.9.4`, §9.5.4 — §1.2'nin notu); (3) iki satır bir GAP numarası aldı, durumu değişmedi (`03 §1.7.3.4`, §8.7.4.4 — GAP-11). **Yazım turunun 2b oturumundan sonra (v0.8):** 1.193 satır — **1.028 eşlendi · 165 ekran dışı** (1a 610 · 70; 1b 418 · 95); iki 1a satırı (`03 §6.1.3.2`, §9.4.2) "ekran dışı"ndan "eşlendi"ye döndü — §1.2'nin 2b notu. **Yazım turunun 4. oturumundan sonra (v0.11):** 1.193 satır — **1.030 eşlendi · 163 ekran dışı** (1a 611 · 69; 1b 419 · 94); iki satır "ekran dışı"ndan "eşlendi"ye döndü — 1a'nın `03 §9.5.6`'sı ve 1b'nin §8.9.7'si; §1.2'nin 4. oturum notu. **Teknik Mimari'nin kalite döngüsünün geri beslemesinden sonra (v0.23):** 1.194 satır — **1.031 eşlendi · 163 ekran dışı** (1a 611 · 69; 1b 420 · 94); yeni satır `03 §1.7.3.7` eşlendi. Sayım betiği:

```sh
# durum dağılımı — oturum ve toplam (1a: §1.1.3–§1.1.7, 1b: §1.1.8–§1.1.10)
awk -F'|' '/^#### 1\.1\./{split($0,h," "); s=h[2]} /^#### 1\.1\.11/{s=""}
  s!="" && /^\| (`0[23] §|KP-|K-[0-9]|Park )/{d=$5; gsub(/^ +| +$|\*/,"",d);
  g=(s=="1.1.8"||s=="1.1.9"||s=="1.1.10")?"1b":"1a"; c[g" "d]++; t[d]++}
  END{for(k in c) print k, c[k]; for(k in t) print "toplam", k, t[k]}' Docs/04_UI_SPECS.md | sort
```

**Yanlış pozitif denetimi (1a).** `03` kalıbı yalnız satır başındaki `| n.m.k |` hücresini yakalar: tarih, `S1…S11`, `Ö1…Ö5` ve öteki kimlik aileleri ilk hücrede bu biçimde durmaz (ilk hücre aileleri sayıldı: `n.m.k` 480 · `n.m.k.j` 313 · `n.m` 45 · `Sn` 11 · `Ön` 5 · başlık ve durum adları). `02` kalıbı yalnız satır başındaki kalın `n.m.k`'yı yakalar; dört düzeyli kalın kural yoktur (sıfır eşleşme). Yinelenen satır kimliği yoktur.

#### 1.1.2 Aday ekran listesi ve ekran dışı değer kümesi

Bu liste matrisin "Ekran" sütununun değer kümesidir; **nihai ekran envanteri değildir** — envanter `04 §4`'te, yazım turunda doğar (UI4-01, UI4-02) ve bir adayı bölebilir, birleştirebilir ya da adını değiştirebilir. Kimlik `E-nn`'dir (K-725); adayın numarası envantere kadar değişmez, yeni aday listenin **sonuna** eklenir (K-729). 1b panel satırlarını eşlerken bir aday ekledi (E-54) ve iki zayıf adayı kaynaklara karşı netleştirdi (E-38, E-48 — tablonun altındaki not).

| # | Aday ekran | Taraf | Aktör(ler) | Amaç |
|---|---|---|---|---|
| E-01 | Ana sayfa | Müşteri | Ziyaretçi · Müşteri | Firmanın seçtiği düzende kurumsal tanıtımı ve ürün vitrinini birlikte gösterir. |
| E-02 | Kategori sayfası | Müşteri | Ziyaretçi · Müşteri | Bir kategorinin ve alt dallarının ürünlerini tek listede gösterir ve süzdürür. |
| E-03 | Arama sonuçları | Müşteri | Ziyaretçi · Müşteri | Ürün adında yapılan aramanın sonucunu kategori sayfasının düzeniyle gösterir. |
| E-04 | Ürün sayfası | Müşteri | Ziyaretçi · Müşteri | Ürünün bilgisini gösterir, varyantı seçtirir ve sepete ekletir. |
| E-05 | Arşivlenmiş ürün sayfası | Müşteri | Ziyaretçi · Müşteri | "Bu ürün artık satılmıyor" bilgisini fiyatsız gösterir. |
| E-06 | "Sayfa bulunamadı" sayfası | Müşteri | Ziyaretçi · Müşteri | Var olmayan ya da ziyaretçiye kapalı adreste dönüş yollarını gösterir. |
| E-07 | İçerik liste sayfası | Müşteri | Ziyaretçi · Müşteri | Hizmet tanıtımlarını ya da referans işleri firmanın sırasıyla listeler. |
| E-08 | İçerik sayfası | Müşteri | Ziyaretçi · Müşteri | Hakkımızda'yı, bir hizmet tanıtımını, bir referans işi ya da bir genel sayfayı gösterir. |
| E-09 | Sık sorulan sorular sayfası | Müşteri | Ziyaretçi · Müşteri | Bütün soruları ve cevapları tek sayfada listeler. |
| E-10 | İletişim sayfası ve formu | Müşteri | Ziyaretçi · Müşteri | Firmanın iletişim ve yasal kimlik bilgilerini, şubeleri ve iletişim formunu — gönderim sonrası hâliyle — taşır. |
| E-11 | Yasal metin sayfası | Müşteri | Ziyaretçi · Müşteri | Aydınlatma metnini, çerez politikasını ya da "İşlem rehberi"ni gösterir. |
| E-12 | Sepet | Müşteri | Ziyaretçi · Müşteri | Kalemleri güncel fiyat ve satın alınabilirlikle gösterir ve ödeme adımına geçirir. |
| E-13 | Ödeme adımı | Müşteri | Müşteri | E-postayı, adresleri, kuponu ve ödeme yöntemini alır; onay özetini ve onay kutularını gösterir ve siparişi onaylatır. |
| E-14 | Sipariş teyit ve bekleme ekranı | Müşteri | Müşteri | Siparişin alındığını, numarasını, havalede IBAN'ı ve kartta ödemenin beklendiğini gösterir. |
| E-15 | Sipariş takibi girişi | Müşteri | Misafir alıcı | Sipariş numarası ve e-postayla sipariş sayfasını açtırır. |
| E-16 | Sipariş sayfası | Müşteri | Müşteri | Siparişin durumunu ve bütün bilgisini gösterir; o anda açık işlemleri sunar. |
| E-17 | İptal ve gecikme feshi ekranı | Müşteri | Müşteri | Siparişi ya da kalemi iptal ettirir ya da gecikme nedeniyle feshettirir; havalede IBAN'ı alır. |
| E-18 | Cayma beyanı ekranı | Müşteri | Müşteri | Kalemi seçtirir, iade adresini ve yükümlülüğü gösterir, beyanı ve havalede IBAN'ı alır. |
| E-19 | Ayıp talebi ekranı | Müşteri | Müşteri | Kalemi seçtirir ve sorunun açıklamasını alır; talebi yeniden açtırır. |
| E-20 | Kayıt ekranı | Müşteri | Ziyaretçi | Ad, e-posta ve şifreyle hesap açtırır; doğrulama bağlantısını yeniden istetir. |
| E-21 | Doğrulama bağlantısının iniş ekranı | Müşteri | Kullanıcı | Kayıt, yeni e-posta ya da Google girişinin teyidini tek düğmeyle tamamlatır ve sonucunu — geçersiz bağlantı dahil — söyler (K-904). |
| E-22 | Müşteri girişi | Müşteri | Ziyaretçi · Üye | E-posta ve şifreyle ya da Google ile giriş yaptırır. |
| E-23 | Şifre sıfırlama ekranları | Müşteri | Kullanıcı | Sıfırlama bağlantısını istetir ve yeni şifreyi kurdurur. |
| E-24 | Yeniden doğrulama ekranı | Müşteri | Üye | Şifre, e-posta değişikliği ve hesap silmeden önce kimliği yeniden doğrular. |
| E-25 | Hesap — profil ve güvenlik | Müşteri | Üye | Adı, e-postayı ve şifreyi değiştirtir; hesabı sildirir. |
| E-26 | Adres defteri | Müşteri | Üye | Kayıtlı adresleri ekletir, düzenletir ve sildirir. |
| E-27 | Sipariş geçmişi | Müşteri | Üye | Hesaba bağlı siparişleri listeler ve sipariş sayfasına götürür. |
| E-28 | E-posta değişikliğini geri alma ekranı | Müşteri | Kullanıcı | "Bu değişikliği ben yapmadım" bağlantısıyla açılır; değişikliği tek düğmeyle geri aldırır ve sonucunu söyler; yeni şifre sıfırlama bağlantısıyla kurulur (K-839). |
| E-29 | Panel girişi ve şifre sıfırlama | Panel | Yönetici | Yöneticiyi şifreyle panele alır; panel şifresini sıfırlatır. |
| E-30 | Yönetici daveti kabul ekranı | Panel | Kullanıcı | Davet bağlantısından yönetici hesabını açtırır. |
| E-31 | Panel ana sayfası | Panel | Yönetici | Bekleyen işleri sayaçlarla, kurulum kontrol listesini ve kanal uyarısını gösterir. |
| E-32 | Ürün listesi | Panel | Yönetici | Ürünleri yayın durumlarıyla listeler. |
| E-33 | Ürün formu | Panel | Yönetici | Ürünü, varyantlarını, stoğunu, görsellerini, indirimini, dijital dosyasını ve cayma istisnasını düzenletir. |
| E-34 | Kategori ağacı | Panel | Yönetici | Kategori ağacını kurdurur ve dalları taşıtır. |
| E-35 | Kuponlar | Panel | Yönetici | Kuponları listeler ve düzenletir. |
| E-36 | Sipariş listesi | Panel | Yönetici | Siparişleri aratır ve durumuna göre süzdürür. |
| E-37 | Sipariş ayrıntısı | Panel | Yönetici | Siparişin bütün bilgisini gösterir; yürütüm işlemlerini ve müdahaleleri yaptırır. |
| E-38 | Ayıp talepleri | Panel | Yönetici | Açık ayıp taleplerini kalem ve sipariş bağlamıyla listeler; talebi çözüldü işaretletir ve yeniden açtırır. |
| E-39 | İletişim talepleri | Panel | Yönetici | İletişim taleplerini listeler, okutur, kapattırır ve yeniden açtırır. |
| E-40 | Üye kaydı görünümü | Panel | Yönetici | Bir üyeyi e-postayla aratır, kaydını salt okunur gösterir ve talep üzerine sildirir. |
| E-41 | Kurumsal içerik | Panel | Yönetici | İçerik tiplerinin, genel sayfaların ve duyurunun kayıtlarını listeler ve düzenletir. |
| E-42 | Ana sayfa, menü ve sosyal bağlantılar | Panel | Yönetici | Ana sayfa düzenini seçtirir, menü adlarını ve sosyal bağlantıları düzenletir. |
| E-43 | Marka | Panel | Yönetici | Logoyu, marka adını, site simgesini, marka rengini ve platform imzasını ayarlatır. |
| E-44 | Firma kimliği | Panel | Yönetici | Firma tipine göre yasal kimlik ve iletişim bilgilerini girdirir. |
| E-45 | Ödeme yöntemleri | Panel | Yönetici | Havaleyi açtırır, kapattırır ve IBAN'ı girdirir. |
| E-46 | Kargo, teslimat, süreler, eşikler ve iade adresi | Panel | Yönetici | Kargo ücretini, teslimat illerini, firma ayarı olan süreleri ve eşikleri ve iade adresini düzenletir. |
| E-47 | Yasal metinler | Panel | Yönetici | Aydınlatma metnini ve çerez politikasını düzenletip yayımlatır; üretilen iki metni gösterir. |
| E-48 | Satışın geçici kapatılması | Panel | Yönetici | Satışı geçici olarak kapatan ve yeniden açan anahtarı taşır — bir ayardır; yeri envanterde belirlenir. |
| E-49 | Yönetici hesapları | Panel | Yönetici | Yöneticileri listeler; davet ettirir, daveti geri çektirir ve yönetici kaldırtır. |
| E-50 | Yöneticinin kendi hesabı | Panel | Yönetici | Yöneticinin kendi e-postasını ve şifresini değiştirtir. |
| E-51 | Satış özeti | Panel | Yönetici | Seçilen dönemin satış ölçülerini gösterir. |
| E-52 | İşlem izi | Panel | Yönetici | Yönetici işlemlerinin izini tarih ve yönetici süzgeciyle okutur. |
| E-53 | Dışa aktarma | Panel | Yönetici | Siparişleri, üye listesini ve iletişim taleplerini dosya olarak dışa aktartır. |
| E-54 | Yönetici hesabının doğrulama ekranları | Panel | Yönetici · Kullanıcı | Yöneticinin kimliğini şifre ve e-posta değişikliğinden önce yeniden doğrular; yeni adresin doğrulamasını ve "bu değişikliği ben yapmadım" bağlantısında geri almayı tek düğmeyle yaptırır ve sonucunu söyler (K-839, K-904). |

Aday sayısı 54'tür: müşteri tarafı 28 (E-01…E-28), panel 26 (E-29…E-54). Aktör adları `03 §0.3.2`'nin adlarıdır (K-700).

**Envanter doğdu (yazım turunun 1. oturumu, 2026-10-04, v0.6; K-764).** Nihai ekran envanteri §4'tedir: **53 ekran** — müşteri tarafı 28, panel 25; E-48 düştü ve satırları E-44'e taşındı. Yukarıdaki tablo aday listesi olarak, o günkü adlarıyla durur; adı ya da kapsamı değişen adaylar — E-38 (Talepler), E-39 (İletişim talebi ayrıntısı), E-42, E-44, E-46 — ve her farkın gerekçesi §4.3'tedir. Matrisin "Ekran" sütunu bundan sonra §4'ün kimlikleriyle okunur; E-48 değeri matriste kalmadı.

**1b'nin netleştirdiği adaylar (2026-10-04).** Numaralar değişmedi (K-729); birleştirme ya da bölme envanterin işidir (UI4-02).

- **E-38 — aday kalır, kaynağı vardır.** Ayıp talebi "kalem ve sipariş bağlamıyla panele düşer" ve "açık talep" sayacındadır (`03 §8.4.10`); her sayaç kendi süzülmüş listesine götürür (`03 §8.9.1`; `02 §10.6.1`) ve `02 §10.1.2` "Talepler"i panelin on iki alanından biri sayar. Talebin işlemleri — çözüldü işareti, yeniden açma, para gerektiren çözüm — siparişin bağlamında yürür (E-37). Kaynakların söylemediği: "açık talep" sayacı tektir ve iletişim taleplerini de sayar; sayacın götürdüğü listenin tek mi (iki tür birlikte) iki mi (E-38 ve E-39 ayrı) olduğu yazılı değildir — GA-9.
- **E-48 — ayrı ekran değil, ayardır.** Kaynak onu "anahtar" diye adlandırır (`02 §3.1.5`'in üçüncü koşulu, §3.1.6), `02 §10.1.2` "Firma kimliği ve satış" alanında sayar, `03 §8.7.5` mağaza ayarlarının bir alt bölümü olarak yazar ve işlem izi onu "panelden değişen ayar" diye kaydeder (`02 §10.3.1`). Aday, matriste anahtarın ve onun onayının satırlarını toplamak için durur; anahtarın hangi ayar ekranında duracağı envanterde ve panelin gezinme iskeletinde belirlenir (UI3-02, UI9-09). Etkilenen 1a satırları (KP-60) değişmedi.
- **E-54 — yeni aday.** Yönetici hesabı müşteri hesabından ayrı bir hesap türüdür ve ayrı kapıdan girilir (`02 §10.2.5`); yeniden doğrulama, e-posta değişikliği ve geri alınması yönetici hesabında müşteriyle aynı kurallarla işler (`02 §10.2.4`; `03 §9.3.7`). Müşteri tarafının E-21, E-24 ve E-28 adayları vitrinin kapısındadır; panelin karşılıkları bu adayda toplanır. 1a'nın `03 §9.3.7` satırı E-50 · E-54 olarak güncellendi.
- **Aday açılmayanlar.** Sitenin kesintisi ve bakım için ekran yoktur: kesintide ürün çalışmaz ve ürünün içinden bilgilendirme yoktur (`03 §10.3.1`), bakım modu yoktur (`03 §10.2.1`; `02 §3.1.6`). Bekleyen işler için ayrı ekran yoktur: sayaçlar ana sayfadadır ve var olan listelerin süzülmüş hâline götürür — "yeni bir ekran ve yeni veri yoktur" (`02 §10.6.1`). Toplu işlem ekranı yoktur (`03 §8.1.15`; `02 §10.7.2`). İlk kurulumda sihirbaz yoktur; kurulum kontrol listesi ana sayfadadır (`02 §10.8.2`).

**2. oturumun önerileri — geri izlenebilirlikten (2026-10-04; K-738).** Kaynağı olmayan aday yoktur: 54 adayın ve on beş ortak bileşen adının her biri §1.1.3–§1.1.10'un en az bir satırında geçer (§1.2). Kaynağı zayıf ya da ekran olmayan adaylar için öneriler aşağıdadır; numaralar değişmedi (K-729), kesin karar ekran envanterinindir (`04 §4`; UI4-01, UI4-02).

| Aday | Bulgu | Öneri |
|---|---|---|
| E-48 Satışın geçici kapatılması | Ekran değil, ayardır — kaynak "anahtar" der (`02 §3.1.5`, §3.1.6; `03 §8.7.5`) ve `02 §10.1.2` onu "Firma kimliği ve satış" alanında sayar | **Bir ayar ekranına iner.** Envanterde ayrı ekran olmaz; sekiz satırı anahtarın duracağı ayar ekranına taşınır. `02 §10.1.2`'nin alanı firma kimliğiyle aynıdır (E-44); kesin yer panelin gezinme iskeletinde belirlenir (UI3-02, UI9-09). **Workshop (K-752):** anahtar "Firma kimliği ve satış" ekranının (E-44) başındaki "Satış durumu" bölümündedir |
| E-54 Yönetici hesabının doğrulama ekranları | Beş satır; müşteri tarafındaki E-21, E-24 ve E-28 ile aynı kurallar (`02 §10.2.4`) | **Kalır; müşteri tarafıyla birleşmez.** İki hesap türü ayrı kapıdan girer (`02 §10.2.5`), panelde Google ile yeniden doğrulama yoktur ve ekranlar panelin çerçevesindedir. Düzen müşteri tarafındaki üç ekranla aynı kalıptır; yazım turu kalıbı bir kez tanımlar, iki tarafta kullanır. Üç ekrana bölünmesi ya da E-50 ile birleşmesi envanterin işidir |
| E-50 Yöneticinin kendi hesabı | Dört satır | **Kalır.** Yönetici hesabının adı da burada değişir (GAP-8); E-54 ile komşudur |
| E-09 Sık sorulan sorular · E-05 Arşivlenmiş ürün sayfası · E-26 Adres defteri | Dört–beş satır | **Kalır.** Üçünün de kendi kuralı vardır (`02 §3.27.6`; `02 §3.7`, KP-7; `02 §3.14`, `03 §9.3.2`); satır azlığı ekranın küçüklüğündendir, kaynaksızlıktan değil |
| ortak bileşen: *boş* | Tek satır (`02 §10.8.1` — site boş kurulur) | **Kalır.** Şablon her ekran tanımında "boş / yükleniyor / hata durumları"nı ister (`04 §5`) ve konu planı kalıbı sayar (UI2-06); kaynaklar boş hâli çoğu yerde ekranın kendi satırında söyler (boş kategori — KP-1, tarayıcıda boş görünen sepet — `03 §2.3.7`). Beklenmeyen hatanın hâli aynı kalıpta karara bağlanır (GAP-10) |
| E-24, E-29, E-35, E-50, E-54 | `10 §2`'den beslenen satırı yok | **Kalır — gerekçesiz ekleme değildir.** Beşinin yeteneği kapsam satırlarının içindedir (yeniden doğrulama ve panel girişi KP-27 ve KP-62'de, kuponun tanımlanması KP-43'te); 1a kapsam satırlarını yalnız birincil ekranlarına eşledi. Beşi de `02` ve `03`'ten beslenir |

**Ekran dışı değer kümesi (K-729).** Ekran doğurmayan bir kaynak satırı GAP değildir; "Ekran" sütununa aşağıdaki sabit değerlerden biri, adıyla yazılır. Bir satır hem bir ekrana hem bir ekran dışı değere eşlenebilir (` · ` ile); en az bir ekran ya da ortak bileşen taşıyan satırın durumu "eşlendi"dir.

| Değer | Ne zaman yazılır | Gerekçesi |
|---|---|---|
| ortak bileşen: *ad* | Satır tek bir ekranın değil, birden çok ekranda yinelenen bir kalıbın işidir | Kalıp `04 §2`'de bir kez tanımlanır (UI2); durumu "eşlendi"dir. 1a'nın kullandığı adlar: *çerçeve* (vitrinin üst bölümü, menüsü, duyuru şeridi, altbilgisi) · *mesaj* (hata, uyarı, bilgi ve nötr limit mesajının kalıbı) · *onay* (geri alınamaz işlemin onay penceresi) · *taban* (tasarım tabanı: kırılma noktaları, marka rengi, erişilebilirlik) · *kart* (ürün kartı) · *adres* (adres formu) · *IBAN* (IBAN alanı) · *rozet* (durum rozetleri ve panel işaretleri) · *süre* (sayaç ve süre göstergeleri) · *taslak* ("Taslak" önizleme bandı) · *satış-kapalı* (satış kapalıyken site hâli). 1b'nin eklediği adlar: *eşzamanlı* (kaydın ya da siparişin arada değiştiğini söyleyen uyarı) · *sebep* (kapalı listeden sebep seçimi) · *tarih* (geçmişe dönük, ileri tarihsiz tarih alanı ve sıra sorusu) · *boş* (boş liste ve boş site hâli). Adlar adaydır; bileşen kimliği yazım turunda verilir (UI0-05) |
| ekran dışı — e-posta (`08`) | Satırın çıktısı bir e-postadır | E-postanın metni ve şablonu `08`'in işidir; `04` yalnız e-postanın ekranda bıraktığı izi taşır (karar kaydı §10.2, "`04`'ün kapsamı") |
| ekran dışı — arka plan | Sistemin kendiliğinden yaptığı işlem ya da zamanlayıcı: ayırma, donma, kendiliğinden iptal, imha | Kullanıcının karşısına bir ekran çıkmaz; sonucu bir ekranda görünüyorsa o ekran da yazılır |
| ekran dışı — ürünün dışında | Ödeme sağlayıcısının sayfası, banka, kargo, firmanın kendi yazışması, merci | Ürün o adımı göstermez ve izlemez (`03 §0.3.2`'nin dış olayı; UI4-03) |
| ekran dışı — mimari (`05`) | Arama motoru verileri, adres üretimi, veri kaybı toleransı, genel istek hızı sınırı | Karşılığı mimaridedir (`03 §0.1.4`) |
| ekran dışı — doğrulama (`12`) | Tarayıcı tabanı ve erişilebilirlik denetimi gibi yalnız doğrulanan kurallar | Ekrana değil doğrulama ölçütüne dönüşür (`03 §0.1.4`) |
| ekran dışı — kurulum (`10 §4.1`) | Kurulum tarafının panelin dışındaki işi (ÖK-1…ÖK-7) | Ekran doğurmaz (karar kaydı §10.3, tamlık taraması) — 1a'da kullanılmadı, 1b'nin `03 §10` satırları için |
| ekran dışı — yazım konvansiyonu | Sözlük, aktör listesi, atıf biçimi | `04`'ün başlık notuna yazılır (K-726; UI0-05), ekran değildir |
| yoktur — kapsam dışı | Kaynağın "yoktur" dediği yetenek (`03 §0.1.3`; `10 §3`) | Ekrana girmez; ilgili ekran tanımında "yoktur" diye anılır. Yokluk bir ekranın görünümünü değiştiriyorsa (sunulmayan düğme) satır o ekrana eşlenir |

#### 1.1.3 MVP Kapsamı — `10 §2` KP satırları (77)

Kapsam ağıdır: her satır en az bir ekrana ya da adıyla yazılmış bir ekran dışı değere eşlenir (K-727). Sıra `10 §2`'nin sırasıdır.

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| KP-1 | Üç seviyeli kategori ağacında gezinme; boş kategori menüde görünmez | E-02 · ortak bileşen: çerçeve | eşlendi |
| KP-2 | Ürün adında arama; Türkçe karaktere duyarsız | E-03 · ortak bileşen: çerçeve | eşlendi |
| KP-3 | Fiyat aralığı ve stok durumuna göre süzme; tek sabit düzen | E-02 · E-03 | eşlendi |
| KP-4 | Varyant seçimi; tükenmiş ya da açılmamış kombinasyon seçilemez | E-04 | eşlendi |
| KP-5 | Ürün sayfası: görsel, açıklama, KDV dahil fiyat, fiyat tarihi, üretim yeri | E-04 | eşlendi |
| KP-6 | Üç ürün tipi aynı katalogda ve aynı sepette | E-04 · E-12 · E-13 | eşlendi |
| KP-7 | Arşivlenmiş ürün sayfası; taslak ve silinmiş ürün "sayfa bulunamadı" | E-05 · E-06 | eşlendi |
| KP-8 | Hesap açmadan sipariş; misafirin e-postası özette görünür ve düzeltilir | E-13 · E-37 | eşlendi |
| KP-9 | Sepete ekleme; canlı fiyat; stok ve ürün sınırı | E-04 · E-12 | eşlendi |
| KP-10 | Üyenin sepeti hesapta, misafirinki tarayıcıda; girişte birleşir | E-12 | eşlendi |
| KP-11 | Kupon kodu; sipariş tutarını sıfıra indiremez | E-13 | eşlendi |
| KP-12 | Teslimat ve fatura adresi; adres defterinden seçim, deftere kaydetme | E-13 · E-26 · ortak bileşen: adres | eşlendi |
| KP-13 | Kargo ücreti, ücretsiz kargoya kalan tutar, asgari tutar, teslimat illeri | E-12 · E-13 | eşlendi |
| KP-14 | Onay özeti, Ön Bilgilendirme Formu, cayma özeti (K-831), onay kutuları, ödeme yükümlülüğü düğmesi | E-13 | eşlendi |
| KP-15 | Kart (sağlayıcının sayfasında, 3D Secure) ya da havale; ekranda sipariş numarası ve IBAN | E-14 · E-16 · ekran dışı — ürünün dışında | eşlendi |
| KP-16 | Stok, kontenjan ve kupon hakkı ödeme süresince ayrılır | ekran dışı — arka plan | ekran dışı |
| KP-17 | Tahmin edilemez sipariş numarası; sipariş anında donan değerler | E-14 · E-16 · ekran dışı — arka plan | eşlendi |
| KP-18 | Sipariş sayfasına üç giriş yolu: geçmiş, numara ve e-posta, erişim anahtarı | E-15 · E-16 · E-27 | eşlendi |
| KP-19 | Kargoya verme süresi vitrinde; takip bilgisi ve "Takip et" sipariş sayfasında | E-04 · E-16 | eşlendi |
| KP-20 | Dijital ürünün sipariş sayfasından indirilmesi | E-16 | eşlendi |
| KP-21 | Müşterinin sipariş, kalem ya da adet iptali, firma onayı beklemeden; gecikme feshinde seçim yok | E-16 · E-17 | eşlendi |
| KP-22 | Sipariş sayfasından cayma — fiziksel ve hizmet kalemi, adetle | E-16 · E-18 | eşlendi |
| KP-23 | Sipariş sayfasından ayıp talebi — ayıplı adetle | E-16 · E-19 | eşlendi |
| KP-24 | Tek kalemin ya da kalemin bir kısmının (adet) iptali ya da iadesi, ardışık işlemler; para işleme giren adet kadar döner | E-16 · E-17 · E-18 · E-37 | eşlendi |
| KP-25 | Ad, e-posta ve şifreyle hesap açma; doğrulanana kadar çalışmaz | E-20 · E-21 | eşlendi |
| KP-26 | Google hesabıyla giriş | E-22 · E-20 · ekran dışı — ürünün dışında | eşlendi |
| KP-27 | "Beni hatırla", şifre sıfırlama ve değiştirme, ad ve e-posta değiştirme, adres defteri, geri alma | E-22 · E-23 · E-25 · E-26 · E-28 | eşlendi |
| KP-28 | Misafir siparişlerinin hesaba düşmesi; e-posta düzeltmesinde bağın güncellenmesi | E-27 · E-37 · ekran dışı — arka plan | eşlendi |
| KP-29 | Üyenin hesabını silmesi ya da firmanın talep üzerine silmesi | E-25 · E-40 | eşlendi |
| KP-30 | Kişisel veri başvurusu: iletişim formunun "KVKK talebi" tipi | E-10 · E-11 | eşlendi |
| KP-77 | Panelin salt okunur üye kaydı görünümü ve talep üzerine hesap silme | E-40 | eşlendi |
| KP-31 | Ana sayfada kurumsal tanıtım ve ürün vitrini birlikte | E-01 | eşlendi |
| KP-32 | Hakkımızda, hizmet tanıtımı, referans iş, SSS ve genel sayfalar; "İlgili ürünler" | E-07 · E-08 · E-09 | eşlendi |
| KP-33 | İletişim sayfası: iletişim bilgileri, şubeler, "Haritada aç", form | E-10 | eşlendi |
| KP-34 | İletişim formundan girişsiz talep | E-10 · E-38 · E-39 | eşlendi |
| KP-35 | Yasal kimlik ve iletişim bilgileri her sayfadan erişilebilir; ETBİS bandı; "İşlem rehberi" | ortak bileşen: çerçeve · E-10 · E-11 | eşlendi |
| KP-36 | Sosyal medya ve WhatsApp bağlantıları, duyuru şeridi, "Paylaş" düğmesi | ortak bileşen: çerçeve · E-04 · E-08 | eşlendi |
| KP-37 | Arama motoru verileri otomatik; kapalı sayfalar | ekran dışı — mimari (`05`) | ekran dışı |
| KP-38 | Satış kapalıyken vitrin: ürünler görünür, sepete ekleme ve ödeme kapalı | ortak bileşen: satış-kapalı · E-04 · E-12 · E-31 | eşlendi |
| KP-39 | Ürünün ve varyantlarının tanımlanıp yayına alınması | E-32 · E-33 | eşlendi |
| KP-40 | Ürünün taslak, yayında, arşiv arasında taşınması; "Taslak" bandıyla önizleme; kalıcı silme | E-32 · E-33 · ortak bileşen: taslak | eşlendi |
| KP-41 | Kategori ağacı; ürünün birden çok kategoriye asılması | E-34 · E-33 | eşlendi |
| KP-42 | Ürün görselleri, alternatif metin, metin biçimi seti | E-33 | eşlendi |
| KP-43 | Tarihli yüzde indirim; referans fiyatı sistem hesaplar | E-33 · E-04 | eşlendi |
| KP-44 | Dijital dosyanın yüklenmesi; indirme hakkının yenilenmesi | E-33 · E-37 | eşlendi |
| KP-45 | Cayma hakkı istisnası işareti ve kapalı listeden sebep | E-33 · E-13 · E-16 | eşlendi |
| KP-46 | Sipariş listesinde arama ve süzme; "ödendi", kargoya verme, teslim, hizmet tamamlama | E-36 · E-37 | eşlendi |
| KP-47 | Firma iptali — kapalı listeden sebep; "stokta bulunamadı" uyarısı | E-37 · ortak bileşen: onay | eşlendi |
| KP-48 | Sipariş müdahaleleri: adres, kalem çıkarma, takip, tarih, durum düzeltmesi, iç not, başka kanal kaydı, e-posta düzeltmesi | E-37 | eşlendi |
| KP-49 | Ayıp talebini çözme ve yeniden açma; iletişim taleplerini listeleme ve kapatma | E-38 · E-39 | eşlendi |
| KP-50 | Panel ana sayfasında altı sayaç ve listeleri | E-31 · E-36 | eşlendi |
| KP-51 | Manuel adım bütçesi: sipariş başına en fazla üç zorunlu elle adım | E-37 | eşlendi |
| KP-52 | Siparişlerin CSV olarak dışa aktarılması | E-53 | eşlendi |
| KP-53 | Satış özeti: dönem, sipariş sayısı, ciro, oranlar | E-51 | eşlendi |
| KP-54 | Kurumsal içerik: taslak, önizleme, yayın, silme | E-41 · ortak bileşen: taslak | eşlendi |
| KP-55 | Ana sayfa düzeni seçimi, menü adları, sosyal bağlantılar | E-42 | eşlendi |
| KP-56 | Logo, marka adı, site simgesi, marka rengi, platform imzası | E-43 | eşlendi |
| KP-57 | Duyurunun taslakta hazırlanıp tarihli yayımlanması | E-41 | eşlendi |
| KP-58 | Firma kimliği — firma tipine göre zorunlu alanlar | E-44 | eşlendi |
| KP-59 | Havale ve IBAN; kargo ücreti, eşik, teslimat illeri, süreler, iade adresi | E-45 · E-46 | eşlendi |
| KP-60 | Satışın geçici kapatılması | E-44 | eşlendi |
| KP-61 | Aydınlatma metni ve çerez politikasının düzenlenmesi; üretilen iki metin | E-47 | eşlendi |
| KP-62 | Yönetici daveti, geri çekme, kaldırma | E-49 · E-30 | eşlendi |
| KP-63 | İşlem izinin okunması | E-52 | eşlendi |
| KP-64 | İşletme parametrelerinin panelden değiştirilmesi | E-46 | eşlendi |
| KP-65 | Kurulum kontrol listesi; site boş kurulur | E-31 | eşlendi |
| KP-66 | Müşteriye on altı olayda e-posta (B-1…B-16) | ekran dışı — e-posta (`08`) | ekran dışı |
| KP-67 | Firmaya ve yöneticilere bildirim e-postaları (F-1…F-6) | ekran dışı — e-posta (`08`) | ekran dışı |
| KP-68 | Yanıt adresi; yeniden deneme; panelde "e-posta ulaşmadı" işareti ve kanal uyarısı | ekran dışı — e-posta (`08`) · E-37 · E-31 | eşlendi |
| KP-69 | Duyarlı tek site; panelin her işi telefondan | ortak bileşen: taban | eşlendi |
| KP-70 | Tarayıcı tabanı — son iki büyük sürüm | ekran dışı — doğrulama (`12`) | ekran dışı |
| KP-71 | Erişilebilirlik tabanı — Kontrol Listesi A Seviyesi ve WCAG 2.2 | ortak bileşen: taban | eşlendi |
| KP-72 | Deneme limitleri — nötr mesaj | ortak bileşen: mesaj | eşlendi |
| KP-73 | Çerez onayı yoktur; yalnız zorunlu çerezler | yoktur — kapsam dışı · E-11 | eşlendi |
| KP-74 | Aydınlatma metni bağlantısı her kişisel veri ekranında; periyodik imha | E-20 · E-22 · E-13 · E-10 · E-16 · E-17 · E-18 · E-19 · ekran dışı — arka plan | eşlendi |
| KP-75 | Sipariş tarafında veri kaybı toleransı sıfır — tek istisna: sunucunun diskinin kalıcı kaybında en çok son bir dakika; bir dakika aktarım çalışırken geçerlidir, aktarım durmuşken pencere aktarımın durduğu ana kadar uzar — kalan risk (K-888, K-939) | ekran dışı — mimari (`05`) | ekran dışı |
| KP-76 | Eşzamanlı düzenleme uyarısı; sipariş işlemleri güncel hâle karşı | E-33 · E-41 · E-37 · ortak bileşen: mesaj | eşlendi |

#### 1.1.4 Kullanıcı Akışları — müşteri tarafı (378)

`03`'ün satırları satır kimliğiyle, tek tek (K-727). Özet satırın kendisinden — aktörün yaptığı ve sistemin cevabı — alınmıştır. Hata, zaman aşımı, itiraz ve kötüye kullanım satırlarının ekranı, bağlandıkları ana akış adımının ekranıdır. Yöneticinin müşteri akışını ilerleten adımları panel adayına (çoğu E-37) eşlenmiştir; panelin kendi akış satırları (`03 §8`) §1.1.8'dedir. `03 §2.10.2`–§2.10.5 anlatılardır, numaralı satır taşımaz ve işaret ettikleri satırlar üzerinden eşlenir (K-730).

**§1.6.1 Geri alınamaz onay isteyen işlemler (8)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §1.6.1.1` | Havale "ödendi" işaretinin onayı; dijital kalemde düzeltilemeyeceği önceden söylenir | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.6.1.2` | Kargoya verme ve yeniden gönderim onayı | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.6.1.3` | Firma iptali onayı; "stokta bulunamadı" sebebinde yasal uyarı | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.6.1.4` | Geri ödemenin işlenmesi onayı — tutar bazlı kısmi geri ödeme dahil | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.6.1.5` | Kart hattında karta para gönderen kalem çıkarma onayı | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.6.1.6` | İade reddi onayı — sonucu tek cümleyle söyler | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.6.1.7` | Başka kanaldan gelen cayma ya da gecikme feshi bildiriminin kaydı onayı | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.6.1.8` | Üye hesabının talep üzerine silinmesi onayı | E-40 · ortak bileşen: onay | eşlendi |

**§1.11 Durum × rol × işlem — müşteri, sipariş sayfası (14)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §1.11.1` | Siparişi bütünüyle iptal etmek — Alındı + Bekliyor | E-16 · E-17 | eşlendi |
| `03 §1.11.2` | Fiziksel kalemi iptal etmek — ödeme onayından kargoya verilene kadar | E-16 · E-17 | eşlendi |
| `03 §1.11.3` | Hizmet kalemini iptal etmek — "tamamlandı" işaretine kadar | E-16 · E-17 | eşlendi |
| `03 §1.11.4` | Dijital kalemi iptal etmek — yoktur, düğme sunulmaz | E-16 | eşlendi |
| `03 §1.11.5` | Fiziksel kalemden caymak — Kargoya verildi'den sonra | E-16 · E-18 | eşlendi |
| `03 §1.11.6` | Hizmet kaleminden caymak — ödeme onayından sonra | E-16 · E-18 | eşlendi |
| `03 §1.11.7` | Dijital kalemden caymak — yoktur, düğme sunulmaz | E-16 | eşlendi |
| `03 §1.11.8` | Gecikme nedeniyle fesih — Z-11 geçmiş, teslim tarihi girilmemiş | E-16 · E-17 | eşlendi |
| `03 §1.11.9` | Ayıp talebi açmak ("sorun bildir") | E-16 · E-19 | eşlendi |
| `03 §1.11.10` | Ayıp talebini yeniden açmak — Çözüldü'yken, Z-18 içinde | E-16 · E-19 | eşlendi |
| `03 §1.11.11` | Geri ödeme IBAN'ını girmek — havale hattında | E-16 · E-17 · E-18 · ortak bileşen: IBAN | eşlendi |
| `03 §1.11.12` | Girilmiş IBAN'ı düzeltmek — geri ödeme işlenene kadar | E-16 · ortak bileşen: IBAN | eşlendi |
| `03 §1.11.13` | Havale bilgisini görmek — donmuş IBAN, Alındı + Bekliyor | E-14 · E-16 | eşlendi |
| `03 §1.11.14` | Dijital dosyayı indirmek — indirme hakkı kaldıkça | E-16 | eşlendi |

**§2.1 Ziyaretçi: vitrinde gezinme ve ürünü bulma (11)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.1.1` | Ana sayfa: firmanın seçtiği düzen; duyuru şeridi her sayfanın üstünde | E-01 · ortak bileşen: çerçeve | eşlendi |
| `03 §2.1.2` | Menüden kategoriye giriş; kategori sayfası alt dallarla tek liste, kırıntı yolu | E-02 · ortak bileşen: çerçeve · ortak bileşen: kart | eşlendi |
| `03 §2.1.3` | Ürün adıyla arama; sonuç kategori sayfasının düzeniyle | E-03 · ortak bileşen: çerçeve | eşlendi |
| `03 §2.1.4` | Listeyi süzme: fiyat aralığı ve stok durumu | E-02 · E-03 | eşlendi |
| `03 §2.1.5` | Ürün kartından ürün sayfası: görsel, fiyat, üretim yeri, indirim, kargoya verme süresi | E-04 · ortak bileşen: kart | eşlendi |
| `03 §2.1.6` | Varyant seçimi; tükenmiş ve açılmamış kombinasyon görünür, seçilemez | E-04 | eşlendi |
| `03 §2.1.7` | Bütün varyantları tükenmiş ürün "Tükendi" işaretiyle kalır | E-04 · ortak bileşen: kart | eşlendi |
| `03 §2.1.8` | Varyantı adediyle sepete ekleme | E-04 · E-12 | eşlendi |
| `03 §2.1.9` | Satış kapalıyken gezme: ürünler görünür, sepete ekleme ve ödeme kapalı | E-04 · E-12 · ortak bileşen: satış-kapalı | eşlendi |
| `03 §2.1.10` | Arşivlenmiş ürünün adresi: "Bu ürün artık satılmıyor" sayfası | E-05 | eşlendi |
| `03 §2.1.11` | Taslak ya da silinmiş ürünün adresi: "Sayfa bulunamadı"; yöneticiye "Taslak" bandı | E-06 · E-04 · ortak bileşen: taslak | eşlendi |

**§2.2 Ziyaretçi: kurumsal içerik ve iletişim formu (10)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.2.1` | Ana sayfanın kurumsal blokları: Hakkımızda, işaretli hizmet ve referanslar | E-01 | eşlendi |
| `03 §2.2.2` | Menüden içerik tipine giriş; liste sayfaları elle sırayla | E-07 · ortak bileşen: çerçeve | eşlendi |
| `03 §2.2.3` | İçerik sayfası; SSS tek sayfa; hizmet tanıtımında "Bize ulaşın"; video bağlantısı | E-08 · E-09 | eşlendi |
| `03 §2.2.4` | "İlgili ürünler"den ürün sayfasına geçiş | E-08 · ortak bileşen: kart | eşlendi |
| `03 §2.2.5` | İletişim sayfası: iletişim ve yasal kimlik bilgileri, şubeler, form | E-10 | eşlendi |
| `03 §2.2.6` | Her sayfanın üst ve alt bölümü: sosyal bağlantılar, altbilgi bağlantıları, platform imzası, ETBİS bandı | ortak bileşen: çerçeve | eşlendi |
| `03 §2.2.7` | İletişim formunu açma; veri toplayan girişlerin kapısı (K-850); üyede ön dolu alanlar | E-10 | eşlendi |
| `03 §2.2.8` | Formu doldurup gönderme; kapalı beş konu tipi | E-10 | eşlendi |
| `03 §2.2.9` | Cevabı bekleme: gönderene numara ve takip sayfası verilmez | E-10 · E-39 | eşlendi |
| `03 §2.2.10` | Taslak ya da silinmiş içeriğin adresi: "Sayfa bulunamadı" | E-06 | eşlendi |

**§2.3 Müşteri: sepet (8)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.3.1` | Sepete ekleme; stok ve "bir siparişte en fazla" sınırı mesajları | E-04 · E-12 · ortak bileşen: mesaj | eşlendi |
| `03 §2.3.2` | Sepeti açma; canlı fiyat, "fiyatı değişti" işareti | E-12 | eşlendi |
| `03 §2.3.3` | Adet değiştirme ve kalem çıkarma | E-12 | eşlendi |
| `03 §2.3.4` | Satın alınamaz kalem sepette kalır: "Tükendi", "Bu adette stok yok", sınır mesajı | E-12 | eşlendi |
| `03 §2.3.5` | Vitrinden kalkan kalem sepetten çıkar, bir kez söylenir | E-12 · ortak bileşen: mesaj | eşlendi |
| `03 §2.3.6` | Girişte iki sepetin birleşmesi; eklenen ürünler bir kez adıyla söylenir | E-12 · E-22 · ortak bileşen: mesaj | eşlendi |
| `03 §2.3.7` | Çıkışta sepet hesapla gider, tarayıcıda boş görünür | E-12 · ortak bileşen: çerçeve | eşlendi |
| `03 §2.3.8` | Ödeme adımına geçiş; asgari sipariş tutarı ve satış kapısı denetimi | E-12 · E-13 | eşlendi |

**§2.4 Müşteri: ödeme adımı ve sipariş onayı (9)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.4.1` | Ödeme adımının açılışı; misafirin e-postası; "bu e-posta kayıtlı" giriş hatırlatması | E-13 · E-22 (GAP-4) | eşlendi |
| `03 §2.4.2` | Teslimat adresi: defterden seçim ya da yeni adres, deftere kaydetme | E-13 · ortak bileşen: adres | eşlendi |
| `03 §2.4.3` | Fatura adresi: varsayılan aynı, "fatura adresim farklı" | E-13 · ortak bileşen: adres | eşlendi |
| `03 §2.4.4` | Kupon kodu girme, değiştirme, kaldırma | E-13 | eşlendi |
| `03 §2.4.5` | Ödeme yöntemi seçimi; kart "şu an kullanılamıyor", havale tavanı (L-8) | E-13 | eşlendi |
| `03 §2.4.6` | Onay özeti: kalemler, döküm, toplam, misafirin e-postası, Ön Bilgilendirme Formu, sabit metin ve aydınlatma bağlantısı, kutuların üstünde cayma özeti (K-831) | E-13 | eşlendi |
| `03 §2.4.7` | Onay kutuları: iki kutu; dijital ve hizmet kaleminde ek kutular | E-13 | eşlendi |
| `03 §2.4.8` | "Siparişi onayla — ödeme yükümlülüğü doğar"; onay anında yeniden değerlendirme | E-13 · E-12 | eşlendi |
| `03 §2.4.9` | Sipariş oluşur: numara, donma, ayırma | E-14 · E-27 · ekran dışı — arka plan | eşlendi |

**§2.5 Müşteri: ödeme ve teslim (17)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.5.1.1` | Kart bilgisi sağlayıcının sayfasında ya da çerçevesinde girilir | ekran dışı — ürünün dışında | ekran dışı |
| `03 §2.5.1.2` | 3D Secure sonrası dönüş sipariş sayfasına; ödeme bekleniyor hâli | E-16 | eşlendi |
| `03 §2.5.1.3` | Kart reddedilir: sipariş sayfası ödemenin gerçekleşmediğini söyler; sepet durur | E-16 · E-12 · E-27 · E-36 | eşlendi |
| `03 §2.5.1.4` | Ödeme yarıda kalır; Z-7 dolunca son sorgu | E-16 · E-12 · E-36 · E-37 · ortak bileşen: rozet · ekran dışı — arka plan | eşlendi |
| `03 §2.5.2.1` | Havaleyle onay: ekranda donmuş IBAN ve sipariş numarası | E-14 · E-16 | eşlendi |
| `03 §2.5.2.2` | Müşteri bankasından havale yapar | ekran dışı — ürünün dışında | ekran dışı |
| `03 §2.5.2.3` | Havale ödeme hatırlatması (B-3) | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §2.5.2.4` | Yönetici "ödendi" işaretler; panel donmuş IBAN'ı gösterir | E-37 | eşlendi |
| `03 §2.5.2.5` | Süre dolunca kendiliğinden iptal | E-16 · ekran dışı — arka plan | eşlendi |
| `03 §2.5.2.6` | Ödeme beklenirken vazgeçme: sipariş bütünüyle iptal | E-16 · E-17 | eşlendi |
| `03 §2.5.3.1` | Ödeme onayının işlenmesi: stok düşer, süreler başlar, dijital teslim | E-16 · E-12 · ekran dışı — arka plan | eşlendi |
| `03 §2.5.3.2` | Dijital dosyanın sipariş sayfasından indirilmesi; hak dolunca iletişim formu | E-16 · E-10 · E-37 | eşlendi |
| `03 §2.5.3.3` | Kargoya verme: sipariş sayfasında şirket, takip numarası, "Takip et" | E-37 · E-16 | eşlendi |
| `03 §2.5.3.4` | "Teslim edilemedi": gönderi firmaya döner | E-37 · E-16 | eşlendi |
| `03 §2.5.3.5` | Teslim işareti ve teslim tarihi; cayma penceresi başlar | E-37 · E-16 | eşlendi |
| `03 §2.5.3.6` | Hizmet kalemi "tamamlandı" işareti | E-37 · E-16 | eşlendi |
| `03 §2.5.3.7` | Fiziksel kalemsiz siparişin izlenmesi: Alındı → Teslim edildi | E-16 | eşlendi |

**§2.6 Müşteri: sipariş takibi (7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.6.1` | Üye sipariş geçmişinden siparişi açar | E-27 · E-16 | eşlendi |
| `03 §2.6.2` | Misafir alıcı sipariş numarası ve e-postayla sorgular (L-5) | E-15 · E-16 | eşlendi |
| `03 §2.6.3` | Sipariş e-postasındaki erişim anahtarlı bağlantı | E-16 | eşlendi |
| `03 §2.6.4` | Sipariş sayfasının içeriği: iki eksen, kalemler, gerçekleşmiş geri ödemeler (K-826), adresler, takip, indirme, IBAN, metin sürümleri, açık işlemler | E-16 | eşlendi |
| `03 §2.6.5` | E-posta ulaşmaz: bilgi sipariş sayfasında; panelde "e-posta ulaşmadı" | E-16 · E-36 · E-37 | eşlendi |
| `03 §2.6.6` | Hesap silinir ya da e-posta değişir: sipariş misafir yolundan sürer | E-15 · E-16 | eşlendi |
| `03 §2.6.7` | Misafir e-postasını yanlış yazmış: firmaya ulaşır, yönetici düzeltir | E-10 · E-37 | eşlendi |

**§2.7 Müşteri: iptal ve gecikme feshi (8)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.7.1` | Ödeme beklenirken siparişin bütünüyle iptali | E-16 · E-17 · E-27 · ortak bileşen: onay (GAP-1) | eşlendi |
| `03 §2.7.2` | Ödenmiş siparişte fiziksel kalem iptali; havalede IBAN girişi | E-16 · E-17 · E-37 | eşlendi |
| `03 §2.7.3` | Ödenmiş siparişte hizmet kalemi iptali | E-16 · E-17 · E-37 | eşlendi |
| `03 §2.7.4` | Ödenmiş dijital kalemin iptali yoktur | E-16 | eşlendi |
| `03 §2.7.5` | Geri ödeme IBAN'ının girilmesi ve düzeltilmesi; aydınlatma bağlantısı | E-16 · E-17 · E-18 · ortak bileşen: IBAN | eşlendi |
| `03 §2.7.6` | İptalin geri ödemesi: kartta kendiliğinden, havalede yönetici | E-37 · E-16 · ekran dışı — arka plan | eşlendi |
| `03 §2.7.7` | Gecikme nedeniyle fesih; havalede IBAN | E-16 · E-17 · E-37 | eşlendi |
| `03 §2.7.8` | Feshin geri ödemesi; kargodaki mal firmaya döner | E-37 · E-16 | eşlendi |

**§2.8 Müşteri: cayma ve iade (15)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.8.1.1` | Cayma düğmesinin görünürlüğü; koşullu istisnada koşul metni | E-16 · E-18 | eşlendi |
| `03 §2.8.1.2` | Cayma beyanı: kalem ve adet seçimi, iade adresi, gönderme yükümlülüğü, IBAN | E-18 · E-37 · ortak bileşen: IBAN (GAP-1) | eşlendi |
| `03 §2.8.1.3` | Teslim beyanla aynı güne işaretlenir: panel sırayı sorar | E-37 | eşlendi |
| `03 §2.8.1.4` | Müşteri malı karşı ödemeli gönderir | ekran dışı — ürünün dışında | ekran dışı |
| `03 §2.8.1.5` | İade malının teslim alınması ve ulaşma tarihi | E-37 · E-16 | eşlendi |
| `03 §2.8.1.6` | Koruyucu ambalajı açılmış mal: iade reddi | E-37 · E-16 | eşlendi |
| `03 §2.8.1.7` | Kullanılmış ya da hasarlı dönen mal: ret ve kesinti yoktur | E-37 | eşlendi |
| `03 §2.8.1.8` | Mal hiç gönderilmez: "iade malı bekleniyor", "mal dönmedi" kapanışı | E-37 | eşlendi |
| `03 §2.8.2.1` | Hizmet kaleminin cayma düğmesinin görünürlüğü | E-16 | eşlendi |
| `03 §2.8.2.2` | Hizmet kaleminden cayma: iade adresi gösterilmez; IBAN | E-18 | eşlendi |
| `03 §2.8.3.1` | Dijital kalemden cayma yoktur | E-16 | eşlendi |
| `03 §2.8.4.1` | Caymanın geri ödemesinin işlenmesi | E-37 · E-16 | eşlendi |
| `03 §2.8.4.2` | Geri ödeme havalesi gerçekleşmez: IBAN alanı yeniden açılır | E-37 · E-16 | eşlendi |
| `03 §2.8.4.3` | Kart iadesi gerçekleşmez: yönetici yeniden dener ya da havale yolunu açar, sipariş sayfası söyler; sonucu bilinmeyen iadede yol sonuç gelene ya da yöneticinin "gerçekleşmedi" işaretine kadar kapalı (K-940) | E-37 · E-16 | eşlendi |
| `03 §2.8.4.4` | Başka kanaldan cayma bildirimi: yönetici kaydeder; IBAN alanı | E-37 · E-16 | eşlendi |

**§2.9 Müşteri: ayıp talebi (6)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.9.1` | "Sorun bildir"in görünürlüğü ve süresi (Z-18) | E-16 · E-10 | eşlendi |
| `03 §2.9.2` | Kalem ve ayıplı adet seçimi ve sorunun açıklaması; iade adresi; aydınlatma bağlantısı | E-19 · E-38 · E-37 | eşlendi |
| `03 §2.9.3` | Talep açıkken sipariş sayfası talebin durumunu gösterir | E-16 | eşlendi |
| `03 §2.9.4` | Çözüm sistemin dışında yürür | ekran dışı — ürünün dışında · E-37 · E-16 | eşlendi |
| `03 §2.9.5` | Yönetici talebi "çözüldü" işaretler | E-38 · E-37 · E-16 | eşlendi |
| `03 §2.9.6` | Müşteri talebi yeniden açar | E-16 · E-19 | eşlendi |

**§2.10 Uçtan uca anlatılar — 2.10.1'in adım tablosu (8)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §2.10.1.1` | Ürünü bulma ve varyant seçimi (2.1.2–2.1.6) | E-02 · E-03 · E-04 | eşlendi |
| `03 §2.10.1.2` | Sepete ekleme (2.3.1) | E-04 · E-12 | eşlendi |
| `03 §2.10.1.3` | Ödeme adımında adres, kupon, yöntem (2.4.1–2.4.5) | E-13 | eşlendi |
| `03 §2.10.1.4` | Özet, form, iki kutu ve onay (2.4.6–2.4.8) | E-13 | eşlendi |
| `03 §2.10.1.5` | Sipariş oluşur (2.4.9) | E-14 | eşlendi |
| `03 §2.10.1.6` | Ödeme: kartta 3D Secure, havalede "ödendi" | E-14 · E-16 · E-37 | eşlendi |
| `03 §2.10.1.7` | Hazırlama ve kargoya verme | E-37 · E-16 | eşlendi |
| `03 §2.10.1.8` | Teslim işareti ve tarihi | E-37 · E-16 | eşlendi |

**§3.1 Bütün akışlara uygulanan ilkeler (6)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §3.1.1` | Hiçbir akış bir e-postanın ulaşmasına bağlı değildir | E-16 · E-20 · E-23 · E-36 · E-37 · E-49 | eşlendi |
| `03 §3.1.2` | Sistem müşterinin ödediği siparişi kendiliğinden iptal etmez | E-16 · E-37 · ekran dışı — arka plan | eşlendi |
| `03 §3.1.3` | Onaylanan özet ile oluşan sipariş birebir aynıdır | E-13 | eşlendi |
| `03 §3.1.4` | Sepet hatalarda korunur | E-12 | eşlendi |
| `03 §3.1.5` | Limit aşımı nötr konuşur | ortak bileşen: mesaj | eşlendi |
| `03 §3.1.6` | Hata ve uyarının anlamı yalnız renkle taşınmaz; biçimi `04`'ün işi | ortak bileşen: mesaj · ortak bileşen: taban | eşlendi |

**§3.2.1 Satın alma hataları (22)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §3.2.1.1` | 3D Secure başarısız ya da kart reddi | E-16 · E-12 · E-27 · E-36 | eşlendi |
| `03 §3.2.1.2` | Banka ekranı kapanır ya da ödeme yarıda kalır | E-16 · E-12 | eşlendi |
| `03 §3.2.1.3` | Onay anında özet değişmiş: güncel özet, yeniden onay | E-13 | eşlendi |
| `03 §3.2.1.4` | Sepetteki kalem tükenmiş ya da kontenjan dolmuş | E-12 · E-13 | eşlendi |
| `03 §3.2.1.5` | Sepetteki ürün arşive ya da taslağa alınmış, silinmiş | E-12 | eşlendi |
| `03 §3.2.1.6` | Stoktan fazla adet: "Bu adette stok yok" | E-04 · E-12 | eşlendi |
| `03 §3.2.1.7` | "Bir siparişte en fazla" sınırı aşılır | E-04 · E-12 | eşlendi |
| `03 §3.2.1.8` | Aynı dijital varyant ikinci kez: "Bu ürün zaten sepetinizde" | E-04 | eşlendi |
| `03 §3.2.1.9` | Önceden alınmış dijital varyant: "Bu ürünü daha önce aldınız — sipariş sayfanızdan indirebilirsiniz" | E-04 | eşlendi |
| `03 §3.2.1.10` | Teslimat yapılmayan il: adres kabul edilmez | E-13 · ortak bileşen: adres | eşlendi |
| `03 §3.2.1.11` | Asgari sipariş tutarının altı: eksik tutar gösterilir | E-12 | eşlendi |
| `03 §3.2.1.12` | Kupon kabul edilmez | E-13 | eşlendi |
| `03 §3.2.1.13` | Misafir e-postasını yanlış yazar: özet gösterir, onaydan sonra firma düzeltir | E-13 · E-10 · E-37 | eşlendi |
| `03 §3.2.1.14` | Hesabı olan kişi misafir sipariş verir: giriş hatırlatması | E-13 | eşlendi |
| `03 §3.2.1.15` | Ödeme sağlayıcısına erişilemez | E-13 · E-12 · E-27 | eşlendi |
| `03 §3.2.1.16` | İptal edilmiş siparişe geç gelen ödeme: kendiliğinden geri ödeme | E-16 · E-37 · ekran dışı — arka plan | eşlendi |
| `03 §3.2.1.17` | Satış kapalıdır | E-04 · E-12 · ortak bileşen: satış-kapalı | eşlendi |
| `03 §3.2.1.18` | Art arda geçersiz kupon (L-6): kupon alanı kapanır | E-13 · ortak bileşen: mesaj | eşlendi |
| `03 §3.2.1.19` | L-7 eşiği: yeni sipariş onaylanamaz | E-13 · E-36 · ortak bileşen: mesaj | eşlendi |
| `03 §3.2.1.20` | Sipariş notu alanı yoktur; yol iletişim formu | E-13 · E-10 | eşlendi |
| `03 §3.2.1.21` | L-8 doluyken havale seçilemez | E-13 · ortak bileşen: mesaj | eşlendi |
| `03 §3.2.1.22` | Harcama itirazı (ters ibraz): ürün bilmez | ekran dışı — ürünün dışında | ekran dışı |

**§3.2.2 Sipariş takibi hataları (6)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §3.2.2.1` | Sipariş e-postası ulaşmaz: bilgi sipariş sayfasında | E-15 · E-16 · E-37 | eşlendi |
| `03 §3.2.2.2` | Yanlış numara ya da e-posta: sayfa açılmaz, L-5 | E-15 · ortak bileşen: mesaj | eşlendi |
| `03 §3.2.2.3` | Hesap silinmiş, sipariş yürüyor: misafir yolu | E-15 · E-16 | eşlendi |
| `03 §3.2.2.4` | Kendiliğinden iptal edilmiş ödenmemiş sipariş listede görünmez | E-27 · E-36 | eşlendi |
| `03 §3.2.2.5` | Misafir siparişinin e-postası sahibi istemeden düzeltilir: B-15, yeniden düzeltme | E-37 · ekran dışı — e-posta (`08`) | eşlendi |
| `03 §3.2.2.6` | Teslimat adresi sahibi istemeden düzeltilir: B-10, geri düzeltme | E-37 · ekran dışı — e-posta (`08`) | eşlendi |

**§3.3 İptal, cayma ve iade hataları (36)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §3.3.1` | Kargodan sonra iptal istenir: iptal düğmesi yok, yol cayma | E-16 | eşlendi |
| `03 §3.3.2` | Z-10 ya da Z-11 aşılır: iptal ve fesih düğmeleri; panelde kanuni faiz uyarısı | E-16 · E-17 · E-37 | eşlendi |
| `03 §3.3.3` | Ödenmiş dijital kalemde iptal ve cayma düğmesi sunulmaz | E-16 | eşlendi |
| `03 §3.3.4` | Cayma istisnalı kalem: mutlakta düğme yok, koşulluda koşul metni | E-16 · E-18 · E-37 | eşlendi |
| `03 §3.3.5` | Tamamlanmış hizmetten cayma: düğme sunulmaz | E-16 | eşlendi |
| `03 §3.3.6` | Cayma penceresi geçmiş: düğme kapanır | E-16 | eşlendi |
| `03 §3.3.7` | Havale geri ödemesinde IBAN beyanla girilir; öteki hâllerde istenir | E-16 · E-17 · E-18 · ortak bileşen: IBAN | eşlendi |
| `03 §3.3.8` | Geri ödeme süresi mal ulaşana kadar başlamaz; panel kalan süreyi gösterir | E-37 · ortak bileşen: süre | eşlendi |
| `03 §3.3.9` | Müşteri kaynaklı teslim edilememe: gidiş kargosu ödenmez | E-37 | eşlendi |
| `03 §3.3.10` | Kısmi iptalden sonra kupon ve kargo yeniden hesaplanmaz | E-16 · E-37 | eşlendi |
| `03 §3.3.11` | Kargodayken vazgeçme: cayma beyanı açık | E-16 · E-18 | eşlendi |
| `03 §3.3.12` | Geç işaretlenen teslimde pencere dolmuş: düğme kapalı | E-16 | eşlendi |
| `03 §3.3.13` | Tek kalemden caymada kargo ücreti geri ödemeye girmez | E-18 · E-37 | eşlendi |
| `03 §3.3.14` | İade kargosu karşı ödemeli gönderilir | E-18 · ekran dışı — ürünün dışında | eşlendi |
| `03 §3.3.15` | Çözülmüş ayıp tekrarlar: talep yeniden açılır | E-16 · E-19 · E-38 · E-37 | eşlendi |
| `03 §3.3.16` | Mal hiç gönderilmez: "iade malı bekleniyor", "mal dönmedi" kapanışı | E-37 | eşlendi |
| `03 §3.3.17` | Teslim alma işareti gecikir: tarih geçmişe dönük girilir | E-37 | eşlendi |
| `03 §3.3.18` | "Mal dönmedi"den sonra mal ulaşır: kalem yeniden açılır | E-37 | eşlendi |
| `03 §3.3.19` | IBAN silindikten sonra mal ulaşır: sipariş sayfasında IBAN alanı açılır | E-16 · E-37 · ortak bileşen: IBAN | eşlendi |
| `03 §3.3.20` | IBAN geç girilir: süre durmaz, alan e-postadan bağımsız görünür | E-16 | eşlendi |
| `03 §3.3.21` | Tamamlanmamış hizmet kaleminden cayma: kalem kapanır | E-18 · E-16 | eşlendi |
| `03 §3.3.22` | Kargodayken cayılan gönderi firmaya döner: teslim alma adımı | E-37 | eşlendi |
| `03 §3.3.23` | Ödeme onayından önce kalem iptali sunulmaz | E-16 · E-17 | eşlendi |
| `03 §3.3.24` | Kart geri ödemesi başarısız: sağlayıcı reddederse "geri ödeme gerçekleşmedi", sonucu bilinmezse "geri ödeme sonucu bekleniyor" işareti (K-940) | E-37 · E-31 | eşlendi |
| `03 §3.3.25` | Başka kanaldan cayma bildirimi: yönetici teyit eder ve kaydeder | E-37 · E-16 | eşlendi |
| `03 §3.3.26` | Yeniden istenen IBAN hiç girilmez: "IBAN bekleniyor" listesi | E-31 · E-37 | eşlendi |
| `03 §3.3.27` | Yanlış IBAN ya da reddedilen havale: düzeltme, "havale gerçekleşmedi" | E-16 · E-37 · ortak bileşen: IBAN | eşlendi |
| `03 §3.3.28` | Kısmen ifa edilmiş hizmetten cayma: tam geri ödeme | E-18 · E-37 | eşlendi |
| `03 §3.3.29` | Fiziksel kalemler teslimden önce kapanır: hizmetin düğmesi sürer | E-16 | eşlendi |
| `03 §3.3.30` | İade gönderisi yolda kaybolur: ürünün dışında | ekran dışı — ürünün dışında | ekran dışı |
| `03 §3.3.31` | Kargodan önce başka kanaldan cayma: "müşteriyle anlaşıldı" iptali | E-37 | eşlendi |
| `03 §3.3.32` | Pencere dışı ya da mutlak istisnada cayma isteği: düğme açılmaz | E-16 · E-37 | eşlendi |
| `03 §3.3.33` | Sahte cayma bildirimi: siparişin kanalından teyit | E-37 | eşlendi |
| `03 §3.3.34` | Beyan ve teslim aynı gün: panel sırayı sorar, beyan saatini gösterir | E-37 | eşlendi |
| `03 §3.3.35` | Ambalajı açılmış mal: iade reddi seçimi | E-37 | eşlendi |
| `03 §3.3.36` | Kullanılmış mal: ret ve kesinti yoktur | E-37 | eşlendi |

**§3.4 Üyelik hataları (17)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §3.4.1` | Doğrulama bağlantısının süresi dolmuş: "bağlantı geçersiz, yeniden kayıt olun" | E-21 | eşlendi |
| `03 §3.4.2` | Doğrulamadan giriş denemesi: beklendiği söylenir, yeniden isteme yolu | E-22 · E-20 | eşlendi |
| `03 §3.4.3` | Kayıtta e-posta zaten kayıtlı | E-20 | eşlendi |
| `03 §3.4.4` | Sıfırlamada kayıtlı olmayan e-posta: nötr mesaj | E-23 · ortak bileşen: mesaj | eşlendi |
| `03 §3.4.5` | Sıfırlama bağlantısı kullanılmış ya da süresi dolmuş | E-23 | eşlendi |
| `03 §3.4.6` | Zayıf ya da yaygın şifre reddedilir | E-20 · E-23 · E-25 | eşlendi |
| `03 §3.4.7` | Google e-postayı doğrulanmamış verir: kayda yönlendirme | E-22 · E-20 | eşlendi |
| `03 §3.4.8` | Şifresiz Google hesabında "şifremi unuttum" şifre belirler | E-23 | eşlendi |
| `03 §3.4.9` | Yeni e-posta doğrulanmaz: değişiklik geçerli olmaz | E-25 (GAP-3) | eşlendi |
| `03 §3.4.10` | Yürüyen siparişle hesap silme engellenmez | E-25 | eşlendi |
| `03 §3.4.11` | L-1, L-2, L-3 aşımı: geçici engel, nötr mesaj | E-20 · E-22 · E-23 · ortak bileşen: mesaj | eşlendi |
| `03 §3.4.12` | Veri toplayan girişlerin kapısı kapalı — aydınlatma tamamlanıp yayına alınmamış ya da çerez politikası yayında değil: kayıt ve ilk Google girişi kapalı (K-850) | E-20 · E-22 | eşlendi |
| `03 §3.4.13` | E-posta sahibinin haberi olmadan değişir: geri alma bağlantısı | E-28 · ekran dışı — e-posta (`08`) | eşlendi |
| `03 §3.4.14` | Doğrulama bağlantısı defalarca istenir (L-9) | E-20 · ortak bileşen: mesaj | eşlendi |
| `03 §3.4.15` | Geri alma bağlantısı açıkken hesap silinemez: sebep ve bitiş tarihi | E-25 · E-40 | eşlendi |
| `03 §3.4.16` | Google e-postası bekleyen kayda eşleşir: kayıt devralınmaz | E-22 | eşlendi |
| `03 §3.4.17` | Yeniden doğrulamada art arda yanlış şifre (L-1) | E-24 · ortak bileşen: mesaj | eşlendi |
| `03 §3.4.18` | Google adres için yetkili değil ve hesap Google'a bağlı değil: teyit bağlantısı | E-22 · E-21 | eşlendi |

**§4.1 Süre envanterinden zaman aşımı akışları (47)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §4.1.1` | Z-1 doğrulama bağlantısının ömrü | E-21 · E-20 · E-25 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.2` | Z-2 şifre sıfırlama bağlantısının ömrü | E-23 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.3` | Z-3 yönetici daveti bağlantısının ömrü | E-30 · E-49 | eşlendi |
| `03 §4.1.4` | Z-4 kısa oturum: oturum kapanır | E-22 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.5` | Z-5 uzun oturum — "beni hatırla" | E-22 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.6` | Z-6 sepetin ömrü: dolmaz | E-12 | eşlendi |
| `03 §4.1.7` | Z-7 kart ödeme süresi: son sorgu, kendiliğinden iptal | E-16 · E-36 · E-37 · ortak bileşen: rozet · ekran dışı — arka plan | eşlendi |
| `03 §4.1.8` | Z-8 havale ödeme süresi: kendiliğinden iptal | E-16 · ortak bileşen: süre · ekran dışı — arka plan | eşlendi |
| `03 §4.1.9` | Z-9 havale ödeme hatırlatması (B-3) | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §4.1.10` | Z-10 kargoya verme süresi: iptal düğmesi açık, panelde faiz uyarısı | E-04 · E-16 · E-37 | eşlendi |
| `03 §4.1.11` | Z-11 yasal teslim üst sınırı: gecikme feshi düğmesi açılır | E-16 | eşlendi |
| `03 §4.1.12` | Z-12 teslim tarihi girilmezse sipariş Kargoya verildi'de kalır | E-37 · E-16 | eşlendi |
| `03 §4.1.13` | Z-39 ifa süresi: iptal düğmesi açık, panelde faiz uyarısı | E-16 · E-37 | eşlendi |
| `03 §4.1.14` | Z-13 cayma penceresi — fiziksel: düğme kapanır | E-16 · ortak bileşen: süre | eşlendi |
| `03 §4.1.15` | Z-14 cayma penceresi — hizmet | E-16 | eşlendi |
| `03 §4.1.16` | Z-15 dijital kalemde hak üçüncü kutuyla düşer | E-13 | eşlendi |
| `03 §4.1.17` | Z-16 caymanın geri ödeme süresi | E-37 · ortak bileşen: süre | eşlendi |
| `03 §4.1.18` | Z-42 iade malını gönderme süresi: "mal dönmedi" kapanışı açılır | E-18 · E-37 | eşlendi |
| `03 §4.1.19` | Z-17 iptalin geri ödeme süresi | E-37 · ortak bileşen: süre | eşlendi |
| `03 §4.1.20` | Z-47 ifanın imkânsızlaştığının bildirimi: sayaç tutulmaz | E-37 · ekran dışı — e-posta (`08`) | eşlendi |
| `03 §4.1.21` | Z-18 ayıp talebinin süresi: kanal kapanır | E-16 · E-10 | eşlendi |
| `03 §4.1.22` | Z-19 indirme hakkı: adet dolunca indirme kapanır | E-16 · E-37 | eşlendi |
| `03 §4.1.23` | Z-20 indirimin tarih aralığı | E-33 · E-04 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.24` | Z-21 referans fiyatın geriye bakış penceresi | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.25` | Z-22 kuponun tarih aralığı | E-35 · E-13 | eşlendi |
| `03 §4.1.26` | Z-23 duyurunun tarih aralığı | ortak bileşen: çerçeve · E-41 | eşlendi |
| `03 §4.1.27` | Z-24 ileri tarihli yayın | E-33 · E-41 | eşlendi |
| `03 §4.1.28` | Z-25 KVKK başvurusuna cevap: sayaç tutulmaz | ekran dışı — ürünün dışında | ekran dışı |
| `03 §4.1.29` | Z-26 e-postanın yeniden denenmesi: "e-posta ulaşmadı" işareti | E-36 · E-37 · E-31 · E-49 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.30` | Z-27 deneme limitlerinin penceresi | ortak bileşen: mesaj · ekran dışı — arka plan | eşlendi |
| `03 §4.1.31` | Z-28 sipariş verisinin periyodik imhası | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.32` | Z-41 ödemesi alınmamış siparişin kişisel verisinin imhası | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.33` | Z-29 ayıp talebi kaydının imhası | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.34` | Z-30 işlem izinin imhası | E-52 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.35` | Z-31 hesap verisi silmeyle birlikte silinir | E-25 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.36` | Z-32 sepet hesapla birlikte silinir | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.37` | Z-33 iletişim talebinin silinmesi | E-39 · E-38 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.38` | Z-34 bildirim gönderim kaydı — hesap, yönetim, firma | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.39` | Z-43 bildirim gönderim kaydı — B-1…B-16 | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.40` | Z-35 geri ödeme IBAN'ının silinmesi | E-16 · ekran dışı — arka plan | eşlendi |
| `03 §4.1.41` | Z-36 periyodik imha: panelde düğme yoktur | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.42` | Z-40 giriş kaydının ve sistem kayıtlarının imhası | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.43` | Z-44 imha kaydının silinmesi | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.44` | Z-45 geri alma bağlantısının ömrü | E-28 · E-25 | eşlendi |
| `03 §4.1.45` | Z-46 tanınan tarayıcı işareti | ekran dışı — arka plan | ekran dışı |
| `03 §4.1.46` | Z-37 veri ihlalinde Kurul'a bildirim: sayaç tutulmaz | ekran dışı — ürünün dışında | ekran dışı |
| `03 §4.1.47` | Z-38 malı dönmeyen caymada IBAN'ın kendiliğinden silinmesi | E-16 · E-37 · ekran dışı — arka plan | eşlendi |

**§4.2 Kendiliğinden işleyen anlar (12)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §4.2.1` | Sipariş onayı: numara, donma, ayırma | E-14 · ekran dışı — arka plan | eşlendi |
| `03 §4.2.2` | Ödeme onayı: kesin düşme, süreler, dijital teslim | E-16 · E-12 · ekran dışı — arka plan | eşlendi |
| `03 §4.2.3` | Kendiliğinden iptal | E-16 · ekran dışı — arka plan | eşlendi |
| `03 §4.2.4` | İptal, çıkarma ve feshte stok ve kupon dönüşü | ekran dışı — arka plan | ekran dışı |
| `03 §4.2.5` | İadede stok ve kontenjan dönüşü | E-37 · ekran dışı — arka plan | eşlendi |
| `03 §4.2.6` | Kısmi iptal ve iadede kupon ve kargo | ekran dışı — arka plan | ekran dışı |
| `03 §4.2.7` | Kart hattında kendiliğinden geri ödeme; onay penceresi yoktur | E-37 · ekran dışı — arka plan | eşlendi |
| `03 §4.2.8` | Malı dönmeyen caymada IBAN'ın silinmesi | ekran dışı — arka plan | ekran dışı |
| `03 §4.2.9` | Periyodik imha ve imha kaydı | ekran dışı — arka plan | ekran dışı |
| `03 §4.2.10` | E-postanın yeniden denenmesi; panel ana sayfasında kanal uyarısı | E-31 · ekran dışı — arka plan | eşlendi |
| `03 §4.2.11` | Sitenin kesintisinde süreler işler | ekran dışı — arka plan | ekran dışı |
| `03 §4.2.12` | Havale süresi kesintide dolarsa iptal ertelenir | E-37 · E-16 · ekran dışı — arka plan | eşlendi |

**§5.1 Üç yol ve itirazın yeri (7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §5.1.1` | Sipariş sayfası üç yolu ayrı düğmelerle sunar: iptal, cayma, ayıp talebi | E-16 | eşlendi |
| `03 §5.1.2` | Üç yola girmeyen konu: iletişim formu, "Sipariş hakkında" | E-10 | eşlendi |
| `03 §5.1.3` | Yönetici talebi okur, cevabı e-postayla verir; işlem panelin var olan işlemiyle | E-39 · E-37 | eşlendi |
| `03 §5.1.4` | Çözülmüş ayıp tekrarlar: talep yeniden açılır; süre dolduysa form | E-16 · E-19 · E-10 | eşlendi |
| `03 §5.1.5` | Müşteri cevabı kabul etmez: uyuşmazlık yolları donmuş formda ve sözleşmede | E-16 · ekran dışı — ürünün dışında | eşlendi |
| `03 §5.1.6` | Merci müşteri lehine karar verir: tutar bazlı geri ödeme, IBAN isteği | E-37 · E-16 | eşlendi |
| `03 §5.1.7` | Yönetici kanıt hazırlar: donmuş metinler, gönderim kaydı, işlem izi | E-37 · E-52 | eşlendi |

**§5.2 Ürünün dışında çözülen anlaşmazlıklar (17)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §5.2.1.1` | Ters ibraz: ürün bilmez | ekran dışı — ürünün dışında | ekran dışı |
| `03 §5.2.1.2` | Yönetici itirazı sağlayıcının panelinde cevaplar; sonucu iç nota yazar | ekran dışı — ürünün dışında · E-37 | eşlendi |
| `03 §5.2.1.3` | Geri ödeme adımından önce ters ibraza ve iadenin kendisine bakma uyarısı (K-940) | E-37 | eşlendi |
| `03 §5.2.1.4` | Ters ibrazlı işlemde kendiliğinden iade: fazla ürünün dışında çözülür | ekran dışı — ürünün dışında | ekran dışı |
| `03 §5.2.2.1` | İade gönderisi ulaşmaz: "iade malı bekleniyor" | E-37 | eşlendi |
| `03 §5.2.2.2` | Müşteri kaybı iletişim formundan bildirir; dosya eki yoktur | E-10 | eşlendi |
| `03 §5.2.2.3` | "Mal dönmedi" kapanışı | E-37 | eşlendi |
| `03 §5.2.2.4` | Firma ödemeye karar verir: tutar bazlı geri ödeme, IBAN isteği | E-37 · E-16 | eşlendi |
| `03 §5.2.2.5` | Mal sonradan ulaşır: kalem yeniden açılır | E-37 | eşlendi |
| `03 §5.2.3.1` | Eksik bilgilendirme iddiasıyla cayma isteği: düğme açılmaz | E-16 · E-10 | eşlendi |
| `03 §5.2.3.2` | Yönetici pencere dışı kaydı ayrıca onaylar; panel uyarır | E-37 · ortak bileşen: onay | eşlendi |
| `03 §5.2.3.3` | Kayıttan sonra olağan cayma hattı | E-37 · E-16 | eşlendi |
| `03 §5.2.3.4` | Yönetici kayıt yapmaz: cevap e-postayla | ekran dışı — ürünün dışında | ekran dışı |
| `03 §5.2.4.1` | Teslim tarihine itiraz: düğme açılmaz | E-16 | eşlendi |
| `03 §5.2.4.2` | Müşteri caymayı başka kanaldan bildirir | ekran dışı — ürünün dışında · E-37 · E-10 | eşlendi |
| `03 §5.2.4.3` | Teslim tarihinin düzeltilmesi ya da bildirimin kaydı; sıra sorusu | E-37 | eşlendi |
| `03 §5.2.4.4` | Yönetici tarihi doğru bulur: ürün karar vermez | ekran dışı — ürünün dışında | ekran dışı |

**§5.3 İade reddi ve değer kaybı (9)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §5.3.1.1` | Koşullu istisnalı kalemde beyan ekranı ambalaj koşulunu yazar | E-18 | eşlendi |
| `03 §5.3.1.2` | Teslim alma adımında "iade reddedildi" seçimi ve geri alınamaz onay | E-37 · ortak bileşen: onay | eşlendi |
| `03 §5.3.1.3` | Reddin sonuçları: geri ödeme yok, IBAN silinir, sayaçtan düşer | E-37 · E-16 · E-31 | eşlendi |
| `03 §5.3.1.4` | Mal müşteriye geri gönderilir: sistemin dışında | ekran dışı — ürünün dışında | ekran dışı |
| `03 §5.3.1.5` | Müşteri reddi kabul etmez: iletişim formu ve uyuşmazlık yolu | E-10 · ekran dışı — ürünün dışında | eşlendi |
| `03 §5.3.1.6` | Karardan dönülür: tutar bazlı geri ödeme, IBAN isteği | E-37 · E-16 | eşlendi |
| `03 §5.3.2.1` | Hasarlı dönen malda ret seçeneği sunulmaz | E-37 | eşlendi |
| `03 §5.3.2.2` | Geri ödeme tam işlenir; kesinti alanı yoktur | E-37 | eşlendi |
| `03 §5.3.2.3` | Değer kaybı talebi ürünün dışında; iç not | ekran dışı — ürünün dışında · E-37 | eşlendi |

**§6.1 Deneme limitleri (22)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §6.1.1.1` | L-1 başarısız şifreli giriş ve yeniden doğrulama | E-22 · E-24 · E-29 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.1.2` | L-2 şifre sıfırlama talebi | E-23 · E-29 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.1.3` | L-3 hesap kaydı | E-20 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.1.4` | L-4 iletişim formu gönderimi; tuzak alan sessizce düşer | E-10 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.1.5` | L-5 başarısız misafir sipariş takibi sorgusu | E-15 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.1.6` | L-6 geçersiz kupon kodu | E-13 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.1.7` | L-7 kendiliğinden iptal edilen ödenmemiş sipariş | E-13 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.1.8` | L-8 aynı anda açık ödenmemiş sipariş | E-13 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.1.9` | L-9 doğrulama bağlantısının yeniden istenmesi | E-20 · E-25 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.2.1` | Eşik aşılır: yalnız o işlem geçici engellenir, mesaj nötr | ortak bileşen: mesaj | eşlendi |
| `03 §6.1.2.2` | Engel kendiliğinden açılır | ekran dışı — arka plan | ekran dışı |
| `03 §6.1.2.3` | Yönetici limite takılır: muafiyet yoktur | E-29 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.2.4` | Ürün düzeyinde limiti olmayan işlem: `05`'in işi | ekran dışı — mimari (`05`) | ekran dışı |
| `03 §6.1.3.1` | Hedefin e-postasıyla şifre denemesi: e-posta ekseni engeller | ekran dışı — arka plan | ekran dışı |
| `03 §6.1.3.2` | Tanınan tarayıcı e-posta ekseninde engellenmez | E-22 · E-29 · ekran dışı — arka plan | eşlendi |
| `03 §6.1.3.3` | Yeni tarayıcıdan giremeyen kullanıcı şifre sıfırlamayı kullanır | E-22 · E-23 | eşlendi |
| `03 §6.1.3.4` | Sıfırlama talepleri de doldurulur (L-2): kalan risk | E-23 · ortak bileşen: mesaj | eşlendi |
| `03 §6.1.3.5` | Google ile giriş L-1 engelinden etkilenmez | E-22 | eşlendi |
| `03 §6.1.4.1` | Ödemeden art arda sipariş: kendiliğinden iptal ve L-7 | ekran dışı — arka plan · E-13 | eşlendi |
| `03 §6.1.4.2` | Havale siparişleriyle stok kilitleme: L-8 | E-13 | eşlendi |
| `03 §6.1.4.3` | Çok IP'den misafir havale siparişi: firmanın incelemesi | E-31 · E-36 | eşlendi |
| `03 §6.1.4.4` | Paylaşılan IP'de gerçek müşteri engellenir: kalan risk | ortak bileşen: mesaj | eşlendi |

**§6.2 Teyit ve kandırılma akışları (21)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §6.2.1.1` | Siparişin iletişim e-postasından gelen talep teyittir | E-37 | eşlendi |
| `03 §6.2.1.2` | Başka kanaldan gelen talep: sipariş bulunur, siparişin kanalına dönülür | E-36 · E-37 | eşlendi |
| `03 §6.2.1.3` | Misafir e-postası düzeltmesinde kimlik siparişteki bilgilerle teyit edilir | E-37 | eşlendi |
| `03 §6.2.1.4` | Sahibine ulaşılamaz: değerlendirme firmanın | ekran dışı — ürünün dışında | ekran dışı |
| `03 §6.2.2.1` | Adres çevirtme girişimi: teyit kalıbı | E-37 | eşlendi |
| `03 §6.2.2.2` | Adres düzeltmesi işlem izine yazılır | E-37 · E-52 | eşlendi |
| `03 §6.2.2.3` | Gerçek sahip B-10'u görür: adres geri düzeltilir | E-37 · ekran dışı — e-posta (`08`) | eşlendi |
| `03 §6.2.3.1` | Sahte cayma ya da iptal bildirimi: teyit | E-37 | eşlendi |
| `03 §6.2.3.2` | Teyit atlanır: bildirimdeki IBAN aktarılmaz | E-37 · E-16 | eşlendi |
| `03 §6.2.3.3` | Yanlış iptal düzeltilir; cayma beyanı geri alınmaz | E-37 | eşlendi |
| `03 §6.2.4.1` | Misafir e-postasını çevirtme girişimi: teyit | E-37 | eşlendi |
| `03 §6.2.4.2` | E-posta düzeltilir: yeni anahtar, "e-posta düzeltildi" işareti | E-37 | eşlendi |
| `03 §6.2.4.3` | Kandıran sipariş sayfasına girer ve işlem yapar | E-16 | eşlendi |
| `03 §6.2.4.4` | Gerçek sahip B-15'i görür: yeniden düzeltme | E-37 · E-16 · ekran dışı — e-posta (`08`) | eşlendi |
| `03 §6.2.5.1` | Hesabın e-postası ele geçirilmiş oturumdan değiştirilir: yeniden doğrulama | E-24 · E-25 | eşlendi |
| `03 §6.2.5.2` | Gerçek sahip geri alma bağlantısını kullanır | E-28 · E-23 | eşlendi |
| `03 §6.2.5.3` | Z-45 dolmuş: geri alma yolu yok; siparişlere e-postadaki bağlantıyla girilir | E-16 · E-28 | eşlendi |
| `03 §6.2.6.1` | Havale IBAN'ı ele geçirilmiş yönetici hesabıyla değiştirilir | E-45 · E-52 | eşlendi |
| `03 §6.2.6.2` | Yönetici F-5'i görür, IBAN'ı düzeltir, şifresini değiştirir | E-45 · E-50 · ekran dışı — e-posta (`08`) | eşlendi |
| `03 §6.2.6.3` | Yanlış IBAN'lı siparişler firma iptaliyle kapatılır | E-37 | eşlendi |
| `03 §6.2.6.4` | Öteki yöneticiler kaldırılır: herkese bildirim; son yönetici kaldırılamaz | E-49 · ekran dışı — e-posta (`08`) | eşlendi |

**§9.1 Kayıt, e-posta doğrulama ve Google ile ilk giriş (7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §9.1.1` | Kayıt ekranı; veri toplayan girişlerin kapısı (K-850) ve aydınlatma bağlantısı; "Google ile giriş" düğmesi | E-20 | eşlendi |
| `03 §9.1.2` | Ad, e-posta ve şifreyle kayıt; şifre politikası; "bu e-posta zaten kayıtlı" | E-20 | eşlendi |
| `03 §9.1.3` | Doğrulama bağlantısını ekrandan yeniden isteme (L-9) | E-20 · E-22 | eşlendi |
| `03 §9.1.4` | Doğrulama bağlantısı açılır; doğrulama ekrandaki tek düğmeyle yapılır (K-904): hesap doğrulanır, misafir siparişleri hesaba düşer | E-21 · E-27 | eşlendi |
| `03 §9.1.5` | Hesap süresinde doğrulanmaz — bağlantı açılmaz ya da açılan ekrandaki düğmeye basılmaz: kayıt silinir, "bağlantı geçersiz" | E-21 | eşlendi |
| `03 §9.1.6` | Google ile ilk giriş: hesap doğrulanmış ve şifresiz doğar | E-22 · ekran dışı — ürünün dışında | eşlendi |
| `03 §9.1.7` | Google e-postayı doğrulanmamış verir: kayda yönlendirme | E-22 · E-20 | eşlendi |

**§9.2 Giriş, oturum, şifre sıfırlama ve yeniden doğrulama (8)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §9.2.1` | E-posta ve şifreyle giriş; "beni hatırla" | E-22 · E-12 | eşlendi |
| `03 §9.2.2` | Google ile giriş mevcut hesaba bağlanır; hesap iki giriş yolu taşır | E-22 · E-25 (GAP-2) | eşlendi |
| `03 §9.2.3` | Çıkış ya da oturumun kendiliğinden kapanması | ortak bileşen: çerçeve · E-22 · E-12 | eşlendi |
| `03 §9.2.4` | "Şifremi unuttum": nötr mesaj; şifresiz hesapta "şifre belirle" | E-23 | eşlendi |
| `03 §9.2.5` | Bağlantıdan yeni şifre kurma; bütün oturumlar kapanır | E-23 · E-22 | eşlendi |
| `03 §9.2.6` | Yeniden doğrulama isteyen işlemler: şifre, e-posta, hesap silme | E-24 | eşlendi |
| `03 §9.2.7` | Yönetici panele girer: ayrı giriş, yalnız şifre | E-29 | eşlendi |
| `03 §9.2.8` | Yönetici panel şifresini sıfırlar | E-29 | eşlendi |

**§9.3 Profil ve adres defteri (7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §9.3.1` | Adın değiştirilmesi | E-25 · E-10 · E-40 | eşlendi |
| `03 §9.3.2` | Adres defteri: ekleme, adlandırma, düzenleme, silme | E-26 · E-13 · ortak bileşen: adres | eşlendi |
| `03 §9.3.3` | Şifre değiştirme | E-25 · E-24 | eşlendi |
| `03 §9.3.4` | E-posta değiştirme isteği: yeni adres, doğrulanana kadar geçersiz | E-25 · E-24 (GAP-3) | eşlendi |
| `03 §9.3.5` | Yeni adresteki bağlantı açılır; doğrulama ekrandaki tek düğmeyle yapılır (K-904): değişiklik geçerli olur | E-21 · E-25 · E-27 · ekran dışı — e-posta (`08`) | eşlendi |
| `03 §9.3.6` | Eski adresteki geri alma bağlantısı açılır; geri alma ekrandaki tek düğmeyle yapılır (K-839) | E-28 · E-23 | eşlendi |
| `03 §9.3.7` | Yönetici kendi e-posta adresini ve adını değiştirir — ad değişikliği yeniden doğrulama istemez (K-736) | E-50 · E-54 | eşlendi |

**§9.4 Hesabın silinmesi ve kişisel veri başvurusu (7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §9.4.1` | Üye hesabını silmek ister: yeniden doğrulama; geri alma bağlantısı açıkken engel | E-25 · E-24 · ortak bileşen: onay (GAP-1) | eşlendi |
| `03 §9.4.2` | Sistem hesabı siler | E-25 · ekran dışı — arka plan | eşlendi |
| `03 §9.4.3` | Silinmiş hesabın siparişi misafir yolundan izlenir | E-15 · E-16 | eşlendi |
| `03 §9.4.4` | Kişisel veri başvurusu: iletişim formunun "KVKK talebi" tipi | E-10 | eşlendi |
| `03 §9.4.5` | Yönetici üye kaydı görünümünde e-postayla arar | E-40 · E-36 · E-37 | eşlendi |
| `03 §9.4.6` | Yönetici talep üzerine hesabı siler: geri alınamaz onay | E-40 · ortak bileşen: onay | eşlendi |
| `03 §9.4.7` | Aynı e-postayla yeniden kayıt: yeni hesap | E-20 | eşlendi |

**§9.5 Tercih yönetimi (6)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §9.5.1` | Bildirim tercihi ekranı yoktur | yoktur — kapsam dışı | ekran dışı |
| `03 §9.5.2` | Pazarlama onayı alanı yoktur | yoktur — kapsam dışı | ekran dışı |
| `03 §9.5.3` | Dil seçimi yoktur | yoktur — kapsam dışı | ekran dışı |
| `03 §9.5.4` | Çerez onay bandı yoktur; çerez politikası altbilgide | yoktur — kapsam dışı · ortak bileşen: çerçeve | eşlendi |
| `03 §9.5.5` | Uygulama içi veri indirme yoktur | yoktur — kapsam dışı | ekran dışı |
| `03 §9.5.6` | Panelde bildirim tercihi ve ayrı bildirim adresi yoktur | yoktur — kapsam dışı · E-44 | eşlendi |

#### 1.1.5 Ürün Gereksinimleri — kural düzeyi: vitrin ve site kuralları, `04`'e iş bırakan cümleler (87)

Akışa girmeyen görünüm ve site kuralları ile `04`'e açıkça iş bırakan cümleler kural kimliğiyle (K-727). İki yüzü olan kural (vitrin ve panel) burada iki tarafın adayına birlikte eşlenmiştir; yalnız panele bakan `02 §3.31`, §10.1, §10.6 ve §10.8 §1.1.9'dadır.

**`04`'e açıkça iş bırakan cümleler — §3.27–§3.34 dışındakiler (12)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3 (giriş)` | Bir kuralın biçimini, metnini ya da yerini `04`'e bırakan ifade arayüz kararını `04`'e bırakır | ortak bileşen: taban | eşlendi |
| `02 §3.1.4` | Yasal kimlik bilgileri sürekli erişilebilir, "İletişim" başlığı altında; yerleşimi `04`'ün işi; ETBİS bandı | ortak bileşen: çerçeve · E-10 · E-44 | eşlendi |
| `02 §3.9.2` | İndirimin başlangıç ve bitiş tarihi ürün sayfasında ve kartta; biçimi `04`'ün işi | E-04 · ortak bileşen: kart | eşlendi |
| `02 §3.13.3` | "Bu e-posta kayıtlı" giriş hatırlatması; biçimi `04`'ün işi | E-13 | eşlendi |
| `02 §3.16.4` | Sepet birleşme mesajı; metni ve yeri `04`'ün işi | E-12 · ortak bileşen: mesaj | eşlendi |
| `02 §3.19.5` | "Ücretsiz kargoya … kaldı" ve "Kargo ücretsiz"; biçimi ve yeri `04`'ün işi | E-12 · E-13 | eşlendi |
| `02 §3.20.1` | Teslimat illeri kısıtı adres adımından önce görünür; biçimi `04`'ün işi | E-04 · E-12 · E-13 | eşlendi |
| `02 §3.24.1` | Ödeme yükümlülüğü yazan düğme; metin ve biçim `04`'ün işi | E-13 | eşlendi |
| `02 §3.24.2` | Dijital kalemde üçüncü onay kutusu; nihai metin `04`'ün işi | E-13 | eşlendi |
| `02 §3.24.6` | Onay kutularının kaydı sipariş sayfasında görünür; kutu metni `04`'ün işi | E-16 · E-13 | eşlendi |
| `02 §6 (giriş)` | Kullanıcıya gösterilen hata metinlerinin biçimi ve yeri `04`'ün işi | ortak bileşen: mesaj | eşlendi |
| `02 §11 (envantere girmeyenler)` | Kırılma noktaları parametre değildir, `04`'ün işidir | ortak bileşen: taban | eşlendi |

**§3.27 Kurumsal içerik (28)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3.27.1` | Kurumsal içerik hazır tiplerle girilir; sayfa kurucu yoktur | E-41 · E-08 | eşlendi |
| `02 §3.27.2` | Beş hazır tip, genel sayfa ve duyuru; ayrı galeri tipi yoktur | E-41 | eşlendi |
| `02 §3.27.3` | Hakkımızda tek kayıttır, silinmez | E-41 · E-08 | eşlendi |
| `02 §3.27.4` | Hizmet tanıtımı fiyatsızdır; "Bize ulaşın" düğmesi | E-08 · E-07 · E-10 | eşlendi |
| `02 §3.27.5` | Referans iş: başlık, kısa açıklama, metin, görseller, kendi sayfası | E-08 · E-07 | eşlendi |
| `02 §3.27.6` | SSS tek sayfada, başlıksız listelenir | E-09 | eşlendi |
| `02 §3.27.7` | Şubeler İletişim sayfasında listelenir; "Haritada aç" | E-10 · E-41 | eşlendi |
| `02 §3.27.8` | İletişim sayfası ayrı içerik tipi değildir: kimlik, şubeler, form | E-10 | eşlendi |
| `02 §3.27.9` | Genel sayfa: başlık, metin, görseller; düzeni sabit | E-08 · E-41 | eşlendi |
| `02 §3.27.10` | Bağlı ürünler "İlgili ürünler" başlığıyla vitrin kartı olarak | E-08 · E-41 · ortak bileşen: kart | eşlendi |
| `02 §3.27.11` | Listeler panelde elle sıralanır; vitrin bu sırayı izler | E-41 · E-07 | eşlendi |
| `02 §3.27.12` | Sosyal medya bağlantıları ve WhatsApp sitenin üst ve alt bölümünde | ortak bileşen: çerçeve · E-42 | eşlendi |
| `02 §3.27.13` | Hiçbir içerik tipi zorunlu değildir; yayın kapısının zorunlu alanları | E-41 | eşlendi |
| `02 §3.27.14` | Hakkımızda boşken kurumsal blok marka adını ve logoyu gösterir | E-01 | eşlendi |
| `02 §3.27.15` | Görsel ve kısa alan kuralları; alternatif metin | E-41 · E-08 | eşlendi |
| `02 §3.27.16` | Uzun metinler kapalı metin biçimi setini kullanır | E-41 · E-08 | eşlendi |
| `02 §3.27.17` | Gömülü video oynatıcı yoktur; video bağlantıdır | E-08 | eşlendi |
| `02 §3.27.18` | Dosya eki yoktur | yoktur — kapsam dışı | ekran dışı |
| `02 §3.27.19` | Müşteri görüşleri ayrı tip değildir; dönen alıntı bloğu yoktur | yoktur — kapsam dışı | ekran dışı |
| `02 §3.27.20` | Blog yoktur | yoktur — kapsam dışı | ekran dışı |
| `02 §3.27.21` | Duyuru şeridi: tek, kısa, tarihli; her sayfanın en üstünde | ortak bileşen: çerçeve · E-41 | eşlendi |
| `02 §3.27.22` | Site boş kurulur; boş sitenin görünüşü kurallarla tanımlıdır | E-01 · ortak bileşen: çerçeve | eşlendi |
| `02 §3.27.23` | Her içerik kaydı Taslak ya da Yayında | E-41 | eşlendi |
| `02 §3.27.24` | Taslak yalnız adla kaydedilir; yayın zorunlu alanları ister | E-41 | eşlendi |
| `02 §3.27.25` | Taslak içerik yöneticiye "Taslak" bandıyla; sayfasız kaydın önizlemesi `04`'ün işi | ortak bileşen: taslak · E-06 · E-41 | eşlendi |
| `02 §3.27.26` | İçerikte sürüm geçmişi yoktur | E-41 | eşlendi |
| `02 §3.27.27` | Kalıcı silme geri alınamaz işlem uyarısıyla | E-41 · ortak bileşen: onay | eşlendi |
| `02 §3.27.28` | Kurumsal içerikte ileri tarihli yayın yoktur | yoktur — kapsam dışı | ekran dışı |

**§3.28 Ana sayfa ve menü (6)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3.28.1` | İki hazır ana sayfa düzeni: tanıtım öncelikli, mağaza öncelikli | E-01 · E-42 | eşlendi |
| `02 §3.28.2` | Kurumsal blok her zaman Hakkımızda'dır | E-01 | eşlendi |
| `02 §3.28.3` | "Ana sayfada göster" işaretli kayıtların blokları; blok yeri ve kayıt sayısı `04`'ün işi | E-01 · E-41 | eşlendi |
| `02 §3.28.4` | Menü sabit iskeletten kurulur; adlar değişir; sıra ve görünüm `04`'ün işi | ortak bileşen: çerçeve · E-42 | eşlendi |
| `02 §3.28.5` | Genel sayfalar altbilgide; "menüde göster" işareti | ortak bileşen: çerçeve · E-41 · E-42 | eşlendi |
| `02 §3.28.6` | Boş kategori menüde görünmez; adresinde boş kategori sayfası | ortak bileşen: çerçeve · E-02 · E-34 · E-42 | eşlendi |

**§3.29 Marka kimliği (6)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3.29.1` | Logo, marka adı, site simgesi ve tek marka rengi | E-43 · ortak bileşen: taban | eşlendi |
| `02 §3.29.2` | Logo yoksa marka adı yazıyla | ortak bileşen: çerçeve · E-01 | eşlendi |
| `02 §3.29.3` | Marka adı zorunludur; üst bölümde, sekmede, e-postalarda | ortak bileşen: çerçeve · E-43 | eşlendi |
| `02 §3.29.4` | Site simgesi isteğe bağlı; yoksa baş harf | E-43 · ortak bileşen: taban | eşlendi |
| `02 §3.29.5` | Marka rengi okunurluğu bozamaz; rengin yerleri `04`'ün işi | ortak bileşen: taban | eşlendi |
| `02 §3.29.6` | "Shopfolio ile kuruldu" imzası altbilgide; panelden kapatılır | ortak bileşen: çerçeve · E-43 | eşlendi |

**§3.30 Sayfa adresleri, arama motorları ve paylaşım (7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3.30.1` | Ürün ve kategori adresi addan üretilir | ekran dışı — mimari (`05`) | ekran dışı |
| `02 §3.30.2` | Adres ilk yayında sabitlenir | ekran dışı — mimari (`05`) | ekran dışı |
| `02 §3.30.3` | Yönlendirme sistemi yoktur | yoktur — kapsam dışı | ekran dışı |
| `02 §3.30.4` | "Sayfa bulunamadı" sayfası sitenin görünümünde, dönüş yollarıyla | E-06 | eşlendi |
| `02 §3.30.5` | Arama motoru bilgileri otomatik üretilir | ekran dışı — mimari (`05`) | ekran dışı |
| `02 §3.30.6` | Arama motorlarına kapalı sayfalar | ekran dışı — mimari (`05`) | ekran dışı |
| `02 §3.30.7` | Ürün ve içerik sayfasında tek "Paylaş" düğmesi | E-04 · E-08 | eşlendi |

**§3.32 İletişim talebi (10)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3.32.1` | İletişim formu girişsiz açıktır; üyede ön dolu | E-10 | eşlendi |
| `02 §3.32.2` | Formun alanları; dosya eki yoktur | E-10 | eşlendi |
| `02 §3.32.3` | Kapalı beş konu tipi | E-10 | eşlendi |
| `02 §3.32.4` | Talebin iki durumu: Açık, Kapatıldı | E-38 · E-39 | eşlendi |
| `02 §3.32.5` | Sistem talebi kaydeder ve iletir; panelde yanıt yazma ekranı yoktur | E-39 · ekran dışı — e-posta (`08`) | eşlendi |
| `02 §3.32.6` | Müşteri talebini takip etmez; numara ve "taleplerim" sayfası yoktur | E-10 | eşlendi |
| `02 §3.32.7` | Görünmez tuzak alan ve gönderim limiti; captcha yoktur | E-10 | eşlendi |
| `02 §3.32.8` | Aydınlatma metni tamamlanıp yayına alınmadan ya da çerez politikası yayına alınmadan form kapalıdır (K-850) | E-10 | eşlendi |
| `02 §3.32.9` | Ayrı şikâyet kanalı ve canlı destek yoktur | yoktur — kapsam dışı | ekran dışı |
| `02 §3.32.10` | İndirme hakkı yenileme ve siparişe dair özel istek bu formdan | E-10 | eşlendi |

**§3.33 Yasal metinler (9)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3.33.1` | Dört sürümlü yasal metin | E-47 · E-11 · E-13 | eşlendi |
| `02 §3.33.2` | Firmanın düzenlediği iki metin zorunludur | E-47 | eşlendi |
| `02 §3.33.3` | Sürüm kendiliğinden artar | E-47 · ekran dışı — arka plan | eşlendi |
| `02 §3.33.4` | Metin değişince yeniden onay alınmaz; onay adımı açıkken güncel metin | E-13 | eşlendi |
| `02 §3.33.5` | Aydınlatma metni bağlantısı kişisel veri alanı açan her ekranda | E-20 · E-22 · E-13 · E-16 · E-17 · E-18 · E-19 · E-10 | eşlendi |
| `02 §3.33.6` | Form ve sözleşme sipariş onay e-postasının gövdesinde | ekran dışı — e-posta (`08`) | ekran dışı |
| `02 §3.33.7` | Uyuşmazlık bilgisi iki metnin zorunlu parçası | E-13 · E-16 | eşlendi |
| `02 §3.33.8` | Ayarlarla çelişen serbest metin firmanın sorumluluğunda | E-41 · E-45 · E-46 | eşlendi |
| `02 §3.33.9` | Dört metin tamamlanmadan satış açılmaz; panel eksik metni adıyla gösterir | E-31 · E-47 | eşlendi |

**§3.34 Site geneli (8)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3.34.1` | Tek site, duyarlı tasarım; kırılma noktaları `04`'ün işi | ortak bileşen: taban | eşlendi |
| `02 §3.34.2` | Vitrin mobil öncelikli, panel masaüstü öncelikli; panelde hiçbir işlev mobilde kapanmaz | ortak bileşen: taban | eşlendi |
| `02 §3.34.3` | Tarayıcı tabanı son iki büyük sürüm | ekran dışı — doğrulama (`12`) | ekran dışı |
| `02 §3.34.4` | En dar desteklenen ekran genişliği bir parametredir | ortak bileşen: taban | eşlendi |
| `02 §3.34.5` | Erişilebilirlik tabanı: Kontrol Listesi A Seviyesi ve WCAG 2.2 | ortak bileşen: taban | eşlendi |
| `02 §3.34.6` | Ziyaretçi ölçümü yoktur | yoktur — kapsam dışı | ekran dışı |
| `02 §3.34.7` | Çalışma süresi taahhüdü ve planlı bakım penceresi yoktur | yoktur — kapsam dışı | ekran dışı |
| `02 §3.34.8` | Sipariş tarafında veri kaybı toleransı sıfır — tek istisna: sunucunun diskinin kalıcı kaybında en çok son bir dakika; bir dakika aktarım çalışırken geçerlidir, aktarım durmuşken pencere aktarımın durduğu ana kadar uzar — kalan risk (K-888, K-939) | ekran dışı — mimari (`05`) | ekran dışı |

**§12.4 Erişilebilirlik (1)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §12.4.1` | Erişilebilirlik yasal yükümlülüktür; uyumluluk beyanı verilmez | ortak bileşen: taban · ekran dışı — doğrulama (`12`) | eşlendi |

#### 1.1.6 Ürün Gereksinimleri — alt bölüm düzeyi (79)

`02`'nin öteki kuralları alt bölüm düzeyinde eşlenir: adım adım hâlleri `03`'ün satırlarıdır ve §1.1.4 ile §1.1.8'de tek tek durur (K-727). Özet sütunu alt bölümün başlığıdır; eşleme, alt bölümün `03`'teki adımlarının ekranlarından türetilmiştir. Yalnız panele bakan 18 alt bölüm (`02 §3.31`, §6.6–§6.9, §8.5, §9.3, §10.1–§10.8, §11.1–§11.3) §1.1.9'dadır.

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §1.1` | Sözlük kuralı | ekran dışı — yazım konvansiyonu | ekran dışı |
| `02 §1.2` | Terim sözlüğü | ekran dışı — yazım konvansiyonu | ekran dışı |
| `02 §1.3` | Aktörler | ekran dışı — yazım konvansiyonu | ekran dışı |
| `02 §2.1` | Akış envanteri | akış dizini — adımları `03 §2`, §8, §9 satırlarında (§1.1.4, §1.1.8) | eşlendi |
| `02 §2.2` | Uçtan uca ana akış | akış dizini — adımları `03 §2.10.1` satırlarında (§1.1.4) | eşlendi |
| `02 §2.3` | Kurumsal içerik akışı | akış dizini — adımları `03 §2.2`, §8.6 satırlarında (§1.1.4, §1.1.8) | eşlendi |
| `02 §3.1` | Firma, kurulum ve satış kapısı | E-44 · E-31 · ortak bileşen: satış-kapalı · ortak bileşen: çerçeve | eşlendi |
| `02 §3.2` | Satış modeli ve ürün tipleri | E-04 · E-33 | eşlendi |
| `02 §3.3` | Ürün, varyant ve seçenek | E-04 · E-33 | eşlendi |
| `02 §3.4` | Kategori | E-02 · E-34 · ortak bileşen: çerçeve | eşlendi |
| `02 §3.5` | Arama, süzgeç ve liste düzeni | E-02 · E-03 | eşlendi |
| `02 §3.6` | Stok ve tükenme | E-04 · E-12 · E-33 | eşlendi |
| `02 §3.7` | Ürünün yayın durumu, arşiv ve silme | E-05 · E-06 · E-32 · E-33 · ortak bileşen: taslak | eşlendi |
| `02 §3.8` | Fiyat ve KDV | E-04 · E-33 | eşlendi |
| `02 §3.9` | İndirim ve referans fiyat | E-04 · ortak bileşen: kart · E-33 | eşlendi |
| `02 §3.10` | Kupon | E-13 · E-35 | eşlendi |
| `02 §3.11` | Ürün görseli ve metni | E-04 · E-33 | eşlendi |
| `02 §3.12` | Dijital ürün | E-16 · E-33 · E-37 | eşlendi |
| `02 §3.13` | Üyelik, e-posta doğrulama ve oturum | E-20 · E-21 · E-22 · E-23 · E-24 · E-13 | eşlendi |
| `02 §3.14` | Adres | E-13 · E-26 · ortak bileşen: adres | eşlendi |
| `02 §3.15` | Hesabın silinmesi ve kişisel veri başvurusu | E-25 · E-40 · E-10 | eşlendi |
| `02 §3.16` | Sepet | E-12 | eşlendi |
| `02 §3.17` | Sipariş onayı ve stok ayırma | E-13 · ekran dışı — arka plan | eşlendi |
| `02 §3.18` | Asgari sipariş tutarı | E-12 · E-46 | eşlendi |
| `02 §3.19` | Kargo ücreti ve ücretsiz kargo eşiği | E-12 · E-13 · E-46 | eşlendi |
| `02 §3.20` | Teslim: bölge, yol, kargoya verme ve takip | E-04 · E-13 · E-16 · E-37 · E-46 | eşlendi |
| `02 §3.21` | Ödeme | E-13 · E-14 · E-37 · E-45 · ekran dışı — ürünün dışında | eşlendi |
| `02 §3.22` | Sipariş numarası ve takip erişimi | E-15 · E-16 · E-27 | eşlendi |
| `02 §3.23` | Sipariş anında donan değerler | E-16 · ekran dışı — arka plan | eşlendi |
| `02 §3.24` | Onay adımı ve yasal metinler | E-13 · E-16 | eşlendi |
| `02 §3.25` | Fatura | E-13 · E-53 · ekran dışı — ürünün dışında | eşlendi |
| `02 §3.26` | İptal, cayma, iade ve ayıp talebi | E-16 · E-17 · E-18 · E-19 | eşlendi |
| `02 §3.27` | Kurumsal içerik | kural düzeyinde — §1.1.5 | eşlendi |
| `02 §3.28` | Ana sayfa ve menü | kural düzeyinde — §1.1.5 | eşlendi |
| `02 §3.29` | Marka kimliği | kural düzeyinde — §1.1.5 | eşlendi |
| `02 §3.30` | Sayfa adresleri, arama motorları ve paylaşım | kural düzeyinde — §1.1.5 | eşlendi |
| `02 §3.32` | İletişim talebi | kural düzeyinde — §1.1.5 | eşlendi |
| `02 §3.33` | Yasal metinler | kural düzeyinde — §1.1.5 | eşlendi |
| `02 §3.34` | Site geneli: cihaz, tarayıcı, erişilebilirlik ve süreklilik | kural düzeyinde — §1.1.5 | eşlendi |
| `02 §4.1` | Sayım kuralları | ortak bileşen: süre · ekran dışı — arka plan | eşlendi |
| `02 §4.2` | Süreler | süre düzeyinde — `03 §4.1` satırlarında (§1.1.4) | eşlendi |
| `02 §4.3` | Kendiliğinden işleyen anlar | an düzeyinde — `03 §4.2` satırlarında (§1.1.4) | eşlendi |
| `02 §5.1` | Ürün ve varyantın yayın durumu | E-04 · E-05 · E-32 · E-33 · ortak bileşen: rozet | eşlendi |
| `02 §5.2` | Kurumsal içeriğin yayın durumu | E-08 · E-41 · ortak bileşen: rozet | eşlendi |
| `02 §5.3` | Sipariş: iki eksen ve oluşma anı | E-16 · E-37 · ortak bileşen: rozet | eşlendi |
| `02 §5.4` | Sevkiyat ekseni — Sipariş durumu | E-16 · E-37 · ortak bileşen: rozet | eşlendi |
| `02 §5.5` | Ödeme ekseni — Ödeme durumu | E-16 · E-37 · ortak bileşen: rozet | eşlendi |
| `02 §5.6` | İki eksenin bağı ve kendiliğinden geçişler | E-16 · E-37 · ekran dışı — arka plan | eşlendi |
| `02 §5.7` | Tipe göre sevkiyat hattı | E-16 · E-37 | eşlendi |
| `02 §5.8` | Sipariş kalemi düzeyindeki kayıtlar | E-16 · E-37 · ortak bileşen: rozet | eşlendi |
| `02 §5.9` | Geri alınamaz geçişler — müşterinin dört işleminin son adımı dahil (K-732) | E-37 · E-40 · E-17 · E-18 · E-25 · ortak bileşen: onay | eşlendi |
| `02 §5.10` | Ayıp talebinin durumu | E-16 · E-38 · ortak bileşen: rozet | eşlendi |
| `02 §5.11` | İndirim ve kuponun zamana ve kullanıma bağlı geçerliliği | E-33 · E-35 · ekran dışı — arka plan | eşlendi |
| `02 §5.12` | Hesap ve oturum | E-22 · E-25 · ekran dışı — arka plan | eşlendi |
| `02 §5.13` | İletişim talebinin durumu | E-38 · E-39 · ortak bileşen: rozet | eşlendi |
| `02 §6.1` | Bütün akışlara uygulanan ilkeler | satır düzeyinde — `03 §3.1` satırlarında (§1.1.4) | eşlendi |
| `02 §6.2` | Satın alma (akış 1) | satır düzeyinde — `03 §3.2.1` satırlarında (§1.1.4) | eşlendi |
| `02 §6.3` | Sipariş takibi (akış 2) | satır düzeyinde — `03 §3.2.2` satırlarında (§1.1.4) | eşlendi |
| `02 §6.4` | İptal, cayma ve iade (akış 3) | satır düzeyinde — `03 §3.3` satırlarında (§1.1.4) | eşlendi |
| `02 §6.5` | Üyelik (akış 4) | satır düzeyinde — `03 §3.4` satırlarında (§1.1.4) | eşlendi |
| `02 §7.1` | Üç yol ve ortak ilkeler | E-16 | eşlendi |
| `02 §7.2` | İptal | E-16 · E-17 · E-37 | eşlendi |
| `02 §7.3` | Cayma | E-16 · E-18 · E-37 | eşlendi |
| `02 §7.4` | İade ve geri ödeme | E-16 · E-18 · E-37 · ortak bileşen: IBAN | eşlendi |
| `02 §7.5` | Ayıp talebi | E-16 · E-19 · E-38 | eşlendi |
| `02 §7.6` | Geri alma sınırları | E-16 · E-37 · E-41 · ortak bileşen: onay | eşlendi |
| `02 §8.1` | Kimlik doğrulama tabanı | E-20 · E-22 · E-23 · E-24 · E-29 | eşlendi |
| `02 §8.2` | Deneme limitleri | ortak bileşen: mesaj — satır düzeyinde `03 §6.1` (§1.1.4) | eşlendi |
| `02 §8.3` | Form ve site güvenliği | E-10 · E-13 · E-16 · E-37 · ekran dışı — mimari (`05`) | eşlendi |
| `02 §8.4` | Veri asgariliği | E-16 · E-20 · E-37 · yoktur — kapsam dışı | eşlendi |
| `02 §9.1` | Kanal ve ilkeler | ekran dışı — e-posta (`08`) · E-37 | eşlendi |
| `02 §9.2` | Müşteriye giden bildirimler | ekran dışı — e-posta (`08`) · E-16 | eşlendi |
| `02 §9.4` | Hesap ve yönetim e-postaları | ekran dışı — e-posta (`08`) · E-20 · E-23 · E-25 · E-28 | eşlendi |
| `02 §9.5` | Olmayan bildirimler | yoktur — kapsam dışı | ekran dışı |
| `02 §12.1` | Ticari çerçeve ve tüketici rejimi | E-04 · E-13 · E-16 · ortak bileşen: çerçeve · ekran dışı — ürünün dışında | eşlendi |
| `02 §12.2` | Kişisel verilerin korunması | E-11 · E-10 · E-47 · yoktur — kapsam dışı · ekran dışı — arka plan | eşlendi |
| `02 §12.3` | Veri sahipliği ve süreklilik | ekran dışı — ürünün dışında | ekran dışı |
| `02 §12.4` | Erişilebilirlik | kural düzeyinde — §1.1.5 | eşlendi |
| `02 §12.5` | Firmanın yükümlülükleri | ekran dışı — ürünün dışında | ekran dışı |

#### 1.1.7 Devir dizinleri ve park satırları — müşteri tarafı (59)

Devrin evi karar satırıdır; dizin onu ikinci kez kaydetmez (`PHASE1_CONFLICT_SCAN.md` §6, `PHASE2_CONFLICT_SCAN.md` §6). Özet, dizinin verdiği iş adıdır; dizinin yalnız doküman numarasıyla işaretlediği Aşama 1 kararlarında kararın konu hücresinden alınmıştır. Aşama 1 dizininin §6.2'sindeki gövde cümleleri `02` kimliğiyle §1.1.5'tedir. Karşılıksız kalan devir GAP adayıdır (UI1-06).

**Park satırları (3)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| Park K-06 · K-97 | Ekran × rol matrisi dört aktör üzerinden; yönetim tek rol | §1.1.2'nin aktör sütunu · ekran dışı — yazım konvansiyonu | eşlendi |
| Park K-14 · K-574 | Firma kimlik bilgileri ve ETBİS bandı sitede sürekli erişilebilir; yerleşim `04`'ün kararı (UI3-01) | ortak bileşen: çerçeve · E-10 · E-44 | eşlendi |
| Park K-27 | İki hazır ana sayfa düzeni tasarlanır (UI5-01) | E-01 · E-42 | eşlendi |

**Aşama 1 dizini — müşteri tarafı (35 / 80)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| K-493 | Ön bilgilendirmede iade taşıyıcısı bilgisi — "form metni" | E-13 | eşlendi |
| K-494 | Cayma beyanı ekranı; "iade malı bekleniyor" görünümü | E-18 · E-16 · E-37 | eşlendi |
| K-497 | Malı dönmeyen caymada IBAN'ın yeniden istenmesi | E-16 · E-37 | eşlendi |
| K-498 | Sipariş sayfasında yeniden açılan IBAN alanı; panelde "IBAN bekleniyor" | E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| K-499 | Gecikme feshi: kargodaki siparişte sınırın aşılması ve kanuni faiz | E-16 · E-17 · E-37 | eşlendi |
| K-503 | Hizmette cayma: onay kutusu, ifa süresi, karışık siparişte pencere | E-13 · E-16 · E-18 | eşlendi |
| K-505 | Ödenmemiş siparişte kısmi iptal yoktur | E-16 · E-17 | eşlendi |
| K-509 | Cayma istisnası sebeplerinin kapalı listesi | E-33 · E-13 · E-18 | eşlendi |
| K-511 | Fiyat etiketinin zorunlu bilgileri: üretim yeri, birim fiyat, fiyat tarihi | E-04 · E-33 | eşlendi |
| K-541 | Platform imzasının kuralı | ortak bileşen: çerçeve · E-43 | eşlendi |
| K-544 | Onaydan hemen önce ödeme yükümlülüğü bilgisi | E-13 | eşlendi |
| K-545 | İndirimin tarihlerinin vitrinde gösterilmesi | E-04 · ortak bileşen: kart | eşlendi |
| K-547 | Sözleşme öncesi bilgiler ve meslek odası | E-11 · E-10 · E-44 | eşlendi |
| K-550 | Üçüncü onay kutusunun metni | E-13 | eşlendi |
| K-553 | Aydınlatma bağlantısının göründüğü yerler ve başvuru kanalları | E-20 · E-22 · E-13 · E-16 · E-10 | eşlendi |
| K-561 | Adres formu | ortak bileşen: adres · E-13 · E-26 | eşlendi |
| K-569 | Sipariş sayfasının IBAN alanı | E-16 · ortak bileşen: IBAN | eşlendi |
| K-574 | Firma kimliği formu; ETBİS bandının yerleşimi | E-44 · ortak bileşen: çerçeve | eşlendi |
| K-575 | Sipariş sayfasının IBAN alanı; panel adımı | E-16 · E-37 | eşlendi |
| K-576 | Satış kapısı uyarıları | ortak bileşen: satış-kapalı · E-31 | eşlendi |
| K-578 | Hizmet kaleminin cayma ekranı | E-18 | eşlendi |
| K-586 | Sipariş sayfasında e-posta geçmişi | E-37 · E-16 | eşlendi |
| K-588 | İki giriş ekranı — müşteri ve yönetici | E-22 · E-29 | eşlendi |
| K-589 | Sipariş sayfasında geç ödeme ve geri ödemesi | E-37 | eşlendi |
| K-591 | Onay adımında metin değişikliği satırı; kutuların yeniden işaretlenmesi | E-13 | eşlendi |
| K-593 | Hizmet kaleminin cayma düğmesi | E-16 | eşlendi |
| K-594 | Boş sepet mesajı | E-12 | eşlendi |
| K-595 | Sipariş sayfasında onay kutusunun kaydı | E-16 | eşlendi |
| K-599 | Hesabın e-postası değişince bildirim metni ve geri alma ekranı | E-28 · ekran dışı — e-posta (`08`) (GAP-5) | eşlendi |
| K-602 | Takip formunun nötr mesajı | E-15 · ortak bileşen: mesaj | eşlendi |
| K-605 | Kayıt formunda ad alanı; hesapta adı değiştirme | E-20 · E-25 | eşlendi |
| K-610 | Ürün sayfasında yerli üretim logosunun yeri | E-04 | eşlendi |
| K-625 | Erişilebilirlik tabanı — tasarım sistemi | ortak bileşen: taban | eşlendi |
| K-626 | "İşlem rehberi" sayfası ve altbilgi bağlantısı | E-11 · ortak bileşen: çerçeve | eşlendi |
| K-627 | "İletişim" başlığının bilgileri ve yerleşimi; kimlik formu | E-10 · ortak bileşen: çerçeve · E-44 | eşlendi |

**Aşama 2 dizini — müşteri tarafı (18 / 35)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| K-657 | Sipariş sayfasında reddedilen iade kaleminin görünümü | E-16 | eşlendi |
| K-659 | Doğrulama bağlantısını yeniden isteme mesajı | E-20 · E-22 · ortak bileşen: mesaj | eşlendi |
| K-663 | Sipariş sayfasında ve "ödendi" işaretinde donmuş IBAN; IBAN değişikliği onayında sayı | E-16 · E-14 · E-37 · E-45 | eşlendi |
| K-665 | Beyan ekranında güncel iade adresi; sipariş sayfasında beyanın adresi | E-18 · E-16 · E-46 | eşlendi |
| K-669 | İzlenebilirlik matrisinin atıf biçimi | ekran dışı — yazım konvansiyonu | ekran dışı |
| K-673 | Sipariş sayfasında hizmet cayma düğmesinin görünürlüğü | E-16 | eşlendi |
| K-676 | Sipariş sayfasında ayıp talebinin görünümü | E-16 | eşlendi |
| K-678 | İletişim formunun gönderim sonrası ekranı | E-10 | eşlendi |
| K-679 | Kupon alanı: kodu değiştirme ve kaldırma | E-13 | eşlendi |
| K-680 | Ödeme adımında yeni adresi deftere kaydetme seçimi | E-13 | eşlendi |
| K-686 | Öteki hâllerde havale geri ödemesi için IBAN isteği | E-16 · E-37 | eşlendi |
| K-690 | Firma iptalinde ve kalem çıkarmada IBAN alanı | E-16 · E-37 · ortak bileşen: IBAN | eşlendi |
| K-697 | Google e-postayı doğrulanmamış verince yönlendirme mesajı | E-22 · E-20 | eşlendi |
| K-698 | Geri alma bağlantısı açıkken hesap silme engelinin mesajı | E-25 · E-40 | eşlendi |
| K-700 | Aktör listesi | ekran dışı — yazım konvansiyonu | ekran dışı |
| K-701 | Matriste `03` atıflarının okunuşu | ekran dışı — yazım konvansiyonu | ekran dışı |
| K-702 | Aktörü olmayan dış olayın yazımı | ekran dışı — yazım konvansiyonu | ekran dışı |
| K-704 | Teyit ve bekleme ekranı | E-14 · E-16 | eşlendi |

**Gövde cümleleri — müşteri tarafı (3 / 7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §0.1.4` | KP-37, KP-69, KP-70, KP-71'in karşılığı ekran tasarımında ve mimaride | ortak bileşen: taban · ekran dışı — mimari (`05`) · ekran dışı — doğrulama (`12`) | eşlendi |
| `03 §2.1.2` | İndirimdeki ürünün vitrin kartının düzeni | ortak bileşen: kart · E-02 | eşlendi |
| `03 §3.1.6` | Hata mesajlarının biçimi | ortak bileşen: mesaj | eşlendi |

#### 1.1.8 Kullanıcı Akışları — firma tarafı ve kalan (416)

`03`'ün satırları satır kimliğiyle, tek tek (K-727, K-730). Kapsam: `03 §1.4` 13 · §1.5 7 · §1.6.2 4 · §1.7 17 · §1.10 8 · §1.11.15–§1.11.41 27 (= §1'in kalan 76 satırı) · §3.5 60 · §6.3 9 · §7 131 · §8 106 · §10 33. Özet satırın kendisinden — aktörün yaptığı, sistemin denetimi ve cevabı — alınmıştır; satırların tamamı okundu (1b). Sütunlar ve değer kümesi §1.1'in başındaki ve §1.1.2'deki gibidir.

- **Durum makinesi satırları (`03 §1.4`–§1.10):** bir geçişin, kaydın ya da işaretin ekranı, onun göründüğü ve işlendiği ekrandır — çoğu sipariş ayrıntısı (E-37) ve sipariş sayfası (E-16). Sistemin kendiliğinden yaptığı ayırma ve geri dönüş "ekran dışı — arka plan"dır; sonucu panelde görünüyorsa (stok alanının yanındaki ayrılmış adet, kuponun ayrılmış hakları) o ekran da yazılır.
- **Hata satırları (`03 §3.5`):** ekran, satırın bağlandığı akış adımının ekranıdır; panelin değeri reddettiği ya da işlemi durdurduğu satır "ortak bileşen: mesaj"ı da taşır.
- **Bildirim haritası (`03 §7`):** satır satır okundu; ölçüt K-731'dedir (K-727'yi netleştirir). Bir bildirim satırı yalnız **kendine özgü bir ekran izi** taşıyorsa ekrana eşlenir: e-postadaki bağlantının açtığı ekran (sipariş sayfası, doğrulama ve sıfırlama ekranları, davet kabul ekranı), IBAN isteğinin sipariş sayfasında açtığı alan ve paneldeki "IBAN bekleniyor" listesi, satırın adıyla andığı panel işareti ya da sayacı, yeniden gönderim. Müşteriye giden sipariş bildirimlerinin (B-1…B-16) tamamına ortak olan "e-posta ulaşmadı" işareti ve yeniden gönderim her bildirim satırında yinelenmez; kendi satırlarında eşlenmiştir (`03 §1.7.3.1`, §7.1.37, §8.9.2, §10.1.2.2). Firmaya giden bildirimlerde (F-1…F-4) işaretin düştüğü satır yazılmıştır; işaretin biçimi workshop konusudur (UI9-01). `03 §7.2`'nin bildirim üretmeyen olayları da bildirim matrisinin satırlarıdır ve "ekran dışı — e-posta (`08`)" değerini alır; gerekçesi bir ekranı adıyla anan satır ("panel sayaçlarla gösterir", "sipariş sayfası yeni son günü gösterir") o ekrana da eşlenir. `03 §7.3` aynı eşlemenin ters okunuşudur: her satırın ekranı, "Harita" sütununun gösterdiği §7.1 ve §7.2 satırlarının ekranlarının birleşimidir (betikle türetildi).
- **Yönetim akışları (`03 §8`):** onay isteyen işlem "ortak bileşen: onay"ı, kapalı listeden sebep seçtiren işlem "ortak bileşen: sebep"i, geçmişe dönük ve ileri tarihsiz tarih alan işlem "ortak bileşen: tarih"i, kaydın ya da siparişin arada değiştiğini söyleyen uyarı "ortak bileşen: eşzamanlı"yı taşır. Manuel adım bütçesinin satırları (`03 §8.5`) adımların atıldığı ekrana eşlenir; bütçenin kendisi ekran değil, ekran tasarımının sınırıdır (UI9-12).
- **Operasyonel akışlar (`03 §10`):** kurulum tarafının işi "ekran dışı — kurulum (`10 §4.1`)"dir. Sitenin kesintisinde ürün çalışmaz ve ürünün içinden bilgilendirme yoktur (`03 §10.3.1`); bakım modu yoktur (`03 §10.2.1`) — kesinti ve bakım için aday ekran açılmamıştır.

**§1.4 İki eksenin bağı — eşzamanlı geçişler ve stok ile kupon hakkının anları (13)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §1.4.2.1` | Ödeme onayı (Ö1) sevkiyat eksenini birlikte ilerletir: fiziksel kalemde S1, yalnız dijitalde S2, dijital kalemlere teslim işareti | E-37 · E-16 · ortak bileşen: rozet | eşlendi |
| `03 §1.4.2.2` | Ödenmemiş siparişin iptali — sistemin, müşterinin ya da yöneticinin — iki ekseni birlikte kapatır (S3 + Ö2) | E-37 · E-16 · ortak bileşen: rozet | eşlendi |
| `03 §1.4.2.3` | Teslim işareti almamış son açık kalemin kapanması ya da teslim işareti alması kapanış kuralını işletir | E-37 · E-16 · ortak bileşen: rozet | eşlendi |
| `03 §1.4.2.4` | Havale "ödendi" işaretinin düzeltilmesi iki ekseni birlikte geri alır (Ödendi → Bekliyor, Hazırlanıyor → Alındı) | E-37 · ortak bileşen: rozet | eşlendi |
| `03 §1.4.4.1` | Sipariş oluşunca stok ve kupon hakkı ayrılır | ekran dışı — arka plan · E-33 · E-35 | eşlendi |
| `03 §1.4.4.2` | Ödeme onayında ayrılan stok kesin düşer, kupon kullanılmış sayılır | ekran dışı — arka plan · E-33 · E-35 | eşlendi |
| `03 §1.4.4.3` | Ödenmeden iptalde ayrılan stok serbest kalır, kupon hakkı geri döner | ekran dışı — arka plan · E-33 · E-35 | eşlendi |
| `03 §1.4.4.4` | Ödenmiş kalemin iptali ve çıkarmada adet stoğa kendiliğinden döner; kupon hakkı yalnız siparişin tamamı iptal ya da iade edilince | ekran dışı — arka plan · E-37 | eşlendi |
| `03 §1.4.4.5` | Gecikme feshinde kargoya verilmemiş kalemin stoğu kendiliğinden döner; kargodan dönen mal teslim alma adımıyla eklenir | ekran dışı — arka plan · E-37 | eşlendi |
| `03 §1.4.4.6` | Cayma ve iadede fiziksel mal yöneticinin teslim alıp eklemesiyle stoğa döner; reddedilen mal dönmez | E-37 | eşlendi |
| `03 §1.4.4.7` | Yanlış iptalin düzeltilmesinde stok yeniden ayrılır; yetmezse düzeltme yapılamaz — varyantı bu arada kalıcı silinmiş kalem ayırma istemez | E-37 · ortak bileşen: mesaj | eşlendi |
| `03 §1.4.4.8` | Havale işaretinin düzeltilmesinde ayırma ve kupon hakkı tutulu kalır | ekran dışı — arka plan · E-37 | eşlendi |
| `03 §1.4.4.9` | Varyantın kalıcı silinmesiyle silinen varyantın ayırması düşer | E-33 · ortak bileşen: onay | eşlendi |

**§1.5 Tipe göre hatlar (7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §1.5.1` | Fiziksel — kart hattı: sistem ödemeyi onaylar, yönetici kargoya verir ve teslim işaretini koyar; iki zorunlu elle adım | E-37 · E-16 | eşlendi |
| `03 §1.5.2` | Fiziksel — havale hattı: ödeme onayını yöneticinin "ödendi" işareti tetikler; üç zorunlu elle adım | E-37 · E-16 | eşlendi |
| `03 §1.5.3` | Yalnız dijital hat: ödeme onayıyla teslim edilir; kartta sıfır, havalede bir elle adım | E-37 · E-16 | eşlendi |
| `03 §1.5.4` | Yalnız hizmet hattı: yöneticinin son "tamamlandı" işaretiyle teslim edilir; bir, havalede iki elle adım | E-37 · E-16 | eşlendi |
| `03 §1.5.5` | Dijital + hizmet hattı: dijital kalem ödeme onayında, hizmet "tamamlandı" işaretinde teslim edilir | E-37 · E-16 | eşlendi |
| `03 §1.5.6` | Karışık, fiziksel kalemli hat: fiziksel hat yürür; dijital ve hizmet kalemi kalem düzeyinde teslim edilir; adımlar toplanır | E-37 · E-16 | eşlendi |
| `03 §1.5.7` | Fiziksel kalemleri kapanmış karışık sipariş bulunduğu durumda kapanış kuralıyla biter | E-37 · E-16 | eşlendi |

**§1.6.2 Düzeltme (4)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §1.6.2.1` | Erken ya da yanlış konmuş teslim işareti bir önceki duruma düzeltilir; cayma penceresi ve ayıp süresi yeni tarihe kadar işlemez | E-37 · ortak bileşen: sebep | eşlendi |
| `03 §1.6.2.2` | Yanlış siparişte yapılmış firma iptali iptalden önceki duruma düzeltilir; kart iadesinin sonucu beklenirken ve ayırma yetmezse düzeltme yapılamaz (K-940) — varyantı silinmiş kalem ayırma istemez (K-1091); kapanış düzeltmenin konusu değildir | E-37 · ortak bileşen: sebep · ortak bileşen: mesaj | eşlendi |
| `03 §1.6.2.3` | Yanlış konmuş Kargoya verildi ya da Teslim edilemedi işareti önceki duruma düzeltilir; o aralıkta doğmuş beyan ve talep kalır | E-37 · ortak bileşen: sebep | eşlendi |
| `03 §1.6.2.4` | Para gelmeden konmuş havale "ödendi" işareti iki eksende birlikte düzeltilir; kalem kaydı varsa düzeltme yapılamaz, ödeme süresi yeniden başlar | E-37 · ortak bileşen: sebep · ortak bileşen: mesaj | eşlendi |

**§1.7 Kalem kayıtları ve panel işaretleri (17)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §1.7.1.1` | Teslim işareti ve teslim tarihi — fizikselde yöneticinin S6'sı, dijitalde ödeme onayı, hizmette "tamamlandı" işareti | E-37 · E-16 · ortak bileşen: rozet | eşlendi |
| `03 §1.7.1.2` | İptal kaydı — müşteri ya da yönetici; yöneticide sebepli; iptal edilen adetle (K-794) | E-37 · E-16 · E-17 | eşlendi |
| `03 §1.7.1.3` | Çıkarma kaydı — yönetici; kalem iptal edilmiş gibi sayılır | E-37 · E-16 | eşlendi |
| `03 §1.7.1.4` | Gecikme feshi kaydı — müşteri sipariş sayfasından ya da yönetici başka kanaldan gelen bildirimi kaydederek | E-17 · E-37 · E-16 | eşlendi |
| `03 §1.7.1.5` | Cayma beyanı kaydı — müşteri sipariş sayfasından ya da yöneticinin kaydıyla; fiziksel kalemde iade adresini taşır | E-18 · E-37 · E-16 | eşlendi |
| `03 §1.7.1.6` | İade teslim alma kaydı — yönetici, ulaşma tarihiyle ve ulaşan adetle; parça parça ulaşan malda her teslim alma ayrı kayıt; stoğa ekleme ayrı adımdır (K-794) | E-37 | eşlendi |
| `03 §1.7.1.7` | İade reddi kaydı — yönetici, koşullu istisna kaleminde, teslim alma adımında | E-37 · E-16 | eşlendi |
| `03 §1.7.1.8` | "Mal dönmedi" kapanışı — yönetici, müşterinin gönderme süresi geçtikten sonra, beyanın ulaşmamış adetlerine (K-794) | E-37 | eşlendi |
| `03 §1.7.1.9` | IBAN isteği kaydı — sistem yöneticinin beş adımıyla birlikte açar ya da yönetici isteği kendisi açar | E-37 · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §1.7.1.10` | Ayıp talebi kaydı — müşteri açar; hattı etkilemez | E-19 · E-16 · E-38 | eşlendi |
| `03 §1.7.1.11` | İndirme sayacı — sistem her indirmede sayar; yönetici yeniler | E-16 · E-37 | eşlendi |
| `03 §1.7.3.1` | "e-posta ulaşmadı" işareti siparişin — ayıp talebinde talebin de — ya da davetin satırına düşer; firmaya giden bildirim satıra işaret düşürmez (K-760); siparişte e-posta yeniden gönderilip ulaşınca, davette davet geçersizleşince kalkar | E-36 · E-37 · E-38 · E-49 · ortak bileşen: rozet | eşlendi |
| `03 §1.7.3.2` | "ödeme sonucu alınamadı" işareti kart son sorgusu yanıtsız kalınca siparişin satırına düşer; sonuç gelince kalkar | E-36 · E-37 · ortak bileşen: rozet | eşlendi |
| `03 §1.7.3.3` | "geri ödeme gerçekleşmedi" işareti kart iadesi sağlayıcıda başarısız olunca — ret, sorgunun "gerçekleşmedi" sonucu ya da yöneticinin işareti (K-940) — siparişin satırına düşer | E-36 · E-37 · ortak bileşen: rozet | eşlendi |
| `03 §1.7.3.4` | "IBAN bekleniyor" işareti kalemde — kalemsiz istekte siparişte (K-1108) — durur ve panelde liste olarak görünür; müşteri IBAN'ı girince kalkar | E-31 · E-37 · ortak bileşen: rozet (GAP-11) | eşlendi |
| `03 §1.7.3.5` | "iade malı bekleniyor" işareti teslimden sonraki cayma beyanıyla kaleme düşer; teslim alma, ret ya da "mal dönmedi" ile — beyanın bütün adetleri için — kalkar; kalan adetler için sürer (K-794) | E-37 · ortak bileşen: rozet | eşlendi |
| `03 §1.7.3.6` | "e-posta düzeltildi" işareti misafir siparişinin e-postası düzeltilince siparişin satırına düşer ve kalkmaz | E-36 · E-37 · ortak bileşen: rozet | eşlendi |
| `03 §1.7.3.7` | "geri ödeme sonucu bekleniyor" işareti kart iadesinin sonucu bilinmezken siparişin satırına düşer; sorgunun sonucuyla ya da yöneticinin "gerçekleşmedi" işaretiyle kalkar (K-940) | E-36 · E-37 · ortak bileşen: rozet | eşlendi |

**§1.10 Durum makinesi olmayan varlıklar (8)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §1.10.1` | İndirim tarih aralığının içinde geçerlidir; sistem başlatır ve bitirir | E-33 · E-04 · ekran dışı — arka plan | eşlendi |
| `03 §1.10.2` | Kupon tarih aralığında ve kullanım hakkı kaldıkça geçerlidir; adet kullanılmış ve ayrılmış hakların altına indirilemez | E-35 | eşlendi |
| `03 §1.10.3` | Kupon hakkı ve stok ayırma: ayrılır, kesin düşer ya da serbest kalır | ekran dışı — arka plan · E-33 · E-35 | eşlendi |
| `03 §1.10.4` | Duyuru Yayında'yken — tarihleri girilmişse — yalnız aralığında görünür | E-41 · ortak bileşen: çerçeve · ekran dışı — arka plan | eşlendi |
| `03 §1.10.5` | Hesap — müşteri ve yönetici: doğrulanmamış kayıt bekler; doğrulama, silme, kaldırma ve kurulum tarafının açtığı yeni yönetici hesabı geçerliliği değiştirir | E-20 · E-21 · E-25 · E-30 · E-49 · E-50 · E-22 · E-28 | eşlendi |
| `03 §1.10.6` | Oturum "beni hatırla" seçimine göre kısa ya da uzundur; şifre sıfırlama, silme, geri alma ve kaldırma oturumları kapatır | E-22 · E-29 · ekran dışı — arka plan | eşlendi |
| `03 §1.10.7` | Yönetici daveti gönderiminden itibaren süreli ve tek kullanımlıktır; süre, geri çekme, yeni davet, gönderenin kaldırılması ya da kabuldeki adres çakışmasıyla geçersizleşir | E-49 · E-30 | eşlendi |
| `03 §1.10.8` | Mağazanın satış açıklığı dört koşula bağlıdır; bir koşulun düşmesi ya da geçici kapatma yeni siparişi durdurur, açık siparişlere dokunmaz | E-31 · E-44 · ortak bileşen: satış-kapalı | eşlendi |

**§1.11 Durum × rol × işlem — yönetici, panel (§1.11.15–§1.11.41) (27)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §1.11.15` | Havale "ödendi" işareti — havale siparişinde ödeme beklenirken; geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.11.16` | Kargoya vermek — Hazırlanıyor'da, açık fiziksel kalem varken; geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.11.17` | Teslim işaretini ve tarihini koymak — Kargoya verildi'de | E-37 · ortak bileşen: tarih | eşlendi |
| `03 §1.11.18` | "Teslim edilemedi" işaretlemek — Kargoya verildi'de | E-37 | eşlendi |
| `03 §1.11.19` | Yeniden göndermek — Teslim edilemedi'de, açık fiziksel kalem varken; geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.11.20` | Hizmet kalemini "tamamlandı" işaretlemek — ödeme onaylanmışken, kalem açıkken | E-37 | eşlendi |
| `03 §1.11.21` | Firma iptali — ödeme beklenirken yalnız siparişin tamamı, ödemeden sonra kalem ve adet düzeyinde (K-794); sebepli ve geri alınamaz | E-37 · ortak bileşen: onay · ortak bileşen: sebep | eşlendi |
| `03 §1.11.22` | Kalem çıkarmak ya da adedini azaltmak — ödeme onayından sonra, kalemin sınırına kadar; kart hattında geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.11.23` | Adresi düzeltmek — sipariş Kargoya verildi'ye geçene kadar | E-37 · ortak bileşen: adres | eşlendi |
| `03 §1.11.24` | Kargo şirketini ve takip numarasını düzeltmek — kargoya verildikten sonra | E-37 | eşlendi |
| `03 §1.11.25` | Teslim tarihini ya da iade malının ulaşma tarihini düzeltmek — işaretten ya da teslim almadan sonra | E-37 · ortak bileşen: tarih | eşlendi |
| `03 §1.11.26` | Durum geçişini düzeltmek — düzeltmenin dört satırının sınırlarında | E-37 · ortak bileşen: sebep | eşlendi |
| `03 §1.11.27` | İç not yazmak — her durumda, siparişin kişisel verisi imha edilene kadar | E-37 | eşlendi |
| `03 §1.11.28` | İade malını teslim almak — cayma beyanlı ya da feshedilmiş kalemin, "mal dönmedi" ile kapatılmış kalemin ve ayıpta sözleşmeden dönmenin malı ulaşınca, ulaşan adetle; kapatılmış kalemi yeniden açar (K-794, K-808) | E-37 · ortak bileşen: tarih | eşlendi |
| `03 §1.11.29` | İade malını reddetmek — koşullu istisna kaleminde, teslim alma adımında; geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §1.11.30` | "Mal dönmedi" kapanışı — müşterinin gönderme süresi geçmiş ve mal ulaşmamışken, yalnız ulaşmamış adetlere (K-794) | E-37 | eşlendi |
| `03 §1.11.31` | Geri ödemeyi işlemek — havale hattında IBAN varken, caymada iki hatta, tutar bazlı geri ödemede ve geç gelen ödemenin havale yolu açılmış geri ödemesinde; geri alınamaz | E-37 · ortak bileşen: onay · ortak bileşen: IBAN | eşlendi |
| `03 §1.11.32` | Kart iadesini yeniden denemek ya da havale yolunu açmak — "geri ödeme gerçekleşmedi" işaretliyken; sonucu beklenen kart iadesini "gerçekleşmedi" diye işaretlemek — "geri ödeme sonucu bekleniyor" işaretliyken (K-940) | E-37 | eşlendi |
| `03 §1.11.33` | "Havale gerçekleşmedi" bildirmek — geri ödeme işlenmeden önce; IBAN silinir ve yeniden istenir | E-37 | eşlendi |
| `03 §1.11.34` | Başka kanaldan gelen caymayı kaydetmek — pencere dışında ve mutlak istisnada ayrıca onayla; geri alınamaz | E-37 · ortak bileşen: onay · ortak bileşen: tarih | eşlendi |
| `03 §1.11.35` | Misafir siparişinin e-postasını düzeltmek — kişisel veriler imha edilene kadar | E-37 | eşlendi |
| `03 §1.11.36` | E-postayı yeniden göndermek — sipariş işaretliyken, ulaşmayan müşteri bildirimi için; davet satırında yeniden gönderim yok (K-759) | E-36 · E-37 | eşlendi |
| `03 §1.11.37` | Ayıp talebini "çözüldü" işaretlemek ya da yeniden açmak | E-38 · E-37 | eşlendi |
| `03 §1.11.38` | İndirme hakkını yenilemek — dijital kalemde | E-37 | eşlendi |
| `03 §1.11.39` | Geri ödeme için müşteriden IBAN istemek — havale hattında IBAN'ı olmayan geri ödemede | E-37 | eşlendi |
| `03 §1.11.40` | Siparişi kapatmak (S9 kapanışı) — Teslim edilemedi'de açık kalem kalmamışken; sebep seçilmez | E-37 | eşlendi |
| `03 §1.11.41` | Başka kanaldan gelen gecikme feshi bildirimini kaydetmek — fesih aralığında; geri alınamaz | E-37 · ortak bileşen: onay · ortak bileşen: tarih | eşlendi |

**§3.5.1 Hatalar — katalog yönetimi (16)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §3.5.1.1` | İndirimli fiyat referans fiyatın altına inmez: indirim kaydedilmez, panel sebebini söyler | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.2` | İçinde ürün ya da alt kategori bulunan kategori silinemez; engelleyenler sayısıyla gösterilir | E-34 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.3` | Üç seviyeyi aşan ya da kendi alt ağacına giden taşıma yapılmaz | E-34 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.4` | Yayın kapısının bir koşulu eksikse ürün yayına alınamaz; panel eksik koşulu gösterir | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.5` | Dijital ürünün yayındaki bir varyantı dosyasızsa ürün yayına alınamaz; panel varyantı gösterir | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.6` | Yayındaki varyantı dosyasız bırakacak dosya silme engellenir | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.7` | Fiyata ikiden fazla ondalık girilemez | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.8` | Sabit tutarlı kuponun asgari sepet tutarı kupon tutarının üstünde olmalıdır; yüzdesel kupon %100 girilemez | E-35 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.9` | Ürünün kargoya verme süresi üst çiti aşamaz | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.10` | İki yönetici aynı kaydı düzenlerse ikinci kaydeden uyarılır | E-33 · ortak bileşen: eşzamanlı | eşlendi |
| `03 §3.5.1.11` | Yayındaki ürünün son Yayında varyantı arşive ya da taslağa alınamaz; panel önce ürünü taslağa almaya yönlendirir | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.12` | Varyanta 0,00 TL fiyat girilemez | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.13` | %100 indirim ya da bir varyantı 0,00 TL'ye indiren indirim kaydedilmez | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.14` | Stok ya da kontenjan ödemesi beklenen siparişlerin ayırdığı adedin altına indirilemez; panel ayırmayı tutan siparişleri gösterir | E-33 · E-37 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.15` | Kuponun kullanım adedi kullanılmış ve ayrılmış hakların altına çekilemez; kampanya bitiş tarihi öne çekilerek durdurulur | E-35 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.1.16` | Açık siparişi olan ürün ya da varyant silinebilir; panel onaydan önce açık sipariş sayısını söyler | E-33 · ortak bileşen: onay | eşlendi |

**§3.5.2 Hatalar — sipariş yürütümü (17)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §3.5.2.1` | Havalede gelen tutar farklıdır: sistem tutar sormaz, yönetici "ödendi" işaretler ya da farkı dışarıda çözer | E-37 | eşlendi |
| `03 §3.5.2.2` | Havale iptal edilmiş siparişe gelir: sipariş "ödendi" işaretlenemez; para sistemin dışında geri ödenir | E-37 · ekran dışı — ürünün dışında | eşlendi |
| `03 §3.5.2.3` | Kargo gönderiyi geri döndürür: yönetici Teslim edilemedi işaretler, yeniden gönderir ya da iptal eder; sipariş "kargoya verilecek" sayacındadır | E-37 · E-31 | eşlendi |
| `03 §3.5.2.4` | Kargoya verirken takip numarası ya da "kendi aracımızla teslim" beyanı olmadan işaret konamaz | E-37 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.2.5` | Yanlış geçiş: panel "geri al" sunmaz; düzeltme sebep seçilerek yapılan yeni bir geçiştir | E-37 · ortak bileşen: sebep | eşlendi |
| `03 §3.5.2.6` | Firma siparişi karşılayamaz: sebepli firma iptali; "stokta bulunamadı"da onaydan önce yasal uyarı | E-37 · ortak bileşen: onay · ortak bileşen: sebep | eşlendi |
| `03 §3.5.2.7` | İndirme hakkı dolar: müşteri iletişim formundan başvurur, yönetici hakkı panelden yeniler | E-37 · E-16 · E-10 | eşlendi |
| `03 §3.5.2.8` | Satılan dijital dosya ayıplıdır: yönetici dosyayı yeniden yükler, yeni hâl eski alıcılara da iner | E-33 · E-16 | eşlendi |
| `03 §3.5.2.9` | İptal edilmiş siparişe kart ödemesi gelir: sistem kendiliğinden geri öder | ekran dışı — arka plan · E-37 | eşlendi |
| `03 §3.5.2.10` | Teslim hiç işaretlenmez: kendiliğinden geçiş yoktur; sipariş "teslim işareti bekleyen" sayacında kalır | E-37 · E-31 · E-16 | eşlendi |
| `03 §3.5.2.11` | Teslim tarihi ya da takip bilgisi yanlış girilir: yönetici panelden düzeltir, pencereler yeniden işler | E-37 · ortak bileşen: tarih | eşlendi |
| `03 §3.5.2.12` | Siparişin adresi yanlıştır: yönetici müşterinin talebiyle Kargoya verildi'ye kadar düzeltir ve teyit eder | E-37 · ortak bileşen: adres | eşlendi |
| `03 §3.5.2.13` | E-posta üç denemede de ulaşmaz: panel satırına "e-posta ulaşmadı" düşer, yönetici yeniden gönderir | E-36 · E-37 · ortak bileşen: rozet | eşlendi |
| `03 §3.5.2.14` | Ödenmemiş siparişte hizmet kalemi "tamamlandı" işaretlenemez: panel işareti sunmaz | E-37 | eşlendi |
| `03 §3.5.2.15` | Aynı siparişte çakışan işlemler: önce tamamlanan uygulanır, sonraki uygulanmaz ve panel güncel hâli — güncel IBAN dahil — gösterir | E-37 · ortak bileşen: eşzamanlı | eşlendi |
| `03 §3.5.2.16` | Gecikme feshinden sonra kalem kargoya verilmez, yeniden gönderilmez ve iptal edilmez; dönen gönderide yönetici kapanışı yapar | E-37 · E-16 | eşlendi |
| `03 §3.5.2.17` | Kesintide havale süresi dolar: iptal ertelenir, yönetici o ana kadar "ödendi" işaretler, sipariş sayfası yeni son günü gösterir | E-37 · E-16 · ekran dışı — arka plan | eşlendi |

**§3.5.3 Hatalar — kurumsal içerik (11)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §3.5.3.1` | Zorunlu alanı eksik kayıt yayına alınamaz; panel eksik alanı gösterir | E-41 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.3.2` | Hakkımızda silinmez, yalnız taslağa alınır | E-41 | eşlendi |
| `03 §3.5.3.3` | Hakkımızda boş ya da yayında değilse ana sayfanın kurumsal bloğu marka adını ve logoyu gösterir | E-01 | eşlendi |
| `03 §3.5.3.4` | İçeriğe bağlı ürün taslağa ya da arşive alınınca bağda kalır ama görünmez; silinen ürün bağdan kalkar | E-08 · E-07 · E-41 | eşlendi |
| `03 §3.5.3.5` | Silinmiş ya da taslaktaki içeriğin adresi "sayfa bulunamadı" döner | E-06 | eşlendi |
| `03 §3.5.3.6` | İki yönetici aynı içerik kaydını düzenlerse ikinci kaydeden uyarılır | E-41 · ortak bileşen: eşzamanlı | eşlendi |
| `03 §3.5.3.7` | Botun doldurduğu iletişim formu sessizce düşer; talep kaydı oluşmaz | E-10 · ekran dışı — arka plan | eşlendi |
| `03 §3.5.3.8` | Aynı IP'den çok sayıda form gönderimi geçici olarak engellenir; mesaj nötrdür | E-10 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.3.9` | Veri toplayan girişlerin kapısı kapalıyken — aydınlatma ya da çerez politikası — iletişim formu çalışmaz (K-850) | E-10 | eşlendi |
| `03 §3.5.3.10` | Müşterinin firma cevabına yanıtı firmanın e-postasına düşer; sisteme girmez | ekran dışı — ürünün dışında | ekran dışı |
| `03 §3.5.3.11` | Yayındaki kaydın zorunlu alanı boşaltılamaz; panel önce taslağa almaya yönlendirir | E-41 · ortak bileşen: mesaj | eşlendi |

**§3.5.4 Hatalar — mağaza ayarları (16)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §3.5.4.1` | Firma tipinin zorunlu kimlik alanları eksikse ya da tip değişmişse satış açılmaz | E-44 · E-31 · ortak bileşen: satış-kapalı | eşlendi |
| `03 §3.5.4.2` | IBAN boşken havale açılamaz | E-45 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.4.3` | Sağlayıcı anahtarları kurulumda tanımlı değilse kart yöntemi görünmez | E-45 · E-13 | eşlendi |
| `03 §3.5.4.4` | Hiçbir ödeme yöntemi açık değilse satış açılmaz | E-45 · E-31 · E-44 · ortak bileşen: satış-kapalı | eşlendi |
| `03 §3.5.4.5` | Çitlerin dışındaki havale ödeme süresi ya da kargoya verme süresi kabul edilmez; panel sebebini söyler | E-46 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.4.6` | Marka adı girilmemişse vitrin işletme adını, o da girilmemişse site alan adını gösterir (K-1649) | E-43 · ortak bileşen: çerçeve | eşlendi |
| `03 §3.5.4.7` | Logo yüklenmemişse marka adı yazıyla gösterilir | E-43 · ortak bileşen: çerçeve | eşlendi |
| `03 §3.5.4.8` | Site simgesi yüklenmemişse marka adının baş harfi marka rengi zeminde gösterilir | E-43 · ortak bileşen: çerçeve | eşlendi |
| `03 §3.5.4.9` | Marka rengi seçilmemişse varsayılan renk kullanılır; üstündeki yazının rengini sistem seçer | E-43 · ortak bileşen: taban | eşlendi |
| `03 §3.5.4.10` | Aydınlatma metni, çerez politikası ya da iade adresi eksikse satış açılmaz; panel eksik olanı adıyla gösterir | E-47 · E-46 · E-31 · E-44 · ortak bileşen: satış-kapalı | eşlendi |
| `03 §3.5.4.11` | Son yönetici ve yöneticinin kendi hesabı kaldırılamaz; panel sebebini söyler | E-49 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.4.12` | Geçersizleşmiş davet bağlantısı hesap açmaz; tıklayan süresi dolmuş davetin mesajını görür | E-30 · ortak bileşen: mesaj | eşlendi |
| `03 §3.5.4.13` | SSS ya da sayfa metni ayarla çelişirse ürün tespit etmez; ilgili ayarın yanında hatırlatma satırı durur | E-45 · E-46 | eşlendi |
| `03 §3.5.4.14` | Ödemesi beklenen havale siparişleri varken IBAN değişir: onay sipariş sayısını söyler; eski hesap kullanılamıyorsa siparişler firma iptaliyle kapatılır | E-45 · E-37 · ortak bileşen: onay | eşlendi |
| `03 §3.5.4.15` | Ödemesi beklenen havale siparişleri varken havale kapatılır ya da kapının bir koşulu düşer: açık siparişler sürer; panel sipariş sayısını söyler | E-45 · E-44 · E-37 · ortak bileşen: onay | eşlendi |
| `03 §3.5.4.16` | İade malı beklenen kalemler varken iade adresi değişir: yapılmış beyanın adresi değişmez; panel bekleyen kalem sayısını söyler | E-46 · E-16 · E-18 · E-19 · ortak bileşen: onay | eşlendi |

**§6.3 Firmanın inceleme akışları (9)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §6.3.1.1` | Yönetici stoğun ya da kupon haklarının açık havale siparişlerince kilitlendiğini görür: sayaçtan süzülmüş listeye gider; stok alanında ayrılmış adet ve siparişler görünür | E-31 · E-36 · E-33 | eşlendi |
| `03 §6.3.1.2` | Yönetici şüpheli siparişleri firma iptaliyle ("diğer", açıklamayla) kapatır; ayrılanlar serbest kalır | E-37 · ortak bileşen: onay · ortak bileşen: sebep | eşlendi |
| `03 §6.3.1.3` | Yönetici havaleyi geçici olarak kapatır; kart açık kalır, açık siparişler etkilenmez | E-45 · ortak bileşen: onay | eşlendi |
| `03 §6.3.2.1` | Firma ihlalden şüphelenir: ürün ihlali tespit etmez; panelde ihlal ekranı yoktur, bildirim firmanın yükümlülüğüdür | yoktur — kapsam dışı · ekran dışı — ürünün dışında | ekran dışı |
| `03 §6.3.2.2` | Yönetici işlem izini tarih ve yönetici süzgeciyle okur; iz dışa aktarmaları da söyler | E-52 | eşlendi |
| `03 §6.3.2.3` | Giriş kaydı panelde görünmez; sistem kayıtlarıyla birlikte barındırma tarafında okunur | yoktur — kapsam dışı · ekran dışı — mimari (`05`) | ekran dışı |
| `03 §6.3.2.4` | Yönetici ele geçirilmiş yönetici hesabını kaldırır; oturumları sonlanır, davetleri düşer | E-49 · ortak bileşen: onay | eşlendi |
| `03 §6.3.3.1` | Yönetici etkilenen kişilerin listesini çıkarır: sipariş dışa aktarması, üye listesi ve iletişim talepleri | E-53 | eşlendi |
| `03 §6.3.3.2` | Firma kişilere kendi e-posta aracıyla yazar; sitedeki araçları duyuru şeridi ve genel sayfadır | ekran dışı — ürünün dışında · E-41 | eşlendi |

**§7.1 Bildirimler ve tetikleyicileri (54)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §7.1.1` | B-1 Sipariş alındı — sipariş oluşur; e-posta sipariş sayfasının bağlantısını ve donan form ile sözleşmeyi taşır; yeniden gönderilebilen e-postadır | ekran dışı — e-posta (`08`) · E-16 · E-36 · E-37 | eşlendi |
| `03 §7.1.2` | B-1 yeni adrese — yönetici misafir siparişinin e-postasını düzeltir; bağlantı yeni erişim anahtarını taşır | ekran dışı — e-posta (`08`) · E-16 · E-37 | eşlendi |
| `03 §7.1.3` | B-2 Havale/EFT seçildi — sipariş havaleyle oluşur; siparişe donan IBAN ve sipariş numarası | ekran dışı — e-posta (`08`) · E-14 · E-16 | eşlendi |
| `03 §7.1.4` | B-3 Havale ödeme hatırlatması — ödeme süresinin son iş gününün başı, süre başına bir kez | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.5` | B-3 — "ödendi" işaretinin düzeltilmesiyle yeniden başlayan sürenin son iş günü, bir kez daha | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.6` | B-3 — kesintide zamanı gelmiş hatırlatma site dönünce, süre hâlâ işliyorsa gider | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.7` | B-4 Ödeme onaylandı — kart ödemesi onaylanır; dijital kalem varsa indirmenin hazır olduğu aynı e-postada | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.8` | B-4 — yönetici havale "ödendi" işaretini koyar | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.9` | B-5 Kargoya verildi — kargo şirketi, takip numarası ve "Takip et" bağlantısı ya da "kendi aracımızla teslim" beyanı | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.10` | B-5 — yönetici açık fiziksel kalemleri yeniden gönderir; yeni takip bilgisiyle | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.11` | B-6 Teslim edilemedi — yönetici geri dönen gönderiyi işaretler | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.12` | B-7 İptal edildi — müşteri ödeme beklenirken iptal eder; kendi işleminin kayıt kopyası | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.13` | B-7 — müşteri ödenmiş siparişte kalemi iptal eder; kayıt kopyası | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.14` | B-7 — yönetici sebep seçerek iptal eder; ifanın imkânsızlaşmasının yasal bildirimi, iptal anında | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.15` | B-7 — sistem siparişi kendiliğinden iptal eder; iptal ve sebebi | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.16` | B-8 Geri ödeme işlendi — sistemin başlattığı kart iadesi sağlayıcıda gerçekleşir | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.17` | B-8 — yönetici geri ödemeyi işler: havale hattı, caymada kart hattı, tutar bazlı geri ödeme, ayıbın çözümü | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.18` | B-8 — yönetici kart iadesini yeniden dener ve iade gerçekleşir | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.19` | B-8 — sistem iptal edilmiş siparişe gelen kart ödemesini kendiliğinden geri öder | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.20` | B-9 Cayma beyanı alındı — müşteri sipariş sayfasından beyan eder; tarih damgası ve iade adresi | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.21` | B-9 — yönetici başka kanaldan gelen cayma bildirimini kaydeder; beyanın tarihi bildirimin ulaştığı tarihtir | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.22` | B-9 Gecikme feshi alındı — müşteri fesheder ya da yönetici fesih bildirimini kaydeder | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.23` | B-9 Ayıp talebi alındı — müşteri ayıp talebi açar; tarih damgası ve iade adresi | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.24` | B-9 — müşteri çözülmüş ayıp talebini yeniden açar | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.25` | B-10 Adres düzeltildi — düzeltilen adres; istemediyse firmaya ulaşması gerektiği | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.26` | B-11 Kalem çıkarıldı — yönetici kalemi çıkarır ya da adedini azaltır | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.27` | B-12 Takip bilgisi düzeltildi — düzeltilmiş takip bilgisi | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.28` | B-13 Durum düzeltildi — düzeltilmiş durum; havale işaretinin düzeltilmesinde havale bilgisi ve yeni son ödeme günü | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.29` | B-14 IBAN gerekli — IBAN silindikten sonra iade malı ulaşır; e-posta sipariş sayfasının bağlantısını taşır ve IBAN oradan girilir | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §7.1.30` | B-14 — kart iadesi gerçekleşmez ve yönetici havale yolunu açar; IBAN girmek müşterinin seçimidir; bağlantı | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §7.1.31` | B-14 — yönetici geri ödeme havalesinin bankada gerçekleşmediğini bildirir; bağlantı | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §7.1.32` | B-14 — yönetici havale hattında IBAN'sız cayma ya da gecikme feshi kaydı yapar; bağlantı | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §7.1.33` | B-14 — yönetici IBAN'ı olmayan bir geri ödeme için IBAN ister; bağlantı | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §7.1.34` | B-14 — havale hattında ödenmiş kalemde firma iptali ya da kalem çıkarması; bağlantı | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §7.1.35` | B-15 E-posta adresi değiştirildi — eski adrese; yeni adresi ve bağlantıyı taşımaz | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.36` | B-16 İade reddedildi — reddedilen kalem, adedi ve sebebi, geri ödeme yapılmayacağı, uyuşmazlık yolları | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.37` | Yeniden gönderim — yönetici "e-posta ulaşmadı" işaretli siparişin ayrıntısından e-postayı yeniden gönderir (K-761); işareti düşüren on altı müşteri bildiriminin hepsi yeniden gönderilir (UI9-01; K-759) | ekran dışı — e-posta (`08`) · E-36 · E-37 | eşlendi |
| `03 §7.1.38` | F-1 Yeni sipariş — firmaya; ulaşmazsa satıra işaret düşmez — panelin ana sayfasında "firma bildirimleri ulaşmıyor" uyarısı (UI9-01; K-760) | ekran dışı — e-posta (`08`) · E-36 · E-31 | eşlendi |
| `03 §7.1.39` | F-2 Yeni iletişim talebi — KVKK talebi dahil; firmaya; ulaşmazsa satıra işaret düşmez — ana sayfanın uyarısı (UI9-01; K-760) | ekran dışı — e-posta (`08`) · E-38 · E-39 · E-31 | eşlendi |
| `03 §7.1.40` | F-3 Yeni cayma beyanı — müşterinin beyanında firmaya; ulaşmazsa satıra işaret düşmez — ana sayfanın uyarısı (UI9-01; K-760) | ekran dışı — e-posta (`08`) · E-36 · E-31 | eşlendi |
| `03 §7.1.41` | F-3 Yeni gecikme feshi — müşterinin feshinde firmaya; ulaşmazsa satıra işaret düşmez — ana sayfanın uyarısı (UI9-01; K-760) | ekran dışı — e-posta (`08`) · E-36 · E-31 | eşlendi |
| `03 §7.1.42` | F-3 Yeni ayıp talebi — firmaya; ulaşmazsa satıra işaret düşmez — ana sayfanın uyarısı (UI9-01; K-760) | ekran dışı — e-posta (`08`) · E-38 · E-31 | eşlendi |
| `03 §7.1.43` | F-3 — müşteri çözülmüş ayıp talebini yeniden açar; firma yeni talep gibi öğrenir; ulaşmazsa satıra işaret düşmez — ana sayfanın uyarısı (UI9-01; K-760) | ekran dışı — e-posta (`08`) · E-38 · E-31 | eşlendi |
| `03 §7.1.44` | F-4 Kendiliğinden kart iadesi — sistemin karta yaptığı geri ödeme firmaya bildirilir; ulaşmazsa satıra işaret düşmez — ana sayfanın uyarısı (UI9-01; K-760) | ekran dışı — e-posta (`08`) · E-36 · E-31 | eşlendi |
| `03 §7.1.45` | F-4 — sistem iptal edilmiş siparişe gelen kart ödemesini geri öder; ulaşmazsa satıra işaret düşmez — ana sayfanın uyarısı (UI9-01; K-760) | ekran dışı — e-posta (`08`) · E-36 · E-31 | eşlendi |
| `03 §7.1.46` | F-5 Havale IBAN'ı değişti — bütün yöneticilerin kendi adreslerine; işaret düşmez | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.47` | F-6 Yönetici hesapları değişti — davet gönderilir; bütün yöneticilere; işaret düşmez | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.48` | F-6 — bir yönetici kaldırılır; bütün yöneticilere, kaldırılan dahil | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.1.49` | E-posta doğrulama bağlantısı — hesap kaydı ve bağlantının yeniden istenmesi; bağlantı iniş ekranına götürür | ekran dışı — e-posta (`08`) · E-21 · E-20 | eşlendi |
| `03 §7.1.50` | Şifre sıfırlama bağlantısı — müşteri ve yönetici hesabı, şifre belirleme ve geri almadan sonraki sıfırlama | ekran dışı — e-posta (`08`) · E-23 · E-29 · E-28 | eşlendi |
| `03 §7.1.51` | Yeni e-posta adresinin doğrulanması — müşteri ve yönetici hesabı; yeni adrese doğrulama bağlantısı | ekran dışı — e-posta (`08`) · E-21 · E-54 | eşlendi |
| `03 §7.1.52` | E-posta değişikliğinin eski adrese bildirimi — "bu değişikliği ben yapmadım" bağlantısıyla | ekran dışı — e-posta (`08`) · E-28 · E-54 | eşlendi |
| `03 §7.1.53` | Yönetici daveti — tek kullanımlık davet bağlantısı; ulaşmazsa davet satırına işaret düşer | ekran dışı — e-posta (`08`) · E-30 · E-49 | eşlendi |
| `03 §7.1.54` | Hesabın silindiği bildirimi — silinen hesabın adresine; bağlantı ve geri alma yolu taşımaz | ekran dışı — e-posta (`08`) | ekran dışı |

**§7.2 Bildirim üretmeyen olaylar ve olmayan bildirimler (30)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §7.2.1` | Hazırlanıyor'a geçiş bildirim üretmez — ödeme onayının e-postası gitmiştir | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.2` | Teslim işareti bildirim üretmez — tarih çoğu zaman geriye dönük girilir | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.3` | Teslim ve ulaşma tarihinin düzeltilmesi ve iç not bildirim üretmez | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.4` | İade malının teslim alınması bildirim üretmez — IBAN isteğinin düştüğü hâl dışında | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.5` | "Mal dönmedi" kapanışı bildirim üretmez | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.6` | Havale hattında IBAN'ın silinmesi bildirim üretmez | ekran dışı — e-posta (`08`) · ekran dışı — arka plan | ekran dışı |
| `03 §7.2.7` | Ayıp talebinin "Çözüldü" işareti ve yöneticinin yeniden açması bildirim üretmez | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.8` | Kart iadesinin sağlayıcıda başarısız olması ya da sonucunun bilinmemesi bildirim üretmez; firma panel işaretini ve uyarıyı görür | ekran dışı — e-posta (`08`) · E-36 · E-37 · ortak bileşen: rozet | eşlendi |
| `03 §7.2.9` | Kart son sorgusunun yanıtsız kalması bildirim üretmez; sonuç gelince olağan bildirim gider | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.10` | İndirme hakkının yenilenmesi bildirim üretmez — cevap firmanın e-postasıdır | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.11` | Dijital dosyanın güncellenmesi bildirim üretmez; yeni hâl sipariş sayfasından iner | ekran dışı — e-posta (`08`) · E-16 | eşlendi |
| `03 §7.2.12` | Doğrulanmamış kaydın süre dolunca silinmesi bildirim üretmez | ekran dışı — e-posta (`08`) · ekran dışı — arka plan | ekran dışı |
| `03 §7.2.13` | Açık kalemi kalmamış siparişin kapanışında B-7 gitmez — müşteri olayın kendi bildirimini almıştır | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.14` | Havale süresinin kesintide dolması ve iptalin ertelenmesi bildirilmez; sipariş sayfası yeni son günü gösterir | ekran dışı — e-posta (`08`) · E-16 | eşlendi |
| `03 §7.2.15` | Sürelerin aşılması ve bekleyen işler e-postayla hatırlatılmaz; panel sayaçlarla gösterir | ekran dışı — e-posta (`08`) · E-31 · ortak bileşen: süre | eşlendi |
| `03 §7.2.16` | Firmanın panelde kendi yaptığı işlem firmaya bildirilmez; panelde görünür — F-5 ve F-6 dışında | ekran dışı — e-posta (`08`) · E-36 · E-37 | eşlendi |
| `03 §7.2.17` | Müşterinin kendi iptali firmaya bildirilmez; havale geri ödemesi sayaca düşer | ekran dışı — e-posta (`08`) · E-31 | eşlendi |
| `03 §7.2.18` | İletişim talebinin kapatılması ve yeniden açılması bildirilmez; talep müşteriye görünmez | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.19` | İletişim formunu gönderene alındı e-postası gitmez | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.20` | Davetin geri çekilmesi ve süresinin dolması davetliye bildirilmez | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.21` | Duyuru sitede durur, kimseye iletilmez | ekran dışı — e-posta (`08`) · ortak bileşen: çerçeve | eşlendi |
| `03 §7.2.22` | Yasal metnin değişmesi bildirilmez; güncel metin altbilgidedir | ekran dışı — e-posta (`08`) · ortak bileşen: çerçeve · E-11 | eşlendi |
| `03 §7.2.23` | Pazarlama iletisi, terk edilmiş sepet hatırlatması ve "stokta haber ver" yoktur | yoktur — kapsam dışı | ekran dışı |
| `03 §7.2.24` | Veri ihlalinde toplu bildirim yoktur; firma kendi e-posta aracıyla ulaşır | yoktur — kapsam dışı · ekran dışı — ürünün dışında | ekran dışı |
| `03 §7.2.25` | Bildirim tercihi yoktur: işlem bildirimleri kapatılamaz | yoktur — kapsam dışı | ekran dışı |
| `03 §7.2.26` | Hesap olayları — doğrulama, giriş, çıkış, şifre, ad, adres defteri, davetlinin hesabı açması — bildirim üretmez; kullanıcının kendi ekranında tamamladığı işlemlerdir | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.2.27` | Kurulum tarafının panele erişimi kurtarması panel işlemi değildir; ize yazılmaz ve bildirim üretmez | ekran dışı — kurulum (`10 §4.1`) | ekran dışı |
| `03 §7.2.28` | Dış servisin ya da sitenin kesintisi ve normale dönüş bildirilmez; firmanın yolu duyuru şerididir | ekran dışı — e-posta (`08`) · E-41 | eşlendi |
| `03 §7.2.29` | Periyodik imha, imha kaydı ve e-postanın yeniden denenmesi sistemin iç işidir; ulaşmayan müşteri bildiriminde siparişin, davette davetin satırına işaret düşer, firma bildiriminde ana sayfa uyarısı çıkar (K-760) | ekran dışı — arka plan · E-36 | eşlendi |
| `03 §7.2.30` | Müşterinin geri ödeme IBAN'ını girmesi ve düzeltmesi bildirim üretmez; sipariş sayfasının işlemidir | ekran dışı — e-posta (`08`) · E-16 | eşlendi |

**§7.3 Geçiş ve olay bazlı eşleme (47)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §7.3.1` | S1 Alındı → Hazırlanıyor — bildirim: Ayrıca yok — Ö1'in B-4'ü | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.2` | S2 Alındı → Teslim edildi — bildirim: Yalnız dijital siparişte ödeme onayında B-4; son teslim işaretinde yok; kapanışta olayın kendi bildirimi | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.3` | S3 Alındı → İptal edildi — bildirim: B-7; kapanışta yok — olayın B-9'u ya da B-11'i | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.4` | S4 Hazırlanıyor → İptal edildi — bildirim: B-7; kapanışta yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.5` | S5 Hazırlanıyor → Kargoya verildi — bildirim: B-5 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.6` | S6 Kargoya verildi → Teslim edildi — bildirim: Yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.7` | S7 Kargoya verildi → Teslim edilemedi — bildirim: B-6 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.8` | S8 Teslim edilemedi → Kargoya verildi — bildirim: B-5, yeniden | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.9` | S9 Teslim edilemedi → İptal edildi — bildirim: B-7; kapanışta yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.10` | S10 Hazırlanıyor → Teslim edildi — bildirim: Olayın kendi bildirimi — B-7, B-9, B-11 ya da hizmet tamamlamada yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.11` | S11 Teslim edilemedi → Teslim edildi — bildirim: Olayın kendi bildirimi — S7'de B-6 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.12` | Ö1 Bekliyor → Ödendi — bildirim: B-4 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.13` | Ö2 Bekliyor → Başarısız — bildirim: S3'ün B-7'si | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.14` | Ö3–Ö5 geri ödeme geçişleri — bildirim: B-8; sistemin kart iadesinde ayrıca F-4 | ekran dışı — e-posta (`08`) · E-36 | eşlendi |
| `03 §7.3.15` | İptal edilmiş siparişe gelen kart ödemesinin geri ödenmesi — eksen değişmez — bildirim: B-8 · F-4 | ekran dışı — e-posta (`08`) · E-36 | eşlendi |
| `03 §7.3.16` | Kart iadesinin başarısız olması ya da sonucunun bilinmemesi — eksen değişmez — bildirim: Yok | ekran dışı — e-posta (`08`) · E-36 · E-37 · ortak bileşen: rozet | eşlendi |
| `03 §7.3.17` | Sipariş oluşur — bildirim: B-1 · havalede B-2 · F-1 · aynı sepetin önceki siparişinde B-7 | ekran dışı — e-posta (`08`) · E-16 · E-36 · E-37 · E-14 | eşlendi |
| `03 §7.3.18` | Havale hatırlatması (Z-9) — bildirim: B-3 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.19` | Kart son sorgusu yanıtsız kalır · havale süresi kesintide dolar — bildirim: Yok | ekran dışı — e-posta (`08`) · E-16 | eşlendi |
| `03 §7.3.20` | IBAN'ın silinmesi · periyodik imha · e-postanın yeniden denenmesi · doğrulanmamış kaydın silinmesi — bildirim: Yok — e-posta ulaşmazsa panel işareti ya da ana sayfa uyarısı (K-760) | ekran dışı — e-posta (`08`) · ekran dışı — arka plan · E-36 | eşlendi |
| `03 §7.3.21` | İptal kaydı — bildirim: B-7 · kart hattında ödenmiş kalemde B-8 ve F-4 · havale hattında firma iptalinde B-14 | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN · E-36 | eşlendi |
| `03 §7.3.22` | Çıkarma kaydı — bildirim: B-11 · kartta B-8 ve F-4 · havale hattında B-14 | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN · E-36 | eşlendi |
| `03 §7.3.23` | Gecikme feshi — bildirim: B-9 · müşterinin feshinde F-3 · kartta B-8 ve F-4 · havale hattında IBAN'sız kayıtta B-14 | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN · E-36 | eşlendi |
| `03 §7.3.24` | Cayma beyanı — bildirim: B-9; müşterinin beyanında F-3; IBAN'sız kayıtta B-14 | ekran dışı — e-posta (`08`) · E-36 · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §7.3.25` | İade teslim alma — bildirim: Yok; IBAN silinmişse B-14 | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §7.3.26` | İade reddi — bildirim: B-16 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.27` | "Mal dönmedi" kapanışı — bildirim: Yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.28` | IBAN isteği — bildirim: B-14 | ekran dışı — e-posta (`08`) · E-16 · E-31 · ortak bileşen: IBAN | eşlendi |
| `03 §7.3.29` | Ayıp talebi — doğuş ve müşterinin yeniden açması — bildirim: B-9 · F-3 | ekran dışı — e-posta (`08`) · E-38 | eşlendi |
| `03 §7.3.30` | Ayıp talebi — "Çözüldü" işareti ve yöneticinin yeniden açması — bildirim: Yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.31` | İndirme sayacı — yenileme · dosya güncellemesi — bildirim: Yok | ekran dışı — e-posta (`08`) · E-16 | eşlendi |
| `03 §7.3.32` | Adres düzeltmesi — bildirim: B-10 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.33` | Takip bilgisinin düzeltilmesi — bildirim: B-12 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.34` | Teslim tarihinin ve iade malının ulaşma tarihinin düzeltilmesi · iç not — bildirim: Yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.35` | Durum geçişinin düzeltilmesi — bildirim: B-13 · havale işaretinde ayrıca B-3 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.36` | Misafir siparişinin e-posta düzeltmesi — bildirim: B-1 → yeni adres · B-15 → eski adres | ekran dışı — e-posta (`08`) · E-16 · E-37 | eşlendi |
| `03 §7.3.37` | İletişim talebi doğar — bildirim: F-2 | ekran dışı — e-posta (`08`) · E-38 · E-39 | eşlendi |
| `03 §7.3.38` | İletişim talebi kapatılır ya da yeniden açılır — bildirim: Yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.39` | Havale IBAN'ının girilmesi ya da değişmesi — bildirim: F-5 | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.40` | Yönetici daveti gönderilir · bir yönetici kaldırılır — bildirim: F-6 · davette davet e-postası | ekran dışı — e-posta (`08`) · E-30 · E-49 | eşlendi |
| `03 §7.3.41` | Davet geri çekilir ya da süresi dolar — bildirim: Yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.42` | Katalog, içerik, marka, ayar ve yayın durumu değişiklikleri · satışın kapatılması · duyuru — bildirim: Yok | ekran dışı — e-posta (`08`) · E-36 · E-37 · ortak bileşen: çerçeve · E-11 | eşlendi |
| `03 §7.3.43` | Hesap kaydı, şifre sıfırlama ve e-posta değişikliği — bildirim: Hesap ve yönetim e-postaları | ekran dışı — e-posta (`08`) · E-21 · E-20 · E-23 · E-29 · E-28 · E-54 | eşlendi |
| `03 §7.3.44` | Ulaşmayan e-postanın yeniden gönderilmesi — bildirim: İlk bildirim, yeniden | ekran dışı — e-posta (`08`) · E-36 · E-37 | eşlendi |
| `03 §7.3.45` | Hesabın silinmesi — üyenin ya da yöneticinin — bildirim: Hesabın silindiği bildirimi | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.46` | Hesabın doğrulanması, Google ile açılması ve bağlanması, giriş ve çıkış, şifrenin değiştirilmesi, ad ve adres defteri, davetlinin hesabı açması — bildirim: Yok | ekran dışı — e-posta (`08`) | ekran dışı |
| `03 §7.3.47` | Kurulum tarafının kurtarması · dış servisin ya da sitenin kesintisi — bildirim: Yok | ekran dışı — kurulum (`10 §4.1`) · ekran dışı — e-posta (`08`) · E-41 | eşlendi |

**§8.1 Katalog yönetimi (15)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §8.1.1` | Yönetici ürün oluşturur ya da düzenler: tip, ad, kategoriler ve ana kategori; yeni ürün Taslak doğar; aynı anda düzenlemede ikinci kaydeden uyarılır; var olan ürüne ürün listesinden, adıyla arayıp yayın durumuna göre süzerek varılır (K-737) | E-32 · E-33 · ortak bileşen: eşzamanlı (GAP-9) | eşlendi |
| `03 §8.1.2` | Yönetici varyantları tanımlar: en fazla iki seçenek boyutu, tekil stok kodu, KDV dahil fiyat; varyant kendi yayın durumunu taşır | E-33 | eşlendi |
| `03 §8.1.3` | Yönetici stoğu ya da kontenjanı girer; alanın yanında ayrılmış adet ve onu tutan siparişler görünür; ayrılmış adedin altına inen değer reddedilir | E-33 · E-37 · ortak bileşen: mesaj | eşlendi |
| `03 §8.1.4` | Yönetici tipe özgü alanları girer: üretim yeri, ölçü birimi ve hatırlatması, kargoya verme süresi, cayma istisnası ve sebebi, ifa süresi, siparişte en fazla adet | E-33 | eşlendi |
| `03 §8.1.5` | Yönetici görselleri yükler, sıralar, ana görseli işaretler ve açıklamayı yazar; alternatif metin boşsa sistem üretir | E-33 | eşlendi |
| `03 §8.1.6` | Yönetici dijital ürünün dosyasını yükler ya da günceller; güncel dosya geçmiş alıcılara da iner; yayındaki varyantı dosyasız bırakan silme engellenir | E-33 · E-16 | eşlendi |
| `03 §8.1.7` | Yönetici taslak ürünü sitede "Taslak" bandıyla önizler ve yayına alır; eksik yayın koşulu panelde gösterilir | E-33 · E-04 · ortak bileşen: taslak (GAP-6) | eşlendi |
| `03 §8.1.8` | Yönetici ürünü ya da varyantı taslağa, arşive ya da yeniden yayına alır; son Yayında varyant engellenir; arşivlenen adres "artık satılmıyor" sayfasını döner | E-32 · E-33 · E-05 | eşlendi |
| `03 §8.1.9` | Yönetici ürünü ya da varyantı kalıcı olarak siler; onaydan önce panel açık sipariş sayısını söyler | E-33 · ortak bileşen: onay | eşlendi |
| `03 §8.1.10` | Yönetici varyantın fiyatını değiştirir; fiyat geçmişe yazılır, sepette "fiyatı değişti" satırı görünür | E-33 · E-12 | eşlendi |
| `03 §8.1.11` | Yönetici ürüne tarihli, yüzde olarak indirim tanımlar; referans fiyatı sistem hesaplar, kaydedilmeyen indirimin sebebini panel söyler | E-33 · ortak bileşen: mesaj | eşlendi |
| `03 §8.1.12` | Yönetici kupon tanımlar: yüzde ya da sabit tutar, tarih aralığı, toplam kullanım adedi | E-35 | eşlendi |
| `03 §8.1.13` | Yönetici kuponun kullanım adedini değiştirir ya da kampanyayı durdurur; panel kullanılmış ve ayrılmış hakları gösterir | E-35 · ortak bileşen: mesaj | eşlendi |
| `03 §8.1.14` | Yönetici kategori ağacını kurar, kategoriyi taşır ya da siler; en fazla üç seviye; silmeyi engelleyenler sayısıyla gösterilir | E-34 · ortak bileşen: mesaj | eşlendi |
| `03 §8.1.15` | Toplu yükleme, liste ekranından toplu fiyat ve stok güncellemesi ve elle sıralama yoktur; ürünler tek tek yönetilir | yoktur — kapsam dışı · E-32 | eşlendi |

**§8.2 Sipariş yürütümü: olağan hat (11)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §8.2.1` | Yönetici yeni siparişi öğrenir: firmaya bildirim gider, sipariş listededir, havale siparişi "ödeme onayı bekleyen" sayacındadır | E-36 · E-31 · ekran dışı — e-posta (`08`) | eşlendi |
| `03 §8.2.2` | Yönetici havale parasını görür ve "ödendi" işaretler: panel donmuş IBAN'ı ve tutarı gösterir, gelen tutarı sormaz; onay geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §8.2.3` | Sistem ödeme onayını işler: ayrılan kesin düşer, süreler başlar, dijital kalem teslim edilir, sipariş ilgili sayaca girer | ekran dışı — arka plan · E-31 · E-37 | eşlendi |
| `03 §8.2.4` | Yönetici siparişi hazırlar ve faturayı kendi aracıyla keser; panel kargoya verme sözünü ve kalan süreyi gösterir, süre aşılınca kanuni faiz uyarısı | E-37 · ortak bileşen: süre · ekran dışı — ürünün dışında | eşlendi |
| `03 §8.2.5` | Yönetici siparişi kargoya verir: kargo şirketi ve takip numarası ya da "kendi aracımızla teslim" beyanı; onay geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §8.2.6` | Yönetici teslim işaretini ve teslim tarihini girer; ileri ve kargodan önceki tarih reddedilir; cayma günüyle çakışırsa panel sırayı sorar | E-37 · ortak bileşen: tarih · E-31 | eşlendi |
| `03 §8.2.7` | Yönetici geri dönen gönderiyi "teslim edilemedi" işaretler; sipariş yeniden "kargoya verilecek" sayacına girer | E-37 · E-31 | eşlendi |
| `03 §8.2.8` | Yönetici açık fiziksel kalemleri yeni takip bilgisiyle yeniden gönderir; onay geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §8.2.9` | Yönetici hizmet kalemini "tamamlandı" işaretler; işaret ödeme onaylanmışken sunulur | E-37 | eşlendi |
| `03 §8.2.10` | Yönetici müşterinin başvurusu üzerine dijital kalemin indirme hakkını yeniler; başvuru iletişim formundan gelir | E-37 · E-39 | eşlendi |
| `03 §8.2.11` | Yönetici siparişi sipariş numarasıyla ya da iletişim e-postasıyla arar, durumuna göre süzer; ekranın biçimi `04`'ün işidir | E-36 · E-39 | eşlendi |

**§8.3 Firma iptali, iade teslim alma ve geri ödeme (16)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §8.3.1.1` | Yönetici siparişi, kalemi ya da kalemin adetlerini kapalı listeden sebep seçerek iptal eder (K-794); "stokta bulunamadı"da ve süre aşımında uyarı; onay geri alınamaz | E-37 · ortak bileşen: onay · ortak bileşen: sebep | eşlendi |
| `03 §8.3.1.2` | Müşteri kaynaklı dönen gönderide iptal: ürün bedeli geri ödenir, gidiş kargosu ödenmez; ayrım sebep kaydından okunur | E-37 · ortak bileşen: sebep | eşlendi |
| `03 §8.3.2.1` | Yönetici dönen malı teslim alır, ulaşma tarihini ve ulaşan adedi girer — ayıpta sözleşmeden dönmenin malı dahil; "iade malı bekleniyor" ulaşan adetler için kalkar (K-794, K-808); yanlış kalemde teslim almanın geri alınması yoktur | E-37 · ortak bileşen: tarih | eşlendi |
| `03 §8.3.2.2` | Yönetici malı kontrol eder ve teslim alınan adet kadar stoğa ekler (K-791); stok kendiliğinden dönmez, silinmiş varyantta ekleme sunulmaz | E-37 | eşlendi |
| `03 §8.3.2.3` | Yönetici koşullu istisna kaleminde koruyucu ambalajı açılmış malı teslim alınan adetle reddeder (K-794); onay sonucu tek cümleyle söyler ve geri alınmaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §8.3.2.4` | Yönetici reddedilen malı müşteriye kendi bedeliyle geri gönderir; ürün izlemez | ekran dışı — ürünün dışında | ekran dışı |
| `03 §8.3.2.5` | Yönetici açık kalemi kalmamış ve gönderisi dönmüş siparişi kapatır; sebep seçilmez, iptal kaydı açılmaz | E-37 | eşlendi |
| `03 §8.3.3.1` | Sistem kart hattında geri ödemeyi kendiliğinden başlatır; onay penceresi yoktur | ekran dışı — arka plan · E-37 | eşlendi |
| `03 §8.3.3.2` | Yönetici havale hattındaki geri ödemeyi bankasından gönderir ve panelden işler; panel kalan süreyi ve müşterinin IBAN'ını gösterir; onay geri alınamaz | E-37 · ortak bileşen: onay · ortak bileşen: süre · ortak bileşen: IBAN | eşlendi |
| `03 §8.3.3.3` | Yönetici caymanın geri ödemesini kart hattında işler; onay geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §8.3.3.4` | Kart iadesi sağlayıcıda gerçekleşmez: satıra "geri ödeme gerçekleşmedi" — sonucu bilinmezse "geri ödeme sonucu bekleniyor" — düşer, kalem sayaca girer ve panelde uyarı çıkar; yönetici sonucu beklenen iadeyi "gerçekleşmedi" diye işaretleyebilir (K-940) | E-36 · E-37 · E-31 · ortak bileşen: rozet | eşlendi |
| `03 §8.3.3.5` | Yönetici kart iadesini yeniden dener ya da müşteriye havale yolunu açar; sipariş sayfasında IBAN alanı açılır — "geri ödeme gerçekleşmedi" işaretliyken; sonucu beklenirken sunulmaz (K-940) | E-37 · E-16 | eşlendi |
| `03 §8.3.3.6` | Yönetici IBAN'ı olmayan bir geri ödeme için müşteriden IBAN ister; istek "IBAN bekleniyor" listesinde görünür ve sayaçta sayılmaz | E-37 · E-31 · E-16 | eşlendi |
| `03 §8.3.3.7` | Yönetici tutar bazlı kısmi geri ödeme işler; tutar ödenmiş ve geri ödenmemiş tutarı aşamaz; onay geri alınamaz | E-37 · ortak bileşen: onay | eşlendi |
| `03 §8.3.3.8` | Yönetici bankada gerçekleşmeyen geri ödeme havalesini "havale gerçekleşmedi" diye bildirir; IBAN alanı yeniden açılır | E-37 · E-31 · E-16 | eşlendi |
| `03 §8.3.3.9` | Müşteri IBAN isteğini cevaplamaz: kalem "IBAN bekleniyor" listesinde kalır; yönetici siparişin iletişim bilgisini görür | E-31 · E-37 | eşlendi |

**§8.4 Sipariş müdahaleleri ve ayıp talebinin yönetimi (11)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §8.4.1` | Yönetici teslimat ya da fatura adresini müşterinin talebiyle düzeltir ve talebi siparişin kanalından teyit eder | E-37 · ortak bileşen: adres | eşlendi |
| `03 §8.4.2` | Yönetici kalem adedini azaltır ya da kalemi çıkarır; sebep listesi yoktur; kart hattında geri alınamaz onay | E-37 · ortak bileşen: onay | eşlendi |
| `03 §8.4.3` | Yönetici kargo şirketini ve takip numarasını düzeltir | E-37 | eşlendi |
| `03 §8.4.4` | Yönetici teslim tarihini ya da iade malının ulaşma tarihini düzeltir; ileri tarih reddedilir; beyan günüyle çakışırsa panel sırayı sorar | E-37 · ortak bileşen: tarih | eşlendi |
| `03 §8.4.5` | Yönetici yanlış durum geçişini kapalı listeden sebep seçerek düzeltir; panel "geri al" sunmaz | E-37 · ortak bileşen: sebep | eşlendi |
| `03 §8.4.6` | Yönetici siparişe iç not yazar; not müşteriye hiçbir yerde görünmez | E-37 | eşlendi |
| `03 §8.4.7` | Yönetici malı dönmemiş cayma kalemini "mal dönmedi" gerekçesiyle kapatır — beyanın ulaşmamış adetlerine; gönderme süresi geçmişken sunulur (K-794) | E-37 | eşlendi |
| `03 §8.4.8` | Yönetici başka kanaldan gelen cayma ya da gecikme feshi bildirimini kaydeder: caymada kalem, cayılan adet ve tarih, fesihte yalnız tarih — kalem ve adet seçilmez (K-787, K-796); pencere dışında ayrıca onay; kayıt geri alınmaz | E-37 · ortak bileşen: onay · ortak bileşen: tarih · ortak bileşen: IBAN | eşlendi |
| `03 §8.4.9` | Yönetici misafir siparişinin iletişim e-postasını düzeltir; satırda "e-posta düzeltildi" işareti görünür; adresler e-posta geçmişinde durur | E-37 · E-36 · ortak bileşen: rozet | eşlendi |
| `03 §8.4.10` | Yönetici yeni ayıp talebini okur: talep kalem ve sipariş bağlamıyla panele düşer ve "açık talep" sayacındadır; çözüm sistemin dışında yürür | E-38 · E-37 · E-31 (GAP-7) | eşlendi |
| `03 §8.4.11` | Yönetici ayıp talebini "çözüldü" işaretler ya da yeniden açar; yeni talep açılmaz | E-38 · E-37 | eşlendi |

**§8.5 Manuel adım bütçesi (8)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §8.5.1` | Kart ile ödenen fiziksel sipariş: iki zorunlu elle adım — kargoya verme, teslim işareti | E-37 | eşlendi |
| `03 §8.5.2` | Havale ile ödenen fiziksel sipariş: üç zorunlu elle adım — "ödendi" işareti ve iki adım | E-37 | eşlendi |
| `03 §8.5.3` | Hizmet siparişi: bir zorunlu elle adım, havalede iki | E-37 | eşlendi |
| `03 §8.5.4` | Dijital sipariş: sıfır zorunlu elle adım, havalede bir | E-37 | eşlendi |
| `03 §8.5.5` | Karışık sipariş: hatların adımları toplanır; "ödendi" işareti bir kez sayılır | E-37 | eşlendi |
| `03 §8.5.6` | Koşullu adımlar: firma iptali, "teslim edilemedi" ve yeniden gönderme, iade teslim alma, elle geri ödeme, ayıbı "çözüldü" işaretleme, indirme hakkını yenileme | E-37 · E-38 | eşlendi |
| `03 §8.5.7` | Bütçeye girmeyen işler: müdahaleler, iade reddi, kart iadesinin yeniden denenmesi ve sonucu beklenen iadenin "gerçekleşmedi" işareti, IBAN isteği, yeniden gönderim, üye hesabının silinmesi | E-37 · E-36 · E-40 | eşlendi |
| `03 §8.5.8` | Sistem dışı adımlar: fatura, reddedilen malın geri gönderilmesi, paranın bankadan gönderilmesi | ekran dışı — ürünün dışında | ekran dışı |

**§8.6 Kurumsal içerik, marka, duyuru ve iletişim talepleri (17)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §8.6.1.1` | Yönetici içerik tipini seçer ve kaydı açar; kayıt Taslak doğar; Hakkımızda tek kayıttır | E-41 | eşlendi |
| `03 §8.6.1.2` | Yönetici içeriği girer: metin, görseller, video bağlantısı; hizmet tanıtımına ve referans işe ürün bağlar | E-41 | eşlendi |
| `03 §8.6.1.3` | Yönetici taslağı "Taslak" bandıyla önizler; kendi sayfası olmayan kayıtlar göründükleri yerde aynı işaretle önizlenir | ortak bileşen: taslak · E-08 · E-09 · E-10 · E-41 · ortak bileşen: çerçeve (GAP-6) | eşlendi |
| `03 §8.6.1.4` | Yönetici kaydı yayına alır; zorunlu alanlar dolmadan yayına alınmaz ve panel eksik alanı gösterir | E-41 · ortak bileşen: mesaj | eşlendi |
| `03 §8.6.1.5` | Yönetici kaydı ana sayfada ve menüde gösterir, listeleri elle sıralar | E-41 · E-42 | eşlendi |
| `03 §8.6.1.6` | Yönetici yayındaki kaydı düzenler; değişiklik anında yayındadır; yayın kapısını bozan düzenleme kaydedilmez | E-41 · ortak bileşen: eşzamanlı · ortak bileşen: mesaj | eşlendi |
| `03 §8.6.1.7` | Yönetici kaydı taslağa alır ya da geri alınamaz uyarısıyla siler; Hakkımızda silinmez | E-41 · ortak bileşen: onay | eşlendi |
| `03 §8.6.2.1` | Yönetici iki hazır ana sayfa düzeninden birini seçer | E-42 | eşlendi |
| `03 §8.6.2.2` | Yönetici menüdeki adları değiştirir; menünün iskeleti sabittir, menü düzenleyici yoktur | E-42 | eşlendi |
| `03 §8.6.2.3` | Yönetici sosyal medya bağlantılarını ve WhatsApp numarasını girer; platform listesi kapalıdır | E-42 | eşlendi |
| `03 §8.6.2.4` | Yönetici marka ayarlarını yapar: logo, marka adı, site simgesi, marka rengi; platform imzasını kapatır | E-43 | eşlendi |
| `03 §8.6.3.1` | Yönetici duyuruyu hazırlar, önizler ve yayına alır: tek kısa metin, isteğe bağlı bağlantı ve tarih aralığı | E-41 · ortak bileşen: taslak | eşlendi |
| `03 §8.6.3.2` | Sistem duyuruyu tarih aralığında gösterir; yönetici taslağa alarak da kaldırır | ekran dışı — arka plan · ortak bileşen: çerçeve · E-41 | eşlendi |
| `03 §8.6.4.1` | Yönetici yeni iletişim talebini öğrenir: talep panele düşer ve "açık talep" sayacındadır | E-38 · E-39 · E-31 | eşlendi |
| `03 §8.6.4.2` | Yönetici talebi okur ve kendi e-postasıyla cevap verir; panelde yanıt ekranı, yazışma dizisi ve hazır şablon yoktur | E-39 · E-37 · ekran dışı — ürünün dışında | eşlendi |
| `03 §8.6.4.3` | Yönetici KVKK talebini işler; süre sayacı yoktur; cevabın dayanağı sipariş listesi ve üye kaydı görünümüdür | E-39 · E-40 · E-36 | eşlendi |
| `03 §8.6.4.4` | Yönetici talebi kapatır ya da yeniden açar; talep müşteriye görünmez | E-39 | eşlendi |

**§8.7 Mağaza ayarları, satış kapısı ve kurulum kontrol listesi (15)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §8.7.1.1` | Yönetici panele ilk kez girer: site boş kurulur; ana sayfadaki kurulum kontrol listesi satış için eksik olanları adıyla sayar; sihirbaz yoktur, liste tamamlanınca kaybolur | E-31 · ortak bileşen: satış-kapalı | eşlendi |
| `03 §8.7.1.2` | Sistem satış kapısını sürekli denetler: bir koşul düşerse sepete ekleme ve ödeme kapanır, panel eksik koşulu adıyla gösterir | E-31 · E-44 · ortak bileşen: satış-kapalı · ekran dışı — arka plan | eşlendi |
| `03 §8.7.2.1` | Yönetici firma tipini seçer ve kimlik alanlarını doldurur; zorunlu alanlar boşaltılamaz; ETBİS alanının yanında hatırlatma; alan doluysa band sitede görünür | E-44 · ortak bileşen: çerçeve | eşlendi |
| `03 §8.7.2.2` | Yönetici aydınlatma metnini ve çerez politikasını ürünün taslağından düzenler ve yayına alır; sürüm kendiliğinden artar | E-47 | eşlendi |
| `03 §8.7.2.3` | Sistem Ön Bilgilendirme Formu'nu ve sözleşmeyi ayarlardan üretir; panel ilgili ayarın yanında metinlerle çelişki hatırlatması gösterir | ekran dışı — arka plan · E-47 · E-44 · E-46 · E-45 | eşlendi |
| `03 §8.7.3.1` | Yönetici havale/EFT'yi açar ve IBAN girer; kartın panelde anahtarı yoktur | E-45 | eşlendi |
| `03 §8.7.3.2` | Yönetici havale IBAN'ını değiştirir; onay ödemesi beklenen havale siparişlerinin sayısını söyler | E-45 · E-37 · ortak bileşen: onay | eşlendi |
| `03 §8.7.3.3` | Yönetici havaleyi kapatır; panel ödemesi beklenen havale siparişlerinin sayısını söyler; başka yöntem yoksa satış kapanır | E-45 · ortak bileşen: onay | eşlendi |
| `03 §8.7.4.1` | Yönetici kargo ücretini, ücretsiz kargo eşiğini ve asgari sipariş tutarını girer | E-46 | eşlendi |
| `03 §8.7.4.2` | Yönetici teslimat yaptığı illeri seçer | E-46 | eşlendi |
| `03 §8.7.4.3` | Yönetici kargoya verme süresinin varsayılanını ve havale ödeme süresini girer; çit dışındaki değer sebebiyle reddedilir | E-46 · ortak bileşen: mesaj | eşlendi |
| `03 §8.7.4.4` | Yönetici indirme hakkını ve KDV oranının varsayılanını değiştirir | E-46 (GAP-11) | eşlendi |
| `03 §8.7.4.5` | Yönetici iade adresini girer ya da değiştirir; değişiklikte panel "iade malı bekleniyor" kalemlerin sayısını söyler | E-46 · ortak bileşen: onay | eşlendi |
| `03 §8.7.5.1` | Yönetici satışı geçici olarak kapatır; vitrin yayında kalır, sepet korunur, açık siparişler yürür | E-44 · ortak bileşen: satış-kapalı | eşlendi |
| `03 §8.7.5.2` | Yönetici satışı yeniden açar; kapının öteki üç koşulu da sağlanıyorsa satış açılır | E-44 | eşlendi |

**§8.8 Yönetici hesapları ve davet (6)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §8.8.1` | Yönetici bir e-posta adresine davet gönderir; davet yönetici listesinde satır olarak görünür; e-posta ulaşmazsa satıra işaret düşer | E-49 · ortak bileşen: rozet | eşlendi |
| `03 §8.8.2` | Davetli bağlantıdan girer, adını yazar ve şifresini kurar — ad zorunludur (K-736); geçersiz bağlantıda süresi dolmuş davetin mesajını görür | E-30 · ortak bileşen: mesaj (GAP-8) | eşlendi |
| `03 §8.8.3` | Yönetici kullanılmamış daveti yönetici listesindeki satırından geri çeker | E-49 | eşlendi |
| `03 §8.8.4` | Sistem süresi dolan daveti geçersiz kılar; yönetici yeni davet gönderir | ekran dışı — arka plan · E-49 · E-30 | eşlendi |
| `03 §8.8.5` | Yönetici başka bir yöneticiyi kaldırır; son yönetici ve kendi hesabı kaldırılamaz; onay kullanılmamış davetlerin sayısını söyler | E-49 · ortak bileşen: onay · ortak bileşen: mesaj | eşlendi |
| `03 §8.8.6` | Davet yanlış adrese gitmiştir: yönetici daveti geri çeker ya da açılan hesabı kaldırır ve işlem izini okur | E-49 · E-52 | eşlendi |

**§8.9 Bekleyen işler, satış özeti, işlem izi ve dışa aktarma (7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §8.9.1` | Yönetici ana sayfada bekleyen işleri görür: altı sayaç kendi süzülmüş listesine götürür; "IBAN bekleniyor" listesi ayrıdır; kanal uyarısı, "firma bildirimleri ulaşmıyor" uyarısı ve "e-posta ulaşmadı" işaretli siparişlere götüren satır (K-760, K-761) | E-31 · E-36 · E-38 · E-39 · ortak bileşen: süre | eşlendi |
| `03 §8.9.2` | Yönetici "e-posta ulaşmadı" işaretli siparişin ayrıntısından e-postayı yeniden gönderir (K-761); B-1…B-16'nın hepsi yeniden gönderilir, firma bildirimi satıra işaret düşürmez (UI9-01; K-759, K-760) | E-36 · E-37 · ortak bileşen: rozet | eşlendi |
| `03 §8.9.3` | Yönetici satış özetini seçtiği dönem için okur: sayılar, dağılım ve dört ölçü; paydası sıfır olan oran "değerlendirilemez" | E-51 | eşlendi |
| `03 §8.9.4` | Yönetici işlem izini tarih aralığı ve yönetici süzgeciyle okur; arama, gruplama ve dışa aktarma yoktur | E-52 | eşlendi |
| `03 §8.9.5` | Yönetici siparişleri tarih aralığıyla CSV olarak dışa aktarır | E-53 | eşlendi |
| `03 §8.9.6` | Yönetici üye listesini ve iletişim taleplerini dışa aktarır | E-53 · E-40 · E-38 | eşlendi |
| `03 §8.9.7` | Katalog, içerik, işlem izi ve satış özeti dışa aktarılmaz | yoktur — kapsam dışı · E-51 · E-52 · E-53 | eşlendi |

**§10.1 Dış servis kesintileri (17)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §10.1.1.1` | Sağlayıcıya erişilemezken kart "şu an kullanılamıyor" görünür ve seçilemez; havale açıksa müşteri ona yönelir | E-13 · ortak bileşen: mesaj | eşlendi |
| `03 §10.1.1.2` | Onaydan sonra ödeme sayfası açılmaz: sipariş kendiliğinden iptal edilir, sepet korunur | ekran dışı — arka plan · E-14 · E-12 | eşlendi |
| `03 §10.1.1.3` | Kart son sorgusu yanıtsız kalır: sipariş iptal edilmez, panelde "ödeme sonucu alınamadı" işareti düşer | ekran dışı — arka plan · E-36 · E-37 · E-14 · ortak bileşen: rozet | eşlendi |
| `03 §10.1.1.4` | Sağlayıcı döner: bekleyen sorgunun sonucu gelir, işaret kalkar, kart yeniden seçilir | ekran dışı — arka plan · E-37 · E-13 | eşlendi |
| `03 §10.1.1.5` | Kesintide başlatılan kart iadesinin sonucu bilinmez: "geri ödeme sonucu bekleniyor" işareti, sonuç sağlayıcıya sorulur; "geri ödeme gerçekleşmedi"den sonra yönetici yeniden dener ya da havale yolunu açar (K-940) | E-36 · E-37 · ortak bileşen: rozet | eşlendi |
| `03 §10.1.1.6` | Yönetici kesintide satışı sürdürür ya da durdurur: geçici kapatma ve duyuru şeridi | E-45 · E-44 · E-41 | eşlendi |
| `03 §10.1.1.7` | Kurulum tarafı sağlayıcı anahtarlarını ya da sağlayıcıyı değiştirir; panel işlemi değildir | ekran dışı — kurulum (`10 §4.1`) | ekran dışı |
| `03 §10.1.2.1` | Sistem e-postayı gönderemez: üç kez yeniden dener; akış etkilenmez, sipariş sayfası her bilgiyi taşır | ekran dışı — arka plan · E-16 | eşlendi |
| `03 §10.1.2.2` | Üç deneme de başarısız olur: müşteriye giden bildirimde siparişin, davette davetin satırına "e-posta ulaşmadı" düşer; firma bildirimlerinde ana sayfada "firma bildirimleri ulaşmıyor" uyarısı çıkar (UI9-01; K-760) | E-31 · E-36 · E-38 · E-49 · ortak bileşen: rozet | eşlendi |
| `03 §10.1.2.3` | Gönderim art arda başarısız olur: panelin ana sayfasında kanal düzeyinde uyarı çıkar | E-31 | eşlendi |
| `03 §10.1.2.4` | Müşteri kesintide sipariş verir ya da izler: sipariş akışı e-postaya bağlı değildir | E-16 · E-15 · E-27 | eşlendi |
| `03 §10.1.2.5` | Kullanıcı kesintide hesap bağlantısı bekler ya da davet gönderilir: bağlantı ulaşmadan işlem tamamlanmaz; yeniden istenir | E-20 · E-23 · E-29 · E-49 · E-25 | eşlendi |
| `03 §10.1.2.6` | Altyapı döner: yönetici işaretli siparişleri ana sayfanın satırından bulur ve e-postayı siparişin ayrıntısından yeniden gönderir; ürün kendiliğinden göndermez (K-761) | E-36 · E-37 | eşlendi |
| `03 §10.1.3.1` | Google'a ulaşılamaz: Google ile giriş tamamlanmaz; şifresi olan hesap şifreyle girer | E-22 | eşlendi |
| `03 §10.1.3.2` | Şifresi olmayan hesap "şifremi unuttum" ile şifre belirler; o zamana kadar yeniden doğrulama isteyen işlemler yapılamaz | E-23 · E-24 | eşlendi |
| `03 §10.1.3.3` | Google uygulaması tanımlı değilse "Google ile giriş" düğmesi görünmez; panelde anahtarı yoktur | E-22 · E-20 · ekran dışı — kurulum (`10 §4.1`) | eşlendi |
| `03 §10.1.3.4` | Yönetici Google kesintisinde panele girer: panel etkilenmez | E-29 | eşlendi |

**§10.2 Bakım ve güncelleme (4)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §10.2.1` | Yönetici bir süre sipariş almamak ister: satışı geçici olarak kapatır; bakım modu ve siteyi kapatan bir yol yoktur | E-44 · yoktur — kapsam dışı | eşlendi |
| `03 §10.2.2` | Yönetici ziyaretçiyi bilgilendirmek ister: duyuru şeridini yayına alır | E-41 · ortak bileşen: çerçeve | eşlendi |
| `03 §10.2.3` | Kurulum tarafı ürünü günceller; planlı bakım penceresi yoktur, güncelleme panelin işi değildir | ekran dışı — kurulum (`10 §4.1`) | ekran dışı |
| `03 §10.2.4` | Kurulum tarafı veriyi yedekler ya da geri döner; ürünün akışı değildir | ekran dışı — kurulum (`10 §4.1`) · ekran dışı — mimari (`05`) | ekran dışı |

**§10.3 Sitenin kesintisi (6)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §10.3.1` | Site kesintidedir: ürün çalışmaz; vitrin, sipariş sayfası ve panel durur; ürünün içinden bilgilendirme yoktur | ekran dışı — ürünün dışında (GAP-10) | ekran dışı |
| `03 §10.3.2` | Kesinti sürer: süreler dondurulmaz; başka kanaldan bildirim yolu açıktır | ekran dışı — arka plan | ekran dışı |
| `03 §10.3.3` | Site döner: zamanı gelen kendiliğinden işler kaçırdıkları sırayla çalışır | ekran dışı — arka plan | ekran dışı |
| `03 §10.3.4` | Havale ödeme süresi kesintide dolmuştur: iptal ertelenir, sipariş sayfası yeni son günü gösterir, yönetici o ana kadar "ödendi" işaretler | ekran dışı — arka plan · E-16 · E-37 | eşlendi |
| `03 §10.3.5` | Yönetici dönüşte panele girer: sayaçlar güncel hâli gösterir; kesintide gelen cayma bildirimi ulaştığı tarihle kaydedilir | E-31 · E-37 | eşlendi |
| `03 §10.3.6` | Yönetici kesintiyi duyurmak ister: ürün bildirim göndermez; yol duyuru şerididir | yoktur — kapsam dışı · E-41 | eşlendi |

**§10.4 Panele erişimin kaybı (6)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §10.4.1` | Yönetici şifresini unutur: panelin şifre sıfırlamasını kullanır | E-29 | eşlendi |
| `03 §10.4.2` | Yönetici girişte deneme limitinin engeline takılır: tanınan tarayıcıdan girer ya da şifre sıfırlar | E-29 · ortak bileşen: mesaj | eşlendi |
| `03 §10.4.3` | Bir yönetici erişimini kaybeder, başka yönetici vardır: yeni adrese davet gönderilir ve eski hesap kaldırılır | E-49 · E-30 | eşlendi |
| `03 §10.4.4` | Hiçbir yönetici panele giremez: kurulum tarafı yeni yönetici hesabı açar; üründe kurtarma akışı yoktur | ekran dışı — kurulum (`10 §4.1`) | ekran dışı |
| `03 §10.4.5` | Ele geçirilmiş hesap tek yönetici kalmıştır: kurulum tarafı yeni hesap açar ve eski hesabın oturumlarını sonlandırır | ekran dışı — kurulum (`10 §4.1`) | ekran dışı |
| `03 §10.4.6` | Yeni yönetici paneli geri alır: hesabı kaldırır, IBAN'ı denetler, siparişleri iptal eder, davetleri düzenler, işlem izini okur | E-49 · E-45 · E-37 · E-52 | eşlendi |

#### 1.1.9 Ürün Gereksinimleri — panel tarafı (32)

Yalnız panele bakan kurallar kural kimliğiyle (14), panel alt bölümleri alt bölüm düzeyinde (18) — K-727, K-730. Kuralların tamamı okundu; alt bölüm satırının eşlemesi, alt bölümün `03`'teki adımlarının (§1.1.8) ekranlarından türetilmiştir. "Sıfır payda" maddesi `02 §10.6.3`'ün madde listesindedir; §1.1.1'in sayımı onu §10.6.2'nin maddesi diye anmıştı ve bu oturumda düzeltildi.

**Kural düzeyi (14)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3.3.4` | Her varyant zorunlu ve tekil bir stok kodu taşır; kodun panelde önceden doldurulması ve düzenlenebilirliği `04`'ün işi | E-33 | eşlendi |
| `02 §3.31.1` | Sessiz üzerine yazma yoktur: aynı kaydı düzenleyen ikinci yönetici kaydın değiştiğini görür ve uyarılır — içerik, ürün ve ayarlarda | ortak bileşen: eşzamanlı · E-33 · E-41 · E-44 | eşlendi |
| `02 §3.31.2` | Siparişe yönelik her işlem güncel hâle karşı uygulanır: sipariş değişmişse işlem uygulanmaz, panel bunu söyler ve güncel hâli gösterir; sipariş kilitlenmez | ortak bileşen: eşzamanlı · E-37 | eşlendi |
| `02 §10.1.1` | Panel tek firmayı yönetir; firma seçimi, operatör paneli ve kurtarma akışı yoktur | yoktur — kapsam dışı | ekran dışı |
| `02 §10.1.2` | Yöneticinin yapabildikleri ve yapamadıkları — on iki alan | E-32 · E-33 · E-34 · E-35 · E-36 · E-37 · E-38 · E-39 · E-40 · E-41 · E-42 · E-43 · E-44 · E-45 · E-46 · E-47 · E-49 · E-51 · E-52 · E-53 | eşlendi |
| `02 §10.1.3` | Parametreler üç katmandadır: firma ayarı panelden değişir, kurulum ayarı panelden değişmez, ürün sabiti değiştirilemez | E-46 · E-33 · ekran dışı — kurulum (`10 §4.1`) | eşlendi |
| `02 §10.1.4` | Panelde hiçbir işlev mobilde kapatılmaz; panel masaüstü öncelikli tasarlanır | ortak bileşen: taban | eşlendi |
| `02 §10.1.5` | Firmaya giden bildirimler ve gittikleri adres | ekran dışı — e-posta (`08`) | ekran dışı |
| `02 §10.6.1` | Panel ana sayfası bekleyen işleri altı sayaçla sayar; her sayaç süzülmüş listesine götürür; "IBAN bekleniyor" listesi ve kanal uyarısı ayrıdır; yeni bir ekran yoktur | E-31 · E-36 · E-38 · E-39 · ortak bileşen: süre | eşlendi |
| `02 §10.6.2` | Panelde analitik olmayan bir satış özeti vardır; dönem seçimi ve ekranın düzeni `04`'ün işi | E-51 | eşlendi |
| `02 §10.6.3` | Ölçülerin tanımı: ödeme tamamlama, iletişim talebi sayısı, kargoya verme sözüne uyum, iptal ve iade oranı, ölçüm penceresi | E-51 | eşlendi |
| `02 §10.6.3 (sıfır payda)` | Paydası sıfır olan oran "değerlendirilemez" sayılır, sıfır yüzde gösterilmez; gösterimi `04`'ün işi | E-51 | eşlendi |
| `02 §10.8.1` | Site boş kurulur; örnek içerik, ürün ve görsel yoktur | E-31 · ortak bileşen: boş | eşlendi |
| `02 §10.8.2` | Panel ana sayfasında kurulum kontrol listesi durur: eksik koşulları adıyla sayar, sihirbaz yoktur, tamamlanınca kaybolur | E-31 | eşlendi |

**Alt bölüm düzeyi (18)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `02 §3.31` | Panelde eşzamanlı düzenleme | kural düzeyinde — §1.1.9 | eşlendi |
| `02 §6.6` | Hatalar — katalog yönetimi (akış 5) | E-32 · E-33 · E-34 · E-35 · ortak bileşen: mesaj | eşlendi |
| `02 §6.7` | Hatalar — sipariş yürütümü (akış 6) | E-36 · E-37 · E-31 | eşlendi |
| `02 §6.8` | Hatalar — kurumsal içerik (akış 7) | E-41 · E-10 · E-01 · E-06 | eşlendi |
| `02 §6.9` | Hatalar — mağaza ayarları (akış 8) | E-43 · E-44 · E-45 · E-46 · E-47 · E-49 · E-30 · E-31 · E-37 | eşlendi |
| `02 §8.5` | Kayıtlar ve veri ihlali — panelde ihlal ekranı yoktur; iz panelde, giriş kaydı barındırma tarafında okunur | E-52 · yoktur — kapsam dışı | eşlendi |
| `02 §9.3` | Firmaya giden bildirimler | ekran dışı — e-posta (`08`) | ekran dışı |
| `02 §10.1` | Panelin kapsamı | kural düzeyinde — §1.1.9 | eşlendi |
| `02 §10.2` | Yönetici hesapları | E-29 · E-30 · E-49 · E-50 · E-54 | eşlendi |
| `02 §10.3` | İşlem izi | E-52 | eşlendi |
| `02 §10.4` | Sipariş müdahaleleri | E-37 | eşlendi |
| `02 §10.5` | Manuel adımlar ve bütçe | E-37 | eşlendi |
| `02 §10.6` | Bekleyen işler ve satış özeti | kural düzeyinde — §1.1.9 | eşlendi |
| `02 §10.7` | Toplu veri işlemleri | E-53 · E-32 | eşlendi |
| `02 §10.8` | İlk kurulum kontrol listesi | kural düzeyinde — §1.1.9 | eşlendi |
| `02 §11.1` | Firma ayarları | E-46 · E-33 | eşlendi |
| `02 §11.2` | Ürün sabitleri — panelde ayarı yoktur | yoktur — kapsam dışı | ekran dışı |
| `02 §11.3` | Hacim kabulleri | ekran dışı — mimari (`05`) | ekran dışı |

#### 1.1.10 Devir dizinleri — panel tarafı (66)

Devrin evi karar satırıdır; dizin onu ikinci kez kaydetmez (`PHASE1_CONFLICT_SCAN.md` §6, `PHASE2_CONFLICT_SCAN.md` §6). Özet, dizinin verdiği iş adıdır; Aşama 1 dizininin yalnız doküman adıyla işaretlediği on sekiz kararda (K-480, K-485, K-510, K-512, K-514, K-522, K-525, K-534, K-535, K-536, K-537, K-538, K-540, K-554, K-564, K-577, K-580, K-643) kararın konu ve karar hücresinden alınmıştır. `03`'ün gövdesindeki dört cümlenin satırları §1.1.8'de de durur; burada devir olarak ikinci kez eşlenir (§1.1.7'nin kalıbı). Üçü karar satırı olmadan devredilen iştir ve workshop konusudur (UI9-01); karşılıksız değildir. Karşılıksız kalan devir GAP adayıdır (UI1-06).

**Aşama 1 dizini — panel tarafı (45 / 80)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| K-480 | Firma tipi üçtür — esnaf, gerçek kişi tacir, tüzel kişi; kimlik alanları tipe göre | E-44 | eşlendi |
| K-484 | Satış özeti — kargoya verme sözüne uyum oranı | E-51 | eşlendi |
| K-485 | Satış özeti — iptal ve iade oranının payı ve paydası | E-51 | eşlendi |
| K-491 | İki modlu geri ödeme sayacı; teslim alma adımında tarih alanı | E-37 · E-31 · ortak bileşen: süre · ortak bileşen: tarih | eşlendi |
| K-495 | Satış özetinde iptal ve iade sayısı | E-51 | eşlendi |
| K-496 | "Mal dönmedi" kapatma düğmesi ve gerekçesi; kapalı kalemin görünümü | E-37 | eşlendi |
| K-510 | Başka kanaldan gelen cayma bildiriminin panelden kaydı — kalem, tarih, IBAN | E-37 | eşlendi |
| K-512 | Salt okunur üye kaydı görünümü ve hesabın talep üzerine silinmesi | E-40 | eşlendi |
| K-514 | İhlalde ulaşma: sipariş, üye listesi ve iletişim talepleri dışa aktarması; yönetici listesi | E-53 · E-49 | eşlendi |
| K-522 | Ulaşmayan e-postanın yeniden gönderilmesi ve ana sayfadaki kanal uyarısı | E-36 · E-37 · E-31 | eşlendi |
| K-525 | Müşteri IBAN girmezse kalem "IBAN bekleniyor" listesinde kalır; sayaçta sayılmaz | E-31 · E-37 | eşlendi |
| K-534 | Satış özetinde iptal ve iade oranı ayrı kalem; ödeme tamamlama oranının dönemi | E-51 | eşlendi |
| K-535 | "Kargoya verilecek" sayacı; "teslim edilemedi" işareti ve yeniden gönderim panelde | E-31 · E-37 | eşlendi |
| K-536 | Hizmetin "tamamlandı" işareti ödenmemiş siparişte sunulmaz | E-37 | eşlendi |
| K-537 | Kalem çıkarmanın sınırı; kart hattında geri alınamaz onay | E-37 · ortak bileşen: onay | eşlendi |
| K-538 | Yayın kapısını bozan işlem engellenir; panel eksik alanı gösterir ve taslağa almaya yönlendirir | E-33 · E-41 · ortak bileşen: mesaj | eşlendi |
| K-540 | Ayıp talebini yeniden açma; davet satırında "e-posta ulaşmadı" işareti; müşteri iptali sayaçta | E-38 · E-49 · E-31 | eşlendi |
| K-554 | Teslim ve ulaşma tarihinin alt sınırı; panel kural dışı değeri sebebiyle reddeder | E-37 · ortak bileşen: tarih · ortak bileşen: mesaj | eşlendi |
| K-564 | Boş alternatif metnin üretilen biçimi; alan formda isteğe bağlı | E-33 · E-41 | eşlendi |
| K-565 | Kupon formu | E-35 | eşlendi |
| K-566 | Düzeltme ekranında ayırması yetmeyen kalem | E-37 · ortak bileşen: mesaj | eşlendi |
| K-570 | Durum düzeltme ekranı | E-37 · ortak bileşen: sebep | eşlendi |
| K-573 | Ürün formunda ölçü birimi alanının hatırlatma metni | E-33 | eşlendi |
| K-577 | Fiziksel kalem Kargoya verildi'den sonra çıkarılamaz | E-37 | eşlendi |
| K-580 | Gecikme feshi satış özetinin iptal ve iade oranına ve sayısına girer | E-51 | eşlendi |
| K-581 | Panelde IBAN'sız cayma kaydı | E-37 · E-31 | eşlendi |
| K-584 | Hakkımızda ve duyuru formu; eksik alan gösterimi | E-41 · ortak bileşen: mesaj | eşlendi |
| K-585 | Misafir siparişinin e-posta düzeltme ekranı; "e-posta düzeltildi" işareti | E-37 · E-36 · ortak bileşen: rozet | eşlendi |
| K-587 | Panelde "sipariş değişti" uyarısı | ortak bileşen: eşzamanlı · E-37 | eşlendi |
| K-590 | Yeniden gönderimde kalem seçimi | E-37 | eşlendi |
| K-592 | Kapanış işlemi; sebep seçiminin olmaması | E-37 | eşlendi |
| K-596 | Kaleme bağlı tutar bazlı geri ödeme | E-37 | eşlendi |
| K-600 | Sıfır fiyat ve %100 indirim için panel uyarısı | E-33 · ortak bileşen: mesaj | eşlendi |
| K-601 | B-10 metni; adres düzeltme ekranındaki teyit hatırlatması | E-37 · ekran dışı — e-posta (`08`) (GAP-5) | eşlendi |
| K-603 | Çerez politikası taslağında beşinci çerez (tanınan tarayıcı işareti) | E-47 | eşlendi |
| K-604 | Cayma bildirimi kaydında kargoya verilmemiş kalem seçilemez | E-37 | eşlendi |
| K-606 | Panelde pencere dışı ve istisnalı kalem uyarısı; ayrı onay | E-37 · ortak bileşen: onay | eşlendi |
| K-607 | Kayıt ekranında ve müşteri talebi iptalinde teyit hatırlatması | E-37 | eşlendi |
| K-608 | Teslim işaretinde, tarih düzeltmesinde ve başka kanaldan gelen bildirimin kaydında sıra sorusu | E-37 | eşlendi |
| K-609 | "Stokta bulunamadı" sebebinde yasal uyarı | E-37 · ortak bileşen: onay | eşlendi |
| K-611 | "Geri ödeme gerçekleşmedi" uyarısının metni | E-37 · E-36 · ortak bileşen: rozet | eşlendi |
| K-612 | "Geri ödeme gerçekleşmedi" uyarısının metni — sağlayıcı panelini kontrol hatırlatması | E-37 · E-36 · ortak bileşen: rozet | eşlendi |
| K-613 | Açık ödenmemiş siparişlerin panel görünümü | E-36 · E-31 | eşlendi |
| K-616 | Havale IBAN'ı değişince yöneticilere giden bildirimin metni (F-5) | E-45 · ekran dışı — e-posta (`08`) (GAP-5) | eşlendi |
| K-643 | Satış özetinde sipariş sayısı ve cirosunun tanımı; dönem seçimi | E-51 | eşlendi |

**Aşama 2 dizini — panel tarafı (17 / 35)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| K-653 | Panelde ayrılmış adet ve reddin mesajı | E-33 · ortak bileşen: mesaj | eşlendi |
| K-654 | Kupon formunda kullanılmış ve ayrılmış hak sayısı; altına inen adedin ret mesajı | E-35 · ortak bileşen: mesaj | eşlendi |
| K-655 | Kalıcı silme onayının metni — açık sipariş sayısıyla | E-33 · ortak bileşen: onay | eşlendi |
| K-656 | Teslim alma adımında "iade reddedildi" seçimi ve geri alınamaz onay | E-37 · ortak bileşen: onay | eşlendi |
| K-660 | Davet satırında geri çekme | E-49 | eşlendi |
| K-662 | Yönetici kaldırma onayının metni — davet sayısıyla | E-49 · ortak bileşen: onay | eşlendi |
| K-664 | Havaleyi kapatma onayında ödemesi beklenen havale siparişlerinin sayısı | E-45 · E-37 · ortak bileşen: onay | eşlendi |
| K-674 | Son Yayında varyantın silinmesinin engellenme mesajı | E-33 · ortak bileşen: mesaj | eşlendi |
| K-675 | Panel işaretlerinin varyantları ve kalkışları | ortak bileşen: rozet · E-36 · E-37 | eşlendi |
| K-677 | Yeniden gönderimin onay penceresi | E-37 · ortak bileşen: onay | eşlendi |
| K-703 | Durum düzeltmesinin engel mesajı | E-37 · ortak bileşen: mesaj | eşlendi |
| K-706 | Başka kanaldan gelen gecikme feshi bildiriminin kayıt ekranı | E-37 | eşlendi |
| K-709 | Pencere dışı kayıtta uyarının metni | E-37 · ortak bileşen: onay | eşlendi |
| K-712 | İade malının ulaşma tarihinin düzeltme ekranı — geçmişe dönük, ileri tarihsiz | E-37 · ortak bileşen: tarih | eşlendi |
| K-714 | Sipariş listesi — arama ve durum süzgeci | E-36 | eşlendi |
| K-715 | Başka kanaldan gelen bildirimin kaydında ve hesap silmede onay metni | E-37 · E-40 · ortak bileşen: onay | eşlendi |
| K-717 | Teslim edilemedi'deki siparişi kapatma düğmesi | E-37 | eşlendi |

**`03`'ün gövdesinde `04`'e iş bırakan cümleler — panel tarafı (4 / 7)**

| Kaynak ID | Kaynak özeti | Ekran | Durum |
|---|---|---|---|
| `03 §7.1.37` | Yeniden gönderilebilen e-postaların kapsamı — firma bildirimlerinin dahil olup olmadığı (karar satırı yoktu; UI9-01'de karara bağlandı — K-759, K-760: yalnız müşteri bildirimleri, B-1…B-16; firma bildirimi yeniden gönderilmez) | E-36 · E-37 | eşlendi |
| `03 §8.2.11` | Panelde sipariş arama ekranı (K-714) | E-36 | eşlendi |
| `03 §8.9.2` | Yeniden gönderimin kapsamı ve firma bildirimlerinin "e-posta ulaşmadı" işaretinin biçimi (karar satırı yoktu; UI9-01'de karara bağlandı — K-759, K-760, K-761) | E-31 · E-36 · E-37 · ortak bileşen: rozet | eşlendi |
| `03 §10.1.2.2` | Firma bildirimlerinin (F-1…F-4) "e-posta ulaşmadı" işaretinin biçimi (karar satırı yoktu; UI9-01'de karara bağlandı — K-760: satıra işaret düşmez, ana sayfada uyarı) | E-31 · ortak bileşen: rozet | eşlendi |

#### 1.1.11 GAP adayları — karara bağlandı → §1.3

**Kapı kapandı: matrisin 2. oturumu (2026-10-04).** On iki adayın her biri kaynakların tam metnine karşı doğrulandı (K-739): **on aday doğrulandı** ve §1.3'te GAP numarası aldı; **iki aday düştü** — cevabı kaynaktaydı, satırları "eşlendi"ye döndü. Aşağıdaki ilk tablo 1a ve 1b'nin yazdığı aday listesidir ve tarihsel kayıt olarak durur; ikinci tablo her adayın sonucudur. Karar ve gerekçe §1.3'te ve karar kaydının §3'ündedir.

| # | Aday | Dayandığı satırlar | Not |
|---|---|---|---|
| GA-1 | Müşterinin geri alınamaz işlemlerinde onay adımı var mı — siparişin iptali, cayma beyanı, gecikme feshi, hesabın silinmesi | `03 §2.7.1`, §2.8.1.2, §9.4.1 | `03 §1.6.1` ve `02 §7.6.1` onay penceresini yalnız yöneticinin işlemleri için sayar; `02 §7.6.7` cayma beyanının geri alınmadığını, `03 §9.4.1` silmenin geri alınmadığını söyler, müşteriye onay sorulup sorulmadığını söylemez |
| GA-2 | Kupon alanı sepette mi, ödeme adımında mı | `03 §2.4.4`, §3.2.1.12, §3.2.1.18 · KP-11 · K-679 | `03 §2.4.4` kuponu ödeme adımında yazar; `03 §3.2.1.18` "o sepetin kupon alanı" der; karar kaydının konu planı kupon alanını sepet ekranının konusunda sayar (§10.3 UI5-05). `02 §3.10` 1a'da satır satır okunmadı — 2. oturum okur |
| GA-3 | Üye, hesabına bağlanmış Google girişini kaldırabilir mi | `03 §9.2.2` | Hesap iki giriş yolu taşır; bağın kalktığı tek yer e-posta değişikliğinin geri alınmasıdır (`03 §9.3.6`). Hesap ekranının giriş yollarını gösterip göstermediği ve bağın kaldırılıp kaldırılamadığı yazılı değil |
| GA-4 | Bekleyen e-posta değişikliği hesap ekranında nasıl görünür; üye onu kendisi iptal edebilir mi | `03 §9.3.4`, §3.4.9 | Değişiklik yeni adres doğrulanana kadar geçerli olmaz ve bağlantının ömrüyle düşer; arada üyenin vazgeçme yolu yazılı değil |
| GA-5 | Ödeme adımındaki giriş hatırlatmasından girişe giden müşteri girişten sonra nereye döner | `03 §2.4.1` | Sepetlerin girişte birleştiği yazılı (`03 §2.3.6`); dönüş yeri ve o ana kadar yazılan e-posta ile adresin korunup korunmadığı yazılı değil |
| GA-6 | Devri `04`'e yazılmış bildirim metinleri `04`'ün kapsamında değil | K-599 ("bildirim metni") — panel tarafında K-601 ("B-10 metni"), K-616 ("bildirim metni") | E-postanın metni `08`'in işidir (karar kaydı §10.2); üç devir `08`'in park bloğuna taşınmalı ya da `04`'te yalnız ekrandaki izi kalmalı. 1b eşledi: K-601'in ekrandaki izi adres düzeltme ekranındaki teyit hatırlatmasıdır (E-37), K-616'nın ekrandaki izi yoktur — F-5 ulaşmazsa işaret de düşmez (`03 §10.1.2.2`) |
| GA-7 | Devri `04`'e yazılmış yasal metin içeriği bir ekran değil | K-493 ("form metni" — Ön Bilgilendirme Formu'nda iade taşıyıcısı bilgisi) | Üretilen metnin içeriği `02 §3.33`'ün ve metin taslağının işidir; `04` yalnız metnin gösterildiği yeri (E-13) taşır. Panel tarafında aynı sınıftan K-603 (çerez politikası taslağında beşinci çerez) var — 1b eşledi: metnin düzenlendiği yer E-47'dir, taslağın içeriği ekran değildir |
| GA-8 | Giriş yapmış yöneticinin vitrindeki görünümü: "Taslak" bandı yazılı; yöneticinin vitrinden panele nasıl döndüğü ve vitrinin hesap ile sepet alanının yönetici oturumunda ne gösterdiği yazılı değil | `03 §8.1.7`, §8.6.1.3 · `02 §3.7.5`, §3.27.25, §10.2.5 | Yönetici hesabının sepeti ve siparişi olmaz, iki hesap türü ayrı kapıdan girer (`02 §10.2.5`); taslağı band ile gören kişi vitrinde yönetici oturumuyla gezmektedir. Panelden vitrine ve önizlemeye geçiş workshop konusudur (UI3-02); vitrinin yönetici oturumundaki hâli o konunun kapsamına yazılmamış |
| GA-9 | "Açık talep" sayacı tektir ve hem iletişim hem ayıp taleplerini sayar; sayacın götürdüğü liste tek mi, iki ayrı liste mi | `03 §8.4.10`, §8.9.1, §8.6.4.1 · `02 §10.6.1`, §10.1.2 | E-38 ve E-39 ayrı adaydır. Kaynak "her sayaç kendi süzülmüş listesine götürür" der; iki talep türünün durumları ve işlemleri ayrıdır (`03 §1.9`). Bir yetenek değil, ekran kurgusu sorusudur — 2. oturum envanterin işi diye düşürebilir (UI4-02, UI9-07) |
| GA-10 | Yönetici hesabının adı nerede girilir ve değiştirilir | `03 §8.8.2`, §8.8.5, §8.9.4 · `02 §10.2.1`, §10.2.2, §9.3 (F-5, F-6) | İşlem izi satırları kaldırılan yöneticiyi "adıyla ve e-posta adresiyle" taşır, F-5 ve F-6 "yapan yöneticiyi" söyler; davetli hesabını açarken yalnız şifre kurar (`03 §8.8.2`; `02 §10.2.1`) ve yöneticinin kendi hesabında yalnız e-posta ve şifre değişir (`03 §9.3.7`). Müşteri hesabında ad kayıtta alınır ve hesapta değiştirilir (`02 §3.13.21`); yönetici hesabında karşılığı yazılı değil |
| GA-11 | Panelin ürün listesinde arama ve süzme var mı | `03 §8.1.1`, §8.1.8, §8.1.15 · `02 §10.1.2`, §11.3 (H-1) | Sipariş listesinin araması ve durum süzgeci sonradan yazıldı (K-714; `03 §8.2.11`); ürün listesi için karşılığı yok. Katalog birkaç yüz ürüne kadardır (H-1) ve yayın durumu değişiklikleri, kalıcı silme ve stok girişi listeden ürüne varmayı gerektirir. Kupon, içerik ve talep listeleri için de aynı soru geçerlidir; üye kaydı görünümü yalnız e-postayla arar (`03 §9.4.5`) |
| GA-12 | Ürün çalışırken bir işlem beklenmeyen bir sebeple tamamlanamazsa ekranın ne söylediği yazılı değil | `03 §10.3.1` · `03 §3.1` | Kesintide ürün çalışmaz ve ürünün içinden bilgilendirme yoktur — kesinti ekranı ürünün işi değildir. Ürünün çalıştığı ama isteğin başarısız olduğu hâl (sistem hatası) için `03 §3`'ün satırları adı konmuş hataları sayar, genel hâli saymaz. Hata durumunun ortak kalıbı plandadır (UI2-06); müşteriye ve yöneticiye ne söylendiği — yeniden deneme, sepetin korunduğu — bir karara bağlı değil |

**Adayların sonucu (2. oturum)**

| Aday | Sonuç | Dayanak |
|---|---|---|
| GA-1 | Doğrulandı → **GAP-1** | `02 §5.9` ve §7.6.1 onayı yalnız yöneticinin işlemleri için sayıyordu; `02 §7.2.2`, §7.2.3, §7.3.5, §3.15 ve `03 §2.7`, §2.8, §9.4 müşterinin onayını yazmıyordu ("emin misiniz", "onay adımı" taraması: sıfır eşleşme) |
| GA-2 | **Düştü** | `02 §3.10.1`: *"Kupon, ödeme adımında girilen ve sepet toplamına inen bir koddur"* — alan ödeme adımındadır (E-13). `02 §3.10.5`'in "o sepetin kupon alanı" sözü ekranı değil, geçersiz deneme sayacının (L-6) sepete bağlı sayıldığını söyler (`03 §2.3.6`: sayaç sepetlerin birleşmesinde büyüğünü taşır). Ayrılan yer konu planıydı: karar kaydının §10.3'ü kupon alanını sepet ekranının konusunda (UI5-05) sayıyordu — hizalama hatası olarak düzeltildi, alan ödeme adımının konusuna (UI5-06) taşındı. Beş satır "eşlendi" |
| GA-3 | Doğrulandı → **GAP-2** | `02 §3.13.7`, §3.13.8, §3.13.14 bağın kurulduğu ve sistemce kalktığı anı yazar; üyenin kaldırıp kaldıramayacağını yazmaz |
| GA-4 | Doğrulandı → **GAP-3** | `02 §3.13.5`, §3.13.14 ve §6.1.1 bekleyen değişikliğin bağlantısının ekrandan yeniden istenebildiğini ve bağlantının ömrüyle düştüğünü yazar; yanlış yazılmış yeni adresin düzeltilmesini yazmaz |
| GA-5 | Doğrulandı → **GAP-4** (ekran kurgusu) | `03 §2.4.1`, §2.3.6 ve `02 §3.13.3` hatırlatmayı ve sepetlerin birleşmesini yazar; girişten sonraki dönüş yeri bir ürün kuralı değil, geçiş tasarımıdır |
| GA-6 | Doğrulandı → **GAP-5** (yanlış adrese devir) | `03 §7` girişi: *"metni, şablonu ve gönderim biçimi `08`'in işidir"*; üç kararın etki sütunu metni `04`'e yazmıştı |
| GA-7 | **Düştü** | İçerik kuralı kaynaktadır: Ön Bilgilendirme Formu'nun taşıyıcı cümlesi `02 §3.24.3` ve §7.4.4'te (K-493), beş çerezin sayımı `02 §12.2.5`'te ve taslağın taşıdıkları `02 §3.33.2`'de (K-603). `04`'e düşen yalnız metnin göründüğü ve düzenlendiği yerdir — E-13 ve E-47 — ve ikisi de eşlenmiştir. Metinlerin kendisinin yazımı ekran işi değildir; `02`'nin kuralı olarak Implementation Planı'nın izlenebilirlik matrisine (`11`) kendiliğinden girer. İki satır "eşlendi" |
| GA-8 | Doğrulandı → **GAP-6** (ekran kurgusu) | `02 §3.7.5`, §3.27.25 ve §10.2.5 bandı ve iki hesap türünün ayrılığını yazar; yöneticinin vitrindeki çerçevesini yazmaz |
| GA-9 | Doğrulandı → **GAP-7** (ekran kurgusu) | `02 §10.6.1` *"her sayaç kendi süzülmüş listesine götürür"* ve `02 §10.1.2` "Talepler"i tek alan sayar; listenin tek mi iki mi olduğu bir yetenek değil, ekran düzenidir |
| GA-10 | Doğrulandı → **GAP-8** | `02 §10.2.2` ve karar kaydının K-314'ü yöneticinin iz satırında "adıyla ve e-posta adresiyle" okunduğunu söyler; adın girildiği ve değiştiği yer hiçbir kaynakta yoktu |
| GA-11 | Doğrulandı → **GAP-9** | `02 §10.1.2` arama ve süzgeci yalnız sipariş listesi (K-714), üye kaydı görünümü ve işlem izi için sayıyordu; ürün listesi için karşılığı yoktu |
| GA-12 | Doğrulandı → **GAP-10** (ekran kurgusu) | `02 §6.1` ve `03 §3.1` ilkeleri (sepet korunur, anlam yalnız renkle taşınmaz) ve adı konmuş hataları yazar; beklenmeyen hatanın ekranını yazmaz. Kesinti satırı (`03 §10.3.1`) "ekran dışı" kalır |

**Aday listesine girmemiş boşluk (2. oturumun taraması).** 1b'nin eşlediği ama kaynağın yerini yazmadığı üç yerleşim tek boşlukta toplandı — **GAP-11** (ekran kurgusu): indirme hakkı ve KDV oranı varsayılanının değiştiği ayar ekranı (`03 §8.7.4.4` — `02 §10.1.2`'nin alan tablosu ikisini adıyla saymaz) ve "IBAN bekleniyor" listesinin panel ana sayfasındaki yeri (`03 §1.7.3.4`, §8.9.1; `02 §10.6.1` — "sayaçlardan ayrıdır" der, yerini söylemez). Karar satırı olmadan devredilen üç iş — yeniden gönderilebilen e-postaların kapsamı ve firma bildirimlerinde "e-posta ulaşmadı" işaretinin biçimi (`03 §7.1.37`, §8.9.2, §10.1.2.2) — yeni bir boşluk değildir: workshop konusudur (UI9-01) ve §1.1.10'da öyle eşlenmiştir.

### 1.2 Geri izlenebilirlik (ekran → kaynak)

**Matrisin 2. oturumu (2026-10-04; K-738).** Tablo §1.1.3–§1.1.10'un "Ekran" sütunundan betikle üretildi: her aday ekranın ve her ortak bileşen adının beslendiği kaynak satırları aile bazında sayılır. **Sonuç: kaynağı olmayan aday yoktur** — 54 adayın 54'ü ve on beş ortak bileşen adının on beşi en az bir kaynak satırından beslenir; gerekçesiz ekleme listesi boştur. Kaynağı zayıf olan ya da ekran olmayan adaylar ve öneriler §1.1.2'nin "2. oturumun önerileri" tablosundadır (UI1-04). **Workshop'un hizalaması (2026-10-04, v0.5):** "e-posta ulaşmadı" işaretinin kararları (K-759…K-761) yedi matris satırının ekran hücresini değiştirdi — işaret iletişim talebinin satırına düşmez (E-39 üç satırdan çıktı), firma bildiriminin uyarısı ve işaretli siparişlere götüren satır panel ana sayfasındadır (E-31 üç satıra girdi); E-31, E-36, E-38 ve E-39'un sayıları aşağıda betikle yenilendi. Durum dağılımı değişmedi: 1.026 eşlendi · 167 ekran dışı. 1a'nın ara denetimi 53 aday üzerindeydi; 1b'nin eklediği E-54 ile aday sayısı 54'tür. **Envanterin hizalaması (yazım turunun 1. oturumu, 2026-10-04, v0.6; K-764):** ekran envanteri (§4) on dört matris satırının ekran hücresini değiştirdi — E-48'in sekiz satırı E-44'e taşındı (`10 §2` KP-60; `03 §1.10.8`, §3.5.4.15, §8.7.5.1, §8.7.5.2, §10.1.1.6, §10.2.1; `02 §10.1.2`'nin satırında E-44 zaten vardı, E-48 çıktı) ve iletişim talebinin "Talepler" listesindeki yüzünü taşıyan altı satır E-38'i de aldı (`10 §2` KP-34; `03 §7.1.39`, §7.3.37, §8.6.4.1; `02 §3.32.4`, §5.13). E-38, E-39, E-44 ve E-48'in satırları aşağıda betikle yenilendi; öteki satırlar ve durum dağılımı değişmedi: 1.193 satır — 1.026 eşlendi · 167 ekran dışı. Ortak bileşen adlarının bileşen kimlikleri (OB-nn) §2'nin tablosundadır.

**Hücrenin okunuşu.** Kalın sayı adayı anan kaynak satırlarının toplamıdır; ardından dört aile gelir: `10 §2` — kapsam satırları, kimlikleriyle · `03` — Kullanıcı Akışları'nın satırları, üst bölüm bazında sayıyla (§2 müşteri akışları, §8 yönetim akışları, §3 hatalar, §1 durum makinesi, §7 bildirim haritası…) · `02` — Ürün Gereksinimleri'nin kural ve alt bölüm satırları, ilk beş kimlikle · devir — devir dizinlerinin ve park satırlarının satırları, ilk dört kimlikle. Yüzlerce kimlik hücreye yazılmaz: bir adayın bütün kaynak satırları, aşağıdaki ikinci betikle adayın kimliği verilerek listelenir — ekran tanımını yazan oturum (`04 §5`, §9) bu listeden okur. Bir satır birden çok adaya eşlenebildiği için sayıların toplamı 1.193'ü aşar.

| Ekran | Beslendiği kaynak(lar) | Durum |
|---|---|---|
| E-01 Ana sayfa | **12** — `10 §2` 1 (KP-31) · `03` 3 (§2 2 · §3 1) · `02` 7 (§3.27.14, §3.27.22, §3.28.1, §3.28.2, §3.28.3, …) · devir 1 (Park K-27) | kaynaklı |
| E-02 Kategori sayfası | **9** — `10 §2` 2 (KP-1, KP-3) · `03` 3 (§2 3) · `02` 3 (§3.28.6, §3.4, §3.5) · devir 1 (03 §2.1.2) | kaynaklı |
| E-03 Arama sonuçları | **6** — `10 §2` 2 (KP-2, KP-3) · `03` 3 (§2 3) · `02` 1 (§3.5) | kaynaklı |
| E-04 Ürün sayfası | **41** — `10 §2` 8 (KP-4, KP-5, KP-6, KP-9, KP-19, KP-36, KP-38, KP-43) · `03` 18 (§1 1 · §2 9 · §3 5 · §4 2 · §8 1) · `02` 12 (§3.9.2, §3.20.1, §3.30.7, §3.2, §3.3, …) · devir 3 (K-511, K-545, K-610) | kaynaklı |
| E-05 Arşivlenmiş ürün sayfası | **5** — `10 §2` 1 (KP-7) · `03` 2 (§2 1 · §8 1) · `02` 2 (§3.7, §5.1) | kaynaklı — az satır, kalır (§1.1.2) |
| E-06 "Sayfa bulunamadı" sayfası | **8** — `10 §2` 1 (KP-7) · `03` 3 (§2 2 · §3 1) · `02` 4 (§3.27.25, §3.30.4, §3.7, §6.8) | kaynaklı |
| E-07 İçerik liste sayfası | **6** — `10 §2` 1 (KP-32) · `03` 2 (§2 1 · §3 1) · `02` 3 (§3.27.4, §3.27.5, §3.27.11) | kaynaklı |
| E-08 İçerik sayfası | **17** — `10 §2` 2 (KP-32, KP-36) · `03` 4 (§2 2 · §3 1 · §8 1) · `02` 11 (§3.27.1, §3.27.3, §3.27.4, §3.27.5, §3.27.9, …) | kaynaklı |
| E-09 Sık sorulan sorular sayfası | **4** — `10 §2` 1 (KP-32) · `03` 2 (§2 1 · §8 1) · `02` 1 (§3.27.6) | kaynaklı — az satır, kalır (§1.1.2) |
| E-10 İletişim sayfası ve formu | **50** — `10 §2` 5 (KP-30, KP-33, KP-34, KP-35, KP-74) · `03` 24 (§2 7 · §3 6 · §4 1 · §5 6 · §6 1 · §8 1 · §9 2) · `02` 16 (§3.1.4, §3.27.4, §3.27.7, §3.27.8, §3.32.1, …) · devir 5 (Park K-14 · K-574, K-547, K-553, K-627, …) | kaynaklı |
| E-11 Yasal metin sayfası | **9** — `10 §2` 3 (KP-30, KP-35, KP-73) · `03` 2 (§7 2) · `02` 2 (§3.33.1, §12.2) · devir 2 (K-547, K-626) | kaynaklı |
| E-12 Sepet | **44** — `10 §2` 5 (KP-6, KP-9, KP-10, KP-13, KP-38) · `03` 31 (§2 15 · §3 10 · §4 2 · §8 1 · §9 2 · §10 1) · `02` 7 (§3.16.4, §3.19.5, §3.20.1, §3.6, §3.16, …) · devir 1 (K-594) | kaynaklı |
| E-13 Ödeme adımı | **73** — `10 §2` 8 (KP-6, KP-8, KP-11, KP-12, KP-13, KP-14, KP-45, KP-74) · `03` 34 (§2 11 · §3 13 · §4 2 · §6 5 · §9 1 · §10 2) · `02` 21 (§3.13.3, §3.19.5, §3.20.1, §3.24.1, §3.24.2, …) · devir 10 (K-493, K-503, K-509, K-544, …) | kaynaklı |
| E-14 Sipariş teyit ve bekleme ekranı | **15** — `10 §2` 2 (KP-15, KP-17) · `03` 10 (§1 1 · §2 4 · §4 1 · §7 2 · §10 2) · `02` 1 (§3.21) · devir 2 (K-663, K-704) | kaynaklı |
| E-15 Sipariş takibi girişi | **11** — `10 §2` 1 (KP-18) · `03` 8 (§2 2 · §3 3 · §6 1 · §9 1 · §10 1) · `02` 1 (§3.22) · devir 1 (K-602) | kaynaklı |
| E-16 Sipariş sayfası | **225** — `10 §2` 11 (KP-15, KP-17, KP-18, KP-19, KP-20, KP-21, KP-22, KP-23, KP-24, KP-45, KP-74) · `03` 168 (§1 33 · §2 44 · §3 32 · §4 15 · §5 10 · §6 4 · §7 22 · §8 4 · §9 1 · §10 3) · `02` 26 (§3.24.6, §3.33.5, §3.33.7, §3.12, §3.20, …) · devir 20 (K-494, K-497, K-498, K-499, …) | kaynaklı |
| E-17 İptal ve gecikme feshi ekranı | **25** — `10 §2` 3 (KP-21, KP-24, KP-74) · `03` 16 (§1 7 · §2 6 · §3 3) · `02` 4 (§3.33.5, §3.26, §5.9, §7.2) · devir 2 (K-499, K-505) | kaynaklı |
| E-18 Cayma beyanı ekranı | **31** — `10 §2` 3 (KP-22, KP-24, KP-74) · `03` 18 (§1 4 · §2 4 · §3 8 · §4 1 · §5 1) · `02` 5 (§3.33.5, §3.26, §5.9, §7.3, §7.4) · devir 5 (K-494, K-503, K-509, K-578, …) | kaynaklı |
| E-19 Ayıp talebi ekranı | **13** — `10 §2` 2 (KP-23, KP-74) · `03` 8 (§1 3 · §2 2 · §3 2 · §5 1) · `02` 3 (§3.33.5, §3.26, §7.5) | kaynaklı |
| E-20 Kayıt ekranı | **33** — `10 §2` 3 (KP-25, KP-26, KP-74) · `03` 21 (§1 1 · §3 8 · §4 1 · §6 2 · §7 2 · §9 5 · §10 2) · `02` 5 (§3.33.5, §3.13, §8.1, §8.4, §9.4) · devir 4 (K-553, K-605, K-659, K-697) | kaynaklı |
| E-21 Doğrulama bağlantısının iniş ekranı | **12** — `10 §2` 1 (KP-25) · `03` 10 (§1 1 · §3 2 · §4 1 · §7 3 · §9 3) · `02` 1 (§3.13) | kaynaklı |
| E-22 Müşteri girişi | **36** — `10 §2` 3 (KP-26, KP-27, KP-74) · `03` 25 (§1 2 · §2 2 · §3 6 · §4 2 · §6 4 · §9 7 · §10 2) · `02` 4 (§3.33.5, §3.13, §5.12, §8.1) · devir 4 (K-553, K-588, K-659, K-697) | kaynaklı |
| E-23 Şifre sıfırlama ekranları | **22** — `10 §2` 1 (KP-27) · `03` 18 (§3 6 · §4 1 · §6 4 · §7 2 · §9 3 · §10 2) · `02` 3 (§3.13, §8.1, §9.4) | kaynaklı |
| E-24 Yeniden doğrulama ekranı | **10** — `03` 8 (§3 1 · §6 2 · §9 4 · §10 1) · `02` 2 (§3.13, §8.1) | kaynaklı |
| E-25 Hesap — profil ve güvenlik | **26** — `10 §2` 2 (KP-27, KP-29) · `03` 18 (§1 1 · §3 4 · §4 3 · §6 2 · §9 7 · §10 1) · `02` 4 (§3.15, §5.9, §5.12, §9.4) · devir 2 (K-605, K-698) | kaynaklı |
| E-26 Adres defteri | **5** — `10 §2` 2 (KP-12, KP-27) · `03` 1 (§9 1) · `02` 1 (§3.14) · devir 1 (K-561) | kaynaklı — az satır, kalır (§1.1.2) |
| E-27 Sipariş geçmişi | **13** — `10 §2` 2 (KP-18, KP-28) · `03` 10 (§2 4 · §3 3 · §9 2 · §10 1) · `02` 1 (§3.22) | kaynaklı |
| E-28 E-posta değişikliğini geri alma ekranı | **12** — `10 §2` 1 (KP-27) · `03` 9 (§1 1 · §3 1 · §4 1 · §6 2 · §7 3 · §9 1) · `02` 1 (§9.4) · devir 1 (K-599) | kaynaklı |
| E-29 Panel girişi ve şifre sıfırlama | **16** — `03` 13 (§1 1 · §6 4 · §7 2 · §9 2 · §10 4) · `02` 2 (§8.1, §10.2) · devir 1 (K-588) | kaynaklı |
| E-30 Yönetici daveti kabul ekranı | **12** — `10 §2` 1 (KP-62) · `03` 9 (§1 2 · §3 1 · §4 1 · §7 2 · §8 2 · §10 1) · `02` 2 (§6.9, §10.2) | kaynaklı |
| E-31 Panel ana sayfası | **75** — `10 §2` 4 (KP-38, KP-50, KP-65, KP-68) · `03` 53 (§1 3 · §3 7 · §4 2 · §5 1 · §6 2 · §7 22 · §8 13 · §10 3) · `02` 7 (§3.33.9, §3.1, §10.6.1, §10.8.1, §10.8.2, …) · devir 11 (K-498, K-576, K-491, K-522, …) | kaynaklı |
| E-32 Ürün listesi | **10** — `10 §2` 2 (KP-39, KP-40) · `03` 3 (§8 3) · `02` 5 (§3.7, §5.1, §10.1.2, §6.6, §10.7) | kaynaklı |
| E-33 Ürün formu | **66** — `10 §2` 8 (KP-39, KP-40, KP-41, KP-42, KP-43, KP-44, KP-45, KP-76) · `03` 33 (§1 6 · §3 13 · §4 2 · §6 1 · §8 11) · `02` 16 (§3.2, §3.3, §3.6, §3.7, §3.8, …) · devir 9 (K-509, K-511, K-538, K-564, …) | kaynaklı |
| E-34 Kategori ağacı | **8** — `10 §2` 1 (KP-41) · `03` 3 (§3 2 · §8 1) · `02` 4 (§3.28.6, §3.4, §10.1.2, §6.6) | kaynaklı |
| E-35 Kuponlar | **16** — `03` 10 (§1 5 · §3 2 · §4 1 · §8 2) · `02` 4 (§3.10, §5.11, §10.1.2, §6.6) · devir 2 (K-565, K-654) | kaynaklı |
| E-36 Sipariş listesi | **68** — `10 §2` 2 (KP-46, KP-50) · `03` 53 (§1 6 · §2 3 · §3 5 · §4 2 · §6 3 · §7 21 · §8 8 · §9 1 · §10 4) · `02` 3 (§10.1.2, §10.6.1, §6.7) · devir 10 (K-522, K-585, K-611, K-612, …) | kaynaklı |
| E-37 Sipariş ayrıntısı | **341** — `10 §2` 10 (KP-8, KP-24, KP-28, KP-44, KP-46, KP-47, KP-48, KP-51, KP-68, KP-76) · `03` 261 (§1 71 · §2 30 · §3 49 · §4 14 · §5 19 · §6 14 · §7 10 · §8 46 · §9 1 · §10 7) · `02` 23 (§3.12, §3.20, §3.21, §5.3, §5.4, …) · devir 47 (K-494, K-497, K-499, K-575, …) | kaynaklı |
| E-38 Talepler (aday adı: Ayıp talepleri) | **28** — `10 §2` 2 (KP-34, KP-49) · `03` 19 (§1 3 · §2 2 · §3 1 · §4 1 · §7 5 · §8 6 · §10 1) · `02` 6 (§3.32.4, §5.10, §5.13, §7.5, §10.1.2, …) · devir 1 (K-540) | kaynaklı — envanterde tek "Talepler" listesi; iletişim talebinin listedeki yüzünü taşıyan altı satır eklendi (§4.3) |
| E-39 İletişim talebi ayrıntısı (aday adı: İletişim talepleri) | **19** — `10 §2` 2 (KP-34, KP-49) · `03` 12 (§2 1 · §4 1 · §5 1 · §7 2 · §8 7) · `02` 5 (§3.32.4, §3.32.5, §5.13, §10.1.2, §10.6.1) | kaynaklı — envanterde tek talebin ayrıntısı; liste E-38'dedir (§4.3) |
| E-40 Üye kaydı görünümü | **16** — `10 §2` 2 (KP-29, KP-77) · `03` 8 (§1 1 · §3 1 · §8 3 · §9 3) · `02` 3 (§3.15, §5.9, §10.1.2) · devir 3 (K-698, K-512, K-715) | kaynaklı |
| E-41 Kurumsal içerik | **53** — `10 §2` 3 (KP-54, KP-57, KP-76) · `03` 23 (§1 1 · §3 5 · §4 2 · §6 1 · §7 2 · §8 9 · §10 3) · `02` 24 (§3.27.1, §3.27.2, §3.27.3, §3.27.7, §3.27.9, …) · devir 3 (K-538, K-564, K-584) | kaynaklı |
| E-42 Ana sayfa, menü ve sosyal bağlantılar | **12** — `10 §2` 1 (KP-55) · `03` 4 (§8 4) · `02` 6 (§3.27.12, §3.28.1, §3.28.4, §3.28.5, §3.28.6, …) · devir 1 (Park K-27) | kaynaklı |
| E-43 Marka | **13** — `10 §2` 1 (KP-56) · `03` 5 (§3 4 · §8 1) · `02` 6 (§3.29.1, §3.29.3, §3.29.4, §3.29.6, §10.1.2, …) · devir 1 (K-541) | kaynaklı |
| E-44 Firma kimliği ve satış (aday adı: Firma kimliği) | **25** — `10 §2` 2 (KP-58, KP-60) · `03` 13 (§1 1 · §3 4 · §8 5 · §9 1 · §10 2) · `02` 5 (§3.1.4, §3.1, §3.31.1, §10.1.2, §6.9) · devir 5 (Park K-14 · K-574, K-547, K-574, K-627, …) | kaynaklı — E-48'in sekiz satırını devraldı (§4.3) |
| E-45 Ödeme yöntemleri | **23** — `10 §2` 1 (KP-59) · `03` 15 (§3 6 · §6 3 · §8 4 · §10 2) · `02` 4 (§3.33.8, §3.21, §10.1.2, §6.9) · devir 3 (K-663, K-616, K-664) | kaynaklı |
| E-46 Kargo, teslimat, süreler, eşikler ve iade adresi | **21** — `10 §2` 2 (KP-59, KP-64) · `03` 10 (§3 4 · §8 6) · `02` 8 (§3.33.8, §3.18, §3.19, §3.20, §10.1.2, …) · devir 1 (K-665) | kaynaklı |
| E-47 Yasal metinler | **12** — `10 §2` 1 (KP-61) · `03` 3 (§3 1 · §8 2) · `02` 7 (§3.33.1, §3.33.2, §3.33.3, §3.33.9, §12.2, …) · devir 1 (K-603) | kaynaklı |
| E-48 Satışın geçici kapatılması | **0** — sekiz satırı E-44'e taşındı (yazım turunun 1. oturumu, v0.6) | düştü → E-44 (§4.3; K-738, K-752, K-764) |
| E-49 Yönetici hesapları | **28** — `10 §2` 1 (KP-62) · `03` 20 (§1 3 · §3 2 · §4 2 · §6 2 · §7 2 · §8 5 · §10 4) · `02` 3 (§10.1.2, §6.9, §10.2) · devir 4 (K-514, K-540, K-660, K-662) | kaynaklı |
| E-50 Yöneticinin kendi hesabı | **4** — `03` 3 (§1 1 · §6 1 · §9 1) · `02` 1 (§10.2) | kaynaklı — az satır, kalır (§1.1.2) |
| E-51 Satış özeti | **13** — `10 §2` 1 (KP-53) · `03` 2 (§8 2) · `02` 4 (§10.1.2, §10.6.2, §10.6.3, §10.6.3 (sıfır payda)) · devir 6 (K-484, K-485, K-495, K-534, …) | kaynaklı |
| E-52 İşlem izi | **13** — `10 §2` 1 (KP-63) · `03` 9 (§4 1 · §5 1 · §6 3 · §8 3 · §10 1) · `02` 3 (§10.1.2, §8.5, §10.3) | kaynaklı |
| E-53 Dışa aktarma | **9** — `10 §2` 1 (KP-52) · `03` 4 (§6 1 · §8 3) · `02` 3 (§3.25, §10.1.2, §10.7) · devir 1 (K-514) | kaynaklı |
| E-54 Yönetici hesabının doğrulama ekranları | **5** — `03` 4 (§7 3 · §9 1) · `02` 1 (§10.2) | kaynaklı — kalır, müşteri tarafıyla birleşmez (§1.1.2) |

**Ortak bileşen adları (15).** Ekran değildir; `04 §2`'de birer kalıp olarak tanımlanır (UI2). Adlar adaydır.

| Ortak bileşen | Beslendiği kaynak(lar) | Durum |
|---|---|---|
| ortak bileşen: IBAN | **27** — `03` 23 (§1 4 · §2 2 · §3 3 · §7 12 · §8 2) · `02` 1 (§7.4) · devir 3 (K-498, K-569, K-690) | kaynaklı |
| ortak bileşen: adres | **10** — `10 §2` 1 (KP-12) · `03` 7 (§1 1 · §2 2 · §3 2 · §8 1 · §9 1) · `02` 1 (§3.14) · devir 1 (K-561) | kaynaklı |
| ortak bileşen: boş | **1** — `02` 1 (§10.8.1) | kaynaklı — tek satır, kalır (§1.1.2) |
| ortak bileşen: eşzamanlı | **8** — `03` 5 (§3 3 · §8 2) · `02` 2 (§3.31.1, §3.31.2) · devir 1 (K-587) | kaynaklı |
| ortak bileşen: kart | **9** — `03` 4 (§2 4) · `02` 3 (§3.9.2, §3.27.10, §3.9) · devir 2 (K-545, 03 §2.1.2) | kaynaklı |
| ortak bileşen: mesaj | **80** — `10 §2` 2 (KP-72, KP-76) · `03` 63 (§1 3 · §2 3 · §3 32 · §4 1 · §6 13 · §8 9 · §10 2) · `02` 3 (§3.16.4, §6 (giriş), §6.6) · devir 12 (K-602, K-659, 03 §3.1.6, K-538, …) | kaynaklı |
| ortak bileşen: onay | **61** — `10 §2` 1 (KP-47) · `03` 47 (§1 18 · §2 1 · §3 5 · §5 2 · §6 3 · §8 16 · §9 2) · `02` 3 (§3.27.27, §5.9, §7.6) · devir 10 (K-537, K-606, K-609, K-655, …) | kaynaklı |
| ortak bileşen: rozet | **38** — `03` 24 (§1 12 · §2 1 · §3 1 · §4 1 · §7 2 · §8 4 · §10 3) · `02` 8 (§5.1, §5.2, §5.3, §5.4, §5.5, …) · devir 6 (K-585, K-611, K-612, K-675, …) | kaynaklı |
| ortak bileşen: satış-kapalı | **12** — `10 §2` 1 (KP-38) · `03` 9 (§1 1 · §2 1 · §3 4 · §8 3) · `02` 1 (§3.1) · devir 1 (K-576) | kaynaklı |
| ortak bileşen: sebep | **13** — `03` 12 (§1 6 · §3 2 · §6 1 · §8 3) · devir 1 (K-570) | kaynaklı |
| ortak bileşen: süre | **12** — `03` 9 (§3 1 · §4 4 · §7 1 · §8 3) · `02` 2 (§4.1, §10.6.1) · devir 1 (K-491) | kaynaklı |
| ortak bileşen: taban | **17** — `10 §2` 2 (KP-69, KP-71) · `03` 2 (§3 2) · `02` 11 (§3 (giriş), §11 (envantere girmeyenler), §3.29.1, §3.29.4, §3.29.5, …) · devir 2 (K-625, 03 §0.1.4) | kaynaklı |
| ortak bileşen: tarih | **13** — `03` 10 (§1 5 · §3 1 · §8 4) · devir 3 (K-491, K-554, K-712) | kaynaklı |
| ortak bileşen: taslak | **8** — `10 §2` 2 (KP-40, KP-54) · `03` 4 (§2 1 · §8 3) · `02` 2 (§3.27.25, §3.7) | kaynaklı |
| ortak bileşen: çerçeve | **42** — `10 §2` 4 (KP-1, KP-2, KP-35, KP-36) · `03` 20 (§1 1 · §2 6 · §3 3 · §4 1 · §7 3 · §8 3 · §9 2 · §10 1) · `02` 13 (§3.1.4, §3.27.12, §3.27.21, §3.27.22, §3.28.4, …) · devir 5 (Park K-14 · K-574, K-541, K-574, K-626, …) | kaynaklı |

**Betikler** (Git Bash; depo kökünden). Birincisi yukarıdaki iki tabloyu üretir; ikincisi tek bir adayın bütün kaynak satırlarını listeler.

```sh
# geri izlenebilirlik — aday başına: toplam, aile bazında sayı ve temsilî kimlikler
awk -F'|' '
/^#### 1\.1\./{split($0,h," "); s=h[2]} /^#### 1\.1\.11/{s=""}
s!="" && /^\| (`0[23] §|KP-|K-[0-9]|Park )/{
  id=$2; gsub(/^ +| +$|`/,"",id); n=split($4,a," · ")
  for(i=1;i<=n;i++){ v=a[i]; gsub(/^ +| +$/,"",v); sub(/ \(GAP-[0-9]+\)/,"",v)
    if(v ~ /^E-[0-9]+$/ || v ~ /^ortak bileşen: [^ ]+$/){ tot[v]++
      if(s=="1.1.3"){kp[v]=kp[v] (kp[v]?", ":"") id; nkp[v]++}
      else if(s=="1.1.4"||s=="1.1.8"){split(id,p,"[ §.]+"); c3[v,p[2]+0]++; n3[v]++}
      else if(s=="1.1.5"||s=="1.1.6"||s=="1.1.9"){sub(/^02 /,"",id); n2[v]++; if(n2[v]<=5) l2[v]=l2[v] (l2[v]?", ":"") id}
      else {nd[v]++; if(nd[v]<=4) ld[v]=ld[v] (ld[v]?", ":"") id} } } }
END{ for(v in tot){ o=""
  if(nkp[v]) o=o "10 §2 " nkp[v] " (" kp[v] ")"
  if(n3[v]){t=""; for(j=1;j<=10;j++) if((v,j) in c3) t=t (t?" · ":"") "§" j " " c3[v,j]; o=o (o?" · ":"") "03 " n3[v] " (" t ")"}
  if(n2[v]) o=o (o?" · ":"") "02 " n2[v] " (" l2[v] (n2[v]>5?", …":"") ")"
  if(nd[v]) o=o (o?" · ":"") "devir " nd[v] " (" ld[v] (nd[v]>4?", …":"") ")"
  print v "\t" tot[v] "\t" o } }' Docs/04_UI_SPECS.md | sort -t"$(printf '\t')" -k1,1V
# tek bir adayın bütün kaynak satırları (örnek: E-48)
awk -F'|' -v e='E-48' '/^#### 1\.1\./{s=$0} /^#### 1\.1\.11/{s=""}
  s!="" && /^\| (`0[23] §|KP-|K-[0-9]|Park )/ && (" " $4 " ") ~ ("[ ·]" e "[ ·(]"){print $2 "|" $3}' Docs/04_UI_SPECS.md
# kaynağı olmayan aday: §1.1.2'nin ve §4'ün kimlikleri eksi "Ekran" sütununda geçenler
# (v0.6'dan itibaren yalnız E-48 dönmeli — envanterde düştü, satırları E-44'e taşındı: §4.3)
comm -23 <(grep -oE '^\| E-[0-9]+ \| ' Docs/04_UI_SPECS.md | grep -oE 'E-[0-9]+' | sort -u) \
         <(awk -F'|' '/^#### 1\.1\.([3-9]|10)/{s=1} /^#### 1\.1\.11/{s=0} s && /^\| /{print $4}' Docs/04_UI_SPECS.md | grep -oE 'E-[0-9]+' | sort -u)
```

**Örneklem doğrulaması — 1a'nın satırları (2026-10-04).** 1a oturumu `03`'ün 378 satırını hücreleri iki–üç yüz karakterle keserek okumuştu (karar kaydı §10.1). 2. oturum bir örneklemi **satırın tamamını** okuyarak yeniden eşledi.

- **İlk örneklem — 82 satır:** `03 §2.3`–§2.9'dan 36, §9'dan 25, §3.1–§3.4'ten 14, §4'ten 4, §5'ten 3. **Ayrışan 9 satır (%11,0):** 2.7.1, 2.7.2, 2.7.3, 2.7.7, 2.8.1.2, 2.9.2, 2.9.4, 4.1.7, 9.5.4. Dokuzunun da ayrışması aynı türdendir: satırın eşlendiği ekran doğruydu, hücrenin kesilen ikinci yarısında adı geçen **ikinci bir ekran eksik kalmıştı** — çoğu panelin siparişte gösterdiği uyarı ya da işaret (E-37), biri panele düşen talep (E-38), biri altbilgi. Yanlış ekrana eşlenmiş satır çıkmadı.
- **Oran %10'un üstünde olduğu için örneklem genişletildi:** ayrışmanın türü belli olduğundan 378 satırın **tamamı** betikle tarandı — kaynak satırın tam metninde "panel", "sipariş sayfası", "müşterinin listesi", "hesap ekranı", "iletişim formu" ve "sepet" geçip eşlemede karşılığı olmayan satırlar. Tarama 43 satır işaretledi; ilk örneklemde olmayan 29'u tam metinle okundu ve **11'i daha ayrıştı:** 2.2.9, 2.5.1.3, 2.5.1.4, 3.2.1.1, 3.2.1.15, 3.2.1.19, 3.2.2.1, 3.2.2.4, 3.3.25, 4.2.12, 6.2.4.4. Kalan işaretler ekran doğurmayan anmalardı ("sepet olduğu gibi durur", "panelde düğme yoktur").
- **Düzeltme:** 20 satırın "Ekran" hücresine eksik ekran eklendi; ikisinin durumu "ekran dışı"ndan "eşlendi"ye döndü (2.9.4, 9.5.4). Hiçbir satır yeni bir GAP doğurmadı ve hiçbir GAP kararını değiştirmedi; E-36, E-37, E-27 ve E-16'nın kaynak satırı sayısı arttı.
- **Kalan belirsizlik:** tam metinle okunan satır 111'dir; 267 satır yalnız anahtar sözcük taramasından geçti. İlk örneklemdeki dokuz ayrışmanın ikisi (4.1.7, 9.5.4) taramanın sözcüklerini taşımıyordu — aynı oran (82 satırda 2) okunmayan 267 satıra uygulanınca tahmin altı–yedi satırdır; bu satırlar doğrulanmamıştır. Beklenen tür "eksik ikinci ekran"dır ve ekran tanımını yazan oturum kaynak satırlarını tam metinle okurken kapanır: **kapı `04 §5` ve §9'un yazımıdır** — ekranı yazan oturum, o ekranın `03` satırlarını yukarıdaki ikinci betikle listeler, kaynakta tam okur ve eksik eşlemeyi aynı PR'da düzeltir. 1b'nin 415 satırı satırın tamamıyla okunmuştu ve bu doğrulamanın dışındadır.
- **Yazım turunun 2a oturumu (2026-10-04, v0.7) — E-01…E-15'in kaynak satırları.** On beş ekranın kaynak satırları yukarıdaki ikinci betikle listelendi ve tam metinle okundu: Kullanıcı Akışları'nın 141 satırı — 119'u 1a'nın satırları, 22'si 1b'nin —, ayrıca 1a'nın 378 satırının tamamı bu on beş ekranın adlarıyla ve yerleriyle ("ana sayfa", "ürün sayfa", "sepet", "ödeme adım", "iletişim form", "İşlem rehberi", "sipariş takib" …) betikle tarandı ve işaretlenen 35 eşleşmenin 34 satırı tam okundu. **Ayrışan 13 satır:** on ikisinde "eksik ikinci ekran" — 2.1.2 (ortak bileşen: kart), 2.1.11 (E-04 — yöneticiye "Taslak" bandıyla açılan ürün sayfası), 2.4.8 (E-12 — siparişe girecek kalem kalmayınca sepete dönüş), 2.4.9 (E-27 — hesaba düşen sipariş), 2.5.3.1 ve 4.2.2 (E-12 — ödeme onayında sepetten çıkan kalemler), 2.5.3.2, 2.9.1 ve 4.1.21 (E-10 — hakkın iletişim formundan sürmesi), 4.1.29 (E-31, E-49 — firma bildiriminin ana sayfa uyarısı ve davet satırının işareti), 9.2.3 (E-12 — o tarayıcıda boş görünen sepet), 9.3.1 (E-10, E-40 — adın ön dolduruluşu ve üye kaydı görünümü); birinde **yanlış eşleme** — 2.5.1.2'den E-14 çıktı: kart dönüşü sipariş sayfasına iner (K-704; 3.5.8). Satırlar düzeltildi; E-04, E-10, E-12, E-14, E-27, E-31, E-40, E-49 ve "kart"ın sayıları yukarıdaki tabloda betikle yenilendi. Durum dağılımı değişmedi (1.193 satır — 1.026 eşlendi · 167 ekran dışı); hiçbir satır yeni bir GAP doğurmadı. **Kalan:** 1a'nın tam metinle hiç okunmamış satırlarından bu oturumun okuduğu pay yukarıdaki 119 satırın içindedir; hangi 111 satırın 2. oturumda okunduğu satır satır kayıtlı olmadığı için kesişim sayılamaz. Kapı değişmedi: 2b oturumu E-16…E-28'in satırlarını aynı yolla okur ve madde orada kapanır (karar kaydı §10.1).
- **Yazım turunun 2b oturumu (2026-10-04, v0.8) — E-16…E-28'in kaynak satırları ve 1a'nın kalanı.** On üç ekranın kaynak satırları yukarıdaki ikinci betikle listelendi ve tam metinle okundu: Kullanıcı Akışları'nın 246 satırı — 181'i 1a'nın, 65'i 1b'nin —, on üç ekranın beslendiği 30 devir satırı ve `02` ile `10 §2`'nin satırları. Ardından 1a'nın müşteri ekranlarına (E-01…E-28) eşlenmemiş **121 satırı** — yalnız panel ekranlarına eşlenmiş 73, yalnız ekran dışı değer ya da ortak bileşen taşıyan 48 — da tam metinle okundu. **Ayrışan 21 satır (1a):** on dokuzunda "eksik ikinci ekran" — 2.5.3.2 ve 4.1.22 (E-37 — indirme hakkını yönetici yeniler) · 2.9.2 ve 3.3.15 (E-37 — ayıp talebinin ayrıntısı ve işlemleri siparişin bölümündedir; K-751, K-764) · 3.3.4 (E-37 — iade reddi teslim alma adımındadır) · 3.1.1 (E-49 — davette yol yeni davettir) · 3.4.2 (E-20 — yeniden kayıt) · 4.1.1 (E-20, E-25 — yeniden kayıt ve değişikliğin yeniden başlatılması) · 5.2.4.2 (E-10 — formdan gelen cayma bildirimi) · 6.1.3.2 (E-22, E-29 — tanınan tarayıcıdan giriş) · 6.2.3.2 (E-16 — havalede IBAN yalnız sipariş sayfasından girilir) · 6.2.5.2 ve 9.3.6 (E-23 — şifre eski adrese giden bağlantıyla kurulur) · 6.2.5.3 (E-28 — süresi dolmuş geri alma bağlantısı) · 9.2.1 (E-12 — girişte sepet birleşmesi) · 9.2.5 (E-22 — yeni şifreyle giriş) · 9.3.2 (E-13 — ödeme adımında deftere kaydetme) · 9.3.5 (E-25, E-27 — bağlantı açıkken engel ve yeni adrese bağlanan siparişler) · 9.4.2 (E-25 — silmenin sonuç hâli; K-781); ikisinde **yanlış eşleme** — devir satırları K-586 ve K-589 E-16'ya eşlenmişti, iki karar da kaydı panelin sipariş ayrıntısına koyar (E-37); K-586'da E-16, e-posta geçmişinin müşteriye görünmediğini taşıdığı için kalır (5.16.10). İki satırın durumu "ekran dışı"ndan "eşlendi"ye döndü (6.1.3.2, 9.4.2). **1b'nin dört satırı** da aynı türden eksik taşıyordu ve düzeldi: 1.10.5 (E-22, E-28) · 3.5.4.16 (E-18, E-19 — yeni beyanlar güncel iade adresini alır) · 10.1.2.4 (E-27) · 10.1.2.5 (E-25). **Ölçüt:** "işlem izine yazılır" cümlesi E-52'ye eşleme doğurmadı — iz bütün yönetici işlemlerini toplar, satırın kendine özgü ekran izi değildir. Hiçbir satır yeni bir GAP doğurmadı. E-10, E-12, E-13, E-16, E-18…E-20, E-22, E-23, E-25, E-27…E-29, E-37 ve E-49'un sayıları yukarıdaki tabloda betikle yenilendi; durum dağılımı 1.193 satır — 1.028 eşlendi · 165 ekran dışı (§1.1.1). **Örneklem doğrulaması kapandı:** 1a'nın 378 satırının tamamı yazım turunda tam metinle okundu — E-01…E-15'e eşlenmiş 102 satırı 2a, E-16…E-28'e eşlenmiş 181 satırı ve müşteri ekranına eşlenmemiş 121 satırı 2b okudu (iki ekran kümesinin kesişimi 26 satır); okunmamış 1a satırı kalmadı. Yazım turu boyunca 1a'da bulunan ayrışma: 2. oturum 20, 2a 13, 2b 21 (karar kaydı §10.1).
- **Yazım turunun 3. oturumu (2026-10-04, v0.10) — E-29…E-37'nin kaynak satırları.** Dokuz ekranın kaynak satırları yukarıdaki ikinci betikle listelendi: Kullanıcı Akışları'nın 364 satırı — 130'u 1a'nın, 234'ü 1b'nin — ve `10 §2`'nin 20 satırı tam metinle okundu; Ürün Gereksinimleri'nin 47 ve devir dizinlerinin 65 satırı özet hücresiyle listelendi ve dayandıkları bölümler ve kararlar okundu (okuma derinliği karar kaydının §10.1'indedir). Ardından Kullanıcı Akışları'nın 793 satırının tamamı bu dokuz ekranın adları ve izleriyle ("panel giriş", "davet", "sayaç", "kurulum kontrol listesi", "ürün listesi", "stok alanı", "kategori", "kupon", "sipariş listesi", "panel satırı", "teslim alma adımı" …) betikle tarandı; işaretlenen 92 satırın kümede olmayan 51'i de tam okundu. **Ayrışan 11 satır:** yedisinde "eksik ikinci ekran" — 2.6.5, 3.1.1 ve 4.1.29 (E-36 — "e-posta ulaşmadı" işareti sipariş listesinin satırında da durur; 2.5.3.1) · 9.4.5 (E-36, E-37 — üye kaydı görünümünün siparişleri listeden okunur ve ayrıntıya açılır; 3.4.14) · 8.1.3 (E-37 — ayırmayı tutan sipariş firma iptaliyle kapatılır; 3.5.1.14'ün kalıbı) · 8.6.4.2 (E-37 — talebin gerektirdiği sipariş işlemi; 5.1.3'ün kalıbı) · 8.7.3.2 (E-37 — eski IBAN'lı siparişlerin firma iptali; 3.5.4.14'ün kalıbı); dördünde **yanlış eşleme** — 3.5.1.11, 3.5.1.16, 8.1.9 ve devir satırı K-655'ten E-32 çıktı: ürün listesinin satırında işlem yoktur, yayın durumu geçişleri ve kalıcı silme ürün formundadır (K-802). Ayrışanların dördü 1a'nın, yedisi 1b'nindir. **Ölçüt:** "sayaçta görünür", "sayaçtan düşer" cümlesi E-31'e eşleme doğurmaz — sayaçlar mevcut durumlardan hesaplanır ve bütün durumları toplar (`02 §10.6.1`); satırın kendine özgü ekran izi değildir (2b'nin işlem izi ölçütünün kalıbı). Yönetici işlemiyle tetiklenen B satırları K-731'in ölçütüyle "ekran dışı — e-posta" kaldı. Hiçbir satır yeni bir GAP doğurmadı. E-32, E-36 ve E-37'nin sayıları yukarıdaki tabloda betikle yenilendi; durum dağılımı değişmedi (1.193 satır — 1.028 eşlendi · 165 ekran dışı).
- **Yazım turunun 4. oturumu (2026-10-04, v0.11) — E-38…E-54'ün kaynak satırları.** On altı ekranın kaynak satırları yukarıdaki ikinci betikle listelendi — 279 eşleme, 225 tekil satır: Kullanıcı Akışları'nın 119 satırı (23'ü 1a'nın, 96'sı 1b'nin), `10 §2`'nin 18, Ürün Gereksinimleri'nin 60 ve devir dizinlerinin 28 satırı. Kullanıcı Akışları'nın ve `10 §2`'nin satırları tam metinle okundu; Ürün Gereksinimleri'nin satırlarının dayandığı bölümler ve devir kararları karar kaydının §10.1'indeki derinlikte okundu. Ardından Kullanıcı Akışları'nın 793 satırının tamamı bu ekranların adları ve izleriyle ("talep", "üye kaydı", "kurumsal içerik", "duyuru", "menü adı", "marka", "satış durumu", "firma kimliği", "ETBİS", "havale IBAN'ı", "iade adresi", "teslimat il", "aydınlatma metni", "yönetici listesi", "davet", "satış özeti", "işlem izi", "dışa aktar", "geri alma bağlantısı" …) betikle tarandı; işaretlenen 59 satır tam okundu. **Ayrışan 18 satır:** on beşinde "eksik ikinci ekran" — `03 §4.1.37` (E-38 — imha edilen talep listeden düşer) · `03 §8.2.11` (E-39 — talepteki numarayla sipariş araması; 9.11.9) · `03 §8.6.1.3` (E-41 — önizleme kaydın formundan başlar) · `03 §8.7.2.3` (E-45 — ayarın yanındaki hatırlatma) · `03 §9.5.6` (E-44 — firma bildirimlerinin adresi kimlik formunda yazar; durum "eşlendi"ye döndü) · `03 §3.5.4.15` ve devir satırı K-664 (E-37 — bekleyen havale siparişlerini kapatmanın yolu firma iptalidir; 3.5.4.14'ün kalıbı) · `02 §6.9` (E-37 — aynı iki satırın alt bölümü) · `03 §8.7.1.2`, §3.5.4.4, §3.5.4.10 (E-44 — "Satış durumu" bölümü karşılanmayan koşulu adıyla gösterir; K-752) · `03 §8.9.7` (E-51, E-52, E-53 — üç ekranın "yoktur" satırı; durum "eşlendi"ye döndü) · `02 §3.1.4` (E-44 — ETBİS alanı ve hatırlatması) · `02 §3.28.5` (E-42 — menüde gösterilen genel sayfalar) · `02 §3.28.6` (E-34, E-42 — kategorinin ve menü öğesinin görünmediğini söyleyen satır metni); üçünde **yanlış eşleme** — `03 §8.9.6`'dan E-39 çıktı, E-38 girdi: dışa aktarmanın "yoktur" satırı liste ekranındadır · `02 §3.33.8`'den E-47 çıktı, E-45 ve E-46 girdi · `03 §3.5.4.13`'ten E-44 çıktı, E-45 girdi: serbest metin hatırlatması ilgili ayarın yanındadır (K-816). Ayrışanların altısı 1a'nın, on ikisi 1b'nindir. **Ölçüt:** "talep doğar" ve "İletişim talebi: Açık" durumu E-38 eşlemesi doğurmaz — liste bütün talepleri toplar (3. oturumun "sayaçta görünür" ölçütünün kalıbı); bir ayarın üretilen metinlerin sürümünü artırması E-47 eşlemesi doğurmaz. Hiçbir satır yeni bir GAP doğurmadı. E-34, E-37, E-38, E-41, E-42, E-44…E-47 ve E-51…E-53'ün sayıları yukarıdaki tabloda betikle yenilendi; durum dağılımı 1.193 satır — 1.030 eşlendi · 163 ekran dışı (§1.1.1).
- **Kalite döngüsü — audit ve deep review (2026-10-04, v0.13).** İki matris satırının — `03 §2.8.1.8`, §5.2.2.1 — ekran hücresinden E-16 çıktı: "iade malı bekleniyor" panel işaretidir ve sipariş sayfasında bir yüzü yoktur; geri ödemenin malın ulaşmasıyla başladığı beyan anında söylenir (5.18.6). E-16'nın satırı yukarıdaki birinci betikle yenilendi (227 → 225); öteki satırlar ve durum dağılımı değişmedi: 1.193 satır — 1.030 eşlendi · 163 ekran dışı.
- **Teknik Mimari'nin kalite döngüsünün geri beslemesi (2026-10-16, v0.23; K-940).** Yeni matris satırı `03 §1.7.3.7` ("geri ödeme sonucu bekleniyor" işareti) 1.7.3.3'ün eşlemesini alır — E-36 · E-37 · ortak bileşen: rozet; üçünün sayısı yukarıdaki birinci betikle yenilendi (67 → 68, 340 → 341, 37 → 38). Dokuz satırın özeti K-940 ile, `03 §1.6.2.2`'ninki K-566'nın okunuşuyla hizalandı; KP-75'in ve `02 §3.34.8`'in özeti K-939'un koşulunu aldı; ekran hücreleri değişmedi. Durum dağılımı: 1.194 satır — 1.031 eşlendi · 163 ekran dışı.

### 1.3 Boşluklar (GAP) ve kararlar

**Matrisin 2. oturumu (2026-10-04).** On bir boşluk: onu §1.1.11'in adaylarından doğrulandı, biri 2. oturumun taramasından geldi. Çalışma modu ⚠ öneriyle kayıttır (karar kaydı K-723): belirgin önerisi olan boşluk öneriyle karara bağlandı ve karar kaydının §2'sine K satırı, §3'üne GAP satırı olarak yazıldı; ⚠ işaretliler proje sahibine tek listede gösterilir (karar kaydı §10.1). Üç sınıf vardır: **(a) üst doküman boşluğu** — Ürün Gereksinimleri'nin ve Kullanıcı Akışları'nın cevaplamadığı ürün kuralı; karar aynı PR'da üst dokümana geri beslendi (K-652, K-726) · **(b) ekran kurgusu** — bu dokümanın kendi kararı; karara bağlanmadı, bir workshop ya da yazım konusuna bağlandı · **(c) yanlış adrese devir** — iş başka dokümanındır; hedef dokümanın park bloğuna satır yazıldı (K-36). "Proje sahibi kararı" sütunu kararın nasıl alındığını da söyler.

**Workshop (2026-10-04; karar kaydı K-740…K-761).** (b) sınıfındaki beş boşluk — GAP-4, GAP-6, GAP-7, GAP-10, GAP-11 — bağlandıkları workshop konularında karara bağlandı; satırları aşağıda güncellendi. Beşi de ekran kurgusudur ve üst dokümana kural döndürmez. Tabloda açık boşluk kalmadı: altısı matrisin 2. oturumunda (K-732…K-737), beşi workshop'ta (K-745, K-748, K-751, K-758; GAP-11 iki kararla — K-750, K-752) kapandı. Workshop'un yedi konusunun kararları — tasarım tabanı, mesaj ve onay kalıbı, vitrin çerçevesi, panelin gezinme iskeleti, iki ana sayfa düzeni, ödeme adımının yapısı, yeniden gönderilebilen e-postalar — karar kaydının §2'sinde yaşar; bu dokümanın §2–§9'u yazım turunda onlardan yazılır (K-30).

| # | Boşluk | Proje sahibi kararı | Nereye yansıdı |
|---|---|---|---|
| GAP-1 | **(a)** Müşterinin geri alınamaz dört işleminde — siparişin ya da kalemin iptali, gecikme nedeniyle fesih, cayma beyanı, hesabın silinmesi — onay adımı olup olmadığı yazılı değildi; onay penceresi yalnız yöneticinin işlemleri için sayılıyordu (GA-1) | **K-732 (öneriyle kaydedildi — ⚠).** Dört işlem tek dokunuşla tamamlanmaz: son adımda sonucu tek cümleyle gösterir ve müşteri onaylayarak tamamlar. Onay işlemin kendi ekranının son adımıdır — ek bekleme, vazgeçirme metni ya da ikinci kanal istemez; hakkın kullanımını zorlaştırmaz | `02 §5.9`, §7.6.1 (v0.56) · `03 §1.6.1` (v0.14) · bu doküman §2 (onay kalıbının müşteri varyantı — UI2-02, UI2-04), §5 (E-17, E-18, E-25) |
| GAP-2 | **(a)** Üyenin hesabına bağlanmış Google girişini kaldırıp kaldıramayacağı yazılı değildi (GA-3) | **K-733 (öneriyle kaydedildi — ⚠).** Kaldıramaz; hesap ekranında böyle bir işlem yoktur. Bağ yalnız e-posta değişikliğinin geri alınmasında, sistemce kalkar | `02 §3.13.7` (v0.56) · `03 §9.2.2` (v0.14) · bu doküman §5 (E-25 — kaldırma işlemi sunulmaz; giriş yollarının gösterimi ekranın yazımındadır, UI5-10) |
| GAP-3 | **(a)** Bekleyen e-posta değişikliğinin hesap ekranında nasıl göründüğü ve yeni adresini yanlış yazan üyenin ne yapacağı yazılı değildi (GA-4) | **K-734 (öneriyle kaydedildi).** Bekleyen değişiklik hesap ekranında yeni adresiyle görünür; yeni bir istek onun yerine geçer ve önceki bağlantı geçersizleşir. Ayrı "vazgeç" işlemi yoktur | `02 §3.13.14`, §8.2 L-9 (v0.56) · `03 §9.3.4`, §6.1.1.9 (v0.14) · bu doküman §5 (E-25) |
| GAP-4 | **(b)** Ödeme adımındaki giriş hatırlatmasından girişe giden müşterinin girişten sonra nereye döndüğü ve o ana kadar yazdığı e-posta ile adresin korunup korunmadığı yazılı değildi (GA-5) | **K-758 (öneriyle kaydedildi) — workshop, UI5-02.** Müşteri girişten sonra ödeme adımına döner: iletişim e-postası hesabın e-postasıdır, sepetler birleşir, misafirken yazdığı adres formda yeni adres olarak durur ve adres defteri seçenek olarak gelir, kupon yeniden uygulanır. Aynı dönüş, oturumu ödeme adımında kapanan üyede de işler. Yazılanlar yalnız o tarayıcıda ve o ziyaret boyunca korunur | Karar kaydı K-758, §3 · bu doküman §3 (girişten dönüş kuralı), §5 (E-13, E-22) · `05` "Aşama 3'ten park edilen girdiler" |
| GAP-5 | **(c)** Üç karar bir bildirim metnini bu dokümana devretmişti; e-postanın metni Entegrasyon Spesifikasyonu'nun (`08`) işidir (GA-6) | **K-735 (öneriyle kaydedildi).** Üç bildirimin metni — e-posta değişikliğinin eski adrese bildirimi, B-10, F-5 — `08`'e devredilir; bu dokümanda yalnız ekrandaki izleri kalır: geri alma ekranı (E-28) ve adres düzeltme ekranındaki teyit hatırlatması (E-37). F-5'in ekranda izi yoktur | `08` "Aşama 3'ten park edilen girdiler" · karar kaydı K-599, K-601, K-616 (geri işaret) · bu doküman §5 (E-28), §9 (E-37) |
| GAP-6 | **(b)** Giriş yapmış yöneticinin vitrindeki görünümü: "Taslak" bandı yazılı; yöneticinin vitrinden panele nasıl döndüğü ve vitrinin hesap ile sepet alanının yönetici oturumunda ne gösterdiği yazılı değildi (GA-8) | **K-748 (öneriyle kaydedildi) — workshop, UI3-01; panelden vitrine geçiş K-749 — UI3-02.** Yönetici vitrini ziyaretçi gibi görür; sayfanın başında "Panele dön" taşıyan bir yönetici şeridi durur, taslak önizlemesinde şerit "Taslak" bandıdır ve "Düzenlemeye dön" taşır. Hesap alanı ve sepet yönetici oturumundan etkilenmez — yönetici hesabı vitrinde oturum sayılmaz. Panel çerçevesi her ekranda "Siteyi görüntüle" bağlantısını taşır | Karar kaydı K-748, K-749, §3 · bu doküman §2 (taslak bandı ve yönetici şeridi), §3 |
| GAP-7 | **(b)** "Açık talep" sayacı tektir ve iletişim ile ayıp taleplerini birlikte sayar; sayacın götürdüğü listenin tek mi iki mi olduğu yazılı değildi (GA-9) | **K-751 (öneriyle kaydedildi) — workshop, UI3-02.** "Talepler" tek menü girişi ve tek listedir: iki tür tür sütunuyla birlikte listelenir, türe ve duruma göre süzülür; sayaç listenin açık taleplere süzülmüş hâline götürür. Satır türüne göre kendi ayrıntısına açılır; E-38 ve E-39'un envanterdeki karşılığı — tek liste, iki ayrıntı — §4'te yazılır | Karar kaydı K-751, §3 · bu doküman §3, §4 (E-38, E-39), §9 (UI9-07) |
| GAP-8 | **(a)** Yönetici işlem izinde ve bildirimlerde "adıyla" anılıyordu; yönetici hesabının adının nerede girildiği ve değiştiği yazılı değildi (GA-10) | **K-736 (öneriyle kaydedildi — ⚠).** Davetli hesabını açarken adını yazar (zorunlu); ilk yöneticinin adı kurulumda verilir; yönetici adını kendi hesabından değiştirir, yeniden doğrulama istemez | `02 §1.2` (Yönetici daveti), §10.2.1, §10.2.4 (v0.56) · `03 §8.8.2`, §9.3.7 (v0.14) · `10 §2` KP-62 (v0.38) · bu doküman §9 (E-30, E-50) |
| GAP-9 | **(a)** Panelin ürün listesinde arama ve süzme olup olmadığı yazılı değildi; katalog birkaç yüz ürüne kadardır (GA-11) | **K-737 (öneriyle kaydedildi — ⚠).** Ürün listesinde ürün adıyla arama ve yayın durumu süzgeci vardır. Kupon ve kurumsal içerik listelerine arama eklenmez; talep listeleri sayaçların götürdüğü süzülmüş listelerdir | `02 §10.1.2` (v0.56) · `03 §8.1.1` (v0.14) · `10 §2` KP-39 (v0.38) · bu doküman §9 (E-32) |
| GAP-10 | **(b)** Ürün çalışırken bir işlem beklenmeyen bir sebeple tamamlanamazsa ekranın müşteriye ve yöneticiye ne söylediği yazılı değildi (GA-12) | **K-745 (öneriyle kaydedildi) — workshop, UI2-02.** Ekran üç şeyi söyler: işlemin tamamlanmadığını, yazılanların ve sepetin durduğunu, ne yapılacağını; teknik ayrıntı göstermez. Üç hâl vardır: işlem düzeyi (mesaj işlemin yerinde, form korunur), sayfa düzeyi (çerçevenin içinde hata sayfası), sonucu belirsiz işlem (kullanıcı sonucu görmeye götürülür). Kalıbın yazımı boş, yükleniyor ve hata durumlarındadır (UI2-06) | Karar kaydı K-745, §3 · bu doküman §2 · `05` "Aşama 3'ten park edilen girdiler" |
| GAP-11 | **(b)** Üç yerleşim yazılı değildi: indirme hakkının ve KDV oranı varsayılanının değiştiği ayar ekranı; "IBAN bekleniyor" listesinin panel ana sayfasındaki yeri (2. oturumun taraması) | **K-750, K-752 (öneriyle kaydedildi) — workshop, UI3-02.** "IBAN bekleniyor" listesi panel ana sayfasının dördüncü bölümüdür ("Müşteriden beklenenler"); sayaç değildir. İndirme hakkı ve KDV oranının varsayılanı "Kargo, süreler ve varsayılanlar" ekranının "ürün varsayılanları" bölümündedir (E-46). Satışın geçici kapatılması anahtarı "Firma kimliği ve satış" ekranının başındaki "Satış durumu" bölümündedir (E-44); E-48 ayrı ekran olmaz | Karar kaydı K-750, K-752, §3 · bu doküman §9 (E-31, E-44, E-46 — UI9-02, UI9-09) |

**Düşen adaylar.** GA-2 (kupon alanının yeri — cevap `02 §3.10.1`'de: ödeme adımı) ve GA-7 (yasal metin içeriği — içerik kuralı `02`'de, `04`'e düşen yalnız metnin yeri) boşluk değildir; dayanakları §1.1.11'dedir.

**Geri besleme satırları (K-726).** Bu tablonun "Nereye yansıdı" sütunu Kullanıcı Akışları'ndaki `03 §11`'in karşılığıdır: bu dokümanın matrisinden ya da yazımından üst dokümana dönen her karar burada bir satırdır. 2. oturumun geri beslemesi: Ürün Gereksinimleri v0.56 · Kullanıcı Akışları v0.14 · MVP Kapsamı v0.38; üçünün de ✓ durumu korunur ve kalite döngüsü yeniden açılmaz — bu dokümanın etki yansıtması onları yeniden tarar.

**Workshop'un geri beslemesi (2026-10-04).** Yedi konunun yirmi iki kararından üçü bir ürün kuralı doğurdu ya da değiştirdi ve aynı PR'da üst dokümanlara yazıldı: Ürün Gereksinimleri v0.57 · Kullanıcı Akışları v0.15 · MVP Kapsamı v0.39. Öteki kararlar ekran kurgusudur ve bu dokümanda yaşar.

| Karar | Üst dokümana dönen kural | Nereye yansıdı |
|---|---|---|
| K-754 **(öneriyle kaydedildi — ⚠)** | Ana sayfanın ürün vitrini yayındaki en yeni ürünleri gösterir; firma ana sayfa için ürün seçmez | `02 §3.28.1` · `03 §2.1.1` · `10 §2` KP-31 · bu doküman §5 (E-01) |
| K-759 **(öneriyle kaydedildi — ⚠)** | "E-posta ulaşmadı" işaretini düşüren her müşteri bildirimi (B-1…B-16) panelden yeniden gönderilir | `02 §6.1.1`, §9.1.6 · `03 §7.1.37`, §8.9.2 · `10 §2` KP-68 · bu doküman §9 (E-37) · `08` park satırı |
| K-760 **(öneriyle kaydedildi — ⚠)** · K-761 **(öneriyle kaydedildi)** | Firmaya giden bildirim (F-1…F-4) ulaşmadığında satıra işaret düşmez; panel ana sayfasında "firma bildirimleri ulaşmıyor" uyarısı çıkar. İşaretli siparişler ana sayfanın uyarılarından süzülmüş listeye götüren bir satırla bulunur | `02 §6.1.1`, §9.1.6, §9.3.1, §10.6.1 · `03 §1.7.3.1`, §8.9.1, §10.1.2.2 · `10 §2` KP-50, KP-68 · bu doküman §2, §9 (E-31, E-36, E-37) · `05` park satırı |

**Yazım turunun 1. oturumu (2026-10-04, v0.6).** Yazım, kayıtta cevabı olmayan beş ekran kurgusu boşluğu buldu ve ⚠ öneriyle kayıt modunda (karar kaydı K-723) karara bağladı; beşi de bu dokümanın kendi kurgusudur, bir ürün kuralı doğurmaz ve üst dokümana dönmez — yukarıdaki geri besleme tablosuna satır girmedi, GAP numarası açılmadı (matrisin boşluğu değil, yazımın boşluğudur).

| Karar | Yazımın bulduğu boşluk | Karar özeti | Bu dokümanda |
|---|---|---|---|
| K-765 **(öneriyle kaydedildi)** | Boş ve yükleniyor hâlinin ortak kalıbı yazılı değildi | Boş bölge ya görünmez ya da neyin olmadığını söyleyen tek satır ve çıkış yolu taşır; içerik beklenen bölge kendi yerinde bekleme göstergesi gösterir, ekran örtülmez | §2.7.1, §2.7.2 |
| K-766 **(öneriyle kaydedildi)** | Uzun listelerin nasıl bölündüğü yazılı değildi | Sayfa numaralı gezinme; sonsuz kaydırma yok; vitrinde sayfa başına 24 ürün, panelde 25 kayıt | §2.13.3 |
| K-767 **(öneriyle kaydedildi)** | Süre göstergesinin birimi yazılı değildi | Kalan gün ve son günün tarihi; saat ve dakika sayan canlı geri sayım yok | §2.6.6 |
| K-768 **(öneriyle kaydedildi)** | Ödeme adımı dışındaki girişlerde ve çıkışta dönüş yeri yazılı değildi | Oturum isteyen ekrana gelen kullanıcı girişten sonra o ekrana, girişi kendisi açan müşteri geldiği sayfaya döner; çıkışta müşteri sayfasında ya da ana sayfada, yönetici panel girişinde kalır; hesap ekranları iç gezinme taşır | §3.6, §3.3.32 |
| K-769 **(öneriyle kaydedildi)** | Panel ana sayfasının uyarılarının götürdüğü yerlerden ikisi yazılı değildi | Kart iadesi uyarısı "iade ve geri ödeme bekleyen" listesine götürür; kanal uyarısı geçiş taşımaz — çözümü kurulum ayarıdır | §3.4.3, §2.5.5 |

Yazım konvansiyonları, alt bölüm haritası ve ekran envanteri de kayda geçti (K-762, K-763, K-764); üçü yöntem ve yerleşim kararıdır.

**Yazım turunun 2a oturumu (2026-10-04, v0.7).** On beş müşteri ekranının yazımı dokuz boşluk buldu ve ⚠ öneriyle kayıt modunda (karar kaydı K-723) karara bağladı; dördü 1. oturumun K satırı açmadan yazdığı türetimlerdi ve kaynakta dayanakları ya eksik ya da örtüktü. Biri bir ürün kuralının metnini ekranla hizaladı ve üst dokümanlara geri beslendi (K-774 — Ürün Gereksinimleri v0.58, MVP Kapsamı v0.40); ötekiler ekran kurgusu, arayüz metni ya da süreç kararıdır. GAP numarası açılmadı — matrisin değil yazımın boşluklarıdır.

| Yazımın bulduğu boşluk | Karar | Karar özeti | Bu dokümanda |
|---|---|---|---|
| Yayına hiç alınmamış aydınlatma metninin ve çerez politikasının vitrindeki hâli | K-770 **(öneriyle kaydedildi — ⚠)** | İlk yayına kadar altbilgide bağlantı yoktur ve adres "sayfa bulunamadı" döner; taslak metin gösterilmez | §5.11.9 |
| Dijital ve hizmet kalemi kutularının nihai metni (devir: K-550) | K-771 **(öneriyle kaydedildi — ⚠)** | `02 §3.24.2`'nin metni; kutu kapsadığı kalemleri adıyla sayar, çok kalemde çoğul söyler | §2.12.7.6, §5.13.9 |
| Kaynağın metnini bıraktığı mesajlar (devir: K-125, K-138, K-594, K-602, K-678) | K-772 **(öneriyle kaydedildi)** | Kaynağın örneği nihai metindir; örneği olmayan beş mesajın metni sabitlendi | §5.10, §5.12, §5.13, §5.15 |
| Teslimat il kısıtının adres adımından önce görünmesi (devir: `02 §3.20.1`) | K-773 **(öneriyle kaydedildi)** | Aynı satır ürün sayfasında, sepette ve ödeme adımının teslimat bölümünde | §5.4.5, §5.12.3, §5.13.6 |
| Ürün kartının sepete ekleme taşımaması — 1. oturumun türetimi | K-774 **(öneriyle kaydedildi — ⚠)** | Kart yalnız ürün sayfasını açar; K-39'un "kartın içinde"si "ürün başına tek kart" diye okunur | §2.11.1, §5.2.4, §5.4.7 |
| Sepet kaleminden ürün sayfasına geçiş — 1. oturumun türetimi | K-775 **(öneriyle kaydedildi)** | Kalemin görseli ve adı ürün sayfasını açar | §3.3.13, §5.12.4 |
| Teyit ekranından sipariş sayfasına bağlantı — 1. oturumun türetimi | K-776 **(öneriyle kaydedildi)** | Teyit ekranı yeni giriş yolu açmaz: üyeye sipariş sayfası, misafir alıcıya sipariş takibi; kartta süreli yönlendirme yok | §3.3.19, §5.14 |
| Siparişin iki ekseninin iki rozetle gösterilmesi — 1. oturumun türetimi | K-777 **(öneriyle kaydedildi)** | İki ayrı, adlı rozet; birleşik etiket yok | §2.5.1 |
| 2. oturumun bölünmesi | K-778 **(öneriyle kaydedildi)** | 2a §5.1…§5.15, 2b §5.16…§5.28 | Başlık notu |

**2a oturumunun geri beslemesi (K-652, K-726).** Ürün Gereksinimleri v0.58 · MVP Kapsamı v0.40; ikisinin de ✓ durumu korunur ve kalite döngüsü yeniden açılmaz.

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| Ziyaretçi vitrinde ürün başına tek kart görür — varyant başına kart yoktur — ve varyant seçimini kartın açtığı ürün sayfasında yapar (kural değişmedi; metin ekranla hizalandı) | K-774 **(öneriyle kaydedildi — ⚠)** | `02 §3.3.1` · `10 §2` KP-4 · bu doküman §2.11.1, §5.2, §5.4 |

1. oturumun beşinci türetimi — eşzamanlı düzenleme uyarısının kayıt varyantındaki iki yol (§2.10.1: güncel hâli açmak ya da uyarıyı görerek üzerine yazmak) — panelin ekranlarına aittir; `02 §3.31.1` "üzerine yazmadan önce uyarılır" der ve iki yolu adıyla saymaz. Gözden geçirmesi panelin ilk ekranlarını yazan 3. oturumundur (karar kaydı §10.1).

**Yazım turunun 2b oturumu (2026-10-04, v0.8).** On üç müşteri ekranının yazımı sekiz boşluk buldu ve ⚠ öneriyle kayıt modunda (karar kaydı K-723) karara bağladı. Biri Ürün Gereksinimleri'nin bir sayımını Kullanıcı Akışları'nın satırıyla (`03 §9.3.4`) hizaladı ve geri beslendi (K-786 — v0.59); ötekiler ekran kurgusu ve arayüz metnidir. GAP numarası açılmadı — matrisin değil yazımın boşluklarıdır.

| Yazımın bulduğu boşluk | Karar | Karar özeti | Bu dokümanda |
|---|---|---|---|
| Kaynağın metnini bu dokümana bıraktığı hesap ve giriş mesajları (devir: K-659, K-697, K-698) | K-779 **(öneriyle kaydedildi)** | Altı mesajın metni sabitlendi; doğrulanmamış hesabın mesajı yalnız e-posta ve şifre doğruysa görünür | §5.20, §5.22, §5.25 |
| Doğrulama bağlantısının iniş ekranında süresi dolmuş bağlantı dışındaki hâller | K-780 **(öneriyle kaydedildi)** | Altı hâl, her birinde tek sonraki adım; yerine yenisi gönderilmiş bağlantı yeniden kayda yönlendirmez | §5.21, §3.3.29, §3.3.34, §3.3.35 |
| Hesap silmenin sonuç ekranı (devir: `04 §3.3.31`'in geçici hedefi) | K-781 **(öneriyle kaydedildi)** | Hesap ekranının sonuç hâli; bir kez görünür, yenilenince ana sayfa | §5.25.13, §3.3.31 |
| Geri alma ekranının hâlleri ve geçersiz bağlantıdaki yol (devir: K-735) | K-782 **(öneriyle kaydedildi)** | Geri alındı ya da geçersiz; geçersiz bağlantıda ürün içi yol olmadığı ve İletişim sayfası | §5.28 |
| Ayıp talebinin yeniden açılmasında açıklama alınıp alınmadığı | K-783 **(öneriyle kaydedildi)** | Açıklama alanı yoktur; ek bilgi firmanın e-postasına yazılır | §5.19.4 |
| Sipariş geçmişinin sırası, sayfa boyu ve satırı | K-784 **(öneriyle kaydedildi)** | En yeni önce, sayfa başına 25 sipariş; satır numara, tarih, ilk kalem, toplam ve iki rozet | §5.27.4 |
| Müşterinin geri alınamaz dört işleminde onay düğmesinin metni ve sonuç cümlesi | K-785 **(öneriyle kaydedildi — ⚠)** | Beş düğme metni ve beş sonuç cümlesi; her biri "Bu işlem geri alınamaz"la | §5.17.6, §5.18.7, §5.25.13 |
| E-posta değişikliğinde yeni adres başka bir müşteri hesabınınsa ekranın ne söylediği | K-786 **(öneriyle kaydedildi — ⚠)** | Dürüst mesaj; hesabın varlığını ele veren üçüncü yer olarak Ürün Gereksinimleri'ne yazıldı | §5.25.11 |

**2b oturumunun geri beslemesi (K-652, K-726).** Ürün Gereksinimleri v0.59; ✓ durumu korunur ve kalite döngüsü yeniden açılmaz.

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| Hesabın e-posta değişikliği, yeni adres başka bir müşteri hesabınınsa bunu söyler; ekranların hesabın varlığını ele verdiği yerlerden biridir (kural `03 §9.3.4`'te vardı; `02`'nin sayımı hizalandı) | K-786 **(öneriyle kaydedildi — ⚠)** | `02 §3.13.11`, §8.1.4 · bu doküman §5.25 |

**Kısmi adet kararı (2026-10-04, v0.9).** 2b oturumunun yöneticiye ilettiği risk — müşterinin iptali ve caymayı bir kalemin bütün adedi yerine bir kısmı için kullanıp kullanamayacağı — proje sahibinin kararıyla kapandı: adet seçilir (K-787; K-178'i genişletir). Kararın açtığı detaylar ⚠ öneriyle kayıt modunda (karar kaydı K-723) karara bağlandı. Gecikme feshi sorunun kapsamında değildi; fesihte seçim yoktur ve K-571 sürer (K-796 — yönetici kararı).

| Karar | Karar özeti | Bu dokümanda |
|---|---|---|
| K-787 (proje sahibinin kararı) | İptal, cayma ve iadede müşteri adedi birden büyük kalemin kaç adedini işleme sokacağını seçer; para işleme giren adet kadar döner | §5.17.4, §5.18.4 |
| K-788 **(öneriyle kaydedildi — ⚠)** | İşleme giren adetlerin tutarı kalemin donmuş değerlerinden ayrılır; kupon payı ve KDV adetle orantılı, kuruşa aşağı; kalemi kapatan son işlem kalanı alır | — (ekran tutar hesaplamaz — K-785) |
| K-789 **(öneriyle kaydedildi — ⚠)** | Kargo ücretinin iki tetiği bütün adetlerle okunur; bir adet bile kargoyla gidiyor ya da müşteride kalıyorsa kargo ücreti geri ödenmez; adede bölünmez | §5.17.5, §5.18.6 |
| K-790 **(öneriyle kaydedildi)** | Yeni durum yoktur; kalem kayıtları adet taşır, açık adet kayıtlardan okunur, ardışık işlemler ayrı kayıttır | §5.16.5, §5.18.4 |
| K-791 **(öneriyle kaydedildi)** | Stok, hizmet kontenjanı ve kupon hakkı işleme giren adet kadar döner; kupon hakkı yalnız bütün adetlerle | — (ekran dışı — arka plan) |
| K-792 **(öneriyle kaydedildi)** | Dijital kalemin adedi birdir; hizmet kaleminde iptal ve cayma adetle, "tamamlandı" işareti açık adetlerin tamamına | §2.12.1.8, §5.18.6 |
| K-793 **(öneriyle kaydedildi)** | Ayıp talebi ayıplı adedi taşır; tek talep kuralı değişmez | §5.19.3, §5.19.4, §5.19.9 |
| K-794 **(öneriyle kaydedildi — ⚠)** | Firma iptali, iade teslim alma, iade reddi ve "mal dönmedi" kapanışı adetle; manuel adım bütçesi değişmez | §9.9.19, §9.9.25, §9.9.27, §9.9.28 |
| K-796 **(öneriyle kaydedildi — ⚠)** | Gecikme feshinde kalem ve adet seçilmez; fesih teslim edilmemiş bütün kalemlerin bütün adetlerine uygulanır (K-571 sürer) | §5.17.4 |
| K-795 **(öneriyle kaydedildi)** | Adet alanı OB-12'nin varyantıdır; varsayılan iptalde ve caymada açık adedin tamamı, ayıp talebinde bir; son adım kalemleri adetle yazar ve sonuç cümlesinin sayısı adetlerin toplamıdır | §2.12.1.8, §5.16.5, §5.17.4, §5.17.6, §5.17.8, §5.17.12, §5.18.4, §5.18.7, §5.18.9, §5.18.12, §5.19.3, §5.19.9 |

**Kısmi adet kararının geri beslemesi (K-652, K-726).** Ürün Gereksinimleri v0.60, Kullanıcı Akışları v0.16, MVP Kapsamı v0.41, Proje Vizyonu v0.33; dördünün ✓ durumu korunur ve kalite döngüsü yeniden açılmaz.

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| İptal, cayma ve iade kalem düzeyinde ve adetle işler; kalem parça parça kapanabilir; "kalemlerin tamamı" bütün adetlerdir; gecikme feshinde seçim yoktur | K-787, K-790 | `02 §1.2`, §5.8, §7.1.3, yeni §7.1.6, §7.2.2, §7.3.5 · `03 §1.4.3`, yeni 1.7.4, §1.11 · `10 §2` KP-21, KP-22, KP-24 · `01 §6` M-4 |
| İşleme giren adetlerin tutarı: birim fiyat × adet, kupon payı ve KDV adetle orantılı ve aşağı yuvarlanır, son işlem kalanı alır | K-788 **(öneriyle kaydedildi — ⚠)** | `02 §3.8.3`, §3.10.3, yeni §7.1.7, §7.2.7, §10.4.3 · `03 2.7.6`, 2.8.4.1, 8.3.3.3 · `10 §2` KP-24, KP-47 |
| Kargo ücreti ve ücretsiz kargo kararı kısmi adet işleminde yeniden hesaplanmaz; iki tetik bütün adetlerle okunur | K-789 **(öneriyle kaydedildi — ⚠)** | `02 §3.19.6`, §4.3, §6.4.10, §7.2.9, §7.4.6 · `03 3.3.10`, 4.2.6 · `10 §2` KP-24 |
| Sayaçlar adet kadar döner | K-791 **(öneriyle kaydedildi)** | `02 §3.6.6`, §7.2.6, §7.4.8 · `03 §1.4.4` |
| Hizmet kaleminde adet; kısmen ifa edilmiş hizmetten cayılan adetlerin bedelinin tamamı | K-792 **(öneriyle kaydedildi)** | `02 §7.2.5`, §7.3.3, §6.4.28, §12.1.9 · `03 2.7.3`, 2.8.2.2 · `10 §2` KP-22 |
| Ayıp talebinde ayıplı adet | K-793 **(öneriyle kaydedildi)** | `02 §5.8`, §7.5.2, §7.5.3 · `03 2.9.2`, 8.4.10 · `10 §2` KP-23 |
| Firma iptali, iade teslim alma, iade reddi ve "mal dönmedi" kapanışı adetle; bütçe değişmez | K-794 **(öneriyle kaydedildi — ⚠)** | `02 §7.2.4`, §7.4.7, §7.4.9, §9.2 B-7, §10.4.9, §10.5.2 · `03 8.3.1.1`, 8.3.2.1–8.3.2.3, 8.4.7, §8.5 · `10 §2` KP-47, KP-48 |

**Yazım turunun 3. oturumu (2026-10-04, v0.10).** Panelin ilk dokuz ekranının (E-29…E-37) yazımı on iki boşluk buldu ve ⚠ öneriyle kayıt modunda (karar kaydı K-723) karara bağladı; dördü ⚠ grubundadır. Üçü bir ürün kuralının kaynakta yazılmamış yüzünü yazdı ya da iki üst dokümanı hizaladı ve geri beslendi (K-805, K-806, K-808); ötekiler arayüz metni ve ekran kurgusudur ve bu dokümanda yaşar. GAP numarası açılmadı — matrisin değil yazımın boşluklarıdır.

| Yazımın bulduğu boşluk | Karar | Karar özeti | Bu dokümanda |
|---|---|---|---|
| Sipariş ayrıntısının ve ürün formunun düğmeleri ile onay cümleleri (devir: K-537, K-655, K-656, K-677, K-715) | K-797 **(öneriyle kaydedildi)** | Düğme işlemin adını taşır; onay sonucu tek cümleyle, geri alınamaz işlemde ardından "Bu işlem geri alınamaz." ile söyler; tutar sistemin hesabıdır, süre yazılmaz | §9.5.15, §9.9.15–§9.9.30 |
| Panelin yasal içerikli uyarıları (devir: K-573, K-601, K-606, K-607, K-609, K-611, K-612, K-709) | K-798 **(öneriyle kaydedildi — ⚠)** | Yedi uyarının metni; süre dışı ya da istisnalı kayıtta ayrı onay bir onay kutusudur | §2.4.3, §9.5.6, §9.9.4, §9.9.19, §9.9.20, §9.9.31 |
| Panelin engel, ret ve uyarı satırı mesajları (devir: K-538, K-554, K-566, K-600, K-653, K-654, K-674, K-703) | K-799 **(öneriyle kaydedildi)** | Mesaj sebebi ve çıkış yolunu söyler; ana sayfanın uyarı satırları sabit sırayladır | §9.2.4, §9.3.3, §9.5, §9.6, §9.7, §9.9 |
| Eşzamanlı düzenleme uyarısının kayıt varyantındaki iki yol — 1. oturumun türetimi (2a'nın notu) | K-800 **(öneriyle kaydedildi)** | İki yol kalır — "Güncel hâli aç" · "Yine de kaydet"; kaynağın "üzerine yazmadan önce uyarılır" cümlesinin (`02 §3.31.1`) karşılığıdır | §2.10.1, §9.5.20, §9.7.7 |
| Stok kodunun ön doldurulması ve düzenlenmesi (devir: `02 §3.3.4`) | K-801 **(öneriyle kaydedildi)** | Sistemin önerdiği tekil kodla gelir ve her zaman düzenlenir | §9.5.5 |
| Panel listelerinin sırası ve satırı; sipariş listesinin araması, süzgeci ve dar sınıftaki kartı (devir: `03 §8.2.11`, K-714, K-741) | K-802 **(öneriyle kaydedildi)** | En yeni önce, süreli süzgeçte kalan süresi en az olan önce; tam eşleşmeli arama; bekleyen iş süzgeci; kart dört bilgi taşır | §9.4, §9.7, §9.8 |
| Sipariş ayrıntısının kurgusu (devir: `04 §2.5.3`, K-741) | K-803 **(öneriyle kaydedildi)** | İki sütun; birincil düğme hattın sıradaki zorunlu adımıdır; "Sipariş işlemleri" ve "Düzeltmeler" grupları | §9.9.2–§9.9.13 |
| Siparişin gönderim kaydının ve e-posta geçmişinin panelde okunması | K-804 **(öneriyle kaydedildi)** | Sipariş ayrıntısının "E-posta geçmişi" bölümü | §9.9.12 |
| Aynı seviyedeki kategorilerin sırası | K-805 **(öneriyle kaydedildi — ⚠)** | Alfabetik; elle sıralama yoktur | §2.2.3, §5.1.6, §9.5.3, §9.6.3 |
| Kupon kodunun tekilliği, kuponun düzenlenmesi ve silinmesi | K-806 **(öneriyle kaydedildi — ⚠)** | Kod tekil ve büyük-küçük harf ayrımsız; alanlar düzenlenir; silme yoktur | §2.12.6.2, §9.7 |
| Davet kabulünden sonra | K-807 **(öneriyle kaydedildi)** | Panel girişine götürür; hesabı açmak oturum açmaz | §9.2.6, §3.4.18 |
| Ayıp talebinde sözleşmeden dönmenin panel yolu | K-808 **(öneriyle kaydedildi — ⚠)** | Talebin ayıplı adetleri için iade hattı: teslim alma, ardından geri ödeme | §9.9.27, §9.9.30 |

**3. oturumun geri beslemesi (K-652, K-726).** Ürün Gereksinimleri v0.61 · Kullanıcı Akışları v0.17; ikisinin de ✓ durumu korunur ve kalite döngüsü yeniden açılmaz. MVP Kapsamı değişmedi.

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| Aynı seviyedeki kategoriler adlarının alfabetik sırasıyla dizilir; firma kategorileri elle sıralamaz | K-805 **(öneriyle kaydedildi — ⚠)** | `02 §3.4.1` · `03 §2.1.2`, §8.1.14 · bu doküman §2.2.3, §5.1.6, §9.6 |
| Kupon kodu kuponlar arasında tekildir ve büyük-küçük harf ayrımı olmadan eşleşir; kupon silinmez, alanlarının değişikliği yeni siparişlere işler | K-806 **(öneriyle kaydedildi — ⚠)** | `02 §3.10.5` · `03 §2.4.4`, §8.1.12 · bu doküman §2.12.6.2, §9.7 |
| Ayıp talebinde sözleşmeden dönmenin geri alınan malı teslim alma adımıyla alınır (kural `02 §7.5.3`'teydi; `03`'ün aralığı hizalandı) | K-808 **(öneriyle kaydedildi — ⚠)** | `03 §1.11.28`, §8.3.2.1 · bu doküman §9.9 |

**Yazım turunun 4. oturumu (2026-10-04, v0.11).** Panelin kalan on altı ekranının (E-38…E-47, E-49…E-54) yazımı on beş boşluk buldu ve ⚠ öneriyle kayıt modunda (karar kaydı K-723) karara bağladı; altısı ⚠ grubundadır. Üçü bir ürün kuralının kaynakta yazılı olmayan parçasıydı ve Ürün Gereksinimleri'ne geri beslendi (K-813, K-818, K-821); öteki on ikisi bu dokümanın kendi kurgusudur ve üst dokümana dönmez. Devir maddesinin 4. oturum payı bu kararlarla kapandı: onay cümleleri (K-814), işaretli kayıt sayısı (K-812), marka renginin örneği (9.15.6), eksik alan gösterimi (K-812), başka bir yöneticinin adresinin mesajı (K-819), E-54'ün farkları (K-819), satış özetinin dönemi ve sıfır paydası (K-821).

| Yazımın bulduğu boşluk | Karar | Karar özeti | Bu dokümanda |
|---|---|---|---|
| Talepler listesinin süzgeç değerleri, satırı ve sırası (devir: K-751) | K-809 **(öneriyle kaydedildi)** | Tür ve durum süzgeci — durumun üç değeri birlikte; iki türün satırı aynı sütunlarda; açılış tarihine göre en yeni önce | §9.10 |
| İletişim talebi ayrıntısının içeriği, düğmeleri ve KVKK talebinde dayanağa geçiş | K-810 **(öneriyle kaydedildi)** | Konu, ulaşma anı, gönderen, tam mesaj; "Talebi kapat" ve "Yeniden aç" onaysız; "Siparişlerde ara" ve "Üye kaydında ara" | §9.11, 3.4.21 |
| Üye kaydı görünümünün araması, doğrulanmamış kayıt, silme engelinin ve sonucunun metni (devir: K-698) | K-811 **(öneriyle kaydedildi — ⚠)** | Tek e-posta alanı, tam eşleşme; doğrulanmamış kayıt da bulunur; üç mesajın metni | §9.12 |
| Kurumsal içerik ekranının kurgusu, işaretli kayıt sayısı ve eksik alan gösterimi (devir: K-584, K-755) | K-812 **(öneriyle kaydedildi)** | Yedi gruplu liste, elle sıranın düğmeleri, "yayın için zorunlu" etiketi; beş metin | §9.13 |
| Ana sayfa ve menü ile marka ekranlarının kurgusu; ana sayfa düzeninin kurulumdaki değeri yazılı değildi | K-813 **(öneriyle kaydedildi)** | Tek form, tek "Kaydet"; menü adı boş kaydedilmez; renk alanı boşaltılabilir; kurulumda tanıtım öncelikli | §9.14, §9.15 |
| Satışın geçici kapatılması, IBAN değişikliği, havalenin kapatılması, iade adresi değişikliği ve yönetici kaldırmanın onay cümleleri (devir: K-662…K-665, K-752) | K-814 **(öneriyle kaydedildi — ⚠)** | Beş cümle ve beş onay düğmesi; iade adresinde eski adrese gelen malın yükümlülüğü | 9.16.7, 9.17.7, 9.17.8, 9.18.10, 9.20.10 |
| Firma kimliği ve satış ekranının "Satış durumu" satırları ve ETBİS hatırlatmasının metni (devir: K-574, K-752) | K-815 **(öneriyle kaydedildi — ⚠)** | Beş koşul satırı; tip değişikliği ve siparişe donma notu; ETBİS hatırlatması | §9.16 |
| Ayarla çelişen serbest metnin hatırlatma satırının yeri ve metni (`02 §6.9.13`) | K-816 **(öneriyle kaydedildi)** | Havale, kargo ve eşikler, süreler ve iade adresi bölümlerinin altında tek satır | 9.17.4, 9.18.3, 9.18.5, 9.18.7 |
| Ödeme ve kargo ayarlarının alan kuralları ve mesajları | K-817 **(öneriyle kaydedildi)** | Firmanın IBAN'ı biçim ve sağlama denetimiyle; hiç il seçilmemesinin satırı; iki çit mesajı; iade adresinin alanları | §9.17, §9.18 |
| Yasal metinler ekranının kurgusu — taslak ve yayındaki sürüm, üretilen metinlerin gösterimi, biçim seti | K-818 **(öneriyle kaydedildi — ⚠)** | Dört metin satırı; "Taslağı kaydet" ve "Yayına al"; yayından çekme yoktur; kapalı biçim seti iki metinde de | §9.19, 3.4.22 |
| Yöneticinin kendi hesabının mesajları ve doğrulama ekranlarının müşteri tarafından farkları (devir: K-780, K-782, K-786) | K-819 **(öneriyle kaydedildi)** | İki mesaj; yeniden doğrulama yalnız şifreyle; iniş ekranlarının panele özgü hâlleri | §9.21, §9.25 |
| Yönetici hesapları ekranının listeleri ve mesajları | K-820 **(öneriyle kaydedildi)** | Yöneticiler ve yalnız geçerli davetler; "Yeni davet gönder"; iki engel mesajı | §9.20 |
| Satış özetinin dönem seçimi, düzeni, sıfır payda gösterimi ve cironun geri ödemelerle ilişkisi (devir: `02 §10.6.2`, §10.6.3; K-490) | K-821 **(öneriyle kaydedildi — ⚠)** | Hazır dönemler ve ölçüm penceresi; pay ve payda sayıyla; "Değerlendirilemez"; ciro geri ödemeleri düşmez | §9.22 |
| İşlem izi ekranının satırı ve süzgeçleri | K-822 **(öneriyle kaydedildi)** | Kim, ne zaman, ne değişti; kaldırılmış yönetici süzgeçte; satırdan geçiş yok | §9.23 |
| Dışa aktarma ekranının sorumluluk satırı ve dosyaların kapsamı | K-823 **(öneriyle kaydedildi — ⚠)** | Sorumluluk satırının metni; sipariş aralığı oluşma gününe göre; üye ve talep listesi tümü | §9.24 |

**4. oturumun geri beslemesi (K-652, K-726).** Ürün Gereksinimleri v0.62; ✓ durumu korunur ve kalite döngüsü yeniden açılmaz. Kullanıcı Akışları, MVP Kapsamı ve Proje Vizyonu değişmedi.

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| Ana sayfa düzeni kurulumda tanıtım öncelikli seçili gelir | K-813 **(öneriyle kaydedildi)** | `02 §3.28.1` · bu doküman 9.14.3 |
| Kapalı metin biçimi seti aydınlatma metninde ve çerez politikasında da geçerlidir | K-818 **(öneriyle kaydedildi — ⚠)** | `02 §3.11.6` · bu doküman 9.19.3 |
| Satış özetinin cirosu ödemesi tamamlanmış siparişlerin onaylanan toplamıdır; sonraki geri ödemeler düşülmez | K-821 **(öneriyle kaydedildi — ⚠)** | `02 §10.6.2` · bu doküman 9.22.4 |

**Yazım turunun 5. oturumu (2026-10-04, v0.12).** Durum × rol matrisi dört eksik varyant, §7 ve §8'in yazımı iki biçim boşluğu buldu; altısı ⚠ öneriyle kayıt modunda (karar kaydı K-723) karara bağlandı, biri ⚠ grubundadır. Biri bir ürün kuralının kaynakta sayılmamış yüzünü yazdı ve Kullanıcı Akışları'na geri beslendi (K-826); öteki beşi bu dokümanın kendi kurgusudur ve üst dokümana dönmez. GAP numarası açılmadı — matrisin değil yazımın boşluklarıdır.

| Yazımın bulduğu boşluk | Karar | Karar özeti | Bu dokümanda |
|---|---|---|---|
| Tarih, saat, sayı ve tutarın yazım biçimi; değerin ekleri; uzun metnin kesilmesi (devir: K-772, `04 §2.12.5.4`) | K-824 **(öneriyle kaydedildi)** | "4 Ekim 2026", "14:30", "1.200 TL" ve "266,67 TL"; değer ek almaz; metin kesilmez — üç istisnası vardır | §8.2, §8.3 |
| Telefon, e-posta, bağlantı ve IBAN alanının biçim denetimi | K-825 **(öneriyle kaydedildi)** | Telefon Türkiye numarasıdır; bağlantı tam adrestir; boşluk yok sayılır | 7.3.2 |
| Sipariş sayfasının geri ödemeyi yalnız rozetle göstermesi — matrisin eksik varyantı | K-826 **(öneriyle kaydedildi — ⚠)** | Gerçekleşmiş geri ödemeler dökümün altında, tarih, tutar ve yolla | 5.16.7, 6.2.16 |
| Arşiv'deki ürünün ürün formundaki yan sütunu — matrisin eksik varyantı | K-827 **(öneriyle kaydedildi)** | "Sitede gör" E-05'i açar; yayına ve taslağa alma | 9.5.10, 9.5.22, 3.4.11 |
| Hiçbir teslimat ili seçilmemişken vitrinin kısıt satırı — matrisin eksik varyantı | K-828 **(öneriyle kaydedildi)** | Satır hiçbir ile teslimat yapılmadığını söyler | 5.4.5, 5.12.3, 5.13.6 |
| Taslak ürünün önizlemesinde sepete ekleme — matrisin eksik varyantı | K-829 **(öneriyle kaydedildi)** | Önizlemede sepete ekleme yoktur | 5.4.15 |

**5. oturumun geri beslemesi (K-652, K-726).** Kullanıcı Akışları v0.18; ✓ durumu korunur ve kalite döngüsü yeniden açılmaz. Ürün Gereksinimleri, MVP Kapsamı ve Proje Vizyonu değişmedi — `02 §3.22.4` sayfanın her bilgiyi taşıdığını zaten söyler.

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| Sipariş sayfası gerçekleşmiş geri ödemeleri tarih, tutar ve yolla taşır (kural `02 §3.22.4`'te vardı; `03`'ün sayımı hizalandı) | K-826 **(öneriyle kaydedildi — ⚠)** | `03 §2.6.4` · bu doküman 5.16.7 |

**Kalite döngüsü — audit ve deep review (2026-10-04, v0.13).** Dokuz mercek ve iki şüphecinin doğruladığı 109 bulgudan on yedisi bir karar istedi ve ⚠ öneriyle kayıt modunda (karar kaydı K-723) karara bağlandı; onu ⚠ grubundadır. Altısı bir ürün kuralının kaynakta yazılmamış ya da eksik yazılmış yüzüdür ve Ürün Gereksinimleri'ne, ikisi ayrıca Kullanıcı Akışları'na geri beslendi; ötekiler bu dokümanın kendi kurgusudur. Bulguların tamamı ve uygulanma biçimleri `Docs/AUDIT_REPORTS/04_AUDIT.md` ve `04_DEEP_REVIEW.md`'dedir. GAP numarası açılmadı — matrisin değil denetimin boşluklarıdır.

| Denetimin bulduğu boşluk | Karar | Karar özeti | Bu dokümanda |
|---|---|---|---|
| Ayıp talebinin adet üst sınırı teslim işaretine bağlıydı; teslim tarihi girilmemiş kalemde talep açılamıyordu (DURUM-1, YASAL-3) | K-830 **(öneriyle kaydedildi — ⚠)** | Üst sınır kalemin talebe açık adedidir; teslim işaretine bağlı değildir | 5.19.3, 7.1.10.2 |
| Cayma bilgisi ödeme yükümlülüğünden hemen önce ayrıca gösterilmiyordu (YASAL-1) | K-831 **(öneriyle kaydedildi — ⚠)** | Onay kutularının hemen üstünde formdan ayrı kısa bir cayma özeti | 5.13.9, 2.12.7.2 |
| İki yasal metnin okunabilirlik alt sınırı yoktu (YASAL-2) | K-832 **(öneriyle kaydedildi — ⚠)** | Alt sınır Ürün Gereksinimleri'nde; kutudaki metin küçültülmez | 5.13.32 |
| Özet farkında onay kutularının işareti yalnız sürüm değişiminde kalkıyordu (YASAL-10) | K-833 **(öneriyle kaydedildi — ⚠)** | Formun içeriğini değiştiren her farkta iki yasal metnin kutuları yeniden işaretlenir | 5.13.20, 2.12.7.3 |
| İlk kurulumda çerez politikası yayında değilken çerez yazılıp yazılmadığı yazılı değildi (YASAL-7) | K-834 **(öneriyle kaydedildi — ⚠)** | İlk yayına kadar vitrin çerez yazmaz | 5.11.9 |
| Ücretsiz kargo eşiği satırının koşullu satış reklamı hükmü karşısındaki durumu tartılmamıştı (YASAL-9) | K-835 **(öneriyle kaydedildi — ⚠)** | Satır sepetin kargo hesabıdır, süreli indirim duyurusu değildir; tarih alanı açılmaz | — (kural Ürün Gereksinimleri'nde) |
| Ulaşma listesinin dışa aktarıldığı yer Ürün Gereksinimleri'yle çelişiyordu (IC-6) | K-836 **(öneriyle kaydedildi — ⚠)** | Liste yalnız dışa aktarma ekranından (E-53) iner | 9.10.7, 9.12.8 |
| Aynı sepetin ödenmemiş önceki siparişinin iptali onaydan önce söylenmiyordu (EKRAN-M-1) | K-837 **(öneriyle kaydedildi — ⚠)** | Onay bölümünün başında önceki siparişin numarası ve iptal edileceği | 5.13.9, 5.13.18 |
| Kargodaki kalemden caymada iade bölümü elde olmayan malın gönderme süresini söylüyordu (EKRAN-M-5) | K-838 **(öneriyle kaydedildi — ⚠)** | Önce kargonun teslim alınmayan malı döndürdüğü; süre mal teslim alınırsa | 5.18.5, 6.2.18.1 |
| Geri alma bağlantısının açılması değişikliği geri alıyordu; e-posta güvenlik tarayıcısı bağlantıyı kullanıcıdan önce açabilir (DR-3) | K-839 **(öneriyle kaydedildi — ⚠)** | Geri alma ekrandaki tek düğmeyle olur | §5.28, §9.25, 6.2.28.1, 6.3.25.4 |
| Teyit ekranının sipariş değiştikten sonra yeniden açılması tanımsızdı (DR-1) | K-840 **(öneriyle kaydedildi)** | Sağlayıcıya geçiş sunulmaz; sipariş sayfasına ya da takibe | 5.14.1, 5.14.10, 3.3.39, 6.2.14.5 |
| Bir satırı dolduramayan vitrinde eksik satır kuralı bütün kartları gizliyordu (DR-5) | K-841 **(öneriyle kaydedildi)** | Kural en az bir tam satırda işler | 5.1.13 |
| Ödeme adımında iletişim formuna bağlantı yoktu (DR-6) | K-842 **(öneriyle kaydedildi)** | Altbilginin "İletişim" başlığı E-10'a götürür | 2.1.4, 2.2.5, 3.1.21, 5.10.1 |
| Kurumsal içerik listesinin sayfalanması tanımsızdı (DR-8) | K-843 **(öneriyle kaydedildi)** | Gruplar sayfalanmaz | 9.13.3 |
| Kaydetme anında kapanmış oturumda yazılanların akıbeti yazılı değildi (DR-10) | K-844 **(öneriyle kaydedildi)** | Form gönderilmez; korunmayacağı girişten önce söylenir | 3.6.5 |
| Kupon reddi tek mesajdı; asgari tutarın altındaki geçerli kod ayırt edilmiyordu (EKRAN-M-6) | K-845 **(öneriyle kaydedildi)** | Asgari tutar ayrı mesajla; öteki retler tek mesaj | 5.13.15, 2.12.6.3, 7.1.5.7 |
| Panelin dokuz düğme adı kaynakta ve kayıtta tırnaklı karşılık taşımıyordu (KAPSAM-K-2, KAPSAM-K-6, ATIF-1, ATIF-2) | K-846 **(öneriyle kaydedildi)** | Dokuz ad sabitlendi | §9.12, §9.13, §9.16, §9.20, §9.21, §9.24 |

**Kalite döngüsünün geri beslemesi (K-652, K-726).** Ürün Gereksinimleri v0.63 · Kullanıcı Akışları v0.19; ikisinin de ✓ durumu korunur ve kalite döngüsü yeniden açılmaz. MVP Kapsamı ve Proje Vizyonu değişmedi — `10 §2` KP-14 özet farkında kutuların yeniden işaretlendiğini zaten söyler (K-833 ona hizalar).

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| Onay kutularının hemen üstünde formdan ayrı kısa bir cayma özeti durur; iki yasal metin ekranda ve e-postada okunabilirlik alt sınırıyla gösterilir | K-831, K-832 **(öneriyle kaydedildi — ⚠)** | `02 §3.24.3` · bu doküman 5.13.9, 5.13.32 · `08` park satırı |
| Eşik satırı sepetin kargo hesabıdır, süreli indirim duyurusu değildir | K-835 **(öneriyle kaydedildi — ⚠)** | `02 §3.19.5` |
| Ulaşma listesi panelin dışa aktarma ekranından iner | K-836 **(öneriyle kaydedildi — ⚠)** | `02 §10.7.4` · bu doküman 9.10.7, 9.12.8 |
| Kargodaki kalemde beyan ekranı önce kargonun teslim alınmayan malı döndürdüğünü söyler | K-838 **(öneriyle kaydedildi — ⚠)** | `02 §7.3.5` · `03 §2.8.1.2` · bu doküman 5.18.5 |
| Geri alma bağlantısının açılması değil ekrandaki tek düğme geri almadır | K-839 **(öneriyle kaydedildi — ⚠)** | `02 §3.13.14` · `03 §9.3.6` · bu doküman §5.28, §9.25 · `05` park satırı |
| Ürün sayfası üretim yerini dijital üründe de — doluysa — gösterir (kural `02 §3.8.5`'teydi; `03`'ün satırı hizalandı) | — (hizalama; FORM-7, YASAL-5) | `03 §2.1.5` · bu doküman 5.4.4, 9.5.6, 9.5.22, 6.3.5.6, 7.2.4.12 |
| Teslimat illeri üretilen metinleri besleyen ayarlar arasındadır (kural `02 §3.24.3` ve §3.33.3'teydi; `03`'ün sayımı hizalandı) | — (hizalama; YASAL-4) | `03 §8.7.2.3`, §8.7.4.2 · bu doküman 9.18.4, 9.18.9, 9.19.4 |

**Cross-review'ın etki yansıtması (2026-10-05, v0.17; K-652, K-726).** Ürün Gereksinimleri v0.64 · Kullanıcı Akışları v0.20 · MVP Kapsamı v0.42; üçünün de ✓ durumu korunur ve kalite döngüsü yeniden açılmaz. Karar alınmadı — hizalama kuralın kendi evindeki metnedir.

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| Daha önce alınmış dijital varyantı sepete ekleyen üye uyarıyı tam metniyle görür: "Bu ürünü daha önce aldınız — sipariş sayfanızdan indirebilirsiniz" (kural `02 §3.12.9`'daydı; §6.2.9, `03` ve `10` uyarıyı yalnız ilk cümlesiyle anıyordu) | — (hizalama; K-236 — audit IC-14, EKRAN-M-2) | `02 §6.2.9` · `03 §2.3.1`, §3.2.1.9 · `10 §2` KP-9 · bu doküman 5.4.10, 6.2.4.6, §1.1 |

**Aşama 3'ün çakışma taraması (2026-10-05, v0.18; K-437'nin 3. adımı; K-652, K-726).** Ürün Gereksinimleri v0.65 · Kullanıcı Akışları v0.21 · MVP Kapsamı v0.43; üçünün de ✓ durumu korunur ve kalite döngüsü yeniden açılmaz. Bir karar (K-850 ⚠) ve yedi hizalama; hizalamalar var olan kararın kuralını öteki yüzlerine taşır, yeni kural değildir. Rapor `Docs/CHECKPOINT_REPORTS/PHASE3_CONFLICT_SCAN.md`.

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| Veri toplayan girişlerin kapısına çerez politikasının yayını da girer: iki metin de yayına alınana kadar iletişim formu, hesap kaydı ve Google ile ilk giriş kapalıdır — böylece ilk yayına kadar vitrin çerez yazmaz (K-834) | K-850 **(öneriyle kaydedildi — ⚠)** | `02 §3.1.5`, §3.13.7, §3.13.19, §3.32.8, §6.5.12, §6.5.16, §6.8.9, §6.9.10, §10.8.2, §12.2.2, §12.2.5 · `03` 2.2.7, 3.4.12, 3.4.16, 3.5.3.9, 3.5.4.10, 9.1.1, 9.1.6, 9.2.2 · `10 §2` KP-25, KP-26, KP-34, `10 §4.1` ÖK-10 · bu doküman 2.8.3, 5.10.12, 5.11.9, 5.20.10, 9.3.4, 9.10.11, 9.19.7, 9.19.10, §1.1 · `05`, `12` park satırları |
| Başka kanaldan gelen gecikme feshinin kaydında kalem ve adet seçilmez | — (hizalama; K-796) | `02 §10.4.10` · `03` 8.4.8 |
| Başka kanaldan gelen caymanın kaydında cayılan adet seçilir | — (hizalama; K-787) | `02 §6.4.25` · `03` 3.3.25 |
| Ayıp talebinin kanalı fiziksel kalemde sipariş kargoya verildiği andan açıktır; iki yıl teslimden işler | — (hizalama; K-830, `02 §7.5.2`) | `02 §7.1.1`, §7.5.1 · bu doküman 6.2.16.24 |
| B-9'un kayıt kopyası kalemleri ve adetleri taşır | — (hizalama; K-790, `02 §9.2`) | `03` 7.1.21–7.1.24 · bu doküman 5.18.10, 5.19.6 |
| Onay bölümünde kutuların üstünde kısa cayma özeti durur | — (hizalama; K-831) | `03` 2.4.6 · `10 §2` KP-14 · bu doküman §1.1 (KP-14) |
| Firma bildirimi ve davet yeniden gönderilmez; yeniden gönderim siparişin ayrıntısındadır | — (hizalama; K-759, K-760, K-761) | `03` §7 girişi, 3.1.1, 1.7.3.1, 1.11.36, 7.1.37, 8.9.2, 10.1.2.6 · bu doküman §1.1.10 (F-1…F-4 — E-31 eklendi), §1.1 (`03 §8.9.1`), §1.2 (E-31) |
| İlk yöneticinin hesabı kurulumda adıyla açılır | — (hizalama; K-736) | `10 §4.1` ÖK-7 · `DEPLOY_RUNBOOK` park satırı · bu doküman §1.1 (`03 §8.8.2`, §9.3.7) |

Bu dokümanın kendi içindeki hizalamaları — üst dokümana dönmez: geri alma ekranının hâli kaç kez açıldığına bakmaz ve E-54'ün ilk görüleni geri alma düğmesini sayar — 5.28.3, 6.2.28.1, 9.25.2, §4.1 (E-28), §4.2 (E-54), §1.1 (`03 §9.3.6`) (K-839) · onay kutusunun validasyonu özet farkını sayar — 7.1.5.9 (K-833) · altbilginin yasal bağlantısı ilk yayına kadar yoktur — 3.1.19 (K-770) · §1.1'in `03 §8.1.1` özeti ürün listesinin aramasını anar (K-737).

**Aşama 3'ün checkpoint'i (2026-10-05, v0.19; K-437'nin 4. adımı; K-652, K-726).** Ürün Gereksinimleri v0.66 · Kullanıcı Akışları v0.22 · MVP Kapsamı v0.44; üçünün de ✓ durumu korunur ve kalite döngüsü yeniden açılmaz. Üst dokümanlara dönen satırların hepsi hizalamadır — var olan bir kararın kuralı eski kalan yüzüne taşındı, yeni kural yok. Rapor `Docs/CHECKPOINT_REPORTS/CP03_PHASE3_CHECKPOINT.md`.

| Üst dokümana dönen kural | Karar | Nereye yansıdı |
|---|---|---|
| Ayıp talebi ayıplı adetle açılır; kanal fiziksel kalemde sipariş kargoya verildiği andan açıktır, iki yıl teslimden işler | — (hizalama; K-793, K-830) | `02 §1.2` (Ayıp talebi) |
| Firmanın işlemleri adetledir: "mal dönmedi" kapanışı beyanın ulaşmamış adetlerine, teslim alma ulaşan adetle, ret teslim alınan adetle; B-16 reddedilen adedi taşır | — (hizalama; K-794) | `02 §1.2` ("Mal dönmedi" kapanışı, İade, İade reddi), §9.2 B-16 · `03` 7.1.36 · bu doküman §1.1 (on iki özet) |
| Stok ve hizmet kontenjanı işleme giren adet kadar döner | — (hizalama; K-791) | `02 §4.3` · `03` 4.2.4, 4.2.5 · bu doküman §1.1 (`03 §8.3.2.2`) |
| Onay adımında kutuların hemen üstünde kısa cayma özeti; iki yasal metin ekranda ve e-postada en az on iki punto karşılığı | — (hizalama; K-831, K-832) | `02 §2.2` adım 4, §12.1.7 · `03` 2.10.1.4 · bu doküman §1.1 (`03 §2.4.6`) |
| Yeniden gönderim siparişin ayrıntısındadır; davet yeniden gönderilmez — yol yeni davettir ve yeni davet L-9'a girmez; ulaşmayan firma bildirimi ana sayfa uyarısıdır | — (hizalama; K-759, K-760, K-761) | `02 §6.1.1`, §8.2 L-9, §9.1.6 · `03` 4.1.29, 6.1.1.9, 7.2.29, 7.3.20 · bu doküman §1.1 (yedi özet) |
| Yayındaki yasal metin yayından çekilmez — değişiklik yeni sürümle yapılır | — (hizalama; K-818) | `02 §3.1.6`, §10.1.2 |
| Firma kategorileri elle sıralamaz — kategoriler alfabetik dizilir | — (hizalama; K-805) | `02 §10.1.2` |
| Veri toplayan girişlerin kapısı iki metnin de yayınını bekler | — (hizalama; K-850) | `03` 8.7.1.2 · bu doküman 2.8.3, 3.5.9, 9.16.3, 9.19.3, §1.1 (üç özet) |
| Kargo ücretinin değişikliği üretilen metinlerin sürümünü artırır | — (hizalama; `02 §3.33.3`, YASAL-4) | `03` 8.7.4.1 · bu doküman 6.3.19.3 |
| Üretim yeri dijital üründe de — doluysa — ürün sayfasında görünür | — (hizalama; FORM-7, `02 §3.8.5`) | `10 §2` KP-5 |
| Sipariş sayfası gerçekleşmiş geri ödemeleri tarih, tutar ve yolla taşır | — (hizalama; K-826) | `10 §2` KP-18 · bu doküman §1.1 (`03 §2.6.4`) |
| Ayıp talebinde sözleşmeden dönmenin malı da iade teslim alma adımıyla alınır | — (hizalama; K-808) | `10 §2` KP-47 · bu doküman §1.1 (`03 §1.11.28`, §8.3.2.1) |
| Satış özetinin cirosu onaylanan toplamdır; sonraki geri ödemeler düşülmez | — (hizalama; K-821) | `10 §2` KP-53 |

| Checkpoint'in bulduğu boşluk | Karar | Bu dokümanda |
|---|---|---|
| İçerik liste sayfasının (E-07) sayfa boyu hiçbir kararda yazılı değildi — 5.7.3 sayfa boyu için §2.13.3'e işaret ediyordu, orada içerik listesi için sayı yoktu | K-851 **(öneriyle kaydedildi)** | 2.13.3, 5.7.3 |

Bu dokümanın kendi içindeki hizalamaları — K-849'un devri; üst dokümana dönmez — CP03 raporunun §3.1 ve §3.2'sindedir: kırk üç yerde özet cümle (başlık notu, §2'nin bileşen kuralları ve "Kullanıldığı ekranlar", §3, §4, §6, §7) ekran tanımına hizalandı. Matrisin `03 §3.2.1.8`–§3.2.1.9 satırlarından E-12 çıktı (§1.2'de E-12 46 → 44); `02 §5.9` satırına E-17, E-18 ve E-25 girdi (K-732; §1.2'de üçünün `02` sayısı birer arttı).

> **Vaka:** Bu matris bir referans projede 7 boşluk yakaladı — hiçbiri o ana kadar hiçbir dokümanda adreslenmemiş ama arayüzde cevap gerektiren sorulardı.

---

## 2. Ortak bileşen kütüphanesi

> **Ne yazılır:** Tekrar eden UI kalıpları — durum rozetleri, modal'lar, geri sayım göstergeleri, boş/yükleniyor/hata durumları.
> **Ekran tanımlarından ÖNCE gelir.** Sonradan çıkarılırsa ekranlar tutarsız yazılır.

**Yazım turunun 1. oturumu (2026-10-04, v0.6).** Bölüm tasarım tabanıyla açılır (K-726) ve yirmi bileşeni tanımlar; her bileşen ne gösterdiğini, varyantlarını, davranışını, kullanıldığı ekranları ve kaynağını taşır. Bileşen bir arayüz kalıbının tanımıdır; teknoloji ya da paket seçimi değildir (konvansiyon 15). "Kullanıldığı ekranlar"ın ilk kümesi matristen betikle çıkarıldı — bileşen adını taşıyan matris satırlarının "Ekran" hücresindeki kimlikler (§1.2'nin betikleri) —; ikinci kümesi bileşeni kuran kararın saydığı ekranlardır. Ekran tanımını yazan oturum listeyi tanımın gösterdiği kullanımla aynı PR'da günceller. Matrisin on beş ortak bileşen adının her biri aşağıdaki tabloda bir kimliğe bağlıdır; beş bileşen (OB-12, OB-17…OB-20) matriste ad taşımaz, konu planının saydığı kalıplardır (karar kaydı §10.3 UI2-07) ya da yazımın bulduğudur (OB-20; K-766).

| Bileşen | Matris adı | Ne gösterir | Varyantlar | Kullanıldığı ekranlar | Alt bölüm |
|---|---|---|---|---|---|
| OB-01 Tasarım tabanı | taban | Üç genişlik sınıfını, sınıflara göre düzen ilkelerini, marka renginin yerlerini ve erişilebilirlik tabanını | dar · orta · geniş | Bütün ekranlar | §2.1 |
| OB-02 Çerçeve | çerçeve | Her ekranı saran sabit bölgeleri: vitrinde duyuru şeridi, üst bölüm, menü ve altbilgi; panelde üst satır ve menü | vitrin · sadeleşmiş vitrin · panel | E-01…E-28 (vitrin; E-13 sadeleşmiş) · E-31…E-47, E-49…E-54 (panel) | §2.2 |
| OB-03 Mesaj | mesaj | Hatayı, uyarıyı, bilgiyi ve başarıyı dört yerde, simge ve metinle | alan mesajı · yerinde kalıcı mesaj · bir kez söylenen mesaj · kısa süreli bildirim | Form ya da işlem taşıyan bütün ekranlar | §2.3 |
| OB-04 Onay | onay | Geri alınamaz ya da sonucu sayıyla bildirilen işlemin son adımını | yöneticinin penceresi · müşterinin son adımı · "geri alınamaz" cümlesi olmayan ayar onayı | E-17, E-18, E-25 · E-33, E-37, E-40, E-41, E-44, E-45, E-46, E-49 | §2.4 |
| OB-05 Rozet ve işaretler | rozet | Durumu, kalem kaydını ve koşulu süren panel işaretini metinli bir etiketle | durum rozeti · kalem kaydı · panel işareti · vitrin işareti | E-01, E-02, E-03, E-04, E-05, E-08, E-12, E-16, E-19, E-27 · E-31, E-32, E-33, E-36, E-37, E-38, E-39, E-40, E-41, E-49 | §2.5 |
| OB-06 Sayaç ve süre göstergeleri | süre | Bekleyen işlerin sayısını, işleyen sürenin kalanını ve eşiğe kalan tutarı | bekleyen iş sayacı · kalan süre · müşteriye görünen süre · eşiğe kalan tutar | E-04, E-12, E-13, E-14, E-16, E-17, E-18, E-20, E-25 · E-31, E-36, E-37, E-40, E-49, E-50 | §2.6 |
| OB-07 Boş, yükleniyor ve hata hâlleri | boş | İçeriği olmayan, içeriği beklenen ve beklenmeyen bir hatayla açılamayan bölgeyi | boş · yükleniyor · beklenmeyen hata (üç hâl) | Bütün ekranlar | §2.7 |
| OB-08 Satış kapalı hâli | satış-kapalı | Satış kapısının kapalı olduğunu vitrinde ve panelde | vitrin · panel · veri toplayan girişlerin kapısı | E-04, E-10, E-12, E-13, E-20, E-22 · E-31, E-44, E-45, E-46, E-47 | §2.8 |
| OB-09 "Taslak" bandı ve yönetici şeridi | taslak | Giriş yapmış yöneticiye vitrinde panele dönüş yolunu ve önizlenen kaydın taslak olduğunu | yönetici şeridi · "Taslak" bandı · "Taslak" etiketi | E-01…E-28 (şerit) · E-04, E-08 (band) · E-09, E-10 ve duyuru şeridi (etiket) · E-33, E-41 (önizlemeye çıkış) | §2.9 |
| OB-10 Eşzamanlı düzenleme uyarısı | eşzamanlı | Kaydın ya da siparişin, kullanıcı ekrandayken başkasınca değiştiğini | kayıt · sipariş | E-16, E-17, E-18 · E-33, E-35, E-37, E-41…E-47 | §2.10 |
| OB-11 Ürün kartı | kart | Bir ürünü ya da içerik kaydını listede tek kartla | ürün kartı · indirimli ürün kartı · tükenmiş ürün kartı · içerik kartı | E-01, E-02, E-03, E-07, E-08 | §2.11 |
| OB-12 Form alanı ve form düzeni | — | Etiketli alanı, zorunluluğu, alan mesajını ve kaydetme düğmesini | tek sütun · bölümlü form | Form taşıyan bütün ekranlar | §2.12.1 |
| OB-13 Adres formu | adres | Teslimat ve fatura adresinin alanlarını | teslimat · fatura · defter kaydı · panelde düzeltme | E-13, E-26 · E-37, E-40 | §2.12.2 |
| OB-14 IBAN alanı | IBAN | Havale hattında geri ödemenin gideceği IBAN'ı | beyanla giriş · istekle açılan alan · panelde salt okunur | E-16, E-17, E-18 · E-31, E-36, E-37 | §2.12.3 |
| OB-15 Sebep seçimi | sebep | Kapalı listeden seçilen sebebi | firma iptali · durum düzeltmesi | E-37 | §2.12.4 |
| OB-16 Tarih alanı | tarih | Geçmişe dönük girilebilen, ileri tarih kabul etmeyen tarihi ve tarih aralığını | olay tarihi · sıra sorusu · tarih aralığı | E-33, E-35, E-37, E-41, E-51, E-52, E-53 | §2.12.5 |
| OB-17 Kupon alanı | — | Ödeme adımında kupon kodunun girildiği ve uygulanan kodun göründüğü satırı | kapalı · açık · uygulanmış · L-6 ile kapanmış | E-13 | §2.12.6 |
| OB-18 Onay kutuları | — | Sipariş onayının kutularını | iki kutu · dijital kalem kutusu · hizmet kalemi kutusu · sipariş sayfasındaki kayıt | E-13, E-16 | §2.12.7 |
| OB-19 Görsel ve dosya yükleme | — | Kayda yüklenen görselleri ve dijital ürünün dosyasını | galeri · tek görsel · dijital dosya | E-33, E-41, E-43 | §2.12.8 |
| OB-20 Liste ve tablo | — | Kayıtların listesini, aramasını, süzgecini ve sayfalarını | ürün ızgarası · içerik listesi · panel tablosu ve kart listesi | E-02, E-03, E-07, E-27 · E-32, E-33, E-35, E-36, E-38, E-40, E-41, E-49, E-51, E-52 | §2.13 |

### 2.1 Tasarım tabanı (OB-01)

Tasarım tabanı bir bileşen değil, bütün bileşenlerin ve ekranların uyduğu dört ilke kümesidir (K-726).

**2.1.1 Üç genişlik sınıfı vardır: dar, orta ve geniş** (K-740). **Dar** sınıf en dar desteklenen genişlikten (P-42) 767 CSS pikseline kadardır — telefon; **orta** sınıf 768–1023 arasıdır — dik tutulan tablet ve küçük pencere; **geniş** sınıf 1024 ve üstüdür — yatay tablet, dizüstü ve masaüstü. Dördüncü bir sınıf yoktur: geniş sınıfta içerik sayfanın ortasında sınırlı bir genişlikte durur ve ekran büyüdükçe yayılmaz. Yatay tutulan telefon orta sınıfın düzenini görür. P-42'nin altında düzenin bozulması kabuldür (`02 §3.34.4`). Sınırlar bu dokümanın tasarım sabitidir; nasıl uygulandıkları Teknik Mimari'nin işidir.

**2.1.2 Vitrin dar sınıftan, panel geniş sınıftan başlayarak tasarlanır; iki tarafta da hiçbir içerik ve işlev bir sınıfta gizlenmez — yalnız yerleşimi değişir** (K-741; `02 §3.34.2`, §10.1.4).

| Sınıf | Vitrin | Panel |
|---|---|---|
| Dar | Tek sütun · menü, arama ve sosyal bağlantılar açılır menüde · ürün listesi iki sütun · süzgeçler açılır bölümde | Menü açılır menüdür · tablo listeler kart listesine döner (§2.13.4) · formlar tek sütun · onay pencereleri tam ekran açılır |
| Orta | Ürün listesi üç sütun | Yan menü daralır · tablolar ikincil sütunlarını satırın altına alır |
| Geniş | Ürün listesi dört sütun · süzgeçler listenin yanında · ürün sayfası, sepet, ödeme adımı, İletişim sayfası ve sipariş sayfası iki sütun (içerik ve yan sütun); hesap ekranlarında iç gezinme solda — sütunlar ekranın "Responsive notları"ndadır | Sabit yan menü · tablo listeler |

Zamana duyarlı beş iş — kargoya verme, havale onayı, hizmet tamamlama, iptal, teslim işareti — dar sınıfta sayaçtan en çok üç adımda yapılır: sayaç → liste → sipariş (K-741). %200 yakınlaştırma ayrı bir düzen değildir; bir alt sınıfın düzenini verir (K-740).

**2.1.3 Marka rengi vitrinde yalnız dolu zemin olarak kullanılır; yazı, ince çizgi ve simge rengi olarak kullanılmaz** (K-742). Yerleri: ekranın birincil eylem düğmesi — ekran başına bir tane · duyuru şeridinin zemini · sepetteki kalem sayısı rozeti · etkin menü öğesinin ve etkin sekmenin kalın işareti · site simgesinin zemini (`02 §3.29.4`). Üstündeki yazıyı sistem, kontrast oranı yüksek olan taraf olarak siyah ya da beyaz seçer (`02 §3.29.5`). **Kullanılmadığı yerler:** bağlantı ve gövde metni, başlıklar, odak göstergesi, form alanlarının kenarı, ikincil düğmeler, anlam renkleri (hata, uyarı, başarı, "Tükendi", indirim), altbilginin yasal bloğu ve panelin tamamı (`02 §3.29.1`). Renk seçilmemişse ürünün varsayılan rengi aynı yerlere uygulanır. E-postadaki yeri Entegrasyon Spesifikasyonu'nun işidir.

**2.1.4 Erişilebilirlik tabanı bileşenlere şöyle yansır.** Taban ve hedef `02 §3.34.5` ile §12.4.1'dedir; uyumluluk beyanı verilmez ve Kontrol Listesi'nin maddeleri Doğrulama Protokolü'nde eşlenir. Bu doküman tabanın test edilen yedi kuralını ve WCAG 2.2'nin iki ölçütünü bileşenlere bağlar; yeni bir erişilebilirlik kuralı koymaz.

| Kural (`02 §3.34.5`) | Bileşendeki karşılığı |
|---|---|
| (1) Yeterli kontrast | Marka rengi yalnız dolu zemindir ve üstündeki yazıyı sistem seçer (2.1.3) |
| (2) Her görselin alternatif metni | OB-19 alternatif metni alır, boşsa sistem üretir; OB-11 kartın görseli aynı metni taşır (`02 §3.11.4`) |
| (3) Klavyeyle tam gezinme | Her bileşenin her eylemi klavyeyle yapılır; onay penceresinde odak "Vazgeç"tedir (2.4.4), hata özetinden sonra odak ilk hatalı alandadır (2.3.2) |
| (4) Görünür odak göstergesi | Odak göstergesi marka renginden bağımsızdır (2.1.3) |
| (5) Etiketli form alanları | OB-12: her alan görünür etiket taşır; alan mesajı etikete bağlıdır (2.12.1.1) |
| (6) Anlam yalnız renkle taşınmaz | OB-03 her mesajda simge ve metin, OB-05 her rozette metin taşır (`02 §6.1.6`) |
| (7) %200 yakınlaştırmada içerik kaybı ve yatay kaydırma olmaz | Yakınlaştırma bir alt sınıfın düzenini verir (2.1.1); OB-20 tabloyu yatay kaydırmaz, karta çevirir (2.13.4) |
| Tutarlı Yardım (WCAG 2.2 — 3.2.6) | İletişim bilgisi ve "İletişim" bağlantısı her vitrin sayfasında aynı yerdedir: altbilginin kimlik bloğu ve onun E-10'a götüren "İletişim" başlığı — ödeme adımı dahil —, menünün bulunduğu sayfalarda ayrıca menünün son öğesi (2.2.5, 2.2.3; K-842) |
| Tekrarlı Giriş (WCAG 2.2 — 3.3.7) | Fatura adresi — teslimat adresi olan siparişte — teslimat adresiyle aynı gelir (2.12.2.2); girişten dönen müşterinin ödeme adımında yazdıkları durur (§3.6.2); üyenin formları ön dolu gelir |

*Kullanıldığı ekranlar:* bütün ekranlar; matriste E-43 (marka renginin örneği). *Kaynak: `02 §3` girişi, §3.29.1, §3.29.4, §3.29.5, §3.34.1, §3.34.2, §3.34.4, §3.34.5, §6.1.6, §10.1.4, §12.4.1, §11 (envantere girmeyenler) · `03 §0.1.4`, §3.1.6, §3.5.4.9 · `10 §2` KP-69, KP-71 · K-726, K-740, K-741, K-742, K-842 · devir: K-262, K-391, K-463, K-625.*

### 2.2 Çerçeve (OB-02)

**Ne gösterir.** Ekranın içeriğini saran ve ekrandan ekrana değişmeyen bölgeleri. Üç varyantı vardır: vitrin çerçevesi, ödeme adımının sadeleşmiş vitrin çerçevesi ve panel çerçevesi. Bölgelerin götürdüğü yerler §3.1 ve §3.2'dedir.

**2.2.1 Vitrinin her sayfası — ödeme adımı dışında (2.2.7) — yukarıdan aşağıya beş bölge taşır: duyuru şeridi (yayındaysa) · üst bölüm · menü · içerik · altbilgi** (K-746). Giriş yapmış yöneticinin tarayıcısında duyuru şeridinin üstüne yönetici şeridi eklenir (§2.9).

**2.2.2 Duyuru şeridi** tek satırlık metin ve isteğe bağlı bağlantıdır; ziyaretçiye yalnız duyuru Yayında'yken ve — tarihleri girilmişse — aralığındayken görünür (`02 §3.27.21`; Z-23); giriş yapmış yönetici taslak duyuruyu şeritte "Taslak" etiketiyle görür (2.9.3; `02 §3.27.25`). Duyuru yoksa bölge de yoktur.

**2.2.3 Üst bölüm ve menü.** Üst bölümde solda logo — yoksa marka adı, o da girilmemişse işletme adı, o da yoksa alan adı (`02 §3.29.2`, §3.29.3; K-1649) —, ortada ürün araması, sağda hesap alanı ve kalem sayısını gösteren sepet durur. Hesap alanı ziyaretçiye "Giriş yap"ı ve "Sipariş takibi"ni, üyeye adını ve altında "Hesabım", "Siparişlerim" ve "Çıkış"ı gösterir. Sosyal medya ve WhatsApp bağlantıları üst bölümün ince bir satırında ve altbilgidedir; ekranda yüzen bir WhatsApp düğmesi ve sohbet penceresi yoktur (`02 §3.27.12`, §3.32.9). **Menünün sırası ana sayfa düzenini izler:** mağaza öncelikli düzende "Ürünler" önce, içerik tipleri — Hizmetlerimiz, Referanslarımız, Hakkımızda, SSS — sonra; tanıtım öncelikli düzende içerik tipleri önce — Hakkımızda başta —, "Ürünler" sonra; "menüde göster" işaretli genel sayfalar ardından gelir, İletişim her zaman sondadır. Kategoriler tek bir "Ürünler" öğesinin altında açılır: birinci seviye kategoriler ve altlarında ikinci ve üçüncü seviye — her seviyede adlarının alfabetik sırasıyla (K-805). Menüye sığmayan öğeler "Diğer" altında toplanır. Görünmeyen öğelerin kuralı `02 §3.28.4` ve §3.28.6'dadır; adlar firmanın değiştirdiği adlardır (K-746).

**2.2.4 Dar sınıfta** menü, arama ve sosyal bağlantılar açılır menüye girer; logo, sepet ve menü düğmesi üst bölümde kalır. Açılır menüde üç seviyeli kategori ağacı katlanarak açılır. Çok uzun marka adı tek satırda kesilir; tam adı sekme başlığında ve altbilgide okunur (K-746).

**2.2.5 Altbilgi firmanın yasal kimlik ve iletişim bilgilerinin tam setini "İletişim" başlığı altında taşır** (K-747). Başlık İletişim sayfasına (E-10) götüren bağlantıdır ve her vitrin sayfasında — ödeme adımı dahil — aynı yerde durur (`02 §3.34.5`; K-842). Blok firma tipinin zorunlu setini eksiltmeden ve doluysa isteğe bağlı alanlarıyla gösterir — setin içeriği `02 §3.1.3`'tedir —; bir bağlantının arkasına saklanmaz ve dar sınıfta da katlanmaz. **ETBİS doğrulama bandı** bloğun hemen yanında — dar sınıfta hemen altında — durur ve doğrulama sayfasına götürür; alan boşsa band da yeri de yoktur (`02 §3.1.4`). Altbilginin öteki bölümleri: genel sayfalar (`02 §3.28.5`) · yasal bağlantılar — aydınlatma metni, çerez politikası, "İşlem rehberi" (`02 §3.24.8`, §3.33.5) · sosyal medya ve WhatsApp bağlantıları · en altta, firma kapatmadıysa, platform imzası (`02 §3.29.6`). Çerez onay bandı yoktur (`02 §3.33.5`). Uzun unvan ve adres satır kırar, kesilmez.

**2.2.6 Altbilgi hiçbir vitrin ekranında kaldırılmaz ve kısaltılmaz** — sepet, ödeme adımı, sipariş teyit ekranı, giriş ve kayıt, sipariş sayfası ve "sayfa bulunamadı" dahil (K-747).

**2.2.7 Sadeleşmiş vitrin çerçevesi yalnız ödeme adımındadır (E-13):** üst bölüm logo ya da marka adı ile "Sepete dön"ü taşır; menü, arama ve duyuru şeridi yoktur; altbilgi eksiksiz kalır (K-757).

**2.2.8 Panel çerçevesi üst satır ve menüden oluşur** (K-749). Üst satır her panel ekranında üç şey taşır: satış durumu göstergesi ("Satış açık" ya da "Satış kapalı") · "Siteyi görüntüle" · yöneticinin adı ve altında "Hesabım" ile "Çıkış". Menü sekiz girişlidir; girişleri ve götürdükleri ekranlar §3.2'dedir. Geniş sınıfta menü solda sabittir ve grupları açıktır; orta sınıfta daralır; dar sınıfta açılır menüdür, gruplar katlanır ve etkin grup açık gelir. Menüde sayaç yinelenmez: Siparişler ve Talepler girişleri bekleyen iş varken yalnız bir işaret taşır — işaretin metni "Bekleyen iş"tir (K-1621); sayılar ana sayfadadır (2.6.1). Uzun yönetici adı üst satırda kesilir. Panelde kimlik bloğu, ETBİS bandı ve marka rengi yoktur (2.1.3; K-747).

**2.2.9 Çerçevesi olmayan panel ekranları.** Panel girişi ve şifre sıfırlama (E-29) ile yönetici daveti kabul ekranı (E-30) oturumdan önce açılır; panel menüsünü ve üst satırını taşımaz, yalnız ürünün panel görünümünde bir başlık taşır. E-54'ün bağlantıyla açılan iki adımı da böyledir (§3.5). Sayfa düzeyindeki beklenmeyen hata sayfası da bu ekranlarda çerçevesiz, yalnız panel başlığıyla çıkar (2.7.3.2).

*Kullanıldığı ekranlar:* vitrin çerçevesi E-01…E-12 ve E-14…E-28; sadeleşmiş E-13; panel çerçevesi E-31…E-47 ve E-49…E-53, E-54'ün yeniden doğrulama adımı. Matriste: E-01, E-02, E-03, E-04, E-07…E-13, E-16, E-22, E-31, E-34, E-36, E-37, E-41…E-44. *Kaynak: `02 §3.1.3`, §3.1.4, §3.24.8, §3.27.12, §3.27.21, §3.27.22, §3.28.4–§3.28.6, §3.29.2, §3.29.3, §3.29.6, §3.32.9, §3.33.5 · `03 §2.1.1`, §2.1.2, §2.2.2, §2.2.6, §4.1.26 · `10 §2` KP-1, KP-2, KP-35, KP-36 · park satırı K-14 · K-574 · K-746, K-747, K-749, K-757, K-805, K-842 · devir: K-248, K-249, K-541, K-574, K-626, K-627.*

### 2.3 Mesaj (OB-03)

**Ne gösterir.** Hatayı, uyarıyı, bilgiyi ve başarıyı. Her mesaj simge ile metin taşır; anlam yalnız renkle taşınmaz (`02 §6.1.6`) ve anlam renkleri marka renginden bağımsızdır (2.1.3).

**2.3.1 Mesaj dört yerde görünür** (K-743):

| # | Yer | Nerede durur | Ne için |
|---|---|---|---|
| 2.3.1.1 | **Alan mesajı** | Hatalı alanın hemen altında, alanın etiketine bağlı | Form alanının doğrulama hatası |
| 2.3.1.2 | **Yerinde kalıcı mesaj** | İlgili satırın ya da bölümün içinde, koşul sürdükçe | Sepet satırındaki "Tükendi" ve fiyat değişimi, ödeme adımındaki özet farkı, teslimat yapılmayan il, panelde engellenen işlemin sebebi, nötr limit mesajı, işlem düzeyindeki beklenmeyen hata |
| 2.3.1.3 | **Bir kez söylenen mesaj** | İçerik alanının başında, kapatılabilen bir kutu; görüldükten sonra yinelenmez ve sayfa yenilenince geri gelmez | Sepet birleşmesi (`02 §3.16.4`), sepetten çıkan kalem (`03 §2.3.5`), ödeme yöntemi kalmadığı için sepete dönüş (`03 §10.1.1.1`; 5.12.15) |
| 2.3.1.4 | **Kısa süreli bildirim** | Ekranın kenarında, 6 saniye sonra kendiliğinden kaybolan satır (K-1621) | Yalnız sonucu ekranda zaten görünen küçük başarılar: sepete eklendi, kaydedildi |

**2.3.2 Form gönderilince** hatalı alanlar birlikte işaretlenir, formun başında hata sayısını söyleyen bir özet çıkar ve odak ilk hatalı alana gider; yazılanlar silinmez. Her alan kendi mesajını taşır (K-743).

**2.3.3 Panelin engel mesajı** işlemin başlatıldığı yerde, yerinde kalıcı mesaj olarak çıkar; sebebi, varsa engelleyen kayıtların sayısını ve çıkış yolunu söyler ("önce taslağa alın") — pencere açmaz (K-743). Yayın kapısını bozan işlem (`03 §1.8.2`), kural dışı değerin reddi ve yapılamayan durum düzeltmesi bu biçimdedir.

**2.3.4 Hata, uyarı ve geri alınamaz bir işlemin sonucu kısa süreli bildirimle verilmez;** sipariş, beyan ve talep gibi sonuçlar kendi teyit ekranında ya da sayfada kalıcı durur (K-743).

**2.3.5 Nötr limit mesajı** engellenen işlemin düğmesinin yanında, yerinde kalıcı mesaj olarak çıkar; metni ve söylemedikleri `02 §6.1.5`'tedir. Hangi limitin hangi formda işlediği §7.3'tedir — 7.3.3.

**2.3.6 Beklenmeyen hatanın mesajı** üç hâliyle §2.7.3'tedir.

*Varyantlar:* dört yer × dört anlam (hata, uyarı, bilgi, başarı); kısa süreli bildirim yalnız başarıdır. *Kullanıldığı ekranlar:* form ya da işlem taşıyan bütün ekranlar. Matriste: E-04, E-10, E-12, E-13, E-15, E-20, E-22…E-25, E-29, E-30, E-32…E-37, E-41, E-45, E-46, E-49. Ekrana özgü mesajın metni ve koşulu ekranın tanımındadır. *Kaynak: `02 §3.16.4`, §6 girişi, §6.1.5, §6.1.6, §6.6 · `03 §2.3.5`, §2.3.6, §3.1.5, §3.1.6, §1.8.2 · `10 §2` KP-72, KP-76 · K-743 · devir: K-125, K-329, K-395, K-538, K-554, K-566, K-584, K-600, K-602, K-653, K-654, K-659, K-674, K-703 (kalıp burada; her birinin metni ekranının tanımında — §5, §9).*

### 2.4 Onay (OB-04)

**Ne gösterir.** Geri alınamaz ya da sonucu sayıyla bildirilen bir işlemin son adımını. Onayın tek anatomisi vardır; yönetici onu pencerede, müşteri işlemin kendi ekranının son adımında görür (K-744).

**2.4.1 Anatomi:** işlemin adı · sonucu söyleyen tek cümle — sayı taşıyan onayda sayıyla · geri alınamaz işlemde "Bu işlem geri alınamaz" · iki düğme: işlemin adını taşıyan onay düğmesi ("Kargoya ver", "Siparişi iptal et" — "Evet" ya da "Tamam" değil) ve "Vazgeç" (K-744).

**2.4.2 Onay isteyen işlemler kaynakta sayılıdır; bu doküman listeye ekleme yapmaz.**

| # | Varyant | İşlemler | Liste nerede |
|---|---|---|---|
| 2.4.2.1 | Yöneticinin penceresi — geri alınamaz | `03 §1.6.1`'in sekiz işlemi — yedisi siparişe dokunur: havale "ödendi" işareti · kargoya verme ve yeniden gönderim · firma iptali · geri ödemenin işlenmesi · kart hattında karta para gönderen kalem çıkarma · iade reddi · başka kanaldan gelen cayma ya da gecikme feshi bildiriminin kaydı · üye hesabının talep üzerine silinmesi | `02 §5.9` · `03 §1.6.1.1`–§1.6.1.8 |
| 2.4.2.2 | Yöneticinin penceresi — geri alınamaz, `03 §1.6.1`'in dışında | Ürünün ya da varyantın kalıcı silinmesi · kurumsal içerik kaydının silinmesi · yöneticinin kaldırılması | `02 §3.7.7`, §3.27.27, §10.2.2 · `03 §8.1.9`, §8.6.1.7, §8.8.5 |
| 2.4.2.3 | Yöneticinin penceresi — "geri alınamaz" cümlesi olmadan | Geri alınabilen ama sonucu sayıyla bildirilen dört ayar değişikliği: havale IBAN'ının değişmesi · havalenin kapatılması · iade adresinin değişmesi · satışın geçici kapatılması | `03 §8.7.3.2`, §8.7.3.3, §8.7.4.5, §8.7.5.1 · K-744, K-752 |
| 2.4.2.4 | Müşterinin son adımı | Dört işlem: siparişin ya da kalemin iptali · gecikme nedeniyle fesih · cayma beyanı · hesabın silinmesi | `02 §5.9` · `03 §1.6.1` · K-732 |

**2.4.3 Sayı ve uyarı taşıyan onaylar** sonucu sayıyla söyler; sayının ne olduğu kaynaktadır: kalıcı silmede açık sipariş sayısı (`03 §8.1.9`) · yönetici kaldırmada geçersizleşecek davet sayısı (`03 §8.8.5`) · IBAN değişikliğinde ve havalenin kapatılmasında ödemesi beklenen havale siparişi sayısı (`03 §8.7.3.2`, §8.7.3.3) · iade adresi değişikliğinde "iade malı bekleniyor" kalem sayısı (`03 §8.7.4.5`) · satışın geçici kapatılmasında açık siparişlerin etkilenmeyeceği (K-752). Onaydan önce gösterilen uyarılar: "stokta bulunamadı" sebebinde yasal uyarı (`02 §7.2.4`) · dijital kalemli siparişte "ödendi" işaretinin düzeltilemeyeceği (`03 §1.6.1.1`) · pencere dışı ya da istisnalı kalemde cayma kaydının ayrıca onayı (`03 §1.11.34`) · Z-10 ya da Z-39 aşılmışsa firma iptalinde ve gecikme feshinin kaydında kanuni faiz uyarısı (`03 §8.3.1.1`) · başka kanaldan gelen bildirimin kaydında ve "müşteriyle anlaşıldı" iptalinde teyit hatırlatması (K-607). Uyarıların metni K-798'de, onay cümleleri K-797'dedir; ekrandaki yerleri 9.9.15, 9.9.19 ve 9.9.20'dedir. Dört ayar onayının ve yönetici kaldırmanın cümleleri K-814'tedir (9.16.7, 9.17.7, 9.17.8, 9.18.10, 9.20.10).

**2.4.4 Yöneticinin penceresi.** Açıldığında — betiksiz yolda onay hâli (`07 §2.2.4`) gösterildiğinde de — odak "Vazgeç"tedir; pencerenin dışına dokunmak ve pencereyi kapatmak vazgeçmektir; yazarak teyit ve ikinci pencere yoktur. Sebep, tarih ve tutar gibi girdiler pencerede değil işlemin formunda alınır (OB-15, OB-16); pencere formun son adımıdır. Dar sınıfta pencere tam ekran açılır (2.1.2). Pencere açıkken sipariş başkasınca değiştiyse işlem uygulanmaz ve eşzamanlı düzenleme uyarısı çıkar (§2.10) (K-744).

**2.4.5 Müşterinin son adımı.** Aynı içerik sayfanın içindedir, pencere değildir: neyin iptal edildiği ya da hangi kalemden cayıldığı, sonuç cümlesi, onay düğmesi ve sipariş sayfasına dönen "Vazgeç" — hesap silmede "Vazgeç" hesap ekranında kalır (5.25.13). Vazgeçirme metni, bekleme, ek soru ve ikinci kanal yoktur; onay iptal, fesih ve cayma hakkının kullanımını zorlaştırmaz (K-732, K-744).

**2.4.6 Onay verildikten sonra** düğme işlem bitene kadar ikinci kez basılamaz (2.7.2). Sonucu belirsiz kalan onayın hâli §2.7.3.3'tedir. Sistemin iptalde kendiliğinden başlattığı kart iadesi onay istemez (`02 §5.9`); "e-posta ulaşmadı" işaretli e-postanın yeniden gönderilmesi de istemez (K-759). Panel "geri al" düğmesi sunmaz (`02 §7.6.1`).

*Kullanıldığı ekranlar:* müşterinin son adımı E-17, E-18, E-25 (E-16 işlemleri bu ekranlara açar); yöneticinin penceresi E-33, E-37, E-40, E-41, E-44, E-45, E-46, E-49 — ürün listesinde (E-32) satır işlemi yoktur, kalıcı silme ürün formundadır (K-802). Matriste ayrıca E-24 ve E-27 (hesap silmenin ve müşteri iptalinin komşu satırları). *Kaynak: `02 §3.7.7`, §3.27.27, §5.9, §7.2.4, §7.6.1, §7.6.4, §10.2.2 · `03 §1.6.1`, §1.11.15, §1.11.16, §1.11.19, §1.11.21, §1.11.22, §1.11.29, §1.11.31, §1.11.34, §1.11.41, §8.1.9, §8.6.1.7, §8.7.3.2, §8.7.3.3, §8.7.4.5, §8.7.5.1, §8.8.5 · `10 §2` KP-47 · K-732, K-744, K-752, K-759, K-797, K-798, K-802, K-814 · devir: K-225, K-537, K-606, K-609, K-655, K-656, K-662, K-663, K-664, K-665, K-677, K-709, K-715 (kalıp burada; onay cümleleri ekranının tanımında).*

### 2.5 Rozet ve işaretler (OB-05)

**Ne gösterir.** Bir kaydın durumunu, kalemin kaydını ve koşulu süren işareti kısa, metinli bir etiketle. Rozet her zaman metin taşır; renk yalnız yardımcıdır (`02 §6.1.6`). Adlar konvansiyon 8'e uyar.

**2.5.1 Durum rozetleri** — adlar kaynakla birebirdir:

| # | Rozet ailesi | Değerler | Nerede görünür | Kaynak |
|---|---|---|---|---|
| 2.5.1.1 | Sipariş durumu (sevkiyat ekseni) | Alındı · Hazırlanıyor · Kargoya verildi · Teslim edildi · Teslim edilemedi · İptal edildi | E-16, E-27 · E-36, E-37, E-40 (bağlı siparişler — 9.12.6) | `02 §5.4` |
| 2.5.1.2 | Ödeme durumu (ödeme ekseni) | Bekliyor · Ödendi · Başarısız · Kısmen geri ödendi · Geri ödendi | E-16, E-27 · E-36, E-37, E-40 (bağlı siparişler — 9.12.6) | `02 §5.5` |
| 2.5.1.3 | Ürün ve varyantın yayın durumu | Taslak · Yayında · Arşiv | E-32, E-33 · E-41 (ilgili ürünler — 9.13.4) | `02 §5.1` |
| 2.5.1.4 | Kurumsal içeriğin yayın durumu | Taslak · Yayında | E-41 | `02 §5.2` |
| 2.5.1.5 | Ayıp talebinin durumu | Açık · Çözüldü | E-16, E-19 · E-37, E-38 | `02 §5.10` |
| 2.5.1.6 | İletişim talebinin durumu | Açık · Kapatıldı | E-38, E-39 | `02 §5.13` |

Siparişin iki ekseni her yerde **iki ayrı rozetle**, yan yana gösterilir; tek rozete indirilmez (`02 §5.3.1`; K-777). İki durumda rozet saklı değerin adını değil durumun anlamını yazar, saklı değer değişmez (K-1647 (3), (4)): ödenmeden iptal edilen siparişte (İptal edildi + Başarısız) ödeme rozeti **"Ödenmedi"**; fiziksel malı hiç kargolanmadan Teslim edildi'ye kapanan siparişte — kargo bilgisi yok, teslim işaretli fiziksel kalemi yok — sevkiyat rozeti **"Kargolanmadan kapandı"**; o siparişte kargo bilgisini düzeltme ve iade malını teslim alma işlemleri sunulmaz. Hesabın ve davetin durum makinesi yoktur (`02 §5.12.1`; `03 §1.10.7`): doğrulanmamış kayıt ve davetin geçerliliği rozet değil, ekranın kendi satır metnidir.

**2.5.2 Kalem kayıtları** sipariş kaleminin satırında kaydın adıyla görünür — iptal kaydı, çıkarma kaydı, gecikme feshi, cayma beyanı, iade teslim alma, iade reddi, "mal dönmedi" kapanışı, IBAN isteği, ayıp talebi, teslim işareti; liste ve her kaydın doğduğu an `02 §5.8` ile `03 §1.7.1`'dedir. Kalem ayrı bir durum rozeti taşımaz.

**2.5.3 Panel işaretleri** bir durum değildir: doğuran koşul sürdükçe görünür ve koşul kalkınca kalkar. Yedi işaretin düştüğü ve kalktığı an `03 §1.7.3`'tedir; işaret metinlidir.

| # | İşaret | Sipariş listesinde (E-36) | Sipariş ayrıntısında (E-37) | Başka yerde |
|---|---|---|---|---|
| 2.5.3.1 | "e-posta ulaşmadı" | Satırda | Altında ulaşmayan e-postalar tek tek — bildirimin adı, ilk gönderim tarihi, gittiği adres — ve her satırda "Yeniden gönder"; birden çok satır varsa "Hepsini yeniden gönder" | Ana sayfanın uyarılarında sayısını söyleyen satır (E-31) · ayıp talebinin bildiriminde talebin satırında (E-38; sipariş ayrıntısının ayıp talepleri bölümünde de — 9.9.7) · davet satırında, yeniden gönder düğmesi olmadan (E-49) |
| 2.5.3.2 | "ödeme sonucu alınamadı" | Satırda | Siparişin işaretleri arasında | — |
| 2.5.3.3 | "geri ödeme gerçekleşmedi" | Satırda | Siparişin işaretleri arasında; yeniden deneme ve havale yolunu açma işlemleri yanında (`03 §1.11.32`) | Ana sayfanın uyarılarında (E-31) · "iade ve geri ödeme bekleyen" sayacında |
| 2.5.3.4 | "IBAN bekleniyor" | — | Kalemde — geç gelen ödemenin geri ödemesinde siparişte (`02 §7.2.8`) | Ana sayfanın "Müşteriden beklenenler" bölümünde liste (E-31; 2.6.2) |
| 2.5.3.5 | "iade malı bekleniyor" | — | Kalemde | — |
| 2.5.3.6 | "e-posta düzeltildi" | Satırda | Siparişin işaretleri arasında; adresler e-posta geçmişinde (`03 §8.4.9`) | — |
| 2.5.3.7 | "geri ödeme sonucu bekleniyor" | Satırda | Siparişin işaretleri arasında; uyarısı ve "Gerçekleşmedi olarak işaretle" yanında — yeniden deneme ve havale yolu sunulmaz (`03 §1.11.32`; K-940) | Ana sayfanın uyarılarında (E-31) · "iade ve geri ödeme bekleyen" sayacında |

**2.5.4 "E-posta ulaşmadı" işaretinin davranışı** (K-759, K-760, K-761). Yeniden gönderilebilenlerin kümesi işareti düşüren müşteri bildirimlerinin — B-1…B-16 — kümesidir (`02 §9.1.6`); yönetici davetinin satırı işareti taşır ama yeniden gönderilmez, yolu yeni davettir (9.20.4, 9.20.9). Başarılı gönderimde satır listeden düşer, son satır düşünce işaret kalkar; gönderim yine başarısızsa satır kalır ve yerinde kalıcı mesaj bunu söyler. Gönderim sürerken düğme ikinci kez basılamaz. Gönderim iş kuyruğundadır: sonuç isteğin yanıtında değil, sayfanın sonraki gösteriminde okunur (`05 §4.4.3`, §5.1.4). Sipariş ayrıntısı, adres yanlışsa yolun e-posta düzeltmesi olduğunu hatırlatır (`02 §10.4.11`). Firmaya giden bildirim (F-1…F-4) satıra işaret düşürmez ve yeniden gönderilmez; ana sayfada "firma bildirimleri ulaşmıyor" uyarısı çıkar (2.5.5). İletişim talebinin satırı işaret taşımaz. Siparişler arası toplu yeniden gönderim yoktur. İşaret "e-posta düzeltildi" ile birlikte durduğunda ikisi ayrı ayrı okunur.

**2.5.5 Panel ana sayfasının uyarıları** rozet değil, çözüleceği ekrana götüren satırlardır (E-31'in "Uyarılar" bölümü — K-750): satışın kapalı olduğu ve sebebi (§2.8) · kanal uyarısı (`02 §6.1.1`) · "firma bildirimleri ulaşmıyor" uyarısı — bildirimlerin gittiği adresi gösterir (K-760) · "e-posta ulaşmadı" işaretli siparişlerin sayısını söyleyen satır (K-761) · kart iadesinin gerçekleşmediği uyarısı (`03 §8.3.3.4`) · kart iadesinin sonucunun sağlayıcıdan beklendiği uyarısı — iade sağlayıcıda gerçekleşmiş olabilir, önce sağlayıcının panelinde bakılır (`03 §8.3.3.4`; K-940). Uyarının götürdüğü yer §3.4'tedir; koşul kalkınca uyarı kalkar.

**2.5.6 Vitrin işaretleri:** "Tükendi" — üründe, varyantta ve sepet satırında (`02 §3.6.3`, §3.6.4) · indirim işareti — referans fiyat ve indirimin tarihleriyle (`02 §3.9.2`; §2.11) · sepet satırındaki fiyat değişimi mesajı bir işaret değil, yerinde kalıcı mesajdır (2.3.1.2) · arşivlenmiş ürün sayfasının "Bu ürün artık satılmıyor" bilgisi metinli bir durum bilgisidir, yayın durumu rozeti değildir (E-05; `02 §3.7.6`). Vitrinde yayın durumu rozeti gösterilmez; taslak kaydı yalnız yönetici, "Taslak" bandı ya da etiketiyle görür (§2.9).

*Kullanıldığı ekranlar:* E-01, E-02, E-03 (ürün kartının vitrin işaretleri), E-04, E-05, E-08, E-12, E-16, E-19, E-27 · E-31, E-32, E-33, E-36, E-37, E-38, E-39, E-40, E-41, E-49 (matristen; E-27 kararla; E-01…E-03 2a, E-19 2b, E-40 4. oturumun tanımlarıyla — bağlı siparişlerin rozetleri, 9.12.6); E-14 matristen gelmişti ve 5. oturumun çapraz denetiminde çıktı — teyit ekranı rozet göstermez (5.14.9). *Kaynak: `02 §3.6.3`, §3.6.4, §3.9.2, §5.1–§5.5, §5.8, §5.10, §5.12.1, §5.13, §6.1.1, §6.1.2, §6.1.6, §9.1.6, §10.4.11 · `03 §1.7.1`, §1.7.3, §1.10.7, §8.3.3.4, §8.9.2, §10.1.2.2 · K-750, K-759, K-760, K-761, K-777, K-940 · devir: K-585, K-611, K-612, K-675; `03 §7.1.37`, §8.9.2, §10.1.2.2'nin karar satırı olmayan devri.*

### 2.6 Sayaç ve süre göstergeleri (OB-06)

**Ne gösterir.** Bekleyen işlerin sayısını, işleyen bir sürenin kalanını ve bir eşiğe kalan tutarı. Değerler yazılmaz; süre, limit ve tutarların evi `02 §4`, §11'dir (konvansiyon 10).

**2.6.1 Bekleyen iş sayacı.** Panel ana sayfasının "Bekleyen işler" bölümü altı sayaç taşır; sayaçların adları, sırası ve neyi saydıkları `02 §10.6.1`'dedir. Sıfır olan sayaç da görünür ve sıfır yazar; her sayaç kendi süzülmüş listesine götürür (§3.4.2); dar sınıfta sayaçlar ikişerli, orta ve geniş sınıfta üçerli dizilir (K-750; K-1621). Yedinci sayaç yoktur. Menüde sayı yinelenmez (2.2.8).

**2.6.2 "IBAN bekleniyor" listesi sayaç değildir** (K-750): ana sayfanın "Müşteriden beklenenler" bölümünde kalemler satır satır — geç gelen ödemenin geri ödemesi sipariş satırıyla (`02 §7.2.8`) —, süresi olan hatta kalan süreyle ve kalan süresi en az olan önce listelenir; her satır siparişine götürür. Uzun liste ilk on satırını gösterir; tamamına sipariş listesinden gidilir.

**2.6.3 Panelde kalan süre** siparişte ve kalemde şu sürelerde gösterilir: kargoya verme sözü ve kalanı (`03 §8.2.4`; Z-10) · hizmet kaleminin ifa süresinin kalanı (Z-39) · havale siparişinde son ödeme günü (Z-8) · iptalin ve caymanın geri ödeme süresinin kalanı (`03 §8.3.3.2`; Z-16, Z-17) · teslimden sonraki caymada, mal ulaşana kadar geri ödeme süresi işlemez ve gösterge beyandan geçen günü gönderme süresiyle (Z-42) birlikte gösterir, mal ulaşınca geri ödemenin kalan süresine döner (`03 §2.8.1.8`, §3.3.8). Süre aşıldığında gösterge aşımı ve kanuni faiz uyarısını yerinde kalıcı mesajla söyler (`03 §8.2.4`; `02 §7.2.3`). Süre sayacı olmayan hâller kaynaktadır (`02 §10.6.1`).

**2.6.4 Müşteriye görünen süreler:** ürün sayfasında fiziksel üründe kargoya verme süresi, hizmette ifa süresi (`03 §2.1.5`) · havale siparişinde son ödeme günü — teyit ekranında ve sipariş sayfasında (`03 §2.5.2.1`, §2.6.4; Z-8; K-776) · cayma beyanı ekranında malı gönderme süresi (`03 §2.8.1.2`; Z-42) · iptal, gecikme feshi ve cayma ekranlarında geri ödemenin süresi, son adımdan önce (5.17.5, 5.18.6) · kaydın ve bekleyen e-posta değişikliğinin doğrulama bağlantısının geçerli olduğu son gün — kayıt ekranının gönderim sonrası hâlinde ve hesap ekranında (`03 §9.1.3`, §9.3.4; K-659) · e-posta değişikliğini geri alma bağlantısının bitiş tarihi — hesap ekranında, değiştirme ve silme kapalıyken (`02 §3.15.6`; Z-45). Bir işlemin süresi dolduğunda sipariş sayfası o işlemi sunmaz (`03 §1.11`); süresi dolmak üzere olan bir işlem için ekranda geri sayan bir uyarı yoktur (2.6.6).

**2.6.5 Eşiğe kalan tutar** sepette ve ödeme adımının özetinde yerinde kalıcı mesajdır: ücretsiz kargoya kalan tutar ya da "Kargo ücretsiz" — tutarın dökümünün içinde, kargo ücretinin altında (`02 §3.19.5`) · asgari sipariş tutarının eksik kalan tutarı — dökümün altında, sepette geçiş düğmesinin yerinde (`03 §2.3.2`; 5.12.6); metni sepette ve özette aynıdır: "Sipariş verebilmek için {tutar}'lik daha ürün ekleyin" (K-1621). Koşulu olmayan sepette mesaj da yoktur; kargo ücreti 0 TL iken eşik mesajı yazılmaz (`02 §3.19.5`; K-1624).

**2.6.6 Süre gün olarak ve son günün tarihiyle birlikte gösterilir** (K-767): kalan gün sayısı ve sürenin dolduğu tarih; saat, dakika ve saniye sayan canlı bir geri sayım yoktur. İş günüyle sayılan süre birimini "iş günü" diye yazar; sayım kuralı `02 §4.1`'dedir. Dolmuş sürede gösterge kaç gün geçtiğini yazar ve aşımı metinle söyler — yalnız renkle değil: "Süre aşıldı: {N} gün geçti · son gün {tarih}"; kanuni faiz doğan sürede (2.6.3) uyarı "Kanuni faiz yükümlülüğü doğar." cümlesidir (K-1621).

*Varyantlar:* bekleyen iş sayacı · kalan süre (panel) · müşteriye görünen süre · eşiğe kalan tutar. *Kullanıldığı ekranlar:* E-04, E-12, E-13, E-14 (havalede son ödeme günü — K-776), E-16, E-17 (geri ödemenin süresi — 5.17.5), E-18, E-20, E-25 (bağlantıların son günü — 2b) · E-31, E-36, E-37, E-40 (geri alma bağlantısının bitiş tarihi — 9.12.7), E-49 (davetin son günü — 9.20.4), E-50 (bekleyen e-posta değişikliğinin son günü — 9.21.4). Matriste: E-16, E-31, E-36…E-39. *Kaynak: `02 §3.15.6`, §3.19.5, §4.1, §7.2.3, §10.6.1 · `03 §1.11`, §2.1.5, §2.3.2, §2.6.4, §2.8.1.2, §2.8.1.8, §9.1.3, §9.3.4, §3.3.8, §4.1.8, §4.1.14, §4.1.17, §4.1.19, §7.2.15, §8.2.4, §8.3.3.2, §8.9.1 · K-750, K-767, K-776 · devir: K-138, K-491, K-659.*

### 2.7 Boş, yükleniyor ve hata hâlleri (OB-07)

**Ne gösterir.** Bir ekranın ya da bölgenin içeriği olmadığını, içeriğin beklendiğini ya da beklenmeyen bir hatayla açılamadığını. Her ekran tanımı bu üç hâli şablonun yedinci alanında, bu kalıba atıfla yazar.

**2.7.1 Boş hâl** (K-765). Boş bir liste ya da bölge iki biçimden biriyle davranır ve hangisinin işlediği ekranın tanımında yazılır:
- **2.7.1.1 Görünmez.** Kaynağın "görünmez" dediği bölge yer tutmaz, boş kutu göstermez: kaydı olmayan içerik tipinin menü öğesi ve ana sayfa bloğu (`02 §3.28.3`, §3.28.4) · yayında ürünü olmayan kategorinin menü öğesi ve ana sayfanın ürün vitrini (`02 §3.28.6`, §3.28.1) · duyurusu olmayan sitenin duyuru şeridi · panel ana sayfasının boş bölümü (K-750). Hakkımızda boşken kurumsal blok geri düşüşünü gösterir (`02 §3.27.14`).
- **2.7.1.2 Boş hâl satırı.** Kullanıcının açtığı ama içeriği olmayan liste, içeriğin yerinde tek cümleyle neyin olmadığını söyler ve bir çıkış yolu taşır: vitrinde ana sayfaya ya da ürünlere dönüş — ürünlere dönüş ana sayfanın kategori bağlantılarıyla aynı birinci seviye kategorilerdir (E-02; 5.6.3), ayrı bir "tüm ürünler" sayfası yoktur (K-754) ve yayında ürün yoksa yerine ana sayfaya dönüş durur —; kaydı kullanıcının kendisinin açtığı listede — vitrinde adres defteri (5.26.9), panelde listenin kaydı panelden açılıyorsa — ilk kaydı açan düğme; kaydı panelden açılmayan panel listesinde (siparişler, talepler, işlem izi) çıkış yolu panelin ana sayfasına dönüştür (3.4.26). Boş kategori sayfası (`02 §3.28.6`), sonucu olmayan arama ve süzgeç, boş sepet (`03 §2.3.7`), doğrudan açılan boş içerik liste sayfası ve SSS sayfası (5.7.8, 5.9.8), siparişi olmayan üyenin sipariş geçmişi, adresi olmayan adres defteri ve panelin boş listeleri bu biçimdedir. Boş hâl bir hata değildir ve hata simgesi taşımaz.
- **2.7.1.3** Site boş kurulur; örnek kayıt yoktur (`02 §10.8.1`). Sayaç boş kalmaz, sıfır yazar (2.6.1); paydası sıfır olan oran "değerlendirilemez" yazar (`02 §10.6.3`).

**2.7.2 Yükleniyor hâli** (K-765). Çerçeve yerinde kalır; içeriği beklenen bölge kendi yerinde, yerini koruyan ve metin taşıyan bir bekleme göstergesi gösterir — ekranın tamamı örtülmez. Bir işlem sürerken işlemi başlatan düğme ikinci kez basılamaz ve sürdüğünü metinle söyler (K-744). Dosya yüklemesi ilerlemesini gösterir (2.12.8.4). Ödeme sonucu beklenen sipariş bir yükleniyor hâli değildir: sipariş sayfası ödemenin beklendiğini kalıcı olarak söyler ve sonuç gelince güncellenir (`03 §2.5.1.2`).

**2.7.3 Beklenmeyen hata** üç hâlde gösterilir (K-745); ekran işlemin tamamlanmadığını, kullanıcının yazdıklarının ve (müşteri tarafında) sepetinin durduğunu ve ne yapacağını söyler, hata kodu ve teknik ayrıntı göstermez:
- **2.7.3.1 İşlem düzeyi.** Bir form ya da düğme işlemi tamamlanamazsa mesaj işlemin yerinde, yerinde kalıcı mesaj olarak çıkar (2.3.1.2); form içeriği korunur ve kullanıcı aynı düğmeyle yeniden dener. Sahtecilik denetimi gönderimi reddettiğinde (`07` 2.5.4, `AntiforgeryValidationFailed`) metin: "İşlem tamamlanamadı. Sayfanın süresi dolmuş olabilir; yazdıklarınız korundu, aynı düğmeyle yeniden deneyin." — mesaj kataloğundaki kodun metnidir; yeniden gösterilen sayfa, sepet ve ödeme adımı dahil, gönderimden önceki içeriğiyle çizilir (K-1627 (1), (2)).
- **2.7.3.2 Sayfa düzeyi.** Sayfa açılamazsa vitrinde vitrinin, panelde panelin çerçevesi içinde — çerçevesi olmayan panel ekranlarında (2.2.9) çerçevesiz, yalnız panel başlığıyla — bir hata sayfası çıkar: kısa açıklama, "Yeniden dene" ve ana sayfaya dönüş. "Sayfa bulunamadı" sayfasından (E-06) ayrıdır.
- **2.7.3.3 Sonucu belirsiz işlem.** Sipariş onayı, müşterinin geri alınamaz dört işlemi, kayıt ve yeni e-posta adresinin doğrulaması (K-904), e-posta değişikliğinin geri alınması ve yöneticinin onay isteyen işlemleri hata verirse mesaj "işlem yapılmadı" demez; kullanıcıyı sonucu görmeye götürür — müşteriyi sipariş sayfasına ya da sipariş takibine, yöneticiyi işlemin dokunduğu kaydın güncel hâline: siparişte siparişin, öteki onaylarda listenin, ayarın ya da aramanın yenilenmiş hâline (9.9.41, 9.12.14, 9.13.16, 9.16.13, 9.17.14, 9.18.15, 9.20.16). Dört ekran istisnadır: geri alma ekranı ve doğrulama bağlantısının iniş ekranı sonucu bağlantı yeniden açılınca söyler (5.28.9, 5.21.12; yöneticide 9.25.11); sipariş onayında numara henüz bilinmeyebileceği için üye sipariş geçmişine, misafir alıcı sipariş takibi girişine gider (5.13.31); hesap silmede ekran hesabı ya da — hesap silindiyse — girişi gösterir (5.25.17).
- **2.7.3.4** Mesaj müşteriye İletişim sayfasını, yöneticiye kurulumu yapanı işaret eder.

**2.7.4 Adı konmuş hatalar bu kalıbın dışındadır:** `02 §6`'nın senaryoları ve `03 §3`'ün satırları kendi mesajlarıyla, OB-03'ün yerlerinde gösterilir. Ödeme yönteminin "şu an kullanılamıyor" hâli böyledir: yöntem listede kalır, seçilemez ve sebebini yanında yazar (`03 §2.4.5`; K-757).

**2.7.5 Kesinti ve bakım için ekran yoktur:** sitenin hiç çalışmadığı kesintide ürünün içinden bilgilendirme yoktur (`03 §10.3.1`) ve bakım modu yoktur (`02 §3.1.6`).

*Kullanıldığı ekranlar:* bütün ekranlar; matriste E-31. Hata sayfası ayrı bir ekran kimliği almaz — her ekranın sayfa düzeyi hata hâlidir (§4.4). *Kaynak: `02 §3.1.6`, §3.27.14, §3.27.22, §3.28.1, §3.28.3, §3.28.4, §3.28.6, §6.1.4, §10.6.3, §10.8.1 · `03 §2.3.7`, §2.4.5, §2.5.1.2, §10.3.1 · K-744, K-745, K-750, K-754, K-757, K-765, K-904 · §1.3 GAP-10.*

### 2.8 Satış kapalı hâli (OB-08)

**Ne gösterir.** Satış kapısının kapalı olduğunu. Kapının dört koşulu ve geçici kapatma anahtarı `02 §3.1.5` ile §3.1.6'dadır; bileşen yalnız hâlin ekrandaki görünümüdür.

**2.8.1 Vitrinde** ürünler ve kurumsal içerik görünür kalır; sepete ekleme ve ödeme adımına geçiş kapalıdır ve ziyaretçi satışın kapalı olduğunu görür: ürün sayfasında (E-04) sepete ekleme düğmesinin yerinde, sepette (E-12) ödeme adımına geçiş düğmesinin yerinde kalıcı mesaj durur (2.3.1.2); metni "Satış şu anda kapalı."dır (K-1621). Var olan sepet korunur ve içeriği görünür (`02 §3.1.6`, §6.1.4). Vitrin yalnız satışın kapalı olduğunu söyler; karşılanmayan koşulu adıyla gösteren paneldir (`02 §3.1.5`). Ana sayfanın ürün vitrini satış kapalıyken de görünür (K-754). Satış kapalıyken ödeme adımına geçilemez (`03 §2.3.8`, §3.2.1.17).

**2.8.2 Panelde** hâl dört yerde görünür: panel çerçevesinin üst satırındaki satış durumu göstergesi (2.2.8) · ana sayfanın "Uyarılar" bölümünde satışın kapalı olduğu ve sebebi — geçici kapatma ya da karşılanmayan koşul, adıyla (K-750) · ana sayfanın kurulum kontrol listesi — eksik maddeler adıyla, her madde kendi ayar ekranına götürür ve hepsi tamamlanınca liste kaybolur (`02 §10.8.2`) · E-44'ün başındaki "Satış durumu" bölümü — kapının dört koşulu tek tek, karşılanmayanı düzeltileceği ekranın bağlantısıyla ve geçici kapatma anahtarı (K-752). Anahtar kimlik formunun kaydından bağımsızdır ve kendi onayıyla işler (2.4.2.3). Satış bir koşul eksik olduğu için kapalıyken anahtar görünür kalır ve tek başına satışı açmaz.

**2.8.3 Veri toplayan girişlerin kapısı** ayrı bir hâldir (`02 §3.1.5`, §3.13.19, §3.32.8): aydınlatma metni tamamlanıp yayına alınmadıysa ya da çerez politikası yayına alınmadıysa (K-850) iletişim formu (E-10), kayıt ekranı (E-20) ve yeni hesap açacak Google ile giriş (E-22) kapalıdır; form yerinde kapalı olduğunu "Bu form şu anda kullanıma kapalı." cümlesiyle söyler (K-1621), kurumsal sayfalar ve mevcut hesapların girişi etkilenmez. Panel karşılanmayan koşulu adıyla üç yerde gösterir: kurulum kontrol listesinin maddesi (9.3.4), E-44'ün "Satış durumu" bölümündeki yasal metin satırı (9.16.3) ve E-47'nin iki metninin bölümü (9.19.3).

*Kullanıldığı ekranlar:* E-04, E-10, E-12, E-13, E-20, E-22 · E-31, E-44, E-45, E-46, E-47. Matriste: E-04, E-12, E-31, E-44…E-47. *Kaynak: `02 §3.1.5`, §3.1.6, §3.13.19, §3.32.8, §6.1.4, §10.8.2 · `03 §1.10.8`, §2.1.9, §3.2.1.17, §3.5.4.1, §3.5.4.4, §3.5.4.10, §8.7.1.1, §8.7.1.2, §8.7.5.1 · `10 §2` KP-38 · K-750, K-752, K-754, K-850 · devir: K-576.*

### 2.9 "Taslak" bandı ve yönetici şeridi (OB-09)

**Ne gösterir.** Giriş yapmış yöneticiye, vitrinde, panele dönüş yolunu ve baktığı kaydın taslak olduğunu. Yönetici vitrini ziyaretçinin gördüğü gibi görür; üstüne yalnız bu bileşen eklenir (K-748).

**2.9.1 Yönetici şeridi** sayfanın en başında, duyuru şeridinin üstünde durur, yalnız panel oturumu açık olan tarayıcıda görünür ve "Panele dön" bağlantısını taşır.

**2.9.2 "Taslak" bandı** taslak bir kaydın önizlemesinde şeridin yerini alır: kaydın taslak olduğunu söyler ve "Düzenlemeye dön" ile kaydın panel formuna götürür. Taslak ürünün ve taslak içerik kaydının sayfası ziyaretçiye "sayfa bulunamadı" döner; yöneticiye bu bantla açılır (`02 §3.7.5`, §3.27.25).

**2.9.3 "Taslak" etiketi** kendi sayfası olmayan taslak kaydı — SSS sorusu, şube, duyuru — yöneticiye göründüğü yerde işaretler: SSS sayfasında (E-09), İletişim sayfasının şube listesinde (E-10) ve duyuru şeridinde (`02 §3.27.25`). Ziyaretçi kaydı ve etiketi görmez.

**2.9.4 Vitrinin hesap alanı ve sepeti yönetici oturumundan etkilenmez:** yönetici hesabı vitrinde oturum sayılmaz; hesap alanı o tarayıcıdaki müşteri oturumunu — yoksa "Giriş yap"ı —, sepet o tarayıcının sepetini gösterir (`02 §10.2.5`). Şerit müşteriye hiçbir koşulda görünmez; panel oturumu kapanınca şerit kalkar ve taslak adresi "sayfa bulunamadı" döner.

*Kullanıldığı ekranlar:* şerit E-01…E-28; band E-04, E-08; etiket E-09, E-10 ve çerçevenin duyuru şeridi; önizlemeye çıkış E-33, E-41 (§3.7). Matriste: E-04, E-05, E-06, E-08, E-09, E-10, E-32, E-33, E-41. *Kaynak: `02 §3.7.5`, §3.27.25, §10.2.5 · `03 §2.1.11`, §8.1.7, §8.6.1.3, §8.6.3.1 · `10 §2` KP-40, KP-54 · K-748 · §1.3 GAP-6.*

### 2.10 Eşzamanlı düzenleme uyarısı (OB-10)

**Ne gösterir.** Kullanıcının ekranında gördüğü kaydın ya da siparişin, o ekrandayken başkasınca değiştiğini. Sessiz üzerine yazma yoktur; kural `02 §3.31`'dedir ve mekanizması Teknik Mimari ile Veri Modeli'nin kararıdır.

**2.10.1 Kayıt varyantı** — kurumsal içerik, ürün — kupon dahil katalog kayıtları — ve ayarlar (`02 §3.31.1`; K-800). İkinci kaydeden, kaydetme düğmesinin yerinde yerinde kalıcı mesajla kaydın o arada değiştiğini görür; kaydı kendiliğinden yazılmaz. Mesaj iki yol sunar: kaydın güncel hâlini açmak — yazdıkları ekranda görünür kalır — ya da uyarıyı görerek üzerine yazmak. Mesajın metni ve iki düğmesi K-800'dedir. Bölümleri ayrı kaydedilen ekranlarda (E-46; E-47'nin iki metni) uyarı yalnız kaydedilen bölüm için çıkar (K-752).

**2.10.2 Sipariş varyantı** (`02 §3.31.2`). Yöneticinin gördüğü hâlden sonra sipariş değiştiyse işlem uygulanmaz: panel siparişin değiştiğini yerinde kalıcı mesajla söyler ve güncel hâli — güncel IBAN dahil — gösterir; yönetici işlemi o hâle göre yeniden başlatır. Üzerine yazma seçeneği yoktur. Onay penceresi açıkken değişen siparişte pencere kapanır ve aynı mesaj çıkar (2.4.4). Kural müşterinin sipariş sayfasındaki işleminde de işler: işlem o arada geçersizleştiyse sipariş sayfası sebebini söyler ve güncel hâli gösterir (E-16; işlemin ekranlarında E-17 ve E-18 — 5.17.11, 5.18.11).

*Kullanıldığı ekranlar:* kayıt varyantı E-33, E-35, E-41…E-47 — E-46'da ve E-47'de bölüm başına (9.18.11, 9.19.8); sipariş varyantı E-37 ve E-16, E-17, E-18 — işlemin ekranında o arada kapanan işlem (5.17.11, 5.18.11). Matriste: E-32, E-33, E-37, E-41, E-44. *Kaynak: `02 §3.31.1`, §3.31.2, §10.1.4 · `03 §3.5.1.10`, §3.5.2.15, §3.5.3.6, §8.1.1 · K-744, K-752, K-800 · devir: K-587.*

### 2.11 Ürün kartı (OB-11)

**Ne gösterir.** Bir ürünü liste içinde tek kartla; ürün başına tek kart vardır, varyant başına kart yoktur (`03 §2.1.5`).

**2.11.1 Ürün kartı** yukarıdan aşağıya şunları taşır: ana görsel işaretli görsel (`02 §3.11.2`) · ürün adı · KDV dahil fiyat. Kartın tek eylemi ürün sayfasını açmaktır; varyant ürün sayfasında seçildiği için kart sepete ekleme taşımaz (`03 §2.1.5`, §2.1.6; `02 §3.3.1`; K-774). Stok adedi, puan ve yorum gösterilmez (`03 §2.1.5`). Uzun ürün adı kartta iki satırda kesilir (K-741).

**2.11.2 İndirimli ürünün kartı** indirimli fiyatın yanında referans fiyatı ve — fiyat satırının hemen altında, tek satırda — indirimin başlangıç ve bitiş tarihini gösterir (`02 §3.9.2`). İndirim işareti metin taşır (2.5.6). Referansın nasıl hesaplandığı `02 §3.9.3`'tedir.

**2.11.3 Tükenmiş ürünün kartı** — bütün varyantları tükenmiş ürün — "Tükendi" işaretini taşır ve listede kalır (`02 §3.6.4`).

**2.11.4 İçerik kartı** hizmet tanıtımını ve referans işi liste sayfasında ve ana sayfa bloğunda gösterir: ana görsel, ad ya da başlık ve kısa açıklama (`02 §3.27.4`, §3.27.5); ana görseli olmayan kayıt kartta görselsiz, yalnız metinle görünür (K-755). Fiyat ve sepete ekleme taşımaz.

**2.11.5 Kartın kullanıldığı ızgara** ürün listelerinde sınıfa göre iki, üç ve dört sütundur (2.1.2). "İlgili ürünler" bloğu ve ana sayfanın ürün vitrini aynı kartı kullanır (`02 §3.27.10`; K-754).

*Varyantlar:* ürün kartı · indirimli · tükenmiş · içerik kartı. *Kullanıldığı ekranlar:* E-01, E-02, E-03, E-07, E-08. Matriste: E-02, E-04, E-08, E-33, E-41 (E-04, E-33 ve E-41 kartın beslendiği alanların ekranlarıdır). *Kaynak: `02 §3.3.1`, §3.6.4, §3.9.2, §3.9.3, §3.11.2, §3.27.4, §3.27.5, §3.27.10 · `03 §2.1.2`, §2.1.5, §2.1.6, §2.1.7, §2.2.4 · K-741, K-754, K-755, K-774 · devir: K-545; `03 §2.1.2`'nin "kartın düzeni" devri.*

### 2.12 Form bileşenleri

#### 2.12.1 Form alanı ve form düzeni (OB-12)

**2.12.1.1** Her alan görünür bir etiket taşır; zorunlu ve isteğe bağlı alan metinle ayırt edilir. Alan mesajı alanın hemen altındadır ve etikete bağlıdır (2.3.1.1).
**2.12.1.2** Form dar sınıfta tek sütundur (2.1.2). Gönderimde hatalar birlikte işaretlenir, yazılanlar silinmez (2.3.2); işlem düzeyindeki beklenmeyen hatada form içeriği korunur (2.7.3.1).
**2.12.1.3** Kapalı listeden seçilen alan — il, konu tipi, firma tipi, sebep — serbest metin kabul etmez; listeler ürünle gelir (`02 §3.14.3`, §3.32.3, §11). Listenin boş ilk seçeneği "Seçiniz"dir (K-1621).
**2.12.1.4** Sayısal sınırı olan alan sınırı aşan değeri alan mesajıyla reddeder; sınırın değeri mesajda kimliğinin (P-) gösterdiği değerdir ve bu dokümanda yazılmaz. Çitli süre ayarı çit dışındaki değeri sebebiyle reddeder (`03 §8.7.4.3`).
**2.12.1.5** Kaydetme başarısı kısa süreli bildirimle söylenir (2.3.1.4); bölümleri ayrı kaydedilen ekranda her bölüm kendi kaydet düğmesini taşır (K-752). Zorunlu alanı boşaltan ya da yayın kapısını bozan kayıt kaydedilmez ve engel yerinde söylenir (2.3.3).
**2.12.1.6** Yeni bir kişisel veri alanı açan formda aydınlatma metninin bağlantısı görünür; hangi ekranlar olduğu `02 §3.33.5`'tedir. Aydınlatmanın onay kutusu yoktur.
**2.12.1.7** Üyenin açtığı formda hesabın bilgisi ön dolu ve düzenlemeye açık gelir (`02 §3.32.1`).
**2.12.1.8 Adet alanı.** Tam sayı alır; birden küçük ve üst sınırı aşan değer alan mesajıyla reddedilir. Dijital kalemde ve adedi bir olan kalemde görünmez (`02 §3.12.4`). *Varyantlar:* **Sepete ekleme** (E-04, E-12) — üst sınır stok ve P-9'dur, aşım ekranın mesajlarıyla söylenir (5.4.10, 5.12.5). **İşlem adedi** (K-795) — iptal, cayma ve ayıp talebinde (E-17, E-18, E-19) ve panelin kalem işlemlerinde (E-37 — 9.9.19, 9.9.20, 9.9.25, 9.9.27, 9.9.28): alan kalem seçildiğinde kalemin satırında açılır; üst sınır kalemin o işleme açık adedidir ve satır onu kalemin adediyle birlikte söyler; varsayılan iptalde ve caymada o işleme açık adedin tamamıdır — kalemi seçmek kalemin tamamını seçer —, ayıp talebinde birdir; seçilen adet son adımın listesinde kalemin adıyla birlikte yazılır (`02 §7.1.6`; K-787, K-793).

*Kullanıldığı ekranlar:* form taşıyan bütün ekranlar; adet alanı E-04, E-12, E-17, E-18, E-19 · E-37 (§9.9); alan envanteri §7'dedir — §7.1, §7.2; ortak alan kuralları 7.3.2. *Kaynak: `02 §3.12.4`, §3.14.3, §3.16.8, §3.16.9, §3.32.1, §3.32.3, §3.33.5, §3.34.5, §7.1.6, §11 · `03 §8.7.4.3`, §1.7.4 · K-743, K-752, K-787, K-793, K-795.*

#### 2.12.2 Adres formu (OB-13)

**2.12.2.1** Alanlar ve zorunlulukları `02 §3.14.6`'dadır: alıcının adı ve soyadı, il — kapalı listeden —, ilçe, tek metin alanında açık adres; teslimat adresi ayrıca telefon taşır. Posta kodu ve T.C. kimlik numarası alanı yoktur (`03 §2.4.2`).
**2.12.2.2 Varyantlar.** *Teslimat* (E-13): üye defterinden seçer ya da yeni adres yazar ve isterse aynı adımda deftere kaydeder; misafir alıcı her siparişte yazar; telefonu olmayan defter kaydı seçilirse telefon burada istenir (`03 §2.4.2`). *Fatura* (E-13): sepette fiziksel kalem varsa "teslimat adresimle aynı" işaretli gelir ve işaret kaldırılınca ikinci form açılır; fiziksel kalemsiz siparişte işaret yoktur ve form doğrudan görünür (5.13.7); telefon taşımaz (`03 §2.4.3`; K-756). *Defter kaydı* (E-26): adres ayrıca bir ad taşır; telefon isteğe bağlıdır (`03 §9.3.2`). *Panelde düzeltme* (E-37): yönetici siparişin adresini düzeltir; ekran teyit hatırlatmasını gösterir (`03 §8.4.1`; K-735).
**2.12.2.3** Teslimat yapılmayan ildeki adres kabul edilmez ve sebebi yerinde söylenir; defterdeki o adres seçilemez (`02 §3.20.1`). Sepette fiziksel kalem yoksa teslimat formu hiç görünmez (`02 §3.14.4`).

*Kullanıldığı ekranlar:* E-13, E-26 · E-37 (matristen), E-40 (defter kaydının alanları, salt okunur — 9.12.5; 5. oturumun çapraz denetimi). *Kaynak: `02 §3.14`, §3.20.1 · `03 §1.11.23`, §2.4.2, §2.4.3, §3.2.1.10, §8.4.1, §9.3.2 · `10 §2` KP-12 · K-735, K-756 · devir: K-561.*

#### 2.12.3 IBAN alanı (OB-14)

**2.12.3.1** Alan havale hattında görünür; kart hattında IBAN alanı yoktur ve istenmez — tek istisna kart iadesinin sağlayıcıda gerçekleşmeyip firmanın havale yolunu açtığı kalem ve iptal edilmiş siparişe geç gelen ödemenin geri ödemesidir: alan orada sipariş sayfasında açılır ve isteğe bağlıdır (2.12.3.2; K-569, K-1075). IBAN girişte biçim ve sağlama basamağıyla denetlenir; hata alan mesajıdır. Alanın yanında aydınlatma metninin bağlantısı durur (`02 §7.4.5`, §3.33.5).
**2.12.3.2 Varyantlar.** *Beyanla giriş:* iptal, gecikme feshi ve cayma beyanı ekranlarında formun alanıdır (E-17, E-18). *İstekle açılan alan:* IBAN isteği doğduğunda sipariş sayfasında (E-16) o kalem için açılır — geç gelen ödemenin geri ödemesi kaleme bağlı olmadığı için onun alanı müşteriden beklenen bölgesinde, sipariş düzeyinde açılır (5.16.4; `02 §6.2.16`; K-1075); kart iadesi gerçekleşmeyip havale yolu açıldığında sayfa önce kart iadesinin gerçekleşmediğini söyler ve IBAN girmek müşterinin seçimidir (`03 §2.8.4.3`). *Panelde salt okunur:* geri ödemeyi işleyen yönetici müşterinin IBAN'ını görür, giremez (`03 §8.3.3.2`); tek istisna `02 §10.1.2`'nin saydığı aktarmadır.
**2.12.3.3** Girilen IBAN geri ödeme işlenene kadar sipariş sayfasından düzeltilir (`03 §1.11.12`); işlendikten sonra alan "Geri ödeme işlendi; IBAN artık değiştirilemez." ipucunu taşır (K-1621). IBAN isteğinin ekrandaki öteki yüzü "IBAN bekleniyor" işareti ve listesidir (2.5.3.4, 2.6.2).
**2.12.3.4** Havale siparişinde firmanın siparişe donmuş IBAN'ı bu bileşen değildir: teyit ekranında ve sipariş sayfasında salt okunur bir bilgidir (`03 §2.5.2.1`).

*Kullanıldığı ekranlar:* E-16, E-17, E-18 · E-31, E-36, E-37 (matristen). *Kaynak: `02 §3.33.5`, §7.4.5, §10.1.2 · `03 §1.7.1.9`, §1.11.11, §1.11.12, §2.5.2.1, §2.7.5, §2.8.4.3, §3.3.7, §3.3.19, §3.3.27, §8.3.3.2 · devir: K-498, K-569, K-690 · K-1075 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün audit'i — geç gelen ödemenin IBAN alanı sipariş düzeyinde).*

#### 2.12.4 Sebep seçimi (OB-15)

**2.12.4.1** Sebep kapalı listeden seçilir; listeler ürünle gelir ve firma düzenlemez. Sebep seçilmeden firma iptalinin onayı açılmaz ve durum düzeltmesinin formu gönderilmez. "Diğer" seçilince açıklama alanı zorunlu olur.
**2.12.4.2 Varyantlar.** *Firma iptali:* liste `03 §8.3.1.1` ile `02 §7.2.4`'tedir; "stokta bulunamadı" seçilince yasal uyarı onaydan önce görünür (2.4.3). *Durum düzeltmesi:* liste `03 §8.4.5`'tedir. Kalem çıkarmada sebep listesi yoktur (`03 §8.4.2`).
**2.12.4.3** Seçilen sebep işlemin kaydında kalır ve sonucu belirler — hangi sebebin hangi geri ödemeyi doğurduğu `03 §8.3.1.2`'dedir; ekran bu sonucu firma iptalinde onay cümlesinde, durum düzeltmesinde formda söyler.

*Kullanıldığı ekranlar:* E-37 (matristen). *Kaynak: `02 §7.2.4`, §10.4.6 · `03 §1.6.2`, §1.11.21, §1.11.26, §8.3.1.1, §8.3.1.2, §8.4.2, §8.4.5 · devir: K-570.*

#### 2.12.5 Tarih alanı (OB-16)

**2.12.5.1 Olay tarihi** — teslim tarihi, iade malının ulaşma tarihi, başka kanaldan gelen bildirimin firmaya ulaştığı tarih: geçmişe dönük girilebilir, ileri tarih reddedilir; alt sınırı olan tarih sınırın altındaki değeri sebebiyle reddeder — sınırlar `03 §8.2.6`, §8.3.2.1 ve §8.4.8'dedir. Ret alan mesajıdır.
**2.12.5.2 Sıra sorusu.** Girilen tarih cayma beyanının günüyle çakışırsa panel hangisinin önce olduğunu sorar; soru formun alanıdır, pencere değildir (`03 §2.8.1.3`, §8.2.6, §8.4.4).
**2.12.5.3 Tarih aralığı** — indirimin, kuponun ve duyurunun başlangıç ve bitişi: ileri tarih serbesttir; duyuruda iki tarih de isteğe bağlıdır (`02 §3.27.21`). Rapor ve işlem izi süzgeçlerinin dönem aralığı ise ileri tarihi reddeder (7.3.2.12); aralık alanı bu iki politikadan birini taşır (K-1621). Aralık başlangıç gününün 00.00'ında başlar ve bitiş gününün 23.59'unda biter (`02 §4.1.4`; K-1023).
**2.12.5.4** Tarihin yazım biçimi §8.2'dedir — 8.2.1.

*Kullanıldığı ekranlar:* olay tarihi ve sıra sorusu E-37; tarih aralığı E-33, E-35, E-41 ve raporların dönem süzgeci — E-51, E-52, E-53. Matriste: E-31, E-37. *Kaynak: `02 §3.9.2`, §3.27.21, §10.1.2 · `03 §1.11.17`, §1.11.25, §1.11.28, §2.8.1.3, §8.2.6, §8.3.2.1, §8.4.4, §8.4.8 · devir: K-491, K-554, K-712.*

#### 2.12.6 Kupon alanı (OB-17)

**2.12.6.1** Alan ödeme adımındadır (`02 §3.10.1`), sipariş özetinin içinde, toplamın üstünde; kapalı bir satır olarak gelir ("Kupon kodum var") (K-757).
**2.12.6.2** Açılınca kod girilir — büyük-küçük harf ayrımı yoktur (K-806) —; uygulanan kod adı ve indirdiği tutarla görünür ve "Değiştir" ile "Kaldır" taşır. Siparişe en fazla bir kod uygulanır.
**2.12.6.3** Geçersiz kod alanın altında alan mesajıyla söylenir; asgari sepet tutarının altında kalan geçerli kodun ayrı mesajı 5.13.15'tedir (K-845). L-6 aşılınca alan kapanır ve nötr mesajı kendi yerinde taşır (2.3.5).
**2.12.6.4** Girişten dönen müşteride girilmiş kod yeniden uygulanır; geçersizse söylenir (§3.6.2).

*Kullanıldığı ekranlar:* E-13. *Kaynak: `02 §3.10.1`, §3.10.5 · `03 §2.4.4`, §3.2.1.18 · K-757, K-758, K-806, K-845 · §1.1.11 GA-2.*

#### 2.12.7 Onay kutuları (OB-18)

**2.12.7.1** Sipariş onayı iki kutuyla, sepete göre üçüncü ve dördüncü kutuyla verilir; hangi kutunun ne zaman çıktığı `02 §3.24.1` ve §3.24.2'dedir. İki sabit kutunun metni "Ön Bilgilendirme Formu'nu okuduğumu teyit ediyorum." ve "Mesafeli Satış Sözleşmesi'ni onaylıyorum."dur; dijital ve hizmet kutusunun metni 2.12.7.6'dadır (K-1621). Hiçbir kutu işaretli gelmez (K-756).
**2.12.7.2** Kutular onay bölümünde, iki yasal metnin ve cayma özetinin altında ve onay düğmesinin hemen üstünde durur (K-831); kutular ile düğme arasına başka içerik girmez (K-756). Bölümün tam sırası E-13'ün tanımındadır (§5.13.9).
**2.12.7.3** İşaretlenmemiş kutuyla onaya basılırsa sipariş oluşmaz; eksik kutu alan mesajıyla işaretlenir ve ekran ilk eksiğe gider. Onay adımı açıkken metnin sürümü değişirse bütün kutuların işareti kalkar (K-756); özet farkı Ön Bilgilendirme Formu'nun içeriğini değiştirirse yalnız iki yasal metnin kutusunun işareti kalkar, dijital ve hizmet kutusu işaretli kalır (`02 §3.24.3`; K-833; K-1621).
**2.12.7.4** KVKK rıza kutusu, yaş beyanı ve pazarlama onayı kutusu yoktur (`02 §3.24.1`, §3.24.4, §3.13.18).
**2.12.7.5** Sipariş sayfası dijital ve hizmet kalemi için işaretlenen kutuların kaydını — kutunun metni ve kapsadığı kalemlerle — salt okunur gösterir (`02 §3.24.6`).
**2.12.7.6** Dijital kalem ve hizmet kalemi kutularının nihai metni `02 §3.24.2`'nin metnidir; kutu kapsadığı kalemleri adıyla sayar ve kapsamda birden çok kalem varsa metin çoğul söylenir (K-771; §5.13.9).

*Kullanıldığı ekranlar:* E-13, E-16. *Kaynak: `02 §3.13.18`, §3.24.1, §3.24.2, §3.24.4, §3.24.6 · `03 §2.4.7`, §2.6.4 · K-756, K-771, K-831, K-833.*

#### 2.12.8 Görsel ve dosya yükleme (OB-19)

**2.12.8.1 Galeri** — ürünün ve kurumsal içerik kaydının görselleri: birden çok görsel yüklenir, sıra elle belirlenir ve ana görsel işareti sıradan bağımsızdır (`02 §3.11.2`, §3.27.15).
**2.12.8.2** Her görselin alternatif metin alanı isteğe bağlıdır; boşsa sistem metni üretir ve alan bunu söyler (`02 §3.11.4`).
**2.12.8.3** Biçim, tek dosya boyutu ve adet sınırını aşan dosya yüklenmez ve sebebi alan mesajıyla söylenir; sınırların kimlikleri P-22…P-25'tir.
**2.12.8.4** Yükleme sürerken bileşen ilerlemeyi gösterir ve form kaydedilemez (2.7.2).
**2.12.8.5 Tek görsel** — logo ve site simgesi: tek dosya; yüklenmemişse geri düşüşü `02 §3.29.2` ve §3.29.4'tedir. **Dijital dosya** — ürün ya da varyant düzleminde tek dosya (P-26; `03 §8.1.6`).
**2.12.8.6** Müşteri tarafında dosya yükleme yoktur: iletişim formu ve ayıp talebi dosya eki almaz (`02 §3.32.2`; `03 §2.9.2`).
**2.12.8.7 Silinmiş yüklemeyle kayıt** (K-1100, K-1130). Formun kaydedilmemiş yüklemesi hiçbir kayda bağlı değildir: bir günden eskiyse gecelik imha işinde silinir — görsel de, tamamlanmış dijital dosya da —; bir günü aşan parçalı dijital dosya yüklemesi kaldığı yerden sürdürülemez, baştan başlar (`05 §7.7.1`–§7.7.3; `06 §4.69`, §4.70). Bir günden uzun açık tutulan form böyle bir yüklemeyle kaydedilirse kayıt yapılmaz ve hata 2.3.2'nin biçimiyle gösterilir: yüklemenin alanı, görselin ya da dosyanın artık bulunmadığını ve yeniden yüklenmesi gerektiğini söyleyen alan mesajıyla işaretlenir, formun öteki girdileri silinmez. Yükleme yeniden yapılınca form kaydedilir.

*Kullanıldığı ekranlar:* E-33, E-41, E-43. *Kaynak: `02 §3.11.1`–§3.11.4, §3.27.15, §3.29.2, §3.29.4, §3.32.2 · `03 §2.9.2`, §8.1.5, §8.1.6 · `05 §7.7.1`–§7.7.3 · K-1100, K-1118, K-1130 (Aşama 5 — Veri modeli aşamasının kalite döngüsü ve etki yansıtması — silinmiş yüklemeyle form kaydı; `06 §1.3`).*

### 2.13 Liste ve tablo (OB-20)

**Ne gösterir.** Aynı türden kayıtların listesini; aramasını, süzgecini ve sayfalarını.

**2.13.1 Sıra.** Ürün listeleri tek bir sabit düzende gelir ve ziyaretçiye sıralama seçeneği sunulmaz (`02 §3.5.3`); kurumsal içerik listeleri firmanın panelde verdiği sırayı izler (`02 §3.27.11`). Panel listelerinin sırası ekranının tanımındadır.

**2.13.2 Arama ve süzgeç yalnız kaynağın saydığı listelerde vardır:** vitrinde ürün adında arama ve iki sabit süzgeç ekseni (`02 §3.5.1`, §3.5.2) · sipariş listesinde sipariş numarası ve iletişim e-postasıyla arama, iki eksenin durum süzgeci ve bekleyen iş ve işaret süzgeci — "IBAN bekleniyor" ve "e-posta ulaşmadı" dahil (9.8.4) · ürün listesinde ürün adıyla arama ve yayın durumu süzgeci (K-737) · üye kaydı görünümünde e-postayla arama · işlem izinde tarih aralığı ve yönetici süzgeci (`02 §10.1.2`; `03 §8.9.4`) · Talepler listesinde tür ve durum süzgeci (K-751). Kupon ve kurumsal içerik listelerinde arama ve süzgeç yoktur (K-737). Bekleyen iş sayacının götürdüğü liste aynı listenin süzülmüş hâlidir; ayrı bir ekran değildir (`02 §10.6.1`).

**2.13.3 Uzun liste sayfalara bölünür** (K-766). Gezinme sayfa numaralıdır — önceki, sonraki ve sayfa numaraları —; kendiliğinden yüklenen sonsuz kaydırma yoktur. Vitrinin ürün listeleri sayfa başına 24 ürün, içerik liste sayfası (E-07) 24 kayıt (K-851), üyenin sipariş geçmişi (E-27) 25 sipariş (K-784) ve panelin listeleri sayfa başına 25 kayıt gösterir — kurumsal içeriğin elle sıralı grupları sayfalanmaz (9.13.3; K-843); sayılar düzenin sabitidir, firma ayarı değildir. Arama ve süzgeç değişince liste ilk sayfasına döner; panelin listelerinde kayıttan listeye dönen kullanıcı bıraktığı sayfayı ve süzgeci bulur; üyenin sipariş geçmişine dönen üye birinci sayfayı görür (K-1208). Tek sayfaya sığan listede gezinme görünmez.

**2.13.4 Panel listeleri** geniş sınıfta tablodur; orta sınıfta ikincil sütunlarını satırın altına alır; dar sınıfta kart listesine döner — kart satırın başlığını, durumunu, işaretlerini ve birincil işlemini taşır, kalanı ayrıntıdadır (K-741). Tablo hiçbir sınıfta yatay kaydırılmaz. Hangi sütunların birincil olduğu ekranın tanımında bu kuraldan türetilir.

**2.13.5 Vitrin listeleri** ürün ızgarasıdır (2.11.5); süzgeçler dar ve orta sınıfta açılır bölümde, geniş sınıfta listenin yanındadır (2.1.2). Boş liste hâli 2.7.1.2'dir.

**2.13.6** Toplu işlem yoktur: liste ekranından toplu güncelleme, toplu yeniden gönderim ve içe aktarma bulunmaz (`02 §10.7.2`; `03 §8.1.15`; K-761).

*Varyantlar:* ürün ızgarası · içerik listesi · panel tablosu ve kart listesi. *Kullanıldığı ekranlar:* E-02, E-03, E-07, E-27 · E-32, E-33 (varyant tablosu — 9.5.24), E-35, E-36, E-38, E-40, E-41, E-49, E-51, E-52. *Kaynak: `02 §3.5.1`–§3.5.3, §3.27.11, §3.34.5, §10.1.2, §10.6.1, §10.7.2 · `03 §2.1.2`–§2.1.4, §8.1.15, §8.2.11, §8.9.4 · K-737, K-741, K-751, K-761, K-766, K-784, K-843, K-851.*

## 3. Navigasyon haritası

> **Ne yazılır:** Ekranlar arası geçişler. **Ekran tanımlarından önce** konumlandırılır.

**Yazım turunun 1. oturumu (2026-10-04, v0.6).** Harita iki tarafı birlikte taşır (K-724): vitrinin ve panelin gezinme iskeleti, iki tarafın geçişleri, sitenin dışından girişler, girişten ve çıkıştan dönüş ve panel ile vitrin arasındaki geçişler. Geçişler tablodur: **nereden · tetikleyici · nereye · koşul · Kaynak**; satır kimliği `3.n.k`'dır (konvansiyon 5). Ekranlar §4'ün kimliğiyle anılır. Harita geçişi yazar, ekranın içini yazmaz: bir geçişin koşulu bir akış kuralıysa kural kopyalanmaz, `03`'ün satırına işaret edilir. Aynı ekranın içinde kalan işlemler — süzme, sayfa değiştirme, satır içi düzenleme, onay penceresi — geçiş değildir ve ekranının tanımındadır.

**Taramanın kapsamı (K-1632).** Haritayı kodla eşitleyen tarama `.cshtml` bağlantılarını, form hedeflerini, işleyici yönlendirmelerini ve boş hâl çıkışlarını okur. C# dizgesiyle yazılan hata sayfası çıkışlarını ("Yeniden dene", "Ana sayfaya dön"; 2.7.3.2 — `UnexpectedErrorLayer`, `RequestBodyLimits`, `RequestRateLimiting`) ve `wwwroot/js` içindeki `location.assign` çıkışlarını (iptal bağlantısı, ödeme dönüşü) okumaz; ikisi bilinen listededir ve yeni bir tane `NavigationOutsideTheMapTests`'i kırar (D-1780).

### 3.1 Vitrinin gezinme iskeleti

Vitrin çerçevesinin (§2.2) her bölgesinin götürdüğü yer. İskelet E-01…E-28'in tamamında aynıdır; tek fark E-13'ün sadeleşmiş üst bölümüdür (3.1.10).

| # | Nereden | Tetikleyici | Nereye | Koşul | Kaynak |
|---|---|---|---|---|---|
| 3.1.1 | Duyuru şeridi | Duyurunun bağlantısı | Firmanın girdiği adres | Duyuru Yayında ve aralığında; bağlantı girilmişse | `02 §3.27.21` · K-746 |
| 3.1.2 | Üst bölüm — logo, marka adı, işletme adı ya da alan adı | Dokunma | E-01 | — | `02 §3.29.2`, §3.29.3 · K-746 |
| 3.1.3 | Üst bölüm — arama | Ürün adı yazıp arama | E-03 | — | `03 §2.1.3` · K-746 |
| 3.1.4 | Üst bölüm — hesap alanı (oturum yok) | "Giriş yap" | E-22 | Girişten sonra dönüş §3.6 | `03 §9.2.1` · K-746 |
| 3.1.5 | Üst bölüm — hesap alanı (oturum yok) | "Sipariş takibi" | E-15 | — | `02 §6.1.1` · `03 §2.6.2` · K-746 |
| 3.1.6 | Üst bölüm — hesap alanı (üye) | "Hesabım" | E-25 | Üye oturumu açık | K-746 |
| 3.1.7 | Üst bölüm — hesap alanı (üye) | "Siparişlerim" | E-27 | Üye oturumu açık | `03 §2.6.1` · K-746 |
| 3.1.8 | Üst bölüm — hesap alanı (üye) | "Çıkış" | §3.6.4 | Üye oturumu açık | `03 §9.2.3` · K-746 |
| 3.1.9 | Üst bölüm — sepet | Dokunma | E-12 | — | `03 §2.3.2` · K-746 |
| 3.1.10 | E-13'ün sadeleşmiş üst bölümü | Logo ya da marka adı · "Sepete dön" | E-01 · E-12 | Menü, arama ve duyuru şeridi yoktur | K-757 |
| 3.1.11 | Menü — "Ürünler" | Birinci, ikinci ya da üçüncü seviye kategori | E-02 | Kategorinin kendisinde ya da alt dallarında yayında ürün var | `02 §3.28.4`, §3.28.6 · `03 §2.1.2` · K-746 |
| 3.1.12 | Menü — Hizmetlerimiz · Referanslarımız | Dokunma | E-07 | Tipin yayında kaydı var | `02 §3.28.4` · `03 §2.2.2` |
| 3.1.13 | Menü — Hakkımızda | Dokunma | E-08 | Hakkımızda Yayında | `02 §3.28.4` |
| 3.1.14 | Menü — SSS | Dokunma | E-09 | Yayında soru var | `02 §3.27.6`, §3.28.4 |
| 3.1.15 | Menü — "menüde göster" işaretli genel sayfa | Dokunma | E-08 | Sayfa Yayında ve işaretli | `02 §3.28.5` |
| 3.1.16 | Menü — İletişim | Dokunma | E-10 | Her zaman; menünün son öğesi | `02 §3.27.8` · K-746, K-747 |
| 3.1.17 | Üst bölümün ince satırı ve altbilgi — sosyal medya ve WhatsApp | Dokunma | Platformun kendi sayfası (ürünün dışında) | Bağlantı girilmişse | `02 §3.27.12` · K-746 |
| 3.1.18 | Altbilgi — genel sayfalar | Dokunma | E-08 | Sayfa Yayında | `02 §3.28.5` · K-747 |
| 3.1.19 | Altbilgi — aydınlatma metni · çerez politikası · "İşlem rehberi" | Dokunma | E-11 | Her sayfada — firmanın düzenlediği metin hiç yayına alınmamışsa o metnin bağlantısı yoktur (5.11.9); "İşlem rehberi" her zaman | `02 §3.24.8`, §3.33.5 · K-747, K-770 |
| 3.1.20 | Altbilgi — ETBİS doğrulama bandı | Dokunma | ETBİS'in doğrulama sayfası (ürünün dışında) | ETBİS doğrulama bilgisi girilmişse | `02 §3.1.4` · K-747 |
| 3.1.21 | Altbilgi — kimlik bloğu | "İletişim" başlığı | E-10 | Her sayfada, E-13 dahil; bloğun kendisi geçiş değildir, bilgi yerinde okunur | `02 §3.1.4`, §3.34.5 · K-747, K-842 |

Dar sınıfta 3.1.3 ve 3.1.11–3.1.17 açılır menünün içindedir; hedefleri değişmez (2.2.4). Menünün sırası ana sayfa düzenine göre değişir (2.2.3); sıra hedefi değiştirmez.

*Kaynak: `02 §3.1.4`, §3.24.8, §3.27.6, §3.27.8, §3.27.12, §3.27.21, §3.28.4–§3.28.6, §3.29.2, §3.29.3, §3.33.5, §6.1.1 · `03 §2.1.2`, §2.1.3, §2.2.2, §2.3.2, §2.6.1, §2.6.2, §9.2.1, §9.2.3 · K-746, K-747, K-757, K-842, K-1208.*

### 3.2 Panelin gezinme iskeleti

Panel çerçevesinin (2.2.8) menüsü sekiz girişlidir ve sırası günlük işten ayara iner (K-749). `02 §10.1.2`'nin on iki alanının her biri bu girişlerden birindedir.

| # | Menü girişi | Alt giriş | Ekran | `02 §10.1.2`'nin alanı | Kaynak |
|---|---|---|---|---|---|
| 3.2.1 | Ana sayfa | — | E-31 | — (bekleyen işler: `02 §10.6.1`) | K-749, K-750 |
| 3.2.2 | Siparişler | — | E-36 → E-37 | Siparişler | K-749 |
| 3.2.3 | Talepler | — | E-38 → E-39 ya da E-37 | Talepler | K-749, K-751 |
| 3.2.4 | Katalog | Ürünler | E-32 → E-33 | Katalog | K-749 |
| 3.2.5 | Katalog | Kategoriler | E-34 | Katalog | K-749 |
| 3.2.6 | Katalog | Kuponlar | E-35 | Katalog | K-749 |
| 3.2.7 | İçerik ve site | Kurumsal içerik | E-41 | Kurumsal içerik ve site | K-749 |
| 3.2.8 | İçerik ve site | Ana sayfa ve menü | E-42 | Kurumsal içerik ve site | K-749 |
| 3.2.9 | İçerik ve site | Marka | E-43 | Marka | K-749 |
| 3.2.10 | Üyeler | — | E-40 | Üye hesapları | K-749 |
| 3.2.11 | Raporlar | Satış özeti | E-51 | İz, özet ve dışa aktarma | K-749 |
| 3.2.12 | Raporlar | İşlem izi | E-52 | İz, özet ve dışa aktarma | K-749 |
| 3.2.13 | Raporlar | Dışa aktarma | E-53 | İz, özet ve dışa aktarma | K-749 |
| 3.2.14 | Ayarlar | Firma kimliği ve satış | E-44 | Firma kimliği ve satış | K-749, K-752 |
| 3.2.15 | Ayarlar | Ödeme yöntemleri | E-45 | Ödeme yöntemleri | K-749 |
| 3.2.16 | Ayarlar | Kargo, süreler ve varsayılanlar | E-46 | Kargo, teslimat ve ödeme süreleri | K-749, K-752 |
| 3.2.17 | Ayarlar | Yasal metinler | E-47 | Yasal metinler | K-749 |
| 3.2.18 | Ayarlar | Yönetici hesapları | E-49 | Yönetici hesapları | K-749 |

**Üst satır** her panel ekranında üç bölgede dört geçiş taşır:

| # | Nereden | Tetikleyici | Nereye | Koşul | Kaynak |
|---|---|---|---|---|---|
| 3.2.19 | Üst satır — satış durumu göstergesi | Dokunma | E-44, "Satış durumu" bölümü | — | K-749, K-752 |
| 3.2.20 | Üst satır | "Siteyi görüntüle" | E-01 (vitrin; §3.7) | — | K-749 |
| 3.2.21 | Üst satır — yöneticinin adı | "Hesabım" | E-50 | — | K-749 |
| 3.2.22 | Üst satır — yöneticinin adı | "Çıkış" | E-29 (§3.6.4) | — | K-749 · `03 §9.2.3` |

Menüde yeri olmayan panel ekranları: E-29 ve E-30 oturumdan önce açılır (§3.5); E-37 ve E-39'a listelerinden, E-33'e ürün listesinden, E-54'e E-50'den ve bağlantıdan, E-50'ye üst satırın "Hesabım"ından (3.2.21) gidilir. E-48 ekran değildir (§4.3).

*Kaynak: `02 §10.1.2`, §10.6.1 · `03 §9.2.3` · K-749, K-750, K-751, K-752.*

### 3.3 Müşteri tarafının geçişleri

Çerçevenin geçişleri §3.1'dedir ve burada yinelenmez.

| # | Nereden | Tetikleyici | Nereye | Koşul | Kaynak |
|---|---|---|---|---|---|
| 3.3.1 | E-01 ürün vitrini | Ürün kartı | E-04 | Yayında ürün var | `03 §2.1.1`, §2.1.5 · K-754 |
| 3.3.2 | E-01 ürün vitrini | Bloğun altındaki birinci seviye kategori bağlantısı | E-02 | Kategoride yayında ürün var | K-754 |
| 3.3.3 | E-01 kurumsal blok | Hakkımızda sayfasının bağlantısı | E-08 | Hakkımızda Yayında | `03 §2.2.1` · K-753 |
| 3.3.4 | E-01 Hizmetlerimiz ve Referanslarımız blokları | İçerik kartı · "Tümünü gör" | E-08 · E-07 | İşaretli kayıt var | `03 §2.2.1` · K-753, K-755 |
| 3.3.5 | E-02 · E-03 | Ürün kartı | E-04 | — | `03 §2.1.5` |
| 3.3.6 | E-02 · E-04 | Kırıntı yolu | E-02 (üst kategori) | Ürün sayfasında yol ana kategoriden üretilir | `02 §3.30.1` · `03 §2.1.2` |
| 3.3.7 | E-04 | Varyantı adediyle sepete ekleme | E-04'te kalır; sonuç kısa süreli bildirimle söylenir, sepete çerçeveden gidilir (3.1.9) | Satış açık; varyant satın alınabilir | `03 §2.1.8`, §2.3.1 · K-743 |
| 3.3.8 | E-07 | İçerik kartı | E-08 | — | `03 §2.2.2`, §2.2.3 |
| 3.3.9 | E-08 (hizmet tanıtımı) | "Bize ulaşın" | E-10, iletişim formu | — | `02 §3.27.4` · `03 §2.2.7` |
| 3.3.10 | E-08 (hizmet tanıtımı, referans iş) | "İlgili ürünler"de ürün kartı | E-04 | Bağlı ürün Yayında | `03 §2.2.4` |
| 3.3.11 | E-10 | İletişim formunun gönderilmesi | E-10'da kalır; ekran gönderim sonrası hâline geçer | Form açık (2.8.3) | `03 §2.2.8`, §2.2.9 |
| 3.3.12 | E-05 · E-06 · boş hâl satırı — E-02, E-03, E-07, E-09, E-12, E-27 (2.7.1.2) | Dönüş bağlantıları | E-01 · E-02 (birinci seviye kategoriler — 2.7.1.2) | — | `02 §3.30.4`, §3.7.6 |
| 3.3.13 | E-12 | Kalemin adı ya da görseli | E-04 | Ürün Yayında | `03 §2.3.2` · K-775 |
| 3.3.14 | E-12 | Ödeme adımına geçiş | E-13 | Satış açık; siparişe girebilecek en az bir kalem var; asgari sipariş tutarı karşılanıyor | `03 §2.3.8` |
| 3.3.15 | E-13 | "Sepete dön" · siparişe girebilecek kalem kalmaması · hiçbir ödeme yönteminin kullanılamaması | E-12 | — | `03 §2.4.8`, §3.2.1.15 · K-757 |
| 3.3.16 | E-13 İletişim bölümü | "Giriş yap" — bölümün başındaki bağlantı ya da e-posta alanının altındaki hatırlatma | E-22 → E-13 | Dönüş §3.6.2 | `03 §2.4.1` · K-758 |
| 3.3.17 | E-13 | "Siparişi onayla — ödeme yükümlülüğü doğar" | E-14 | Özet değişmemiş; kutular işaretli; sipariş doğar | `03 §2.4.8`, §2.4.9 · K-756 |
| 3.3.18 | E-14 (kart) | Sipariş numarası gösterildikten sonra | Ürünün ödeme sayfası — sağlayıcının ödeme formu bu sayfada çerçevede açılır (`08 §2.1.4`; K-1255 (1)) | Ödeme yöntemi kart | `03 §2.4.9`, §2.5.1.1 |
| 3.3.19 | E-14 (havale) | Siparişe ulaşma bağlantısı | Üyede E-16 · misafir alıcıda E-15 | Ödeme yöntemi havale; ekran IBAN'ı, sipariş numarasını, ödenecek toplamı ve son ödeme gününü gösterir; misafire sipariş sayfasına yeni bir giriş yolu açılmaz (`02 §3.22.3`) | `03 §2.5.2.1` · K-776 |
| 3.3.20 | E-27 | Sipariş satırı | E-16 | Üye oturumu açık | `03 §2.6.1` |
| 3.3.21 | E-15 | Sipariş numarası ve e-postayla sorgu | E-16 | İkisi eşleşirse; eşleşmezse E-15'te kalır | `03 §2.6.2` |
| 3.3.22 | E-16 | İptal · gecikme nedeniyle fesih | E-17 | İşlem açık: `03 §1.11.1`–§1.11.3, §1.11.8 | `03 §2.7.1`–§2.7.3, §2.7.7 |
| 3.3.23 | E-16 | Cayma | E-18 | İşlem açık: `03 §1.11.5`, §1.11.6 | `03 §2.8.1.1`, §2.8.2.1 |
| 3.3.24 | E-16 | "Sorun bildir" · ayıp talebini yeniden açma | E-19 | İşlem açık: `03 §1.11.9`, §1.11.10 | `03 §2.9.1`, §2.9.6 |
| 3.3.25 | E-17 · E-18 · E-19 | Son adımın onayı (E-17, E-18) · talebin gönderilmesi ya da yeniden açılması (E-19) · "Vazgeç" | E-16 | Onayda sonuç sipariş sayfasında kalıcı durur | `03 §2.9.2`, §2.9.6 · K-732, K-744 |
| 3.3.26 | E-22 | Kayıt bağlantısı · "şifremi unuttum" | E-20 · E-23 | Kayıt ekranı açık (2.8.3) | `03 §9.1.1`, §9.2.4 |
| 3.3.27 | E-22 · E-20 | "Google ile giriş" | Google'ın sayfası (ürünün dışında) → §3.6 | Google uygulaması kurulumda tanımlı | `03 §9.1.1`, §9.1.6, §9.2.2 |
| 3.3.28 | E-20 | Kaydın gönderilmesi | E-20'de kalır; ekran doğrulama bağlantısının gönderildiğini söyleyen hâline geçer | — | `03 §9.1.2`, §9.1.3 |
| 3.3.29 | E-21 · E-23 (yeni şifre kurulduktan sonra) | Giriş bağlantısı | E-22 | Kayıt doğrulandı ya da daha önce doğrulanmıştı · bağlantının yerine yenisi gönderilmişti — girişte yeniden istenir · şifre kuruldu | `03 §9.1.3`, §9.1.4, §9.2.5 · K-780 |
| 3.3.30 | E-25 | Şifre değiştirme · e-posta değiştirme · hesap silme | E-24 → E-25 | Üç işlem yeniden doğrulama ister | `03 §9.2.6` |
| 3.3.31 | E-25 | Hesap silmenin son adımının onayı | E-25'in sonuç hâli (5.25.13); oturum kapanmıştır | Geri alma bağlantısı açık değil | `03 §9.4.1`, §9.4.2 · K-732, K-781 |
| 3.3.32 | E-25 · E-26 · E-27 | Hesap ekranlarının iç gezinmesi | E-25 · E-26 · E-27 | Üye oturumu açık | K-768 |
| 3.3.33 | E-28 | Şifre sıfırlama bağlantısı eski adrese gönderilir | E-28'de kalır; yeni şifre §3.5.5'in bağlantısıyla E-23'te kurulur | Geri alma bağlantısı geçerli | `03 §9.3.6` |
| 3.3.34 | E-21 (kayıt bağlantısının süresi dolmuş) | Kayıt bağlantısı | E-20 | Kayıt silinmiş; e-posta yeniden kayda açık | `03 §9.1.5`, §3.4.1 · K-780 |
| 3.3.35 | E-21 (yeni e-posta adresinin bağlantısı) | Sonraki adımın bağlantısı | Oturum açıksa E-25 · değilse E-22 (§3.6.1) | Değişiklik geçerli oldu ya da bağlantı geçersiz | `03 §9.3.5`, §4.1.1 · K-734, K-780 |
| 3.3.36 | E-25 (şifresi olmayan hesap) | Şifre belirleme | E-23, isteme adımı; e-posta ön dolu | Hesapta şifre yok — Google ile açılmış hesap | `02 §3.13.8`, §3.13.10 · `03 §9.3.3`, §9.2.4 |
| 3.3.37 | E-24 (Google girişi taşıyan hesap) | Google ile doğrulama | Google'ın sayfası (ürünün dışında) → E-25, başlatılan işlemin formu | Google uygulaması kurulumda tanımlı | `02 §3.13.13` · `03 §9.2.6` |
| 3.3.38 | E-14 (kart) | Ödeme sağlayıcısına onaydan sonra bağlanılamaması | E-12 | Sipariş kendiliğinden iptal edilir; sepet korunur | `03 §10.1.1.2` |
| 3.3.39 | E-14 | Ekranın yeniden açılması | Üyede E-16 · misafir alıcıda E-15 | Sipariş artık Alındı + Bekliyor değil — Ödendi ya da İptal edildi; havalede iptal edildi ya da ödemesi alındı | `03 §2.4.9`, §3.2.1.16 · K-840 · K-1209 |
| 3.3.40 | E-25 — hesap silmenin sonuç hâli | "Sipariş takibi" · "Ana sayfa" | E-15 · E-01 | Hesap silindi; sonuç hâli bir kez görünür (5.25.13) | §5.25.13 · `03 §9.4.2` · K-781, K-1617 |
| 3.3.41 | E-15 — başka iki yolun hatırlatması | "Giriş yap" | E-22 | Üye siparişini hesabındaki sipariş geçmişinden açar; girişten sonra dönüş §3.6 | §5.15.3 · `02 §3.22.3` · `03 §2.6.1`, §2.6.3 · K-1617 |
| 3.3.42 | E-16 — teslimat bölgesi | "Takip et" | Kargo şirketinin takip sayfası (ürünün dışında) | Kargoya verilmiş; şirket listedeki şirketlerden biri — "Diğer"de bağlantı yoktur | §5.16.8 · `02 §3.20.7`, §3.20.8 · `03 §2.5.3.3` · K-1617 |
| 3.3.43 | E-20 — "e-posta zaten kayıtlı" alan mesajı | Mesajdaki "Giriş yap" bağlantısı | E-22 | E-posta bir müşteri hesabına ya da bekleyen kayda ait | §5.20.9 · `02 §3.13.11` · `03 §3.4.3` · K-1617 |
| 3.3.44 | E-10 · E-13 · E-16 · E-17 · E-18 · E-19 · E-20 · E-22 — kişisel veri alanı açan formlar | Aydınlatma metninin bağlantısı | E-11 | Form açık; firmanın düzenlediği aydınlatma metni yayında | §2.12.1.6 · §5.19.3 (4) · `02 §3.33.5` · K-1617 |
| 3.3.45 | E-10 — şubeler | "Haritada aç" | Haritanın sayfası (ürünün dışında) | Şubenin harita bağlantısı girilmişse | §5.10.4 · `02 §3.27.7`, §3.27.11 · K-1617 |

**Sipariş sayfasına (E-16) üç yoldan girilir** (`02 §3.22.3`): üyenin sipariş geçmişi (3.3.20) · misafir alıcının sipariş takibi girişi (3.3.21) · sipariş e-postasındaki bağlantı (3.5.1). Kart ödemesinden dönüş de sipariş sayfasına iner (3.5.8).

*Kaynak: `02 §3.7.6`, §3.13.8, §3.13.10, §3.13.13, §3.22.3, §3.27.4, §3.30.1, §3.30.4 · K-1209 · `03 §1.11.1`–§1.11.10, §2.1–§2.9, §3.4.1, §4.1.1, §9.1, §9.2, §9.3.3, §9.3.5, §9.3.6, §9.4 · K-732, K-743, K-744, K-753…K-758, K-768, K-775, K-776, K-780, K-781, K-1255, K-1617 (ekran tanımlarının yazdığı yedi bağlantı grubunun satırları: 3.3.40–3.3.45; `02 §3.13.11`, §3.20.7, §3.20.8, §3.27.7, §3.27.11, §3.33.5 · `03 §2.5.3.3`, §3.4.3, §9.4.2 · §2.12.1.6, §5.10.4, §5.15.3, §5.16.8, §5.19.3, §5.20.9, §5.25.13).*

### 3.4 Panelin geçişleri

Menünün geçişleri §3.2'dedir. Panelin omurgası sayaçtan siparişe iner: ana sayfa → süzülmüş liste → kayıt → işlem (K-741).

| # | Nereden | Tetikleyici | Nereye | Koşul | Kaynak |
|---|---|---|---|---|---|
| 3.4.1 | E-29 | Giriş | E-31 ya da istenen panel ekranı (§3.6.1) | Yönetici hesabı; şifreyle | `03 §9.2.7` |
| 3.4.2 | E-31 "Bekleyen işler" | Sayaç | E-36'nın o sayaca süzülmüş hâli — beş sayaç; "açık talep" sayacında E-38'in açık taleplere süzülmüş hâli | Sıfır sayaç da boş listeye götürür | `02 §10.6.1` · `03 §8.9.1` · K-750, K-751 |
| 3.4.3 | E-31 "Uyarılar" | Uyarı satırı | Satış kapalı: karşılanmayan koşulun ekranı — E-44, E-45, E-46 ya da E-47 · "firma bildirimleri ulaşmıyor": E-44 · "e-posta ulaşmadı" satırı: E-36'nın bu işarete süzülmüş hâli · kart iadesinin gerçekleşmediği uyarısı ve sonucunun beklendiği uyarısı: E-36'nın "iade ve geri ödeme bekleyen" sayacına süzülmüş hâli (K-940) · kanal uyarısı: geçiş taşımaz — çözümü kurulum ayarıdır | Koşul sürerken | `02 §6.1.1`, §10.6.1 · K-750, K-760, K-761, K-769, K-940 |
| 3.4.4 | E-31 kurulum kontrol listesi | Madde | Kimlik alanları: E-44 · ödeme yöntemi: E-45 · aydınlatma metni ve çerez politikası: E-47 · iade adresi: E-46 | Madde eksikken | `02 §10.8.2` · `03 §8.7.1.1` · K-750, K-752 |
| 3.4.5 | E-31 "Müşteriden beklenenler" | "IBAN bekleniyor" satırı · "Tümünü gör" | Satır: E-37 · "Tümünü gör": E-36'nın "IBAN bekleniyor" süzgeciyle | — | K-750, K-802 |
| 3.4.6 | E-36 | Sipariş satırı | E-37 | — | `03 §8.2.11` |
| 3.4.7 | E-37 | Sipariş işlemi ya da müdahale | E-37'de kalır: işlemin formu, ardından onay penceresi (OB-04); sonuçta siparişin güncel hâli | İşlem açık: `03 §1.11.15`–§1.11.41 | `03 §8.2`–§8.4 · K-744 |
| 3.4.8 | E-38 | Talep satırı | İletişim talebi: E-39 · ayıp talebi: E-37, siparişin ayıp talebi bölümü | — | `03 §8.4.10`, §8.6.4.2 · K-751 |
| 3.4.9 | E-39 · E-37 (ayıp talebi bölümü) | Listeye dönüş | E-38, bırakılan süzgeçle | — | K-766 |
| 3.4.10 | E-32 | Yeni ürün · ürün satırı | E-33 | — | `03 §8.1.1` |
| 3.4.11 | E-33 | "Önizle" ya da "Sitede gör" | E-04 (vitrin; §3.7) — arşivdeki üründe E-05 | Taslak üründe "Taslak" bandıyla | `03 §8.1.7` · K-748, K-749, K-827 |
| 3.4.12 | E-41 | Kayıt satırı · yeni kayıt | E-41'in kayıt formu | — | `03 §8.6.1.1` |
| 3.4.13 | E-41 kayıt formu | "Önizle" ya da "Sitede gör" | E-08; kendi sayfası olmayan kayıtta göründüğü yer — E-09, E-10 ya da duyuru şeridi (vitrin; §3.7) | — | `03 §8.6.1.3` · K-748 |
| 3.4.14 | E-40 | Üyenin bağlı siparişi | E-37 | Kayıt bulunmuşsa | `03 §9.4.5` |
| 3.4.15 | E-44 "Satış durumu" bölümü | Karşılanmayan koşulun bağlantısı | E-44'ün kimlik formu · E-45 · E-46 · E-47 | Koşul karşılanmıyorken | K-752 |
| 3.4.16 | E-50 | Şifre ya da e-posta değiştirme | E-54 (yeniden doğrulama) → E-50 | — | `03 §9.3.7` |
| 3.4.17 | E-49 | Davet · geri çekme · kaldırma | E-49'da kalır | — | `03 §8.8.1`, §8.8.3, §8.8.5 |
| 3.4.18 | E-30 | Hesabın açılması | E-29, davetin adresi ön dolu | Geçerli davet; geçersiz bağlantıda mesajın altındaki bağlantıyla | `03 §8.8.2` · K-807 |
| 3.4.19 | E-33 — stok ya da kontenjan alanı | Ayrılmış adedi tutan sipariş | E-37 | Ödemesi beklenen sipariş varken | `02 §3.6.7` · `03 §8.1.3` |
| 3.4.20 | E-33 · E-37 | "Listeye dön" | E-32 · E-36 — bırakılan sayfa, arama ve süzgeçle | — | K-766, K-802 |
| 3.4.21 | E-39 | "Siparişlerde ara" · "Üye kaydında ara" | E-36 · E-40 — arama talebin e-postasıyla yapılmış | — | `03 §8.6.4.2`, §8.6.4.3 · K-810 |
| 3.4.22 | E-47 — aydınlatma metninin tamamlanma satırı | Eksik firma kimliği alanının bağlantısı | E-44, kimlik formu | Aydınlatmanın yer tutucusunu besleyen kimlik alanı boşken | `02 §3.33.2` · K-818 |
| 3.4.23 | E-54 — yeni adresin bağlantısı · geri alma bağlantısı | Sonraki adımın bağlantısı | Oturum açıksa E-50 · değilse E-29 (§3.6.1) | Değişiklik geçerli oldu, geri alındı ya da bağlantı geçersiz | `03 §9.3.7` · K-780, K-819 |
| 3.4.24 | E-45 — havale bölümünün ödeme süresi notu | Not bağlantısı | E-46 | — | §9.17.4 · `02 §3.21.5` · K-1617 |
| 3.4.25 | E-37 — teslimat bölgesi | "Takip et" | Kargo şirketinin takip sayfası (ürünün dışında) | Kargoya verilmiş; şirket listedeki şirketlerden biri | §9.9.9 · `02 §3.20.7`, §3.20.8 · K-1617 |
| 3.4.26 | E-36 · E-38 · E-52 — boş hâl satırı (3.3.12'nin panel karşılığı) | "Ana sayfaya dön" | E-31 | Hiç kayıt yok (süzgeç ya da arama yokken); süzgecin sonucu boşsa çıkış süzgeci kaldırmaktır ve listede kalır (§2.13.2) | §9.8.13, §9.10.12, §9.23.11 · §2.7.1.2 · K-1617 |

*Kaynak: `02 §3.6.7`, §3.33.2, §6.1.1, §10.6.1, §10.8.2 · `03 §1.11.15`–§1.11.41, §8.1.1, §8.1.3, §8.1.7, §8.2–§8.4, §8.6.1, §8.6.4.2, §8.6.4.3, §8.7.1.1, §8.8, §8.9.1, §9.2.7, §9.3.7, §9.4.5 · K-741, K-744, K-748…K-752, K-760, K-761, K-766, K-769, K-802, K-807, K-810, K-818, K-827, K-940, K-1617 (3.4.24, 3.4.25, 3.4.26: §9.9.9, §9.17.4, §9.8.13, §9.10.12, §9.23.11; `02 §3.20.7`, §3.20.8, §3.21.5) · devir: K-653.*

### 3.5 Sitenin dışından girişler

Kullanıcının bir e-postadaki bağlantıyla, bir dış sayfadan dönerek ya da adresi doğrudan açarak geldiği girişler. E-postanın metni ve bağlantının biçimi Entegrasyon Spesifikasyonu'nun, adreslerin biçimi API Tasarımı'nın işidir; burada yalnız inilen ekran yazılır.

| # | Nereden | Tetikleyici | Nereye | Koşul | Kaynak |
|---|---|---|---|---|---|
| 3.5.1 | Sipariş e-postası | Sipariş sayfasının bağlantısı — misafirde ve hesabı silinmiş müşterinin siparişinde erişim anahtarlı; üyede hesaptaki sipariş sayfasının adresi (K-1240 (4), K-1249 (1), K-1256) | E-16 — erişim anahtarlıda e-posta sormadan; üyenin sayfası girişsiz açılmaz, oturum yoksa giriş istenir | Siparişin kişisel verileri imha edilmemiş | `02 §3.22.5` · `03 §2.6.3` |
| 3.5.2 | Sipariş e-postası | Dijital ürünün indirme bağlantısı | E-16 — aynı kapı | 3.5.1 | `02 §3.22.3` · `03 §2.6.3` |
| 3.5.3 | B-14 "IBAN gerekli" e-postası | Sipariş sayfasının bağlantısı | E-16; kalemin — geç gelen ödemenin geri ödemesinde müşteriden beklenen bölgesinin — IBAN alanı açıktır (2.12.3.2, 5.16.4) | IBAN isteği sürüyor | `03 §7.1.29`–§7.1.34 |
| 3.5.4 | E-posta doğrulama bağlantısı (kayıt) | Bağlantı | E-21 | Geçerliyse doğrulama adımı açılır ve hesap ekrandaki tek düğmeyle doğrulanır — açılış doğrulamaz (K-904); süresi dolmuşsa ekran bunu söyler | `03 §9.1.4`, §9.1.5 · K-904 |
| 3.5.5 | Şifre sıfırlama bağlantısı | Bağlantı | Müşteri hesabında E-23 · yönetici hesabında E-29 | Bağlantı tek kullanımlık ve ömrü içinde | `03 §9.2.4`, §9.2.5, §9.2.8 |
| 3.5.6 | Yeni e-posta adresinin doğrulama bağlantısı | Bağlantı | Müşteri hesabında E-21 · yönetici hesabında E-54 | Bağlantı ömrü içinde | `03 §9.3.5`, §9.3.7 |
| 3.5.7 | "Bu değişikliği ben yapmadım" bağlantısı | Bağlantı | Müşteri hesabında E-28 · yönetici hesabında E-54 | Z-45 içinde | `03 §9.3.6`, §9.3.7 |
| 3.5.8 | Ödeme sağlayıcısının formu (ödeme sayfasında çerçevede) | 3D Secure'dan dönüş — çerçevede yüklenir ama sipariş sayfasını çerçevede açmaz: çerçevesiz, tek cümlelik **geçiş sayfası** görünür — "Siparişinize yönlendiriliyorsunuz; yönlendirilmezseniz *Siparişime git*." (sitenin başlığı ve altlığı yoktur; bağlantı metni "Siparişime git") — ve üst pencereyi sipariş sayfasına götürür; betik kapalıysa aynı adrese giden bağlantı durur. Geçiş sayfası ekran sayılmaz (dönüş ucunun yanıtıdır; ekran envanteri değişmez) | E-16, üst pencerede; sonuç gelmemişse sayfa ödemenin beklendiğini söyler (`08 §2.1.4` madde 3; K-1255 (1), K-1259) | Kart ödemesi | `03 §2.5.1.2`, §2.5.1.3 |
| 3.5.9 | Google'ın sayfası | Girişten dönüş | §3.6'nın dönüş yeri; Google e-postayı doğrulanmamış verdiyse E-20; veri toplayan girişlerin kapısı kapalıyken yeni hesap açacak dönüşte E-22, formun başındaki mesajla (5.22.10); Google adres için yetkili değilse ve hesap Google'a bağlı değilse yine E-22, teyit mesajıyla (5.22.15) | — | `03 §9.1.6`, §9.1.7, §9.2.2 |
| 3.5.10 | Yönetici daveti e-postası | Davet bağlantısı | E-30; bağlantı kullanılmış, süresi dolmuş ya da geçersizleşmişse ekran süresi dolmuş davetin mesajını gösterir | — | `03 §8.8.2` |
| 3.5.11 | Paylaşılmış ya da arama motorundan gelen ürün adresi | Adres | Yayında: E-04 · Arşiv: E-05 · Taslak ya da silinmiş: E-06 — yöneticiye taslak, bantla (§2.9) | — | `03 §2.1.10`, §2.1.11 |
| 3.5.12 | Paylaşılmış içerik adresi | Adres | Yayında: E-08 · Taslak ya da silinmiş: E-06 — yöneticiye taslak, bantla | — | `03 §2.2.10` |
| 3.5.13 | Var olmayan adres | Adres | E-06 | — | `02 §3.30.4` |
| 3.5.14 | Oturum gerektiren ekranın adresi | Adres | Vitrinde E-22, panelde E-29 → istenen ekran (§3.6.1) | Oturum yok | K-768 |
| 3.5.15 | Google girişinin teyit bağlantısı | Bağlantı | E-21 (müşteri hesabı); geçerliyse onay adımı açılır ve Google girişi hesaba ekrandaki tek düğmeyle bağlanır — açılış onaylamaz (K-904), oturum açılmaz; süresi dolmuşsa ekran bunu söyler (5.21.14, 5.21.15) | Bağlantı ömrü içinde (Z-2) | `03 §9.2.2`, §3.4.18 · K-1281 |

Firmaya ve yöneticilere giden bildirimlerin (F-1…F-6) panelde indiği ekran bu tabloda yoktur: bildirimin taşıdığı bağlantı Entegrasyon Spesifikasyonu'nda yazılır; bağlantı bir panel ekranına iniyorsa 3.5.14 işler.

*Kaynak: `02 §3.22.3`, §3.22.5, §3.30.4 · `03 §2.1.10`, §2.1.11, §2.2.10, §2.5.1.2, §2.5.1.3, §2.6.3, §7.1.29–§7.1.34, §8.8.2, §9.1.4–§9.1.7, §9.2.2, §9.2.4, §9.2.5, §9.2.8, §9.3.5–§9.3.7 · K-768, K-904, K-1240, K-1249, K-1255, K-1256, K-1259, K-1281.*

### 3.6 Girişten ve çıkıştan dönüş

**3.6.1 Oturum gerektiren bir ekrana oturumsuz gelen kullanıcı kendi kapısının giriş ekranına götürülür ve girişten sonra istediği ekrana iner** (K-768): hesap ekranlarında (E-25, E-26, E-27) vitrin girişi (E-22), panel ekranlarında panel girişi (E-29). İki kapı ayrıdır ve birbirinin hesabını aramaz (`02 §10.2.5`). Panel girişini doğrudan açan yönetici E-31'e iner.

**3.6.2 Ödeme adımından girişe giden müşteri girişten sonra ödeme adımına döner ve yazdıkları durur** (K-758). Müşteri ödeme adımını üye olarak görür: iletişim e-postası hesabın e-postasıdır; sepetler birleşmiştir — birleşme bir şey eklediyse bu ekranın başında bir kez söylenir (2.3.1.3) ve özet yeniden hesaplanır —; misafirken yazdığı teslimat ve fatura adresi formda yeni adres olarak durur ve adres defteri seçenek olarak yanına gelir; girilmiş kupon kodu yeniden uygulanır, geçersizse söylenir. Girişten vazgeçen müşteri ödeme adımına yazdıklarıyla döner. Yazılanlar yalnız o tarayıcıda ve o ziyaret boyunca korunur ve sipariş onaylanmadan bir kayıt oluşturmaz.

**3.6.3 Giriş ekranını çerçeveden kendisi açan müşteri girişten sonra geldiği vitrin sayfasına döner** (K-768); geldiği sayfa bir giriş, kayıt, sıfırlama ya da bağlantı iniş ekranıysa ana sayfaya iner. Google ile giriş aynı dönüş yerini kullanır (3.5.9). Giriş yerine kayda ya da şifre sıfırlamaya sapan kullanıcıya dönüş sözü verilmez: bu yollar e-postadaki bağlantıyla sürer ve giriş ekranında biter (3.3.29); sepeti durur (K-758).

**3.6.4 Çıkış.** Çıkış yapan müşteri bulunduğu sayfa oturum gerektirmiyorsa o sayfada kalır, gerektiriyorsa ana sayfaya iner; sepeti hesapta kalır ve o tarayıcıda sepet boş görünür (`03 §2.3.7`). Çıkış yapan yönetici panel girişine iner (K-768).

**3.6.5 Kendiliğinden kapanan oturum.** Oturumu kapanan kullanıcı oturum gerektiren bir işlem yaptığında ekran oturumun kapandığını söyler ve girişe götürür; dönüş 3.6.1'dir. Ödeme adımında kapanan oturumda dönüş 3.6.2'dir: müşteri ödeme adımına döner, sepeti hesabındadır ve yazmakta olduğu yeni adres durur (K-758). Ödeme sağlayıcısının sayfasındayken kapanan oturum siparişi etkilemez. Panelde ve hesap ekranlarında kaydetme anında oturum kapanmışsa form gönderilmez; ekran girişe götürmeden önce oturumun kapandığını ve kaydedilmemiş değişikliklerin girişten sonra korunmayacağını söyler; dönüş 3.6.1'dir (K-844).

*Kaynak: `02 §3.16.4`, §10.2.5 · `03 §2.3.6`, §2.3.7, §2.4.1, §9.2.1, §9.2.3, §9.2.7 · K-758, K-768, K-844 · §1.3 GAP-4 · devir: K-99.*

### 3.7 Panel ile vitrin arasındaki geçişler

| # | Nereden | Tetikleyici | Nereye | Koşul | Kaynak |
|---|---|---|---|---|---|
| 3.7.1 | Panelin her ekranı — üst satır | "Siteyi görüntüle" | E-01; sayfanın başında yönetici şeridi | Panel oturumu açık | K-748, K-749 |
| 3.7.2 | E-33 · E-41 kayıt formu | "Önizle" (taslak kayıt) ya da "Sitede gör" (yayındaki kayıt) | Kaydın vitrindeki sayfası; taslakta "Taslak" bandıyla | Kayıt kaydedilmiş | `03 §8.1.7`, §8.6.1.3 · K-748, K-749 |
| 3.7.3 | Vitrinin her sayfası — yönetici şeridi | "Panele dön" | E-31 | Panel oturumu açık | K-748 |
| 3.7.4 | Önizlenen taslak kaydın sayfası — "Taslak" bandı | "Düzenlemeye dön" | Kaydın panel formu — E-33 ya da E-41 | Panel oturumu açık | K-748 |
| 3.7.5 | Vitrin — yönetici oturumu kapanmışken taslak adresi | Adres | E-06 | Panel oturumu yok | `02 §3.27.25` · K-748 |

Yönetici oturumu vitrinin hesap alanını ve sepetini değiştirmez (2.9.4): yönetici şeridi açıkken hesap alanının geçişleri §3.1'deki gibi, o tarayıcıdaki müşteri oturumuna göre işler.

*Kaynak: `02 §3.27.25`, §10.2.5 · `03 §8.1.7`, §8.6.1.3 · K-748, K-749 · §1.3 GAP-6.*

## 4. Ekran envanteri

**Yazım turunun 1. oturumu (2026-10-04, v0.6; K-764).** Envanter matrisin aday listesinden (§1.1.2) doğdu: 54 aday kimliğin 53'ü ekrandır, biri düşmüştür. **Müşteri tarafı 28 ekran (E-01…E-28), panel 25 ekran (E-29…E-47, E-49…E-54).** Kimlikler yeniden numaralanmadı (konvansiyon 2); aday listeden her fark §4.3'te gerekçesiyle durur. "Tanım" sütunu ekranın yazılacağı alt bölümdür (başlık notunun alt bölüm haritası; K-763). Aktör adları konvansiyon 7'nin adlarıdır.

### 4.1 Müşteri tarafının ekranları

| # | Ekran | Aktör(ler) | Amaç | Tanım |
|---|---|---|---|---|
| E-01 | Ana sayfa | Ziyaretçi · Müşteri | Firmanın seçtiği düzende kurumsal tanıtımı ve ürün vitrinini birlikte gösterir. | §5.1 |
| E-02 | Kategori sayfası | Ziyaretçi · Müşteri | Bir kategorinin ve alt dallarının ürünlerini tek listede gösterir ve süzdürür. | §5.2 |
| E-03 | Arama sonuçları | Ziyaretçi · Müşteri | Ürün adında yapılan aramanın sonucunu kategori sayfasının düzeniyle gösterir. | §5.3 |
| E-04 | Ürün sayfası | Ziyaretçi · Müşteri | Ürünün bilgisini gösterir, varyantı seçtirir ve sepete ekletir. | §5.4 |
| E-05 | Arşivlenmiş ürün sayfası | Ziyaretçi · Müşteri | "Bu ürün artık satılmıyor" bilgisini fiyatsız gösterir. | §5.5 |
| E-06 | "Sayfa bulunamadı" sayfası | Ziyaretçi · Müşteri | Var olmayan ya da ziyaretçiye kapalı adreste dönüş yollarını gösterir. | §5.6 |
| E-07 | İçerik liste sayfası | Ziyaretçi · Müşteri | Hizmet tanıtımlarını ya da referans işleri firmanın sırasıyla listeler. | §5.7 |
| E-08 | İçerik sayfası | Ziyaretçi · Müşteri | Hakkımızda'yı, bir hizmet tanıtımını, bir referans işi ya da bir genel sayfayı gösterir. | §5.8 |
| E-09 | Sık sorulan sorular sayfası | Ziyaretçi · Müşteri | Bütün soruları ve cevapları tek sayfada listeler. | §5.9 |
| E-10 | İletişim sayfası ve formu | Ziyaretçi · Müşteri | Firmanın iletişim ve yasal kimlik bilgilerini, şubeleri ve iletişim formunu — gönderim sonrası hâliyle — taşır. | §5.10 |
| E-11 | Yasal metin sayfası | Ziyaretçi · Müşteri | Aydınlatma metnini, çerez politikasını ya da "İşlem rehberi"ni gösterir. | §5.11 |
| E-12 | Sepet | Ziyaretçi · Müşteri | Kalemleri güncel fiyat ve satın alınabilirlikle gösterir ve ödeme adımına geçirir. | §5.12 |
| E-13 | Ödeme adımı | Müşteri | Tek ekranda e-postayı, adresleri, kuponu ve ödeme yöntemini alır; onay özetini, iki yasal metni ve onay kutularını gösterir ve siparişi onaylatır. | §5.13 |
| E-14 | Sipariş teyit ve bekleme ekranı | Müşteri | Siparişin alındığını, numarasını, havalede IBAN'ı ve kartta ödemenin beklendiğini gösterir. | §5.14 |
| E-15 | Sipariş takibi girişi | Misafir alıcı | Sipariş numarası ve e-postayla sipariş sayfasını açtırır. | §5.15 |
| E-16 | Sipariş sayfası | Müşteri | Siparişin durumunu ve bütün bilgisini gösterir; o anda açık işlemleri sunar. | §5.16 |
| E-17 | İptal ve gecikme feshi ekranı | Müşteri | Siparişi, kalemi ya da kalemin bir kısmını (adet) iptal ettirir ya da gecikme nedeniyle feshettirir; havalede IBAN'ı alır; son adımda onaylatır. | §5.17 |
| E-18 | Cayma beyanı ekranı | Müşteri | Kalemi ve adedini seçtirir, iade adresini ve yükümlülüğü gösterir, beyanı ve havalede IBAN'ı alır; son adımda onaylatır. | §5.18 |
| E-19 | Ayıp talebi ekranı | Müşteri | Kalemi ve ayıplı adedi seçtirir ve sorunun açıklamasını alır; talebi yeniden açtırır. | §5.19 |
| E-20 | Kayıt ekranı | Ziyaretçi | Ad, e-posta ve şifreyle hesap açtırır; doğrulama bağlantısını yeniden istetir. | §5.20 |
| E-21 | Doğrulama bağlantısının iniş ekranı | Kullanıcı | Kayıt ya da yeni e-posta doğrulamasını tek düğmeyle tamamlatır ve sonucunu — geçersiz bağlantı dahil — söyler (K-904). | §5.21 |
| E-22 | Müşteri girişi | Ziyaretçi · Üye | E-posta ve şifreyle ya da Google ile giriş yaptırır. | §5.22 |
| E-23 | Şifre sıfırlama ekranları | Kullanıcı | Sıfırlama bağlantısını istetir ve yeni şifreyi kurdurur. | §5.23 |
| E-24 | Yeniden doğrulama ekranı | Üye | Şifre, e-posta değişikliği ve hesap silmeden önce kimliği yeniden doğrular. | §5.24 |
| E-25 | Hesap — profil ve güvenlik | Üye | Adı, e-postayı ve şifreyi değiştirtir; bekleyen e-posta değişikliğini gösterir; hesabı sildirir. | §5.25 |
| E-26 | Adres defteri | Üye | Kayıtlı adresleri ekletir, düzenletir ve sildirir. | §5.26 |
| E-27 | Sipariş geçmişi | Üye | Hesaba bağlı siparişleri listeler ve sipariş sayfasına götürür. | §5.27 |
| E-28 | E-posta değişikliğini geri alma ekranı | Kullanıcı | "Bu değişikliği ben yapmadım" bağlantısıyla açılır; değişikliği tek düğmeyle geri aldırır, sonucunu söyler; yeni şifrenin önceki adrese gönderilen sıfırlama bağlantısıyla kurulacağını bildirir (K-839). | §5.28 |

### 4.2 Panelin ekranları

Panel ekranlarının aktörü Yönetici'dir; yönetim tarafı tek roldür (`02 §1.3`). Davet, sıfırlama ve e-postadaki bağlantıyla açılan ekran ve adımlarda aktör Kullanıcı'dır; panel girişinde Yönetici'dir. "Menü" sütunu ekranın panel menüsündeki yeridir (§3.2).

| # | Ekran | Aktör(ler) | Amaç | Menü | Tanım |
|---|---|---|---|---|---|
| E-29 | Panel girişi ve şifre sıfırlama | Yönetici · Kullanıcı | Yöneticiyi şifreyle panele alır; panel şifresini sıfırlatır. | — (oturumdan önce) | §9.1 |
| E-30 | Yönetici daveti kabul ekranı | Kullanıcı | Davet bağlantısından, ad ve şifreyle yönetici hesabını açtırır. | — (oturumdan önce) | §9.2 |
| E-31 | Panel ana sayfası | Yönetici | Uyarıları, kurulum kontrol listesini, bekleyen işleri sayaçlarla ve "IBAN bekleniyor" listesini gösterir. | Ana sayfa | §9.3 |
| E-32 | Ürün listesi | Yönetici | Ürünleri yayın durumlarıyla listeler, adla aratır ve yayın durumuna göre süzdürür. | Katalog › Ürünler | §9.4 |
| E-33 | Ürün formu | Yönetici | Ürünü, varyantlarını, stoğunu, görsellerini, indirimini, dijital dosyasını ve cayma istisnasını düzenletir. | Katalog › Ürünler | §9.5 |
| E-34 | Kategori ağacı | Yönetici | Kategori ağacını kurdurur ve dalları taşıtır. | Katalog › Kategoriler | §9.6 |
| E-35 | Kuponlar | Yönetici | Kuponları listeler ve düzenletir. | Katalog › Kuponlar | §9.7 |
| E-36 | Sipariş listesi | Yönetici | Siparişleri aratır; iki eksenin durumuna, bekleyen işe ve işarete göre süzdürür; sayaçların süzülmüş listesidir. | Siparişler | §9.8 |
| E-37 | Sipariş ayrıntısı | Yönetici | Siparişin bütün bilgisini gösterir; yürütüm işlemlerini ve müdahaleleri yaptırır; siparişin ayıp talebini okutur, çözüldü işaretletir ve yeniden açtırır. | Siparişler | §9.9 |
| E-38 | Talepler | Yönetici | İletişim ve ayıp taleplerini tür sütunuyla tek listede gösterir; türe ve duruma göre süzdürür. | Talepler | §9.10 |
| E-39 | İletişim talebi ayrıntısı | Yönetici | Bir iletişim talebini okutur, kapattırır ve yeniden açtırır. | Talepler | §9.11 |
| E-40 | Üye kaydı görünümü | Yönetici | Bir üyeyi e-postayla aratır, kaydını salt okunur gösterir ve talep üzerine sildirir. | Üyeler | §9.12 |
| E-41 | Kurumsal içerik | Yönetici | İçerik tiplerinin, genel sayfaların ve duyurunun kayıtlarını listeler ve düzenletir. | İçerik ve site › Kurumsal içerik | §9.13 |
| E-42 | Ana sayfa ve menü | Yönetici | Ana sayfa düzenini seçtirir, menü adlarını ve sosyal bağlantıları düzenletir. | İçerik ve site › Ana sayfa ve menü | §9.14 |
| E-43 | Marka | Yönetici | Logoyu, marka adını, site simgesini, marka rengini ve platform imzasını ayarlatır. | İçerik ve site › Marka | §9.15 |
| E-44 | Firma kimliği ve satış | Yönetici | Satış durumunu ve kapının koşullarını gösterir, satışı geçici olarak kapattırır; firma tipine göre yasal kimlik ve iletişim bilgilerini girdirir. | Ayarlar › Firma kimliği ve satış | §9.16 |
| E-45 | Ödeme yöntemleri | Yönetici | Havaleyi açtırır, kapattırır ve IBAN'ı girdirir. | Ayarlar › Ödeme yöntemleri | §9.17 |
| E-46 | Kargo, süreler ve varsayılanlar | Yönetici | Kargo ücretini ve eşikleri, teslimat illerini, süreleri, ürün varsayılanlarını ve iade adresini düzenletir. | Ayarlar › Kargo, süreler ve varsayılanlar | §9.18 |
| E-47 | Yasal metinler | Yönetici | Aydınlatma metnini ve çerez politikasını düzenletip yayımlatır; üretilen iki metni gösterir. | Ayarlar › Yasal metinler | §9.19 |
| E-49 | Yönetici hesapları | Yönetici | Yöneticileri listeler; davet ettirir, daveti geri çektirir ve yönetici kaldırtır. | Ayarlar › Yönetici hesapları | §9.20 |
| E-50 | Yöneticinin kendi hesabı | Yönetici | Yöneticinin kendi adını, e-postasını ve şifresini değiştirtir. | Üst satır › "Hesabım" | §9.21 |
| E-51 | Satış özeti | Yönetici | Seçilen dönemin satış ölçülerini gösterir. | Raporlar › Satış özeti | §9.22 |
| E-52 | İşlem izi | Yönetici | Yönetici işlemlerinin izini tarih ve yönetici süzgeciyle okutur. | Raporlar › İşlem izi | §9.23 |
| E-53 | Dışa aktarma | Yönetici | Siparişleri, üye listesini ve iletişim taleplerini dosya olarak dışa aktartır. | Raporlar › Dışa aktarma | §9.24 |
| E-54 | Yönetici hesabının doğrulama ekranları | Yönetici · Kullanıcı | Yöneticinin kimliğini şifre ve e-posta değişikliğinden önce yeniden doğrular; yeni adresin doğrulamasını tek düğmeyle tamamlatır ve sonucunu söyler (K-904); "bu değişikliği ben yapmadım" bağlantısında değişikliği tek düğmeyle geri aldırır (K-839). | — (E-50'den ve bağlantıdan) | §9.25 |

### 4.3 Aday listeden envantere farklar ve düşen kimlik

Aday listenin 54 kimliğinden envantere geçişte değişen her şey bu tablodadır (K-764); tabloda olmayan aday adı, aktörü ve amacıyla aynen geçti. Düşen kimlik yeniden verilmez.

| Aday (§1.1.2) | Envanterde | Gerekçe |
|---|---|---|
| E-48 Satışın geçici kapatılması | **Düştü → E-44.** Anahtar "Firma kimliği ve satış" ekranının başındaki "Satış durumu" bölümündedir | Ekran değil, ayardır: kaynak onu "anahtar" diye adlandırır ve `02 §10.1.2` "Firma kimliği ve satış" alanında sayar; tek anahtar için ayrı ekran bir menü girişi açardı (K-738, K-752). Sekiz matris satırı E-44'e taşındı (§1.2) |
| E-44 Firma kimliği | Ad: **Firma kimliği ve satış**; amaç satış durumunu ve geçici kapatma anahtarını da taşır | E-48'in düştüğü yer; ad `02 §10.1.2`'nin alan adıdır (K-752) |
| E-38 Ayıp talepleri | Ad: **Talepler**; iletişim ve ayıp taleplerinin tek listesi | "Açık talep" sayacı tektir ve iki türü birlikte sayar; iki liste ya da iki sekme sayaç ile listeyi ayrıştırırdı (K-751). Listenin iletişim talebi yüzünü taşıyan altı matris satırı E-38'i de aldı (§1.2) |
| E-39 İletişim talepleri | Ad: **İletişim talebi ayrıntısı**; liste E-38'e geçti, ekran tek talebin okunması, kapatılması ve yeniden açılmasıdır | "Tek liste, iki ayrıntı" (K-751): liste birleşince E-39'un kalan işi ayrıntıdır |
| — (ayıp talebinin ayrıntısı) | **Yeni kimlik açılmadı;** ayrıntı E-37'nin siparişe bağlı ayıp talebi bölümüdür | Ayıp talebi kalem ve sipariş bağlamıyla panele düşer ve işlemleri — çözüldü işareti, yeniden açma, para gerektiren çözüm — siparişte yürür (`03 §8.4.10`, §8.4.11); ayrı bir ekran aynı kalemi iki yerde gösterirdi (K-751, K-764) |
| E-42 Ana sayfa, menü ve sosyal bağlantılar | Ad: **Ana sayfa ve menü** | Panel menüsündeki adıdır (K-749); kapsamı değişmedi — sosyal bağlantılar bu ekranda kalır |
| E-46 Kargo, teslimat, süreler, eşikler ve iade adresi | Ad: **Kargo, süreler ve varsayılanlar**; indirme hakkı ile KDV oranının varsayılanı da buradadır | Beş bölümlü ekran ve iki varsayılanın yeri (K-752; §1.3 GAP-11) |
| E-54 Yönetici hesabının doğrulama ekranları | **Kalır, tek kimlik;** üç adımı vardır — yeniden doğrulama, yeni adresin doğrulamasının iniş ekranı, geri alma ekranı | Müşteri tarafındaki E-21, E-24 ve E-28 ile birleşmez: iki hesap türü ayrı kapıdan girer ve panelde Google ile yeniden doğrulama yoktur (`02 §10.2.5`; K-738). Üç kimliğe bölünmedi: matrisin beş satırı tek kimliğe bağlıdır ve üç adım aynı kalıbı paylaşır — kalıp müşteri tarafında bir kez tanımlanır (§5.21, §5.24, §5.28), §9.25 farkları yazar (K-764) |
| E-50 Yöneticinin kendi hesabı | Kalır; amaç yöneticinin adını da taşır | Yönetici adını kendi hesabından değiştirir (K-736). E-54 ile birleşmedi: E-50 oturum içindeki hesap ekranıdır, E-54 doğrulama adımlarıdır |
| E-30 Yönetici daveti kabul ekranı | Kalır; amaç adı da taşır | Davetli hesabını açarken adını yazar (K-736) |
| E-31 · E-32 · E-13 · E-17 · E-18 · E-19 · E-25 · E-28 · E-29 · E-36 · E-37 | Kalır; amaç cümlesi ya da aktörü matrisin, workshop'un ve yazımın kararlarıyla hizalandı | E-31 dört bölüm (K-750) · E-32 arama ve süzgeç (K-737) · E-13 tek ekran (K-756) · E-17, E-18 son adımda onay (K-732) · E-17, E-18, E-19 kısmi adet (K-787) · E-29 sıfırlama bağlantısını açan Kullanıcı da aktördür (9.1.1; konvansiyon 7) · E-25 bekleyen e-posta değişikliği (K-734) · E-28 şifre geri alma ekranında değil, bağlantıyla kurulur (`03 §9.3.6`) · E-36 sayaçların süzülmüş listesi (`02 §10.6.1`) · E-37 ayıp talebi bölümü (K-751) |
| E-05 · E-09 · E-26 | Kalır | Az satırlı adaylardır; üçünün de kendi kuralı vardır (§1.1.2; K-738) |

**Sayım.** 54 aday kimlik − 1 düşen (E-48) = **53 ekran:** müşteri tarafı 28, panel 25. Panel ekranları toplamın yarısına yakındır ve envanterde, navigasyonda, durum × rol matrisinde ve form envanterinde müşteri tarafıyla aynı derinlikte yer alır (K-724).

### 4.4 Ekran olmayan yüzeyler

Kullanıcının karşısına çıkan ama bu dokümanda ekran olarak tanımlanmayan yüzeyler. Her biri adıyla ve evine işaretle yazılır; boş bırakılmaz (karar kaydı §10.3 UI4-03).

| # | Yüzey | Neden ekran değildir | Evi |
|---|---|---|---|
| 4.4.1 | E-postalar — B-1…B-16, F-1…F-6, hesap ve yönetim e-postaları | Ürünün ekranı değil, gönderdiği iletidir; bu dokümanda yalnız ekranda bıraktığı iz yazılır (§3.5, 2.5.3) | Metin ve şablon: Entegrasyon Spesifikasyonu (`08`) · içerik kuralı: `02 §9` · tetikleyiciler: `03 §7` |
| 4.4.2 | Ödeme sağlayıcısının formu ve 3D Secure ekranı | Ürün göstermez; ürünün ödeme sayfasında çerçevede açılır ve kart bilgisi çerçevede sağlayıcıda girilir (`03 §2.5.1.1`; `02 §8.3.4`) | Ürünün dışında · entegrasyon: `08 §2.1.4` |
| 4.4.3 | Google'ın giriş sayfası | Ürün göstermez | Ürünün dışında · entegrasyon: `08` |
| 4.4.4 | ETBİS doğrulama sayfası · sosyal medya ve WhatsApp sayfaları · kargo şirketinin takip sayfası · video platformu · şubenin harita bağlantısı | Bağlantının götürdüğü dış sayfalardır | Ürünün dışında |
| 4.4.5 | Arama motorlarına verilen veriler, site haritası ve paylaşım önizlemesi | Ziyaretçinin gördüğü bir ekran değil, sayfanın taşıdığı veridir (`02 §3.30.5`; `10 §2` KP-37) | Teknik Mimari (`05`) |
| 4.4.6 | Tarayıcı sekmesinin başlığı ve site simgesi | Tarayıcının yüzeyidir; kuralı `02 §3.29.3`, §3.29.4 ve §3.30.5'tedir; arama motoruna kapalı ekranların başlığı ekranın §4'teki adı ve marka adıdır (`02 §3.30.5` (1)) | `02` — burada yeniden yazılmaz |
| 4.4.7 | Cihazın paylaşım menüsü | "Paylaş" düğmesinin açtığı, cihaza ait menüdür (`02 §3.30.7`) | Ürünün dışında |
| 4.4.8 | Dışa aktarılan dosyalar | Ekran değil dosyadır; taşıdığı alanlar `02 §10.7`'dedir | `02 §10.7` |
| 4.4.9 | Onay penceresi, hata sayfası ve bekleme göstergesi | Kendi ekran kimliği olmayan kalıplardır: onay OB-04, sayfa düzeyindeki beklenmeyen hata ve bekleme OB-07'dir | §2.4, §2.7 |
| 4.4.10 | Kesinti ve bakım ekranı | Yoktur: kesintide ürünün içinden bilgilendirme ve bakım modu bulunmaz (`03 §10.3.1`; `02 §3.1.6`) | — |
| 4.4.11 | Bekleyen işler, toplu işlem ve kurulum sihirbazı ekranı | Yoktur: sayaçlar var olan listelerin süzülmüş hâline götürür (`02 §10.6.1`), toplu işlem yoktur (`02 §10.7.2`), sihirbaz yoktur (`02 §10.8.2`) | — |
| 4.4.12 | Fatura, banka havalesi ve kargo teslimi | Sistem dışı adımlardır; ürün izlemez (`03 §8.5.8`) | Ürünün dışında |

*Kaynak (§4.1–§4.4): `02 §1.3`, §3.1.6, §3.29.3, §3.29.4, §3.30.5, §3.30.7, §9, §10.1.2, §10.2.5, §10.6.1, §10.7, §10.8.2 · `03 §0.1.3`, §0.1.4, §2.5.1.1, §7, §8.4.10, §8.4.11, §8.5.8, §9.3.6, §10.3.1 · `10 §2` KP-15, KP-37 · K-724, K-725, K-729, K-732, K-734, K-736, K-737, K-738, K-749, K-750, K-751, K-752, K-756, K-763, K-764, K-787, K-839, K-904.*

## 5. Ekran tanımları

**Yazım turunun 2a oturumu (2026-10-04, v0.7).** Müşteri tarafının ilk on beş ekranı (E-01…E-15) — vitrin, kurumsal içerik, sepet, ödeme adımı, sipariş teyit ekranı ve sipariş takibi girişi — başlık notunun sekiz alanlı şablonuyla yazıldı (konvansiyon 4). Her ekranın maddeleri alanlardan bağımsız tek sırayla numaralanır (`04 §5.n.k`; konvansiyon 5): ilk madde aktörü ve §3'ün giriş-çıkış satırlarını, ikinci madde ilk görüleni taşır. "Durum × rol varyantları" alanı ekranın durumla ve aktörle değişen parçalarını yazar; tam matris §6.2'dedir — blok 6.2.n = E-n (6.1.1). Ekranın kaynak satırları §1.2'nin ikinci betiğiyle listelendi ve Kullanıcı Akışları'nda, Ürün Gereksinimleri'nde ve MVP Kapsamı'nda tam metinle okundu; matrisin bu okumada düzelen satırları §1.2'nin notundadır. Yazımın bulduğu boşluklar §1.3'te ve karar kaydında K-770…K-778'dir. **2b oturumu (2026-10-04, v0.8)** kalan on üç ekranı (E-16…E-28) — sipariş sayfası, sipariş sayfasından açılan üç işlemin ekranları, üyelik ve hesap ekranları — aynı biçimle yazdı ve §5 tamamlandı; şablonun `S<NN>` bloğu kaldırıldı (konvansiyon 3). Müşterinin geri alınamaz dört işleminin son adımı OB-04'ün müşteri varyantıdır ve ekranların içindedir (E-17, E-18, E-25); düğme metinleri ve sonuç cümleleri K-785'tedir. 2b'nin bulduğu boşluklar K-779…K-786'dır (§1.3).

### 5.1 E-01 — Ana sayfa

- **5.1.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: logo (3.1.2, 3.1.10), dönüş bağlantıları ve boş hâl satırları (3.3.12), "Siteyi görüntüle" (3.2.20, 3.7.1), girişten ve çıkıştan dönüş (3.6.3, 3.6.4), hesap silmenin sonuç hâlinin "Ana sayfa"sı (3.3.40; K-1621). Çıkış: blokların geçişleri 3.3.1–3.3.4 ve çerçevenin geçişleri (§3.1).
- **5.1.2 İlk görülen:** firmanın seçtiği düzende ilk blok — tanıtım öncelikli düzende kurumsal blok, mağaza öncelikli düzende ürün vitrini. Ekranın birincil düğmesi yoktur; her blok kendi bağlantısını taşır.
- **Bilgi hiyerarşisi** — çerçevenin (OB-02) içinde dört blok, sırası düzene göre (K-753):
  - **5.1.3 Tanıtım öncelikli:** (1) kurumsal blok, geniş hâliyle — Hakkımızda'nın kısa tanıtımı, ana görseli ve Hakkımızda sayfasının bağlantısı · (2) Hizmetlerimiz · (3) Referanslarımız · (4) ürün vitrini, tek satır.
  - **5.1.4 Mağaza öncelikli:** (1) ürün vitrini, iki satır · (2) kurumsal blok, dar hâliyle — kısa tanıtım ile ana görsel yan yana, tek bant · (3) Hizmetlerimiz · (4) Referanslarımız.
  - **5.1.5 Blok başlığı** menüdeki addır — firmanın değiştirdiği ad dahil — ve kendi liste sayfasına götüren bağlantıyı taşır (K-753). Hizmetlerimiz ve Referanslarımız en çok üçer kayıt gösterir: "ana sayfada göster" işaretli kayıtların firmanın elle sırasındaki ilk üçü, içerik kartıyla (OB-11, §2.11.4); fazlası "Tümünü gör" ile liste sayfasındadır (K-755; `02 §3.28.3`).
  - **5.1.6 Ürün vitrini** yayındaki en yeni ürünleri ürün kartıyla gösterir — mağaza öncelikli düzende en çok sekiz, tanıtım öncelikli düzende en çok dört; firma ürün seçmez (`02 §3.28.1`; K-754, K-755). Sırası gelen tükenmiş ürün "Tükendi" işaretiyle görünür (§2.11.3). Bloğun altında yayında ürünü olan birinci seviye kategorilerin bağlantıları, adlarının alfabetik sırasıyla durur (K-805); ayrı bir "tüm ürünler" sayfası yoktur (K-754).
  - **5.1.7 Yoktur:** kayan afiş, kampanya görseli, alıntı bloğu ve kategori vitrini (`02 §3.27.19`, §3.27.21); SSS, şube ve genel sayfa ana sayfaya çıkmaz (`02 §3.28.3`). Duyuru şeridi ve altbilgi çerçevenindir, blok değildir.
- **Aksiyonlar**
  - **5.1.8** Ürün kartı → E-04 (3.3.1; `03 §2.1.5`) · kategori bağlantısı → E-02 (3.3.2) · Hakkımızda bağlantısı → E-08 (3.3.3) · içerik kartı → E-08, "Tümünü gör" → E-07 (3.3.4; `03 §2.2.1`). Hiçbiri onay istemez; ekranda mesaj yoktur.
- **5.1.9 Validasyonlar:** form yoktur.
- **5.1.10 Durum × rol varyantları.** Aktörle değişen parça yoktur; giriş yapmış yöneticiye sayfanın başında yönetici şeridi görünür (§2.9.1). Satış kapalıyken ürün vitrini görünür kalır (§2.8.1; K-754). Tam matris §6.2'dedir — 6.2.1.
- **Boş / yükleniyor / hata durumları** (OB-07)
  - **5.1.11 Görünmez bloklar** (§2.7.1.1): işaretli kaydı olmayan Hizmetlerimiz ya da Referanslarımız bloğu ve yayında ürünü yokken ürün vitrini — bağlantılarıyla — hiç görünmez; tek kayıtlı blok tek kartla görünür, boşluk doldurulmaz (K-755). Hakkımızda boşken ya da yayında değilken kurumsal blok marka adını ve logoyu gösterir; boş kutu görünmez (`02 §3.27.14`; `03 §3.5.3.3`). Hiç içeriği ve ürünü olmayan yeni sitede ana sayfa yalnız bu geri düşüşten oluşur (`02 §3.27.22`; K-755).
  - **5.1.12** Bloklar kendi yerlerinde yüklenir (§2.7.2); sayfa açılamazsa sayfa düzeyindeki hata hâli işler (§2.7.3.2).
- **5.1.13 Responsive notları.** Dar sınıfta bloklar aynı sırayla alt alta gelir; kurumsal bloğun dar hâli de alt alta dizilir (K-753). Ürün vitrininin kart sayısı sınıfın sütun sayısıyla (§2.11.5) satır doldurur: orta sınıfta son satırı doldurmayan kartlar gösterilmez — vitrin eksik satır göstermez (K-755). Kural yalnız kartlar en az bir tam satırı dolduruyorsa işler; bir satırı dolduramayan vitrin kartlarının tamamını gösterir (K-841). Dar sınıfın iki sütununda dört ve sekiz kart tam satır kurar.

*Kaynak: `02 §3.27.14`, §3.27.19, §3.27.21, §3.27.22, §3.28.1–§3.28.3, §3.29.2, §6.8.3 · `03 §2.1.1`, §2.2.1, §3.5.3.3 · `10 §2` KP-31 · park satırı K-27 · K-753, K-754, K-755, K-805, K-841 · devir: K-246.*

### 5.2 E-02 — Kategori sayfası

- **5.2.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: menüdeki kategori (3.1.11), ana sayfanın kategori bağlantısı (3.3.2), kırıntı yolu (3.3.6), arşivlenmiş ürün ve "sayfa bulunamadı" sayfalarının ve boş listelerin dönüş bağlantısı (3.3.12). Çıkış: ürün kartı → E-04 (3.3.5), kırıntı yolu → üst kategori (3.3.6).
- **5.2.2 İlk görülen:** kategorinin adı ve ürün ızgarası; ekranın birincil düğmesi yoktur.
- **Bilgi hiyerarşisi**
  - **5.2.3** (1) Kırıntı yolu — kategorinin ağaçtaki yolu · (2) kategorinin adı · (3) süzgeçler — fiyat aralığı ve stok durumu (`02 §3.5.2`) · (4) ürün ızgarası (OB-20, OB-11): kategoriye doğrudan asılı ürünler ve bütün alt dallarındakiler tek listede, en yeni önce (`02 §3.4.3`, §3.5.3) · (5) sayfa gezinmesi (§2.13.3).
  - **5.2.4 Yoktur:** ziyaretçiye sıralama seçeneği, seçenek değerine göre süzgeç (`02 §3.5.2`, §3.5.3) ve ürün kartında sepete ekleme (§2.11.1; K-774).
- **Aksiyonlar**
  - **5.2.5** Süzgeci uygulamak ya da kaldırmak — liste ilk sayfasına döner (§2.13.3); stok süzgecinin varsayılanı tükenmiş ürünleri de gösterir (`03 §2.1.4`). Onay ve mesaj yoktur.
  - **5.2.6** Ürün kartı → E-04 (3.3.5; `03 §2.1.5`); sayfa değiştirmek ekranın içinde kalır.
- **5.2.7 Validasyonlar.** Fiyat aralığının alt ve üst değeri sayıdır; alt değer üst değerden büyükse alan mesajı çıkar ve süzgeç uygulanmaz (OB-12, §2.12.1.1). Alan envanteri §7.1'dedir — 7.1.1.
- **5.2.8 Durum × rol varyantları.** Aktörle değişen parça yoktur. Tükenmiş ürün kartta "Tükendi" işaretiyle kalır (§2.11.3), indirimli ürün indirimli kartla görünür (§2.11.2). Tam matris §6.2'dedir — 6.2.2.
- **Boş / yükleniyor / hata durumları** (OB-07)
  - **5.2.9 Boş kategori:** yayında ürünü olmayan kategorinin adresi boş kategori sayfası döner — "sayfa bulunamadı" değil (`02 §3.28.6`); ekran boş hâl satırını ana sayfaya dönüş yoluyla gösterir (§2.7.1.2). Süzgecin sonucu boşsa aynı satır süzgeci kaldırma yolunu taşır.
  - **5.2.10** Izgara kendi yerinde yüklenir (§2.7.2); sayfa açılamazsa §2.7.3.2.
- **5.2.11 Responsive notları.** Izgara dar sınıfta iki, orta sınıfta üç, geniş sınıfta dört sütundur; süzgeçler dar ve orta sınıfta açılır bölümde, geniş sınıfta listenin yanındadır (§2.1.2, §2.13.5). Uzun kırıntı yolu dar sınıfta satır kırar.

*Kaynak: `02 §3.4.3`, §3.4.4, §3.5.2, §3.5.3, §3.28.6 · `03 §2.1.2`, §2.1.4, §2.10.1.1 · `10 §2` KP-1, KP-3 · K-766, K-774 · devir: `03 §2.1.2`'nin "kartın düzeni" devri — karşılığı OB-11.*

### 5.3 E-03 — Arama sonuçları

- **5.3.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: üst bölümün araması (3.1.3). Çıkış: ürün kartı → E-04 (3.3.5).
- **5.3.2 İlk görülen:** aranan sözcük ve sonuç ızgarası; ekranın birincil düğmesi yoktur.
- **Bilgi hiyerarşisi**
  - **5.3.3** (1) Aranan sözcük, arama alanında düzenlenebilir hâliyle · (2) süzgeçler — kategori sayfasıyla aynı iki eksen · (3) sonuç ızgarası, kategori sayfasının sabit düzeniyle, en yeni önce (`03 §2.1.3`; `02 §3.5.3`) · (4) sayfa gezinmesi (§2.13.3).
  - **5.3.4** Arama yalnız ürün adında, büyük-küçük harfe ve Türkçe karaktere duyarsız çalışır; açıklama, kategori adı ve seçenek değerleri aranmaz (`02 §3.5.1`). Arşivlenmiş ürün sonuçlarda görünmez (`02 §3.7.6`).
- **Aksiyonlar**
  - **5.3.5** Aramayı yenilemek ve süzmek — liste ilk sayfasına döner (§2.13.3) · ürün kartı → E-04 (3.3.5).
- **5.3.6 Validasyonlar.** Boş arama gönderilmez; fiyat aralığı 5.2.7 gibidir.
- **5.3.7 Durum × rol varyantları.** Aktörle değişen parça yoktur; kart varyantları 5.2.8 gibidir. Tam matris §6.2'dedir — 6.2.3.
- **Boş / yükleniyor / hata durumları** (OB-07)
  - **5.3.8** Sonucu olmayan arama boş hâl satırını gösterir: aranan sözcükle sonuç bulunmadığını söyler ve ürünlere — ana sayfanın kategori bağlantılarına — dönüş yolunu taşır (§2.7.1.2). Yükleniyor ve hata 5.2.10 gibidir.
- **5.3.9 Responsive notları.** Izgara ve süzgeçler 5.2.11 gibidir; dar sınıfta arama alanı açılır menüdedir ve sonuç sayfasında aranan sözcük içerik alanının başında da yazar (§2.2.4).

*Kaynak: `02 §3.5.1`–§3.5.3, §3.7.6 · `03 §2.1.3`, §2.1.4, §2.10.1.1 · `10 §2` KP-2, KP-3 · K-766.*

### 5.4 E-04 — Ürün sayfası

- **5.4.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: ürün kartı (3.3.1, 3.3.5, 3.3.10), sepet kalemi (3.3.13), paylaşılmış ya da arama motorundan gelen adres (3.5.11), yöneticinin önizlemesi (3.4.11, 3.7.2). Çıkış: kırıntı yolu (3.3.6), sepete ekleme — sayfada kalır (3.3.7), çerçevenin sepeti (3.1.9), taslak önizlemede "Düzenlemeye dön" (3.7.4).
- **5.4.2 İlk görülen:** ürünün görseli, adı ve KDV dahil fiyatı ile varyant seçimi; birincil düğme sepete eklemedir.
- **Bilgi hiyerarşisi** — dar sınıfın sırasıyla:
  - **5.4.3** (1) Kırıntı yolu — ürünün ana kategorisinden (`02 §3.4.4`) · (2) görsel galerisi — firmanın galeri sırasıyla; seçilen varyantın kendi görseli varsa galeri onunla açılır, yoksa ürününki görünür (`02 §3.11.1`, §3.11.2) · (3) ürün adı · (4) fiyat bloğu (5.4.4) · (5) varyant seçimi (5.4.6) · (6) adet ve sepete ekleme (5.4.7) · (7) teslimat bilgisi (5.4.5) · (8) açıklama — kapalı metin biçimi setiyle (`02 §3.11.6`) · (9) "Paylaş" düğmesi (`02 §3.30.7`).
  - **5.4.4 Fiyat bloğu** fiyat etiketinin zorunlu bilgilerini taşır (`02 §3.8.5`, §12.1.5): seçilen varyantın KDV dahil fiyatı · fiyatın uygulanmaya başlandığı tarih · ölçü birimi ve seçilen varyantın net miktarı doluysa o varyantın birim fiyatı, satış fiyatının yanında — satış fiyatıyla aynıysa gösterilmez · üretim yeri — fiziksel üründe, dijital üründe doluysa — ve üretim yeri Türkiye olan fiziksel üründe fiyatın yanında yerli üretim logosu; firma logoyu kapatamaz (K-610). **İndirimdeki üründe** indirimli fiyatın yanında referans fiyat ve — fiyat satırının hemen altında, tek satırda — indirimin başlangıç ve bitiş tarihi durur; düzen ürün kartıyla aynıdır (§2.11.2; `02 §3.9.2`), indirim işareti metinlidir (§2.5.6) ve tarihin yazım biçimi §8.2'dedir — 8.2.1. Varyant seçilmeden önce fiyat ve birim fiyat, ürünün varsayılan varyantınınkidir — oluşturulma sırasıyla yayındaki ve tükenmemiş ilk varyant; hepsi tükenmişse yayındaki ilk varyant; yayında varyant yoksa (taslak önizlemesi) listenin ilk varyantı (K-1621); varyantların fiyatı ya da net miktarı farklıysa seçim fiyatı, birim fiyatı ve indirim satırını günceller (`02 §3.8.5`; K-1019). Taksit bilgisi yoktur (`02 §3.21.9`).
  - **5.4.5 Teslimat bilgisi** ürün tipine göre: fiziksel üründe kargoya verme süresi — `02 §3.20.4`'ün biçimiyle, ör. "2 iş günü içinde kargoya verilir"; değer ayardandır (§2.6.4) — ve firmanın teslimat il kısıtı varsa kısıt satırı: iki listeden kısa olanı adıyla sayar — "Teslimat yapılan iller: …" ya da "Teslimat yapılmayan iller: …"; liste beş ilden uzunsa ilk beşi ve kalan sayı görünür, tamamı satırın içinde, sayfa değişmeden açılır (K-773) — firma hiçbir ili seçmediyse satır "Şu an hiçbir ile teslimat yapılmıyor." der (K-828) · hizmette ifa süresi, ödeme onayından itibaren gün olarak (`02 §3.2.2`) · dijital üründe indirmenin ödeme onayında açıldığı. Stok adedi hiçbir biçimde gösterilmez; "son 2 adet" türünden eşik uyarısı yoktur (`02 §3.6.5`).
  - **5.4.6 Varyant seçimi** en çok iki seçenek boyutudur (`02 §3.3.2`); seçeneği olmayan ürünün tek varyantı vardır ve seçim alanı görünmez (`02 §3.3.1`). Tükenmiş varyant seçenek listesinde "Tükendi" işaretiyle görünür ve seçilemez; firmanın açmadığı kombinasyon da görünür ve seçilemez; taslak varyant ziyaretçiye görünmez, arşivlenmiş varyant vitrinden kalkar (`02 §3.3.3`, §3.6.3, §3.7.5, §5.1; `03 §2.1.6`). Satın alınabilirlik ayrılmış adetler düşülerek okunur.
  - **5.4.7 Adet ve sepete ekleme.** Adet alanı fiziksel ürün ve hizmette vardır; dijital üründe adet birdir ve alan görünmez (`02 §3.12.4`). Sepete ekleme düğmesi ekranın birincil düğmesidir; metnini kaynak vermez, işleviyle adlandırılır (konvansiyon 9).
  - **5.4.8 Yoktur:** yorum, puan ve öneri bloğu (`02 §3.3.6`) · "bu ürünün geçtiği referanslar" (`02 §3.27.10`) · "Stokta haber ver" ve istek listesi (`02 §3.16.13`) · gömülü paylaşım kodları (`02 §3.30.7`) · cayma hakkının genel anlatımı (süre, yöntem) ürün sayfasında ayrı bir blok değildir; o Ön Bilgilendirme Formu'ndadır (`02 §3.24.3`; E-13). Cayma istisnası işaretli üründe ise istisna ve sebebi — koşullu sebepte koşulu — teslimat bilgisinin (5.4.5) altında tek satırla gösterilir; metni Ön Bilgilendirme Formu şablonundakiyle aynıdır ve istisnasız üründe satır yoktur (`02 §3.24.3`, §7.3.4; K-1645).
- **Aksiyonlar**
  - **5.4.9 Varyantı seçmek** — fiyat bloğu, görsel ve satın alınabilirlik seçilen varyanta göre güncellenir (`03 §2.1.6`).
  - **5.4.10 Varyantı adediyle sepete eklemek** (`03 §2.1.8`, §2.3.1; 3.3.7): satış açık ve varyant satın alınabilirken. Onay istemez; başarı kısa süreli bildirimle söylenir ve çerçevenin sepet sayısı artar (§2.3.1.4). Eklenmeyen durumlar düğmenin yanında yerinde kalıcı mesajla söylenir (§2.3.1.2): adet stoğu aşarsa "Bu adette stok yok" — adet söylenmez (`03 §3.2.1.6`) · ürünün "bir siparişte en fazla" sınırı aşılırsa sınır sayısıyla, ör. "Bu üründen bir siparişte en fazla 2 adet alınabilir" — sınır ve stok birlikte aşılıyorsa sınır söylenir (`02 §3.16.9`; `03 §3.2.1.7`) · aynı dijital varyant ikinci kez eklenirse "Bu ürün zaten sepetinizde" (`03 §3.2.1.8`). Üye daha önce aldığı dijital varyantı eklerse ekleme yapılır ve düğmenin yanında "Bu ürünü daha önce aldınız — sipariş sayfanızdan indirebilirsiniz" uyarısı kalır; misafirde uyarı yoktur (`03 §2.3.1`, §3.2.1.9).
  - **5.4.11 Paylaşmak** — cihazın paylaşım menüsü açılır, yoksa bağlantı kopyalanır ve sonuç düğmenin yanında yerinde söylenir (2.3.1.2) (`02 §3.30.7`; §4.4.7).
- **5.4.12 Validasyonlar.** Varyant seçilmeden sepete ekleme yapılmaz; seçilmemiş boyut alan mesajıyla işaretlenir (OB-12). Adet birden küçük olamaz; üst sınırı stok ve P-9 sınırıdır ve aşımı 5.4.10'un mesajlarıyla söylenir (`02 §3.16.8`, §3.16.9). Alan envanteri §7.1'dedir — 7.1.2.
- **Durum × rol varyantları** (tam matris §6.2'de — 6.2.4)
  - **5.4.13 Bütün varyantları tükenmiş ürün:** ürün sayfası açılır, sepete ekleme düğmesinin yerinde "Tükendi" durur (`02 §3.6.4`; `03 §2.1.7`).
  - **5.4.14 Satış kapalı:** ürün görünür; sepete ekleme düğmesinin yerinde satışın kapalı olduğunu söyleyen yerinde kalıcı mesaj durur (OB-08, §2.8.1; `03 §2.1.9`, §3.2.1.17).
  - **5.4.15 Taslak ürün:** ziyaretçiye "sayfa bulunamadı" (E-06) döner; giriş yapmış yöneticiye sayfa "Taslak" bandıyla, taslak varyantlar dahil açılır (§2.9.2; `02 §3.7.5`; `03 §2.1.11`, §8.1.7). Önizlemede — taslak ürünün sayfasında ve yayındaki ürünün taslak varyantı seçildiğinde — sepete ekleme yoktur: düğmenin yerinde sayfanın bir önizleme olduğu yazar; taslak kalem sepette kalamaz (`02 §3.16.7`; K-829). Arşivlenmiş ürün E-05'tir.
  - **5.4.16 Misafir alıcı ile üye arasındaki fark** yalnız 5.4.10'un dijital varyant uyarısıdır (üye); yöneticinin önizlemesi 5.4.15'tedir. Kart ödemesinin, kuponun ve hesabın ürün sayfasında yüzü yoktur.
- **Boş / yükleniyor / hata durumları** (OB-07)
  - **5.4.17** Ekrana özgü boş hâl yoktur — görselsiz ürün, ürün adından üretilen alternatif metinle görselsiz görünür (`02 §3.11.4`); açıklama boşsa açıklama bölgesi görünmez. Sepete ekleme sürerken düğme ikinci kez basılamaz (§2.7.2); ekleme beklenmeyen bir sebeple tamamlanmazsa §2.7.3.1.
- **5.4.18 Responsive notları.** Geniş sınıfta ekran iki sütundur: solda galeri ve açıklama, sağda ad, fiyat bloğu, varyant seçimi, adet, sepete ekleme ve teslimat bilgisi (§2.1.2). Dar sınıfta 5.4.3'ün sırasıyla tek sütundur; galeri kaydırılan tek görsel alanıdır. Fiyat bloğunun indirim tarihleri ve yerli üretim logosu hiçbir sınıfta gizlenmez.

*Kaynak: `02 §3.2.2`, §3.3.1–§3.3.3, §3.3.6, §3.4.4, §3.6.3–§3.6.5, §3.7.5, §3.8.5, §3.9.2, §3.11.1, §3.11.2, §3.11.4, §3.11.6, §3.12.4, §3.12.9, §3.16.8, §3.16.9, §3.16.13, §3.20.1, §3.20.4, §3.21.9, §3.24.3, §3.27.10, §3.30.7, §5.1, §12.1.5 · `03 §1.10.1`, §2.1.5–§2.1.11, §2.3.1, §2.10.1.1, §2.10.1.2, §3.2.1.6–§3.2.1.9, §3.2.1.17, §4.1.10, §8.1.7 · `10 §2` KP-4, KP-5, KP-6, KP-9, KP-19, KP-36, KP-38 · K-773, K-774, K-828, K-829 · devir: K-545 (indirim tarihlerinin biçimi), K-610 (logonun yeri), `02 §3.20.1` (il kısıtının görünürlüğü) · K-1019 (Aşama 5 — Veri modeli aşamasının workshop'unun 2. oturumu — varyantın birim fiyatı).*

### 5.5 E-05 — Arşivlenmiş ürün sayfası

- **5.5.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: arşivlenmiş ürünün paylaşılmış adresi (3.5.11) ve yöneticinin ürün formundaki "Sitede gör"ü (3.4.11). Çıkış: dönüş bağlantıları (3.3.12) ve çerçeve.
- **5.5.2 İlk görülen:** ürünün adı ve "Bu ürün artık satılmıyor" bilgisi; birincil düğme yoktur.
- **Bilgi hiyerarşisi**
  - **5.5.3** (1) Ürün adı · (2) ana görsel · (3) "Bu ürün artık satılmıyor" — durum bilgisi, metinli (`02 §3.7.6`) · (4) ana sayfaya ve ürünlere dönüş bağlantıları (3.3.12).
  - **5.5.4** Sayfa yalnız bu üç bilgiyi taşır; fiyat ve sepete ekleme yoktur (`02 §3.7.6`; `03 §2.1.10`). Sayfa listelerde, kategori sayfalarında, aramada ve site haritasında görünmez; yalnız doğrudan adresle açılır (`02 §3.7.6`, §3.30.6).
- **5.5.5 Aksiyonlar:** yalnız dönüş bağlantıları; onay ve mesaj yoktur.
- **5.5.6 Validasyonlar:** form yoktur.
- **5.5.7 Durum × rol varyantları.** Ziyaretçiye ve yöneticiye aynı görünür — arşiv bir önizleme değildir; yönetici şeridi çerçevenin parçasıdır (§2.9.1). Ürün yeniden yayına alınırsa adres E-04'ü döner, kalıcı silinirse E-06'yı (`03 §8.1.8`; `02 §3.7.7`). Tam matris §6.2'dedir — 6.2.5.
- **5.5.8 Boş / yükleniyor / hata durumları.** Görseli olmayan arşiv ürünü görselsiz, yalnız adıyla görünür. Yükleniyor ve hata OB-07'nin kalıbıdır (§2.7.2, §2.7.3.2).
- **5.5.9 Responsive notları.** Tek sütundur ve sınıflar arasında yalnız görselin genişliği değişir.

*Kaynak: `02 §3.7.6`, §3.7.7, §3.30.6, §5.1 · `03 §2.1.10`, §8.1.8 · `10 §2` KP-7 · K-827.*

### 5.6 E-06 — "Sayfa bulunamadı" sayfası

- **5.6.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: taslak ya da silinmiş ürünün ve içeriğin adresi (3.5.11, 3.5.12), var olmayan adres (3.5.13), yönetici oturumu kapanmışken taslak adresi (3.7.5); boş kategori bu sayfaya düşmez (`02 §3.28.6`; 5.2.9). Çıkış: dönüş bağlantıları (3.3.12).
- **5.6.2 İlk görülen:** sayfanın bulunamadığını söyleyen başlık ve iki dönüş yolu; birincil düğme yoktur.
- **Bilgi hiyerarşisi**
  - **5.6.3** Sayfa vitrinin tam çerçevesindedir — marka, menü, altbilgi (`02 §3.30.4`; §2.2.6) — ve içerik alanında: (1) sayfanın bulunamadığını söyleyen başlık · (2) ana sayfaya dönüş · (3) ürünlere dönüş — ana sayfanın kategori bağlantılarıyla aynı birinci seviye kategoriler; yayında ürün yoksa bu yol görünmez (§2.7.1.1). İçeriği firma düzenlemez (`02 §3.30.4`).
  - **5.6.4** Sayfa adresin neden bulunamadığını — taslak, silinmiş ya da hiç olmamış — ayırt etmez; ziyaretçiye kapalı kaydın varlığı açığa çıkmaz (`02 §3.30.4`).
- **5.6.5 Aksiyonlar:** yalnız dönüş bağlantıları.
- **5.6.6 Validasyonlar:** form yoktur.
- **5.6.7 Durum × rol varyantları.** Taslak adresi giriş yapmış yöneticiye bu sayfayı değil, kaydı "Taslak" bandıyla açar (§2.9.2; `02 §3.7.5`, §3.27.25); panel oturumu kapanınca adres yeniden bu sayfayı döner (3.7.5). Tam matris §6.2'dedir — 6.2.6.
- **5.6.8 Boş / yükleniyor / hata durumları.** Sayfa beklenmeyen hata sayfasından ayrıdır (§2.7.3.2); ekrana özgü boş hâl yoktur.
- **5.6.9 Responsive notları.** Tek sütun; dönüş yolları dar sınıfta alt alta dizilir.

*Kaynak: `02 §3.7`, §3.27.25, §3.28.6, §3.30.4, §6.8.5 · `03 §2.1.11`, §2.2.10, §3.5.3.5 · `10 §2` KP-7.*

### 5.7 E-07 — İçerik liste sayfası

- **5.7.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: menüdeki Hizmetlerimiz ya da Referanslarımız (3.1.12), ana sayfa bloğunun "Tümünü gör"ü (3.3.4). Çıkış: içerik kartı → E-08 (3.3.8).
- **5.7.2 İlk görülen:** içerik tipinin adı — menüdeki ad — ve kayıtların kartları; birincil düğme yoktur.
- **Bilgi hiyerarşisi**
  - **5.7.3** (1) Tipin adı, firmanın değiştirdiği ad dahil (§2.2.3) · (2) içerik kartları (OB-11, §2.11.4): ana görsel, ad ya da başlık ve kısa açıklama; firmanın panelde verdiği elle sırayla (`02 §3.27.11`) · (3) sayfa gezinmesi — liste sayfa başına 24 kaydı aşarsa (§2.13.3; K-851).
  - **5.7.4 Yoktur:** fiyat, sepete ekleme, süzgeç ve arama (`02 §3.27.4`; §2.13.2).
- **5.7.5 Aksiyonlar:** içerik kartı → E-08 (3.3.8; `03 §2.2.2`).
- **5.7.6 Validasyonlar:** form yoktur.
- **5.7.7 Durum × rol varyantları.** Ekran iki tipte aynı düzendedir; taslak kayıt ziyaretçiye listede görünmez (`02 §3.27.25`). Tam matris §6.2'dedir — 6.2.7.
- **5.7.8 Boş / yükleniyor / hata durumları.** Yayında kaydı olmayan tipin menü öğesi görünmez (§2.7.1.1); adresi doğrudan açılırsa boş hâl satırı ana sayfaya dönüş yoluyla görünür (§2.7.1.2). Ana görseli olmayan kayıt kartta görselsiz, yalnız metinle görünür (K-755).
- **5.7.9 Responsive notları.** Kart ızgarası ürün ızgarasının sütun düzenini izler (§2.11.5).

*Kaynak: `02 §3.27.4`, §3.27.5, §3.27.11, §3.27.25, §3.28.4 · `03 §2.2.2`, §3.5.3.4 · `10 §2` KP-32 · K-755, K-766, K-851.*

### 5.8 E-08 — İçerik sayfası

- **5.8.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: menü ve altbilgi (3.1.13, 3.1.15, 3.1.18), ana sayfa (3.3.3, 3.3.4), liste sayfası (3.3.8), paylaşılmış adres (3.5.12), yöneticinin önizlemesi (3.4.13, 3.7.2). Çıkış: "Bize ulaşın" → E-10 (3.3.9), "İlgili ürünler" → E-04 (3.3.10), taslak önizlemede "Düzenlemeye dön" (3.7.4).
- **5.8.2 İlk görülen:** kaydın adı ya da başlığı ve metni; hizmet tanıtımında birincil düğme "Bize ulaşın"dır, öteki türlerde birincil düğme yoktur.
- **Bilgi hiyerarşisi** — dört tür aynı iskeletle (`03 §2.2.3`):
  - **5.8.3** (1) Ad ya da başlık · (2) görseller — firmanın galeri sırasıyla (`02 §3.27.15`) · (3) metin — kapalı metin biçimi setiyle (`02 §3.27.16`) · (4) türe özgü bölge (5.8.4) · (5) "Paylaş" düğmesi (`02 §3.30.7`).
  - **5.8.4 Türe özgü bölge:** **Hakkımızda** — uzun metin ve görseller; kısa tanıtım ana sayfanın bloğundadır (`02 §3.28.2`) · **hizmet tanıtımı** — fiyatsızdır ve satın alınmaz; "Bize ulaşın" düğmesi iletişim formuna götürür (`02 §3.27.4`); "İlgili ürünler" · **referans iş** — başlıkta müşteri adı; ayrı müşteri adı, yıl ve kategori alanı yoktur (`02 §3.27.5`); "İlgili ürünler" · **genel sayfa** — başlık, metin, görseller; düzeni sabittir (`02 §3.27.9`).
  - **5.8.5 "İlgili ürünler"** hizmet tanıtımında ve referans işte, firmanın bağladığı ürünlerden yalnız yayındakileri ürün kartıyla gösterir; bağlı ürün yoksa ya da hiçbiri yayında değilse başlığıyla birlikte görünmez (`02 §3.27.10`; §2.7.1.1).
  - **5.8.6 Video** firmanın verdiği bir bağlantıdır ve kendi platformunda açılır (`02 §3.27.17`; §4.4.4). **Yoktur:** gömülü video oynatıcı, dosya eki ve blog (`03 §2.2.3`).
- **Aksiyonlar**
  - **5.8.7** "Bize ulaşın" → E-10'un iletişim formu (3.3.9; `03 §2.2.7`) · "İlgili ürünler"de ürün kartı → E-04 (3.3.10; `03 §2.2.4`) · "Paylaş" (5.4.11 gibi) · video bağlantısı → dış sayfa. Onay ve mesaj yoktur.
- **5.8.8 Validasyonlar:** form yoktur.
- **5.8.9 Durum × rol varyantları.** Taslak kaydın sayfası ziyaretçiye E-06 döner, yöneticiye "Taslak" bandıyla açılır (§2.9.2; `02 §3.27.25`). Hakkımızda silinmez; taslaktaysa adres ziyaretçiye E-06 döner (`02 §3.27.3`). Bağlı ürün taslağa ya da arşive alınırsa kartı görünmez, yayına dönünce geri gelir (`03 §3.5.3.4`). Tam matris §6.2'dedir — 6.2.8.
- **5.8.10 Boş / yükleniyor / hata durumları.** Görselsiz kayıt yalnız metinle görünür. Yükleniyor ve hata OB-07'nin kalıbıdır.
- **5.8.11 Responsive notları.** Tek sütundur; "İlgili ürünler" ürün ızgarasının sütun düzenini izler (§2.11.5). Görsel galerisi dar sınıfta kaydırılan tek görsel alanıdır.

*Kaynak: `02 §3.27.1`, §3.27.3–§3.27.5, §3.27.9, §3.27.10, §3.27.15–§3.27.17, §3.27.25, §3.28.2, §3.30.7, §5.2 · `03 §2.2.3`, §2.2.4, §2.2.7, §3.5.3.4, §8.6.1.3 · `10 §2` KP-32, KP-36.*

### 5.9 E-09 — Sık sorulan sorular sayfası

- **5.9.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: menüdeki SSS (3.1.14), yöneticinin taslak soru önizlemesi (3.4.13). Çıkış: çerçeve.
- **5.9.2 İlk görülen:** soruların listesi; birincil düğme yoktur.
- **Bilgi hiyerarşisi**
  - **5.9.3** (1) Sayfanın adı — menüdeki ad · (2) bütün sorular ve cevapları tek listede, başlıklara bölünmeden, firmanın elle sırasıyla (`02 §3.27.6`, §3.27.11) · (3) "Paylaş" düğmesi (`02 §3.30.7`). Her soru açık hâlde, cevabıyla birlikte görünür; cevap kapalı metin biçimi setini kullanır (`02 §3.11.6`).
  - **5.9.4 Yoktur:** soru kategorisi ve ara başlık (`02 §3.27.6`) ve sayfa içi arama — site içi arama yalnız ürün adındadır (`02 §3.5.1`).
- **5.9.5 Aksiyonlar:** cevabın içindeki bağlantılar; onay ve mesaj yoktur.
- **5.9.6 Validasyonlar:** form yoktur.
- **5.9.7 Durum × rol varyantları.** Taslak soru ziyaretçiye görünmez; yöneticiye listede yerinde "Taslak" etiketiyle görünür (§2.9.3; `03 §8.6.1.3`). Tam matris §6.2'dedir — 6.2.9.
- **5.9.8 Boş / yükleniyor / hata durumları.** Yayında soru yoksa menü öğesi görünmez (§2.7.1.1; 3.1.14); adres doğrudan açılırsa boş hâl satırı ana sayfaya dönüş yoluyla görünür (§2.7.1.2).
- **5.9.9 Responsive notları.** Tek sütundur; sınıflar arasında fark yoktur.

*Kaynak: `02 §3.5.1`, §3.11.6, §3.27.6, §3.27.11, §3.30.7 · `03 §2.2.3`, §8.6.1.3 · `10 §2` KP-32.*

### 5.10 E-10 — İletişim sayfası ve formu

- **5.10.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: menünün son öğesi İletişim (3.1.16), altbilginin "İletişim" başlığı (3.1.21), hizmet tanıtımının "Bize ulaşın"ı (3.3.9) — formun başına iner —, yöneticinin taslak şube önizlemesi (3.4.13). Çıkış: formun gönderilmesi — ekranda kalır (3.3.11); şubenin "Haritada aç" bağlantısı (§4.4.4).
- **5.10.2 İlk görülen:** "İletişim" başlığı altında firmanın iletişim ve yasal kimlik bilgileri ile iletişim formu; birincil düğme formun gönderme düğmesidir.
- **Bilgi hiyerarşisi** — dar sınıfın sırasıyla:
  - **5.10.3** (1) **"İletişim" başlığı altında kimlik bloğu** — altbilgideki blokla aynı tam set: firma tipinin zorunlu seti, iletişim bilgileri ve KEP adresi, meslek odası ve meslekle ilgili davranış kuralları, doluysa işletme adı ya da tescilli marka; setin içeriği `02 §3.1.3`'tedir ve burada kopyalanmaz. ETBİS doğrulama bilgisi girilmişse doğrulama bandı bloğun hemen yanında — dar sınıfta hemen altında — durur; alan boşsa band da yeri de yoktur (`02 §3.1.4`; K-747). Firma bu sayfaya ayrıca metin girmez (`02 §3.27.8`).
  - **5.10.4** (2) **İletişim formu** (OB-12) · (3) **şubeler** — firmanın elle sırasıyla; her şubede ad, adres, doluysa telefon, çalışma saatleri, görsel ve "Haritada aç" bağlantısı (`02 §3.27.7`, §3.27.11). Gömülü harita yoktur (`02 §8.3.3`).
  - **5.10.5 Formun alanları** (`02 §3.32.2`, §3.32.3): ad, e-posta, konu tipi ve mesaj zorunlu; telefon isteğe bağlı. Konu tipi kapalı beş değerden seçilir: Genel soru · Sipariş hakkında · Ürün hakkında · KVKK talebi · Diğer. Formun altında aydınlatma metninin bağlantısı durur; onay kutusu yoktur (`02 §3.33.5`; §2.12.1.6). Görünmez tuzak alan ziyaretçiye görünmez (`02 §3.32.7`).
  - **5.10.6 Yoktur:** dosya eki, ayrı sipariş numarası alanı — numara mesaja yazılır (`02 §3.32.2`) · ayıp talebi konu tipi — ayıp talebi sipariş sayfasından gider (`02 §3.32.3`) · üçüncü taraf captcha (`02 §8.3.1`) · gönderene talep numarası, "taleplerim" sayfası ve durum sorgusu (`02 §3.32.6`) · canlı destek, sohbet penceresi ve ayrı şikâyet kanalı (`02 §3.32.9`).
- **Aksiyonlar**
  - **5.10.7 Formu göndermek** (`03 §2.2.8`; 3.3.11). Onay istemez. Geçen gönderim bir iletişim talebi kaydı açar (İletişim talebi: Açık) ve ekran gönderim sonrası hâline geçer (5.10.8); gönderene alındı e-postası gitmez (K-678). Tuzak alanı dolu gönderim hata vermeden sessizce düşer ve ekran aynı gönderim sonrası hâlini gösterir (`03 §3.5.3.7`). L-4 aşılınca gönderim engellenir ve gönderme düğmesinin yanında nötr limit mesajı çıkar (`03 §3.5.3.8`; §2.3.5); yazılanlar silinmez.
  - **5.10.8 Gönderim sonrası hâli** formun yerinde, sayfa değişmeden görünür (K-678 devri; K-772): talebin firmaya iletildiğini ve cevabın yazılan e-posta adresine — sistemin dışında — geleceğini söyler; talep numarası ve takip yolu vermez (`02 §3.32.6`). Hâl yeni bir form açan bir bağlantı taşır; kimlik bloğu ve şubeler yerinde kalır.
  - **5.10.9 Formun kullanıldığı başka yollar** — ürünün ayrıca ekran açmadığı konular bu formdan, uygun konu tipiyle gelir: fiyat sorusu (`02 §3.2.1`), siparişe dair özel istek (`03 §3.2.1.20`), indirme hakkının yenilenmesi (`02 §3.32.10`), e-postasını yanlış yazan misafir alıcının düzeltme talebi (`03 §2.6.7`, §3.2.1.13), sipariş sayfasının üç yoluna girmeyen konular ve süresi dolan ayıp talebi (`03 §5.1.2`, §5.1.4), kaybolan gönderi (`03 §5.2.2.2`), bilgilendirmenin eksik kaldığı iddiasıyla cayma (`03 §5.2.3.1`), iade reddine itiraz (`03 §5.3.1.5`) ve KVKK başvurusu — "KVKK talebi" tipi (`03 §9.4.4`; `02 §3.15.4`). Ekran bu konular için ayrı alan ya da yönlendirme metni taşımaz; konu tipi listesi yeterlidir.
- **Validasyonlar** (alan envanteri §7.1'de — 7.1.3)
  - **5.10.10** Zorunlu dört alan boşsa ve e-posta biçimi geçersizse alan mesajı; gönderimde hatalar birlikte işaretlenir, özet çıkar ve odak ilk hatalı alana gider (§2.3.2). Konu tipi serbest metin kabul etmez (§2.12.1.3). L-4 için 5.10.7.
- **Durum × rol varyantları** (tam matris §6.2'de — 6.2.10)
  - **5.10.11 Üye girişliyken** ad ve e-posta ön dolu ve düzenlenebilir gelir (`02 §3.32.1`; §2.12.1.7); misafir alıcıda ve ziyaretçide boştur.
  - **5.10.12 Veri toplayan girişlerin kapısı kapalıyken** — aydınlatma metni tamamlanıp yayına alınmamışsa ya da çerez politikası yayına alınmamışsa (K-850) — form yerinde kapalı olduğunu söyler ve çalışmaz; kimlik bloğu ve şubeler görünür kalır (`02 §3.32.8`; `03 §3.5.3.9`; OB-08, §2.8.3).
  - **5.10.13** Taslak şube ziyaretçiye görünmez; yöneticiye listede "Taslak" etiketiyle görünür (§2.9.3).
- **Boş / yükleniyor / hata durumları** (OB-07)
  - **5.10.14** Şubesi olmayan firmada şubeler bölgesi görünmez (§2.7.1.1). Gönderim sürerken düğme ikinci kez basılamaz (§2.7.2); gönderim beklenmeyen bir sebeple tamamlanmazsa mesaj düğmenin yanında çıkar ve yazılanlar korunur (§2.7.3.1).
- **5.10.15 Responsive notları.** Geniş sınıfta iki sütundur: solda kimlik bloğu ve şubeler, sağda form; şubeler formun satırının altından başlar, böylece sekme formun düğmesinden şubelere aşağı iner (K-1668); dar sınıfta 5.10.3–5.10.4'ün sırasıyla tek sütundur. Kimlik bloğu hiçbir sınıfta katlanmaz ve bir bağlantının arkasına saklanmaz (K-747); uzun unvan ve adres satır kırar.

*Kaynak: K-1568 · `02 §3.1.3`, §3.1.4, §3.2.1, §3.15.4, §3.27.7, §3.27.8, §3.27.11, §3.32.1–§3.32.3, §3.32.6–§3.32.10, §3.33.5, §8.3.1, §8.3.3, §6.8.7–§6.8.9, §12.2.6 · `03 §2.2.5`, §2.2.7–§2.2.9, §2.6.7, §3.2.1.13, §3.2.1.20, §3.5.2.7, §3.5.3.7–§3.5.3.9, §5.1.2, §5.1.4, §5.2.2.2, §5.2.3.1, §5.3.1.5, §6.1.1.4, §9.4.4 · `10 §2` KP-30, KP-33, KP-34, KP-35, KP-74 · park satırı K-14 · K-574 · K-747, K-772, K-850 · devir: K-547, K-553, K-627, K-678 (gönderim sonrası hâli).*

### 5.11 E-11 — Yasal metin sayfası

- **5.11.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: altbilginin yasal bağlantıları (3.1.19) ve kişisel veri alanı açan ekranlardaki aydınlatma bağlantısı (`02 §3.33.5`). Çıkış: çerçeve.
- **5.11.2 İlk görülen:** metnin başlığı ve metnin kendisi; birincil düğme yoktur.
- **Bilgi hiyerarşisi** — üç sayfa aynı iskeletle:
  - **5.11.3** (1) Başlık: aydınlatma metni · çerez politikası · "İşlem rehberi" · (2) metnin tamamı, tek sayfada, bağlantının ya da pencerenin arkasında değil.
  - **5.11.4 Aydınlatma metni ve çerez politikası** firmanın yayına aldığı **güncel sürümdür** (`02 §3.33.1`–§3.33.3; `03 §7.2.22`); içeriğin kuralı `02 §3.33.2` ve §12.2'dedir. Siparişe donmuş eski sürümler bu sayfada değil, siparişin sayfasında okunur (`02 §3.33.3`; E-16).
  - **5.11.5 "İşlem rehberi"** onay adımındaki sabit "sipariş nasıl kurulur" metnini taşır — dört bilginin listesi `02 §3.24.8`'dedir; metin ürünün ürettiği sabit metindir ve satış kapalıyken de görünür (K-626).
  - **5.11.6 Yoktur:** Ön Bilgilendirme Formu ve Mesafeli Satış Sözleşmesi bu sayfada genel bir metin olarak durmaz — ikisi siparişe göre üretilir; ödeme adımında (E-13) ve siparişin sayfasında (E-16) okunur (`02 §3.33.1`). Ayrı üyelik sözleşmesi yoktur (`02 §3.24.4`). Çerez onay bandı yoktur; sitede yalnız zorunlu çerezler vardır (`02 §3.33.5`, §12.2.5; `10 §2` KP-73).
- **5.11.7 Aksiyonlar:** metnin içindeki bağlantılar; onay ve mesaj yoktur.
- **5.11.8 Validasyonlar:** form yoktur.
- **5.11.9 Durum × rol varyantları.** Firmanın düzenlediği iki metin henüz hiç yayına alınmamışsa — ilk kurulumda — altbilgide o metnin bağlantısı görünmez ve adresi E-06 döner (K-770). İki metin de yayına alınana kadar satış ve veri toplayan girişler kapalıdır — kapının tanımı `02 §3.1.5`'tedir (K-850) — ve çerez politikası ilk kez yayına alınana kadar vitrin ziyaretçinin tarayıcısına çerez yazmaz (`02 §12.2.5`; K-834). "İşlem rehberi" bu kapıya bağlı değildir. Tam matris §6.2'dedir — 6.2.11.
- **5.11.10 Boş / yükleniyor / hata durumları.** Ekrana özgü boş hâl yoktur — firmanın düzenlediği iki metin zorunludur ve boşaltılamaz (`02 §3.33.2`). Yükleniyor ve hata OB-07'nin kalıbıdır.
- **5.11.11 Responsive notları.** Tek sütun; uzun metin sınıflar arasında yalnız satır uzunluğuyla değişir.

*Kaynak: `02 §3.24.4`, §3.24.8, §3.32.8, §3.33.1–§3.33.3, §3.33.5, §3.33.9, §12.2 · `03 §7.2.22`, §7.3.42 · `10 §2` KP-30, KP-35, KP-73 · K-770, K-834, K-850 · devir: K-547, K-626 ("İşlem rehberi" sayfası).*

### 5.12 E-12 — Sepet

- **5.12.1 Aktör · giriş · çıkış.** Ziyaretçi · Müşteri. Giriş: çerçevenin sepeti (3.1.9), ödeme adımından "Sepete dön" ve ödeme adımının sepete geri gönderdiği hâller (3.1.10, 3.3.15) ve teyit ekranından sağlayıcıya bağlanılamaması (3.3.38). Çıkış: kalemin adı ya da görseli → E-04 (3.3.13), ödeme adımına geçiş → E-13 (3.3.14).
- **5.12.2 İlk görülen:** sepetteki kalemler ve ödenecek tutar; birincil düğme ödeme adımına geçiştir.
- **Bilgi hiyerarşisi** — dar sınıfın sırasıyla:
  - **5.12.3** (1) Bir kez söylenen mesajlar, içerik alanının başında (§2.3.1.3): girişte sepet birleştiyse eklenenler adıyla (`02 §3.16.4`) ve vitrinden kalkıp sepetten çıkan kalem (`02 §3.16.7`; `03 §2.3.5`) — metinleri K-772'dedir · (2) kalemler · (3) teslimat il kısıtı satırı — sepette fiziksel kalem varsa ve kısıt varsa (5.4.5; K-773); hiçbir il seçili değilse K-828'in satırı · (4) tutarın dökümü · (5) ödeme adımına geçiş düğmesi.
  - **5.12.4 Kalem satırı:** görsel ve ürün adı — ürün sayfasına götürür (K-775) — · varyantın seçenek değerleri · güncel birim fiyat · adet ve adedi değiştiren alan · satır tutarı · kalemi çıkarma. Dijital kalemin adedi birdir ve adet alanı yoktur (`02 §3.12.4`). Kalem fiyatını ve satın alınabilirliğini güncel üründen okur (`02 §3.16.5`).
  - **5.12.5 Kalemin satırındaki mesajlar** yerinde kalıcıdır ve koşul sürdükçe durur (§2.3.1.2): güncel fiyat ilk eklenme anındakinden farklıysa "Sepete eklediğinizden beri fiyatı değişti" — eski fiyat ve değişimin yönü gösterilmez (`02 §3.16.5`) · tükenmiş varyant ya da kontenjanı dolmuş hizmet "Tükendi" (§2.5.6) · stok sepetteki adedin altına düştüyse "Bu adette stok yok" · ürünün sınırı aşıldıysa sınır mesajı (`02 §3.16.6`, §3.16.8, §3.16.10). Bu kalemler sepette kalır, siparişe girmez ve tutara, kargo hesabına ve eşiklere girmez; adet kendiliğinden düşürülmez (`03 §2.3.4`).
  - **5.12.6 Tutarın dökümü:** siparişe giren kalemlerin toplamı · kargo ücreti — sepette fiziksel kalem varsa; sipariş başına sabittir (`02 §3.19.1`) · ücretsiz kargo mesajı — eşik tanımlıysa, kargo ücreti 0 TL değilse (K-1624) ve fiziksel kalem varsa, kargo ücretinin hemen altında: eşiğe kalan tutar ya da "Kargo ücretsiz" (`02 §3.19.5`; §2.6.5; metni K-772) · ödenecek toplam. Asgari sipariş tutarı tanımlıysa ve fiziksel kalemli sepet altındaysa eksik tutar dökümün altında, ödeme adımına geçiş düğmesinin yerinde söylenir (5.12.10) (`02 §3.18.1`; `03 §3.2.1.11`; metni K-772). Kupon ödeme adımında girilir; sepette kupon alanı yoktur (`02 §3.10.1`).
  - **5.12.7 Yoktur:** taksit bilgisi (`02 §3.21.9`) · stok adedi (`02 §3.6.5`) · istek listesi ve sepet hatırlatması (`02 §3.16.13`) · sepetin süresi — sepet kendiliğinden boşalmaz (`02 §3.16.2`; `03 §4.1.6`) · sepette varyant değiştirme — başka varyant ürün sayfasından eklenir (K-775).
- **Aksiyonlar**
  - **5.12.8 Adedi değiştirmek** — artırma sepete eklemenin denetiminden geçer ve aşım kalemin satırında 5.12.5'in mesajlarıyla söylenir (`03 §2.3.3`, §2.3.1). Onay istemez; tutar yerinde güncellenir.
  - **5.12.9 Kalemi çıkarmak** — onay istemez; kalem satırdan kalkar ve tutar güncellenir (`03 §2.3.3`). Sonuç ekranda görünür olduğu için ayrı bildirim yoktur.
  - **5.12.10 Ödeme adımına geçmek** → E-13 (3.3.14; `03 §2.3.8`): satış açık, siparişe girebilecek en az bir kalem var ve — fiziksel kalem varsa — asgari tutar karşılanıyorsa. Geçiş kapalıysa düğmenin yerinde sebebi yerinde kalıcı mesajla söylenir: siparişe girebilecek kalem kalmadığı (K-594; metni K-772) · asgari tutarın eksiği (5.12.6) · satışın kapalı olduğu (5.12.14).
  - **5.12.11 Kalemin adı ya da görseli** → E-04 (3.3.13; K-775).
- **5.12.12 Validasyonlar.** Adet birden küçük olamaz ve tam sayıdır; üst sınırın aşımı 5.12.5'in mesajlarıyla söylenir (`02 §3.16.8`, §3.16.9). Alan envanteri §7.1'dedir — 7.1.4.
- **Durum × rol varyantları** (tam matris §6.2'de — 6.2.12)
  - **5.12.13 Üye ve misafir** aynı ekranı görür; üyenin sepeti hesabındadır ve her cihazda aynıdır, misafirinki tarayıcıya bağlıdır (`02 §3.16.1`). Çıkış yapan üyenin tarayıcısında sepet boş görünür (`03 §2.3.7`).
  - **5.12.14 Satış kapalıyken** sepet ve içeriği görünür kalır; ödeme adımına geçiş düğmesinin yerinde satışın kapalı olduğunu söyleyen yerinde kalıcı mesaj durur (OB-08, §2.8.1; `03 §2.1.9`, §3.2.1.17).
  - **5.12.15 Ödeme yarıda kaldıysa ya da ödeme sağlayıcısına erişilemediyse** sepet olduğu gibi durur ve müşteri aynı sepetten yeniden dener; ödeme başarılı olunca yalnız siparişe giren kalemler sepetten çıkar (`03 §3.1.4`, §2.5.3.1; `02 §3.16.12`). Ödeme adımında hiçbir ödeme yöntemi kullanılamadığı için sepete dönen müşteri daha sonra denemesi gerektiğini bu ekranın başında bir kez görür (`03 §10.1.1.1`; §2.3.1.3). Teyit ekranından ödeme sağlayıcısına bağlanılamadığı için dönen müşteri de aynı mesajı bir kez görür (`03 §10.1.1.2`; 3.3.38; K-1200).
- **Boş / yükleniyor / hata durumları** (OB-07)
  - **5.12.16 Boş sepet** boş hâl satırını ürünlere dönüş yoluyla gösterir (§2.7.1.2); tutarın dökümü ve geçiş düğmesi görünmez.
  - **5.12.17** Adet değişikliği ve kalem çıkarma sürerken o satırın denetimi ikinci kez kullanılamaz ve döküm kendi yerinde bekler (§2.7.2); işlem beklenmeyen bir sebeple tamamlanmazsa mesaj satırda çıkar (§2.7.3.1).
- **5.12.18 Responsive notları.** Geniş sınıfta iki sütundur: solda kalemler, sağda döküm, il kısıtı satırı ve geçiş düğmesi. Dar sınıfta tek sütundur; kalem satırı görsel ile adı bir satıra, fiyat, adet ve satır tutarını alt satıra alır; ödenecek toplam ve geçiş düğmesi kalemlerin altında durur.

*Kaynak: `02 §3.6.5`, §3.10.1, §3.12.4, §3.16.1–§3.16.13, §3.18.1–§3.18.3, §3.19.1, §3.19.5, §3.20.1, §3.21.9 · `03 §2.1.8`, §2.1.9, §2.3.1–§2.3.8, §2.5.1.3, §2.5.1.4, §2.5.3.1, §2.10.1.2, §3.1.4, §3.2.1.1–§3.2.1.7, §3.2.1.10, §3.2.1.11, §3.2.1.15, §3.2.1.17, §4.1.6, §8.1.10, §10.1.1.1, §10.1.1.2 · `10 §2` KP-6, KP-9, KP-10, KP-13, KP-38 · K-772, K-773, K-775, K-828 · devir: K-125 (birleşme mesajının metni ve yeri), K-138 (ücretsiz kargo mesajının biçimi ve yeri), K-594 (siparişe girebilecek kalem kalmadığının mesajı), `02 §3.20.1` (il kısıtının görünürlüğü) · K-1200 (Aşama 6 — API tasarımı aşamasının audit'i — sağlayıcıya bağlanılamayınca sepetin bir kez söylenen mesajı; karar kaydı §2).*

### 5.13 E-13 — Ödeme adımı

- **5.13.1 Aktör · giriş · çıkış.** Müşteri — misafir alıcı ya da üye. Giriş: sepetten geçiş (3.3.14), girişten dönüş (3.3.16, §3.6.2) ve ödeme adımında kapanan oturumdan dönüş (§3.6.5). Çıkış: "Sepete dön" ve sepete geri gönderen hâller → E-12 (3.1.10, 3.3.15) · giriş → E-22 → E-13 (3.3.16) · onay → E-14 (3.3.17).
- **5.13.2 İlk görülen:** İletişim bölümü ve — geniş sınıfta yanında, dar ve orta sınıfta üstte katlanmış — sipariş özeti ile ödenecek toplam. Ekranın tek birincil düğmesi onay bölümünün sonundaki "Siparişi onayla — ödeme yükümlülüğü doğar"dır (K-756).
- **Bilgi hiyerarşisi** — ekran tek sayfadır; bölümler alt alta ve hepsi açık durur, ardışık ekranlara bölünmez (K-756):
  - **5.13.3 Çerçeve:** sadeleşmiş vitrin çerçevesi — üst bölümde logo ya da marka adı ve "Sepete dön"; menü, arama ve duyuru şeridi yoktur; altbilgi kimlik bloğu ve ETBİS bandı dahil eksiksiz kalır (OB-02, §2.2.7; K-747, K-757).
  - **5.13.4 Bölümlerin sırası** `03 §2.4`'ün sırasıdır: (1) İletişim · (2) Teslimat adresi — sepette fiziksel kalem varsa · (3) Fatura adresi · (4) Ödeme yöntemi · (5) Onay (K-756).
  - **5.13.5 (1) İletişim.** Misafir alıcıda bölümün başında "Hesabınız var mı? Giriş yapın" bağlantısı ve e-posta alanı durur; e-posta doğrulama koduyla sınanmaz ve ikinci kez yazdırılmaz (`02 §3.24.5`). Yazılan e-posta kayıtlı bir müşteri hesabınınsa alanın hemen altında "bu e-posta kayıtlı, giriş yaparsanız adresleriniz dolu gelir" hatırlatması "Giriş yap" bağlantısıyla, yerinde kalıcı mesaj olarak çıkar ve siparişi engellemez (`02 §3.13.3`; `03 §2.4.1`; K-758). Üyede alan yoktur; siparişin iletişim e-postası olarak hesabın doğrulanmış e-postası gösterilir (`03 §2.4.1`).
  - **5.13.6 (2) Teslimat adresi** — adres formunun teslimat varyantı (OB-13, §2.12.2.2): üye adres defterinden seçer ya da yeni adres yazar ve yeni adresi aynı adımda deftere kaydetmeyi seçebilir; misafir alıcı her siparişte yazar; telefon zorunludur ve telefonu olmayan defter kaydı seçilince burada istenir (`03 §2.4.2`). Bölümün başında firmanın teslimat il kısıtı — varsa — K-773'ün satırıyla (5.4.5), hiçbir il seçili değilse K-828'in satırıyla yinelenir; teslimat yapılmayan ildeki defter kaydı seçilemez ve sebebini yanında yazar (`02 §3.20.1`). Teslimat seçeneği yoktur — tek teslimat yolu kargodur (`02 §3.20.2`). Sepette fiziksel kalem yoksa bölüm hiç görünmez (`02 §3.14.4`).
  - **5.13.7 (3) Fatura adresi** — adres formunun fatura varyantı: sepette fiziksel kalem varsa "Teslimat adresimle aynı" işaretli gelir ve işaret kaldırılınca ikinci form açılır; fiziksel kalemsiz siparişte işaret yoktur ve form doğrudan görünür. Telefon, kurumsal fatura alanı, posta kodu ve T.C. kimlik numarası yoktur (`03 §2.4.3`; `02 §3.14.6`; K-756).
  - **5.13.8 (4) Ödeme yöntemi:** kart — kurulumda sağlayıcı anahtarları tanımlıysa — ve Havale/EFT — firma açtıysa (`02 §3.21.4`, §3.21.5). Tek yöntem açıksa seçili gelir (K-757). Kullanılamayan yöntem listede kalır, seçilemez ve sebebini yanında yazar: sağlayıcıya erişilemiyorsa kart "şu an kullanılamıyor"; L-8 doluysa havale, nötr mesajla — kart yolu açık kalır (`03 §2.4.5`, §3.2.1.21; §2.7.4). Kapıda ödeme ve taksit bilgisi yoktur; taksit yalnız sağlayıcının kart ekranındadır (`02 §3.21.9`).
  - **5.13.9 (5) Onay bölümü** yasal bilgilendirmeyi tek yerde, şu sırayla ve hiçbirini bir bağlantının ya da pencerenin arkasına koymadan taşır (K-756):
    - (a) **Özet farkı mesajı** — varsa, bölümün başında, yerinde kalıcı (5.13.20). Aynı yerde, sepete bağlı ödenmemiş önceki bir sipariş varsa onun numarası ve bu onayla kendiliğinden iptal edileceği yerinde kalıcı mesajla söylenir (`03 §2.4.9`; K-837).
    - (b) **Onay özeti** — siparişe girecek kalemler, tutarın dökümü (KDV, indirim, kuponun payı, kargo ücreti ya da "Kargo ücretsiz") ve ödenecek toplam (`03 §2.4.6`); misafir alıcıda "Siparişiniz şu adrese gönderilecek: …" satırı ve yanında İletişim bölümüne götüren "Düzelt" (`02 §3.24.5`).
    - (c) **Ön Bilgilendirme Formu'nun tam metni**, sayfanın içinde kaydırılan bir kutuda, açık. Form özetle birebir aynıdır; içeriği `02 §3.24.3`'tedir ve burada kopyalanmaz — cayma hakkının koşulları ve süresi, istisna işaretli kalemde istisna ve sebebi, hizmette ifa süresi, firmanın kimliği ve iade adresi formun içindedir.
    - (d) **Mesafeli Satış Sözleşmesi'nin tam metni**, aynı biçimde.
    - (e) Sabit **"sipariş nasıl kurulur" metni** ve **aydınlatma metninin bağlantısı** (`02 §3.24.3`, §3.33.5).
    - (f) **Cayma özeti** — onay kutularının hemen üstünde, Ön Bilgilendirme Formu'nun kutusundan ayrı, kısa: cayma hakkının kullanılma şartları, süresi, usulü ve iade için taşıyıcıya ilişkin bilgi; istisna işaretli kalemde cayma hakkının olmadığı ve sebebi, koşullu sebepte hakkın hangi koşulda kaybedildiği. İçerik formun ürettiği bilgidir; yeni alan ya da ayar doğurmaz (`02 §3.24.3`; K-831).
    - (g) **Onay kutuları** (OB-18): her siparişte iki kutu — Ön Bilgilendirme Formu'nun okunduğunun teyidi ve Mesafeli Satış Sözleşmesi'nin onayı —; sepette dijital kalem varsa üçüncü, hizmet kalemi varsa dördüncü kutu (`02 §3.24.1`, §3.24.2). Dijital ve hizmet kutusunun nihai metni ve kapsadığı kalemlerin gösterimi K-771'dedir. Hiçbir kutu işaretli gelmez.
    - (h) **Ödenecek toplam** ve hemen altında **"Siparişi onayla — ödeme yükümlülüğü doğar"** düğmesi (`02 §3.24.1`; K-544). Kutular ile düğme arasına başka içerik girmez (§2.12.7.2).
  - **5.13.10 Sipariş özeti sütunu** (K-757): kalemler, döküm, kargo ücreti ya da "Kargo ücretsiz", kupon alanı ve ödenecek toplam. Ücretsiz kargo eşiğine kalan tutar dökümde, kargo ücretinin hemen altında durur (`02 §3.19.5`; §2.6.5; metni K-772). **Kupon alanı** özetin içinde, toplamın üstündedir ve kapalı bir satır olarak gelir ("Kupon kodum var") — varyantları OB-17'dedir (§2.12.6).
  - **5.13.11 Yoktur:** sipariş notu ya da teslimat talimatı alanı — özel istek iletişim formundan gelir (`02 §3.24.7`; 5.10.9) · KVKK rıza kutusu, yaş beyanı ve doğum tarihi (`02 §3.24.1`, §3.24.4) · pazarlama onayı kutusu (§2.12.7.4) · e-postanın doğrulama kodu (`02 §3.24.5`) · ayrı üyelik sözleşmesi (`02 §3.24.4`).
- **Aksiyonlar**
  - **5.13.12 E-postayı yazmak** (misafir alıcı; `03 §2.4.1`) — kayıtlı adreste hatırlatma çıkar (5.13.5).
  - **5.13.13 Giriş yapmak** → E-22 ve geri E-13 (3.3.16): girişten — şifreyle ya da Google ile — dönen müşteri ödeme adımını üye olarak görür; sepetler birleşir ve birleşme bir şey eklediyse ekranın başında bir kez söylenir; misafirken yazdığı adres yeni adres olarak durur ve defter yanına gelir; kupon yeniden uygulanır (§3.6.2; K-758). Girişten vazgeçen müşteri yazdıklarıyla döner.
  - **5.13.14 Adresleri seçmek, yazmak ve yeni adresi deftere kaydetmeyi seçmek** (`03 §2.4.2`, §2.4.3); deftere kayıt müşterinin seçimidir ve kendiliğinden yapılmaz (K-680).
  - **5.13.15 Kupon kodunu uygulamak, değiştirmek ya da kaldırmak** (`03 §2.4.4`; OB-17): kabul edilen kod adı ve indirdiği tutarla görünür ve özet yerinde güncellenir; kabul edilmeyen kod alanın altında alan mesajıyla söylenir (`03 §3.2.1.12`) — asgari sepet tutarının altında kalan geçerli kod ayrı mesajla ve asgari tutarla (`02 §3.10.4`), öteki retler (kod yok, tarih aralığının dışında, kullanım hakkı dolmuş, toplamı sıfıra indiriyor) sebep ayırt etmeyen tek mesajla (K-845); L-6 aşılınca alan kapanır ve nötr mesajı kendi yerinde taşır (`03 §3.2.1.18`; §2.3.5). Kupon ücretsiz kargo eşiğinin ve asgari tutarın tabanını düşürmez (`02 §3.18.2`, §3.19.4).
  - **5.13.16 Ödeme yöntemini seçmek** (`03 §2.4.5`).
  - **5.13.17 Kutuları işaretlemek** (`03 §2.4.7`).
  - **5.13.18 Siparişi onaylamak** — "Siparişi onayla — ödeme yükümlülüğü doğar" (`03 §2.4.8`, §2.4.9; 3.3.17). Onay penceresi açılmaz: onay bölümü onayın kendisidir. Eksik ya da hatalı bölüm varken basılırsa sipariş oluşmaz, eksikler alan mesajıyla işaretlenir ve ekran ilk eksiğe gider — işaretlenmemiş kutu dahil (§2.3.2, §2.12.7.3; K-756). Sepet onay anında yeniden değerlendirilir: fark yoksa sipariş doğar ve müşteri E-14'e geçer (Alındı + Bekliyor). Aynı sepete bağlı ödenmemiş önceki sipariş bu onayla kendiliğinden iptal edilir (`03 §2.4.9`); onaydan önce 5.13.9 (a) bunu söyler (K-837).
  - **5.13.19 "Sepete dön"** → E-12 (3.1.10); yazılanlar o tarayıcıda ve o ziyaret boyunca durur (§3.6.2).
  - **5.13.20 Onay anında fark çıkarsa** sipariş oluşmaz (`03 §3.2.1.3`; `02 §3.17.2`): ekran onay bölümüne döner; bölümün başında neyin değiştiğini söyleyen yerinde kalıcı mesaj çıkar — ör. "Lambanın fiyatı 1.000 TL'den 1.200 TL'ye değişti" (`02 §3.17.2`) — ve güncel özet ile metinler gösterilir; Ön Bilgilendirme Formu'nun ya da sözleşmenin sürümü değiştiyse kutuların işareti kalkar, özet farkı formun içeriğini değiştirdiğinde iki yasal metnin kutularının işareti kalkar (`02 §3.24.3`; K-833) ve müşteri onları yeniden işaretler (§2.12.7.3). Ayrılamayan kalem için sayı söylenmez. Siparişe girebilecek kalem kalmadıysa sipariş oluşmaz ve müşteri E-12'ye döner (`03 §2.4.8`, §3.2.1.4). Fiziksel kalemli sepetin toplamı asgari tutarın altına düştüyse de sipariş oluşmaz ve müşteri E-12'ye döner; eksik tutarı sepet gösterir (`02 §3.18.1`, §6.2.11; `03 §3.2.1.11`; K-1229).
  - **5.13.21 Onaylanamayan hâller** düğmenin yanında yerinde kalıcı mesajla söylenir ve sipariş oluşmaz: L-7'nin eşiği — nötr mesaj (`03 §3.2.1.19`; §2.3.5) · satışın o arada kapanmış olması (5.13.27). Hiçbir ödeme yöntemi kullanılamıyorsa sipariş verilemez ve müşteri daha sonra denemesi söylenerek sepetine döner (`03 §3.2.1.15`, §10.1.1.1; 3.3.15): ödeme yöntemi bölümü kullanılabilir yöntem kalmadığını gösterdiğinde onay düğmesinin yerinde sepete dönüş durur; L-8 doluyken kartın da erişilemediği bileşim bu hâldir (`03 §3.2.1.21`).
- **Validasyonlar** (alan envanteri §7.1'de — 7.1.5)
  - **5.13.22 İletişim:** e-posta zorunlu ve biçimi geçerli (misafir alıcı).
  - **5.13.23 Adresler:** alıcının adı ve soyadı, il — kapalı listeden —, ilçe ve açık adres zorunlu; teslimat adresinde telefon zorunlu (`02 §3.14.6`; OB-13). Teslimat ili firmanın teslimat yaptığı illerden biri olmalıdır; değilse alan mesajı sebebi söyler — "Bu firma Ankara iline teslimat yapmıyor" biçiminde (`02 §3.20.1`; `03 §3.2.1.10`; metni K-772).
  - **5.13.24 Ödeme ve onay:** ödeme yöntemi seçilmiş olmalıdır; kutular işaretli olmalıdır (`02 §3.24.1`, §3.24.2). Kupon `02 §3.10`'un koşullarıyla ve L-6 ile denetlenir. L-7 ve L-8 nötr mesajla söylenir (`02 §6.1.5`).
- **Durum × rol varyantları** (tam matris §6.2'de — 6.2.13)
  - **5.13.25 Misafir alıcı ve üye:** misafirde e-posta alanı, giriş bağlantısı ve hatırlatma, özette "Siparişiniz şu adrese gönderilecek" satırı; üyede hesabın e-postası, adres defteri ve deftere kaydetme seçimi. Giriş yapmadan sipariş veren hesap sahibinin siparişi hesabına anında düşer — ekran bunu engellemez (`02 §3.13.3`; `03 §3.2.1.14`).
  - **5.13.26 Sepetin içeriğine göre:** fiziksel kalem yoksa teslimat bölümü, il kısıtı satırı ve kargo satırı görünmez ve fatura formu doğrudan açılır; dijital kalem varsa üçüncü, hizmet kalemi varsa dördüncü kutu çıkar (`02 §3.14.4`, §3.24.2). Ödeme yöntemine göre ekran değişmez; havale ve kartta düğme metni aynıdır (`02 §3.24.1`).
  - **5.13.27 Satış kapalı:** satış kapalıyken ödeme adımına geçilemez (`03 §2.3.8`); müşteri ekrandayken satış kapanırsa onay sipariş doğurmaz ve düğmenin yanında satışın kapalı olduğu söylenir; sepet korunur (OB-08, §2.8.1; `03 §3.2.1.17`).
  - **5.13.28 Oturumu ödeme adımında kapanan üye** oturumun kapandığını görür ve girişe götürülür; dönüşü 5.13.13'tür (§3.6.5; K-758).
- **Boş / yükleniyor / hata durumları** (OB-07)
  - **5.13.29** Ekranın boş hâli yoktur: siparişe girebilecek kalemi olmayan sepette ödeme adımı açılmaz (`03 §2.3.8`).
  - **5.13.30** Kupon, adres ya da yöntem değişince özet kendi yerinde yeniden hesaplanır ve bu sürede özet bölgesi bekleme göstergesi gösterir; onay sürerken düğme ikinci kez basılamaz ve sürdüğünü metinle söyler (§2.7.2).
  - **5.13.31** Onay beklenmeyen bir sebeple sonuçsuz kalırsa ekran "işlem yapılmadı" demez (K-745); müşteriyi sonucu görmeye götürür — üyeyi sipariş geçmişine, misafir alıcıyı sipariş takibi girişine (§2.7.3.3); yazılanlar ve sepet durur. Ödeme sağlayıcısına erişilemezliği adı konmuş hatadır ve 5.13.8'in "şu an kullanılamıyor" hâliyle gösterilir (§2.7.4).
- **5.13.32 Responsive notları** (K-757). **Geniş** sınıfta iki sütundur: solda sayfayla birlikte görünür kalan sipariş özeti, sağda beş bölüm — özet dar sınıfta bölümlerin başında durduğundan işaretlemede bölümlerden önce gelir; görsel sıra sekme sırasıdır (K-1668). **Dar ve orta** sınıfta tek sütundur: özet bölümlerin üstünde katlanmış bir satırdır — kalem sayısı ve ödenecek toplam; açılınca tamamı ve kupon alanı — ve onay bölümünde tam hâliyle yeniden durur; ekranın altında ödenecek toplamı gösteren sabit bir satır kalır. İki yasal metnin kutuları her sınıfta sabit yükseklikte kaydırılır; kutular ve düğme metinlerin altında kalır ve hiçbir sınıfta metinler katlanmaz ya da bağlantıya dönüşmez (K-756). Kutulardaki metin gövde metninin boyutundadır ve hiçbir sınıfta küçültülmez; boyutun alt sınırı `02 §3.24.3`'tedir (K-832).

*Kaynak: K-1229 · `02 §3.10`, §3.13.3, §3.14, §3.17.1, §3.17.2, §3.18.2, §3.19.4, §3.19.5, §3.20.1, §3.20.2, §3.21.4, §3.21.5, §3.21.9, §3.24.1–§3.24.7, §3.33.1, §3.33.4, §3.33.5, §3.33.7, §6.1.5, §8.3, §12.1 · `03 §2.3.8`, §2.4.1–§2.4.9, §2.10.1.3, §2.10.1.4, §3.1.3, §3.2.1.3, §3.2.1.4, §3.2.1.10, §3.2.1.12–§3.2.1.15, §3.2.1.17–§3.2.1.21, §3.5.4.3, §4.1.16, §4.1.25, §6.1.1.6–§6.1.1.8, §6.1.4.1, §6.1.4.2, §10.1.1.1, §10.1.1.4 · `10 §2` KP-6, KP-8, KP-11, KP-12, KP-13, KP-14, KP-45, KP-74 · K-745, K-747, K-756, K-757, K-758, K-771, K-772, K-773, K-828, K-831…K-833, K-837, K-845 · devir: K-99 (hatırlatmanın biçimi), K-493, K-503, K-509 (formun içeriği), K-544 (düğmenin metni ve biçimi), K-550 (dijital kutunun nihai metni), K-553, K-561, K-591, K-679, K-680.*

### 5.14 E-14 — Sipariş teyit ve bekleme ekranı

- **5.14.1 Aktör · giriş · çıkış.** Müşteri. Giriş: yalnız ödeme adımında onaydan hemen sonra (3.3.17); başka bir yoldan açılmaz — kart dönüşü sipariş sayfasına iner (3.5.8). Çıkış: kartta ürünün ödeme sayfası — sağlayıcının formu çerçevede (3.3.18); havalede üyeye sipariş sayfası, misafir alıcıya sipariş takibi girişi (3.3.19; K-776); sağlayıcıya onaydan sonra bağlanılamazsa sepet (3.3.38); yeniden açılan ekranda sipariş artık ödeme beklemiyorsa üyeye sipariş sayfası, misafir alıcıya sipariş takibi girişi (3.3.39; K-840; K-1209).
- **5.14.2 İlk görülen:** siparişin alındığı ve sipariş numarası (`02 §3.17.1`; K-704). Kartta birincil düğme ürünün ödeme sayfasını açar (sağlayıcının formu orada çerçevededir); havalede birincil düğme yoktur — siparişe ulaşma yolu bağlantıdır (5.14.4).
- **Bilgi hiyerarşisi** — iki varyant (K-776):
  - **5.14.3 Kart:** (1) siparişin alındığı ve sipariş numarası · (2) ödemenin henüz alınmadığı ve ödemenin ödeme sayfasındaki sağlayıcı formunda yapılacağı · (3) birincil düğme: ödeme sayfasını açmak. Ekran kendiliğinden, süreli bir yönlendirme yapmaz (K-776). Kart bilgisi bu ekranda ve üründe girilmez (`02 §8.3.4`).
  - **5.14.4 Havale/EFT:** (1) siparişin alındığı ve sipariş numarası · (2) firmanın siparişe donmuş IBAN'ı — salt okunur bilgi, OB-14 değildir (§2.12.3.4; `02 §3.21.6`; K-663) · (3) ödenecek toplam · (4) son ödeme günü (§2.6.4; Z-8) — sipariş sayfasının gösterdiği aynı bilgi (`03 §2.5.2.1`, §2.6.4) · (5) siparişe nereden ulaşılacağı: üyede sipariş sayfasına giden bağlantı, misafir alıcıda sipariş e-postasındaki bağlantı ve sipariş takibi girişine giden bağlantı (K-776).
  - **5.14.5** Aynı bilgi sipariş e-postasıyla da gider (B-1, havalede B-2 — `03 §2.4.9`); ekran e-postanın metnini taşımaz (§4.4.1).
- **Aksiyonlar**
  - **5.14.6 Kart:** ödeme sayfasını açmak (3.3.18; `03 §2.5.1.1`). Sayfa sağlayıcının ödeme formunu bir çerçevede taşır; kart bilgisi çerçevede sağlayıcıda girilir ve üründe girilmez (`02 §8.3.4`; `08 §2.1.4`; K-1255 (1)). Ödeme orada yarıda kalırsa sepet olduğu gibi durur (`03 §2.5.1.4`); dönüş çerçevede yüklenen geçiş sayfasıyla üst pencerede sipariş sayfasını açar ve sonuç gelmemişse sayfa ödemenin beklendiğini söyler (3.5.8; `03 §2.5.1.2`; K-1259). Çerçevenin yüksekliği ürünün kendi kuralıdır (dar sınıfta ekran yüksekliği, geniş sınıfta sabit yükseklik; sığmayan içerik çerçevenin içinde kaydırılır — `08 §2.1.4`, K-1558); form adresi çerçevesiz açılabilirse (`08` DV-5) ödeme sayfası yerine doğrudan sağlayıcının sayfası açılır ve bu satırdaki çerçeve cümleleri o sayfa için geçerli olmaz.
  - **5.14.7 Havale:** IBAN'ı kopyalamak — sonucu düğmenin yanında yerinde söylenir (2.3.1.2) · siparişe gitmek (5.14.4; 3.3.19).
- **5.14.8 Validasyonlar:** form yoktur.
- **5.14.9 Durum × rol varyantları.** Sipariş Alındı + Bekliyor'dadır; ekran durum rozeti göstermez — iki eksenin rozetleri sipariş sayfasındadır (§2.5.1; K-777). Üye ile misafir alıcı arasındaki fark siparişe ulaşma yoludur: havalede 5.14.4'ün (5) satırı, yeniden açılan kart ekranında gidilen yer — üyede sipariş sayfası, misafir alıcıda sipariş takibi girişi (5.14.10). Tam matris §6.2'dedir — 6.2.14.
- **5.14.10 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Sayfa yenilenirse ya da geri gelinirse ekran yeniden sipariş oluşturmaz; sipariş onay anında doğmuştur (`02 §5.3.2`). Sipariş o arada Alındı + Bekliyor dışına çıkmışsa — Ödendi ya da İptal edildi; aynı sepetin yeni siparişiyle, ödeme sonucuyla ya da başka sekmede — yeniden açılan ekran, ödeme yönteminden bağımsız olarak, sağlayıcının sayfasına geçişi ve havale bilgisini (IBAN) sunmaz; üyeyi sipariş sayfasına, misafir alıcıyı sipariş takibi girişine götürür (3.3.39; K-840; K-1209). Ödeme sağlayıcısına onaydan sonra bağlanılamazsa ödeme sayfası açılmaz, sipariş kendiliğinden iptal edilir ve sepet korunur (`03 §10.1.1.2`; 3.3.38); bu adı konmuş bir hatadır (§2.7.4) ve müşteri sepete döner.
- **5.14.11 Responsive notları.** Tek sütundur; IBAN dar sınıfta satır kırmadan ve kopyalanabilir biçimde tek blokta durur.

*Kaynak: `02 §3.17.1`, §3.21.6, §5.3.2, §8.3.4 · K-1209 · `03 §1.11.13`, §2.4.9, §2.5.1.1, §2.5.1.2, §2.5.1.4, §2.5.2.1, §2.6.4, §2.10.1.5, §3.2.1.16, §4.2.1, §10.1.1.2 · `10 §2` KP-15, KP-17 · K-776, K-777, K-840 · devir: K-663 (donmuş IBAN), K-704, K-1255, K-1259 (teyit ve bekleme ekranı).*

### 5.15 E-15 — Sipariş takibi girişi

- **5.15.1 Aktör · giriş · çıkış.** Misafir alıcı — ekran çerçevenin "Sipariş takibi" bağlantısıyla oturumsuz her kullanıcıya açıktır (3.1.5). Giriş: 3.1.5; teyit ekranından — havalede (3.3.19; 5.14.4) ve yeniden açılan kart teyit ekranında (3.3.39); hesap silmenin sonuç hâlinin "Sipariş takibi" (3.3.40; K-1621). Çıkış: eşleşen sorgu → E-16 (3.3.21) · hatırlatmanın "Giriş yap" bağlantısı → E-22, çerçevenin "Giriş yap"ıyla aynı hedef ve dönüş (3.1.4, 3.3.41, §3.6.3; K-1621).
- **5.15.2 İlk görülen:** sipariş numarası ve e-posta alanları; birincil düğme sorgudur.
- **Bilgi hiyerarşisi**
  - **5.15.3** (1) Başlık · (2) sipariş numarası ve e-posta alanları (OB-12) · (3) sorgu düğmesi · (4) başka iki yolun hatırlatması: misafirin sipariş e-postasındaki bağlantı sayfayı e-posta sormadan açar (üyenin bağlantısı girişsiz açılmaz — 3.5.1); üye siparişini hesabındaki sipariş geçmişinden açar — "Giriş yap" bağlantısıyla (`02 §3.22.3`; `03 §2.6.1`, §2.6.3).
- **Aksiyonlar**
  - **5.15.4 Sorgulamak** (`03 §2.6.2`; 3.3.21): numara ve e-posta eşleşirse E-16 açılır; numara tek başına açmaz. Eşleşmezse ekranda kalınır ve formun başında nötr bir mesaj hangi alanın yanlış olduğunu ve siparişin var olup olmadığını söylemeden eşleşmediğini söyler (`03 §3.2.2.2`; metni K-772). L-5 iki eksende ayrı ayrı sayılır; eşik aşılınca sorgu düğmesinin yanında `02 §6.1.5`'in nötr limit mesajı çıkar ve 5.15.3'ün (4) hatırlatması yerinde kalır (`03 §6.1.1.5`; K-602; §2.3.5). Onay istemez.
- **5.15.5 Validasyonlar.** İki alan zorunludur; e-posta biçimi denetlenir — alan mesajı. Biçimce geçerli sorgunun sonucu 5.15.4'ün mesajlarıdır. Alan envanteri §7.1'dedir — 7.1.6.
- **Durum × rol varyantları** (tam matris §6.2'de — 6.2.15)
  - **5.15.6** Hesabı silinmiş müşteri ve e-postası değişmiş hesabın siparişi bu ekrandan siparişe donmuş e-postayla açılır (`03 §2.6.6`, §3.2.2.3, §9.4.3). E-postası yanlış yazılmış misafir siparişi bu ekrandan açılamaz; yol iletişim formu ve firmanın düzeltmesidir (`03 §3.2.2.1`, §3.2.1.13; 5.10.9).
- **5.15.7 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Sorgu sürerken düğme ikinci kez basılamaz (§2.7.2); beklenmeyen hata §2.7.3.1'dir. Kesinti sürerken de sipariş akışı e-postaya bağlı değildir ve bu yol açıktır (`03 §10.1.2.4`).
- **5.15.8 Responsive notları.** Tek sütundur; iki alan her sınıfta alt alta durur.

*Kaynak: `02 §3.22.3`, §3.22.5, §6.1.5, §8.3.5 · `03 §2.6.1`–§2.6.3, §2.6.6, §3.2.1.13, §3.2.2.1–§3.2.2.3, §6.1.1.5, §9.4.3, §10.1.2.4 · `10 §2` KP-18 · K-772, K-776 · devir: K-602 (takip formunun nötr mesajı).*

### 5.16 E-16 — Sipariş sayfası

- **5.16.1 Aktör · giriş · çıkış.** Müşteri — misafir alıcı ya da üye. Giriş üç yoldandır (`02 §3.22.3`): üyenin sipariş geçmişi (3.3.20), misafir alıcının sipariş takibi girişi (3.3.21), sipariş e-postasındaki bağlantı — dijital ürünün indirme bağlantısı ve B-14'ün bağlantısı dahil (3.5.1–3.5.3); ayrıca kart ödemesinden dönüş (3.5.8) havale teyit ekranından üyenin bağlantısı (3.3.19) ve yeniden açılan kart teyit ekranından üyenin dönüşü (3.3.39); iptal, cayma ve ayıp talebi ekranlarından dönüş (3.3.25). Çıkış: iptal ve gecikme feshi → E-17 (3.3.22) · cayma → E-18 (3.3.23) · "sorun bildir" ve ayıp talebini yeniden açma → E-19 (3.3.24) · kargo şirketinin takip sayfası (§4.4.4) · üyede çerçevenin "Siparişlerim"i (3.1.7).
- **5.16.2 İlk görülen:** sipariş numarası ve siparişin iki ekseninin iki rozeti (§2.5.1; K-777); müşteriden bir şey bekleniyorsa — havale ödemesi, açılmış bir IBAN alanı — hemen altında o. Birincil düğme yalnız müşteriden bir giriş beklenirken vardır: açılmış IBAN alanının kaydetme düğmesi. Öteki hâllerde birincil düğme yoktur; iptal, cayma ve "sorun bildir" eşit ağırlıkta ikincil düğmelerdir — hiçbiri öne çıkarılmaz ve hiçbiri saklanmaz.
- **Bilgi hiyerarşisi** — dar sınıfın sırasıyla:
  - **5.16.3** (1) **Başlık:** sipariş numarası, sipariş tarihi ve iki rozet — Sipariş durumu ve Ödeme durumu, yan yana, adlarıyla (§2.5.1.1, §2.5.1.2; `02 §5.4`, §5.5) · (2) **müşteriden beklenen** (5.16.4) — varsa · (3) **kalemler** (5.16.5) · (4) **işlemler** (5.16.6) · (5) **tutarın dökümü ve geri ödemeler** (5.16.7) · (6) **teslimat** (5.16.8) · (7) **adresler ve iletişim e-postası** — siparişe donmuş hâliyle (`02 §3.23.3`) · (8) **belgeler** (5.16.9) · (9) yokluklar (5.16.10).
  - **5.16.4 Müşteriden beklenen** — bölgenin başında yerinde kalıcı mesaj olarak (§2.3.1.2), koşul sürdükçe: **havale ödemesi** — Alındı + Bekliyor'da firmanın siparişe donmuş IBAN'ı, ödenecek toplam, sipariş numarası ve son ödeme günü (`03 §1.11.13`, §2.6.4; §2.6.4, §2.6.6; Z-8); IBAN salt okunur bir bilgidir ve OB-14 değildir (§2.12.3.4; K-663); sitenin kesintisinde ertelenen sürede sayfa yeni son günü gösterir (`03 §3.5.2.17`, §7.2.14) · **kart ödemesinin beklendiği** — 3D Secure dönüşünde sonuç henüz gelmemişse; sonuç gelince bölge güncellenir (`03 §2.5.1.2`; K-704) · **kart ödemesinin gerçekleşmediği** — sipariş İptal edildi + Başarısız'dır ve sepet olduğu gibi durur; müşteri sepetten yeni bir siparişle yeniden dener, sepete çerçeveden gidilir (`03 §2.5.1.3`; 3.1.9) · **IBAN gereken kalem** — bir ya da daha çok kalemde IBAN alanı açıksa, sayısıyla ve kalemlerine götüren bir bağlantıyla (5.16.12) · **geç gelen ödemenin geri ödemesi için IBAN** — iptal edilmiş siparişe geç gelen ödemenin kart iadesi gerçekleşmeyip firma havale yolunu açtıysa alan bu bölgenin içinde açılır — kalem satırı yoktur; 5.16.12'nin kuralları geçerlidir (`02 §6.2.16`; K-1075).
  - **5.16.5 Kalem satırı** — siparişe donmuş hâliyle (`02 §3.23.1`): görsel, ürün adı ve varyantın seçenek değerleri · adet — adetlerinin bir kısmı kapanmış kalemde açık adetle birlikte (K-790) —, birim fiyat ve satır tutarı · cayma istisnası işaretli kalemde istisna ve sebebi — koşullu sebepte koşulu (`02 §7.3.4`) · **kalemin kayıtları**, kaydın adı, tarihi ve — adedi birden büyük kalemde — kapsadığı adetle; aynı türden ardışık kayıtlar ayrı ayrı görünür (OB-05, §2.5.2; K-790, K-795): teslim işareti ve teslim tarihi · iptal kaydı · çıkarma kaydı · gecikme feshi · cayma beyanı — fiziksel kalemde beyana yazılan iade adresiyle; adres sonradan değişse de o beyan için değişmez (`02 §3.1.7`; K-665) · iade teslim alma · iade reddi — reddin sebebiyle ve malın siparişteki teslimat adresine firmanın bedeliyle geri gönderileceğiyle (`02 §7.4.9`; K-657) · "mal dönmedi" kapanışı · **ayıp talebi** — durum rozetiyle (Açık · Çözüldü; §2.5.1.5) ve açılış ya da yeniden açılış tarihiyle; talep Açık'ken "sorun bildir"in yerinde talebin durumu durur (`03 §2.9.3`; K-676) · **IBAN alanı** — istekle açıldığında ya da iptal, gecikme feshi veya cayma beyanında IBAN verilmişse, geri ödeme işlenene kadar (5.16.12) · **dijital kalemde indirme düğmesi** (5.16.13). Kalem ayrı bir durum rozeti taşımaz (§2.5.2). Bir kaleme dokunan geri ödeme kalemin satırında değil, ödeme ekseninin rozetinde ve tutarın dökümünün altındaki geri ödemelerde okunur (`02 §5.5`; 5.16.7).
  - **5.16.6 İşlemler** — sayfanın tek bölümünde, o anda açık olanlar; açık olmayan işlem hiç gösterilmez (`03 §1.11`): **siparişi iptal etmek** — yalnız Alındı + Bekliyor'da · **kalem iptali** · **gecikme nedeniyle fesih** · **cayma** · **"sorun bildir"**. Üç yol — iptal, cayma, ayıp talebi — ayrı düğmelerdir ve ayrı kayıt taşır (`03 §5.1.1`; `02 §7.1.1`). Her düğme seçimi kendi ekranında yaptırır; kalemin satırı işlemi başlatmaz, yalnız sonucunu gösterir (5.16.5).
  - **5.16.7 Tutarın dökümü** — donmuş değerlerle (`02 §3.23.2`): kalemlerin toplamı, indirim ve kuponun payı, KDV, kargo ücreti ya da "Kargo ücretsiz", ödenen ya da ödenecek toplam ve ödeme yöntemi. Kısmi iptalden ve iadeden sonra döküm yeniden hesaplanmaz (`03 §3.3.10`; `02 §7.2.7`, §7.4.6). **Geri ödemeler** dökümün altında, gerçekleştikçe tarih sırasıyla durur (K-826): her geri ödemenin tarihi, tutarı ve yolu — karta ya da IBAN'a; IBAN'ın kendisi gösterilmez — ve kaleme bağlıysa kalemin adı ve adedi, değilse tutar bazlı olduğu; iptal edilmiş siparişe geç gelen kart ödemesi ve sistemin onu geri ödemesi de buradadır (`02 §3.22.4`, §6.2.16; `03 §2.6.4`). Gerçekleşmemiş — işlenmesi ya da sağlayıcıda sonuçlanması beklenen — geri ödeme satır almaz; süresi işlemin ekranında söylenmiştir (5.17.5, 5.18.6) ve sayfada geri sayım yoktur (2.6.4).
  - **5.16.8 Teslimat** — fiziksel kalem varsa: kargoya verildikten sonra kargo şirketi ve takip numarası, listedeki şirkette "Takip et" bağlantısı; "Diğer"de yalnız şirket adı ve takip numarası; ya da "kendi aracımızla teslim" beyanı (`02 §3.20.7`, §3.20.8; `03 §2.5.3.3`) · teslim edildiyse teslim tarihi (`03 §2.5.3.5`) · Teslim edilemedi'de gönderinin firmaya döndüğü (`03 §2.5.3.4`). Fiziksel kalemsiz siparişte bölge yoktur; yazacak satırı olmayan bölge (söz kalkmış, gönderi yok — fesih, kapanış) başlığıyla birlikte çizilmez (K-1659); sipariş Hazırlanıyor ve Kargoya verildi'yi kullanmaz (`03 §2.5.3.7`).
  - **5.16.9 Belgeler** — sayfanın içinde açılıp kapanan bölümler; hiçbiri bir dış bağlantının ya da dosyanın arkasında değildir: siparişin onaylandığı sürümleriyle Ön Bilgilendirme Formu ve Mesafeli Satış Sözleşmesi — uyuşmazlık yolları ikisinin içindedir (`03 §2.6.4`, §5.1.5; `02 §3.33.7`) · siparişin onaylandığı gün yürürlükte olan aydınlatma metni (`02 §3.23.3`, §3.33.3) · dijital ve hizmet kalemi için işaretlenen onay kutularının kaydı — kutunun gösterilen metni ve kapsadığı kalemler, salt okunur (§2.12.7.5; `02 §3.24.6`; K-595). Donmuş sürümler sonradan değişen metinden etkilenmez (`02 §3.33.4`). İki belge müşterinin onay anındaki adını, adresini ve e-postasını gösterir — firma adresi ya da e-postayı sonradan düzelttiyse de (`02 §3.23.3`; K-1027).
  - **5.16.10 Yoktur:** fatura — firma onu kendi kanalından iletir (`02 §3.25.2`; `03 §2.6.4`) · siparişin e-posta geçmişi ve adres geçmişi — panelde durur, müşteriye görünmez (K-586; `02 §10.4.2`) · müşterinin siparişin adresini ya da e-postasını değiştirmesi — ikisini firma, müşterinin talebi üzerine teyitle düzeltir; yol iletişim formudur (`02 §8.3.6`, §8.3.7; 5.10.9) · "hakkımı yenile" düğmesi (`02 §3.12.6`) · sipariş notu ve ek yükleme (`02 §3.24.7`, §8.4.1) · ayrı bir şikâyet kanalı — üç yolun dışındaki her konu iletişim formundandır (`02 §7.1.5`). Sayfa arama motorlarına kapalıdır (`03 §2.6.4`; §4.4.5).
- **Aksiyonlar** — işlemin açık olduğu aralık `03 §1.11`'dedir ve burada yinelenmez; aralığın dışında düğme sunulmaz:
  - **5.16.11 İptal, fesih, cayma ve "sorun bildir"i başlatmak** — sayfada onay istemez; işlemin kendi ekranını açar ve onay orada, son adımdadır (§2.4.5; K-732): **siparişi iptal etmek** → E-17 (`03 §1.11.1`, §2.7.1) — ödeme onayından önce kalem iptali sunulmaz (`03 §3.3.23`; K-505) · **kalem iptali** → E-17 (`03 §1.11.2`, §1.11.3) — dijital kalemde yoktur (`03 §1.11.4`); sipariş kargoya verildikten sonra fiziksel kalemde sunulmaz, yol caymadır (`03 §3.3.1`) · **gecikme nedeniyle fesih** → E-17 (`03 §1.11.8`; K-499) — sipariş kargodayken de açıktır (`03 §3.3.2`) · **cayma** → E-18 (`03 §1.11.5`, §1.11.6) — hizmet kaleminde ödeme onayından sonra açılır ve karışık siparişte fiziksel kalemler teslimden önce kapanmışsa "tamamlandı" işaretine kadar sürer (K-673; K-593; `03 §3.3.29`); dijital kalemde, mutlak istisnada, tamamlanmış hizmette ve penceresi geçmiş kalemde sunulmaz (`03 §1.11.7`, §3.3.3–§3.3.6) · **"sorun bildir"** → E-19 (`03 §1.11.9`) — Çözüldü talepte talebin satırındaki yeniden açma düğmesi → E-19 (`03 §1.11.10`).
  - **5.16.12 Geri ödeme IBAN'ını girmek ya da düzeltmek** — sayfada kalır (`03 §1.11.11`, §1.11.12): IBAN isteği doğunca alan o kalemin satırında — geç gelen ödemenin geri ödemesinde müşteriden beklenen bölgesinde (5.16.4) — açılır (OB-14, istekle açılan alan; §2.12.3.2) ve alanın üstünde neden istendiği söylenir — iade malı ulaştı ve IBAN silinmişti · geri ödeme havalesi bankada gerçekleşmedi · başka kanaldan bildirilen cayma ya da fesih IBAN taşımıyordu · firma kalemi iptal etti ya da çıkardı · firma bir geri ödemeye karar verdi (`02 §7.4.5`, §9.2 B-14; K-497, K-498, K-575, K-686, K-690). Kart iadesi sağlayıcıda gerçekleşmeyip firma havale yolunu açtıysa alan önce kart iadesinin gerçekleşmediğini söyler; IBAN girmek müşterinin seçimidir ve alan boş bırakılabilir (`03 §2.8.4.3`; K-569). Kaydetme onay istemez; alanın yanında aydınlatma metninin bağlantısı durur (`02 §3.33.5`). Kayıttan sonra girilen IBAN alanda görünür ve geri ödeme işlenene kadar düzeltilir; işlenince alan kalkar (`02 §7.4.5`). İptal, gecikme feshi ya da cayma beyanında verilen IBAN da kalemin satırındaki alanda görünür ve geri ödeme işlenene kadar aynı alandan düzeltilir (`03 §1.11.12`). Kart iadesinin yeniden denemesi IBAN girilmeden gerçekleşirse alan kapanır (`03 §8.3.3.5`). Kaydetme e-posta üretmez (`02 §9.2`; K-710); başarı kısa süreli bildirimle söylenir — sonuç alanda görünür (§2.3.1.4). Alan e-postanın ulaşmasından bağımsızdır (`03 §3.3.20`).
  - **5.16.13 Dijital dosyayı indirmek** (`03 §1.11.14`, §2.5.3.2): kalem satırındaki düğme kalemin bağlı olduğu varyantın güncel dosyasını indirir (`02 §3.12.7`). Hak dolunca düğmenin yerinde yerinde kalıcı mesaj durur: hakkın dolduğu ve yenileme için iletişim formunun "Sipariş hakkında" tipiyle başvurulacağı; forma çerçeveden gidilir (`02 §3.12.6`; `03 §3.5.2.7`; 3.1.16). Havalede indirme firmanın "ödendi" işaretiyle açılır (`02 §3.12.1`). Bir kayıtla (iptal, cayma, çıkarma) açık adedi kalmayan kalemde düğme de mesaj da yoktur; kalem kapanmadan açılmış sayfadan gelen gönderim düğmenin yerinde kalemin kapandığını söyler: "Bu kalem iptal, cayma ya da siparişten çıkarmayla kapandığı için dosyası artık indirilemez." (K-1624 (1), K-1629).
  - **5.16.14 Havale bilgisini kullanmak** — IBAN'ı kopyalamak; sonuç düğmenin yanında yerinde söylenir (5.14.7'nin kalıbı) · **"Takip et"** → kargo şirketinin sayfası.
  - **5.16.15 Eşzamanlı değişiklik.** Müşteri işlemin ekranındayken sipariş değişir ve işlem geçersizleşirse — sipariş kargoya verildi, kalem tamamlandı, kalem başka bir işlemle kapandı — onay uygulanmaz; ekran sebebini söyler ve sipariş sayfasının güncel hâlini gösterir (OB-10, §2.10.2; `02 §3.31.2`).
- **5.16.16 Validasyonlar.** IBAN girişte biçim ve sağlama basamağıyla denetlenir; hata alan mesajıdır (OB-14, §2.12.3.1; `02 §7.4.5`). Sayfanın başka formu yoktur. Alan envanteri §7.1'dedir — 7.1.7.
- **Durum × rol varyantları** (tam matris §6.2'de — 6.2.16)
  - **5.16.17 İki eksenin hâlleri** `03 §1.4.1`'in izinli çiftleridir ve sayfa her birinde iki rozeti ve o an açık işlemleri gösterir; sayfanın her çiftteki hâli 6.2.16.1–6.2.16.10'dadır. Kendiliğinden iptal edilmiş ödenmemiş sipariş üyenin sipariş geçmişinde görünmez, e-postadaki bağlantıyla açılır (`02 §3.17.8`; `03 §2.5.1.3`). Kart son sorgusu yanıtsız kalan sipariş Alındı + Bekliyor'da ödemenin beklendiğini söyler (`03 §2.5.1.4`). Kalem kayıtları ve kapanış kuralı rozetleri `03 §1.4.3`'e göre değiştirir; sayfa kendi başına durum türetmez.
  - **5.16.18 Aktör farkı yoktur:** üye ve misafir alıcı aynı sayfayı görür; fark girişin yoludur. Hesabı silinmiş müşterinin ve e-postası değişmiş hesabın siparişi aynı sayfayla, misafir yolundan ya da e-postadaki bağlantıyla açılır (`03 §2.6.6`, §9.4.3). Satış kapısının kapanması ve ürünün arşive alınması açık siparişi etkilemez (`03 §1.10.8`; `02 §3.23.1`). Yönetici şeridi çerçevenin parçasıdır (§2.9.1).
- **Boş / yükleniyor / hata durumları** (OB-07)
  - **5.16.19** Ekranın boş hâli yoktur: sipariş en az bir kalem taşır. Ödeme sonucu beklenen sipariş bir yükleniyor hâli değildir (§2.7.2). E-postanın ulaşmaması sayfayı etkilemez — sayfa her bilgiyi taşır (`03 §2.6.5`, §3.1.1, §10.1.2.1).
  - **5.16.20** Geçersiz erişim anahtarıyla — misafir siparişinin e-postası düzeltildikten sonraki eski bağlantı (`02 §3.22.5`; `03 §6.2.4.2`) — ya da kişisel verileri imha edilmiş siparişin bağlantısıyla açılan adres var olmayan adrestir ve E-06 döner (3.5.13); sayfa siparişin varlığını açığa çıkarmaz. IBAN kaydı tamamlanmazsa §2.7.3.1; sayfa açılamazsa §2.7.3.2.
- **5.16.21 Responsive notları.** Geniş sınıfta iki sütundur: solda başlık, müşteriden beklenen, kalemler ve işlemler; sağda tutarın dökümü, teslimat, adresler; belgeler altta tam genişlikte. Dar sınıfta 5.16.3'ün sırasıyla tek sütundur; kalem satırı görsel ile adı bir satıra, kayıtları altına alır. İki rozet hiçbir sınıfta tek rozete inmez; IBAN dar sınıfta satır kırmadan kopyalanabilir tek blokta durur.

*Kaynak: `02 §3.1.7`, §3.12.1, §3.12.6, §3.12.7, §3.17.8, §3.20.7, §3.20.8, §3.22.3–§3.22.5, §3.23.1–§3.23.3, §3.24.6, §3.24.7, §3.25.2, §3.31.2, §3.32.2, §3.33.3, §3.33.4, §3.33.5, §3.33.7, §5.4, §5.5, §7.1.1, §7.1.5, §7.2.7, §7.3.4, §7.4.5, §7.4.6, §7.4.9, §8.3.6, §8.3.7, §9.2 · `03 §1.4`, §1.5, §1.7.1, §1.10.8, §1.11.1–§1.11.14, §2.5.1.2–§2.5.1.4, §2.5.2.1, §2.5.3, §2.6, §2.7, §2.8, §2.9, §3.1.1, §3.2.1.16, §3.2.2.1, §3.2.2.3, §3.3, §3.5.2.7, §3.5.2.17, §4.1, §5.1.1, §5.1.5, §6.2.4.2, §6.2.4.3, §7.1.29–§7.1.34, §7.2.14, §7.2.30, §10.1.2.1 · `10 §2` KP-15, KP-17–KP-24, KP-74 · K-710, K-732, K-744, K-777, K-790, K-795, K-826 · devir: K-494, K-497, K-498, K-499, K-503, K-505, K-553, K-569, K-575, K-586 (e-posta geçmişinin yokluğu), K-593, K-595, K-657 (reddedilen kalemin görünümü), K-663 (donmuş IBAN), K-665, K-673, K-676, K-686, K-690, K-704 (kart dönüşünün bekleme hâli); K-777 (iki rozetin yazımı) · K-1027 (Aşama 5 — Veri modeli aşamasının workshop'unun 2. oturumu — belgenin onay anındaki değerleri) · K-1075 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün audit'i — geç gelen ödemenin IBAN alanı sipariş düzeyinde).*

### 5.17 E-17 — İptal ve gecikme feshi ekranı

- **5.17.1 Aktör · giriş · çıkış.** Müşteri. Giriş: sipariş sayfasının iptal ve gecikme feshi düğmeleri (3.3.22). Çıkış: son adımın onayı ve "Vazgeç" → E-16 (3.3.25).
- **5.17.2 İlk görülen:** işlemin adı ve işlemin kapsadığı kalemler; birincil düğme son adımın onay düğmesidir.
- **Bilgi hiyerarşisi** — ekran üç işlemden birini, aynı iskeletle taşır (K-744):
  - **5.17.3** (1) İşlemin adı — siparişin iptali · kalem iptali · gecikme nedeniyle fesih · (2) kapsam (5.17.4) · (3) geri ödeme ve — havale hattında — IBAN alanı (5.17.5) · (4) son adım (5.17.6).
  - **5.17.4 Kapsam.** **Siparişin iptali** — Alındı + Bekliyor'da siparişin bütün kalemleri, dijital kalem dahil, salt okunur listedir; ödeme onaylanmadığı için kalem seçimi ve IBAN yoktur (`03 §2.7.1`; `02 §7.2.2`). **Kalem iptali** — ödenmiş siparişte iptali açık kalemler seçilebilir listedir: fiziksel kalem sipariş Kargoya verildi'ye geçene kadar, hizmet kalemi "tamamlandı" işaretine kadar (`03 §1.11.2`, §1.11.3); dijital kalem ve kapanmış kalem listede yer almaz (`03 §1.11.4`). Müşteri bir ya da birden çok kalemi aynı işlemde seçer — iptal tek seferde ya da ardışık yapılır (`02 §7.2.9`); adedi birden büyük kalemde seçilen kalemin satırında adet alanı açılır (OB-12, 2.12.1.8): üst sınırı kalemin iptale açık adedidir, varsayılanı onun tamamıdır; bir kısmı daha önce kapanmış kalem kalan adediyle listede kalır (`02 §7.1.3`, §7.1.6; K-787, K-795). **Gecikme feshi** — seçim yoktur: fesih teslim edilmemiş fiziksel kalemlerin işleme açık adetlerinin tamamına uygulanır ve liste bunları işleme açık adetleriyle salt okunur gösterir — kalem ve adet seçilmez, adet alanı yoktur (`02 §7.1.6`; K-796); istisna işaretli kalem de feshin içindedir — fesih cayma değildir; teslim edilmiş dijital ve hizmet kalemleri ile tamamlanmamış hizmet kalemi feshin dışındadır ve listede yer almaz (`02 §7.2.3`; `03 §2.7.7`).
  - **5.17.5 Geri ödeme.** Ekran paranın hangi yoldan döneceğini söyler: kart hattında karta — sistem kendiliğinden başlatır; havale hattında müşterinin IBAN'ına — firma işler (`02 §7.2.8`). Süre gün olarak söylenir (§2.6.6): iptalde Z-17, fesihte `02 §7.2.3`'ün süresidir. Seçim siparişin kargoya verilmemiş bütün fiziksel kalemlerinin bütün açık adetlerini kapsıyorsa ekran ödenmiş kargo ücretinin de geri ödeneceğini söyler (`02 §7.2.9`; K-789); fesihte kargo ücreti her durumda geri ödenir (`02 §7.2.3`). Siparişin iptalinde geri ödeme satırı yoktur. **IBAN alanı** (OB-14, beyanla giriş; §2.12.3.2) yalnız ödenmiş havale siparişinde çıkar ve zorunludur; boş gelir — önceki bir işlemin IBAN'ı taşınmaz (`02 §7.4.5`); yanında aydınlatma metninin bağlantısı durur (`02 §3.33.5`). Kart hattında IBAN alanı yoktur.
  - **5.17.6 Son adım** (OB-04, müşterinin son adımı; §2.4.5) — sayfanın içinde, kapsamın ve IBAN alanının altında: neyin iptal edildiği ya da feshedildiği — seçilen kalemler adıyla ve adetle · sonuç cümlesi (K-785) — sayısı seçilen adetlerin toplamıdır (K-795) · "Bu işlem geri alınamaz" · işlemin adını taşıyan onay düğmesi — "Siparişi iptal et", "Seçilen ürünleri iptal et" ya da "Gecikme nedeniyle feshet" (K-744, K-785) · E-16'ya dönen "Vazgeç". Vazgeçirme metni, bekleme, ek soru ve ikinci kanal yoktur; iptal ve fesih firma onayı beklemez (K-732; `02 §7.2.1`).
  - **5.17.7 Yoktur:** sebep alanı — müşterinin iptali ve feshi sebep istemez; sebep yalnız firma iptalinde seçilir (`02 §7.2.4`) · kanuni faiz bilgisi — uyarı panelde firmaya gösterilir (`02 §7.2.3`; `03 §3.3.2`) · ödenmemiş siparişte kalem iptali — müşteri siparişi iptal edip yeniden verir (`03 §3.3.23`; K-505).
- **Aksiyonlar**
  - **5.17.8 Kalemleri ve adetlerini seçmek ve — havalede — IBAN'ı yazmak.** Seçim ya da adet değişince son adımın kalem listesi, sonuç cümlesi ve kargo ücreti satırı yerinde güncellenir. Onay istemez.
  - **5.17.9 Onaylamak** (`03 §2.7.1`–§2.7.3, §2.7.7; 3.3.25). Kalemler iptal kaydını ya da gecikme feshini alır ve müşteri E-16'ya döner; sonuç orada kalıcı durur — kalemlerin kaydı ve, kapanış kuralı işlediyse, siparişin güncel rozetleri (`03 §1.4.3`; §2.3.4). Kayıt kopyası e-postayla gider — iptalde B-7, fesihte B-9 (`02 §7.1.4`). Sonuç kısa süreli bildirimle verilmez (§2.3.4).
  - **5.17.10 "Vazgeç"** → E-16; hiçbir kayıt doğmaz ve girilen IBAN saklanmaz.
  - **5.17.11 İşlem o arada kapandıysa** — sipariş kargoya verildi, kalem tamamlandı ya da başka bir işlemle kapandı — onay uygulanmaz; ekran sebebini söyler ve E-16'nın güncel hâline götürür (5.16.15; §2.10.2).
- **5.17.12 Validasyonlar.** Kalem iptalinde en az bir kalem seçilmeden onaylanmaz; eksik seçim alan mesajıdır. Adet 2.12.1.8'in sınırlarındadır. Havale hattında IBAN zorunludur ve biçim ile sağlama basamağıyla denetlenir (OB-14). Gönderimde hatalar birlikte işaretlenir (§2.3.2). Alan envanteri §7.1'dedir — 7.1.8.
- **5.17.13 Durum × rol varyantları.** Ekranın üç işlemi siparişin durumuna göre açılır (`03 §1.11.1`–§1.11.3, §1.11.8); kart ve havale hattı yalnız 5.17.5'te ayrılır. Üye ile misafir alıcı arasında fark yoktur. Tam matris §6.2'dedir — 6.2.17.
- **5.17.14 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur: açık işlemi olmayan siparişte sipariş sayfası düğmeyi sunmaz (`03 §1.11`); o arada kapanmış işlemde 5.17.11 işler. Onay sürerken düğme ikinci kez basılamaz ve sürdüğünü metinle söyler (§2.7.2). Onay beklenmeyen bir sebeple sonuçsuz kalırsa ekran "işlem yapılmadı" demez; müşteriyi E-16'ya, sonucu görmeye götürür (§2.7.3.3).
- **5.17.15 Responsive notları.** Tek sütundur; dar sınıfta kalem satırı görsel ile adı bir satıra, adet alanını ve açık adedi altına alır; ad satır kırar. Son adımın dört parçası — kalemler, sonuç cümlesi, "geri alınamaz" cümlesi ve iki düğme — hiçbir sınıfta birbirinden ayrılmaz.

*Kaynak: `02 §3.33.5`, §7.1.3, §7.1.4, §7.1.6, §7.2.1–§7.2.4, §7.2.8, §7.2.9, §7.4.5 · `03 §1.4.3`, §1.7.1.2, §1.7.1.4, §1.11.1–§1.11.3, §1.11.8, §1.11.11, §2.5.2.6, §2.7, §3.3.2, §3.3.7, §3.3.23 · `10 §2` KP-21, KP-24, KP-74 · K-732, K-744, K-785, K-787, K-789, K-795, K-796 · devir: K-499, K-505.*

### 5.18 E-18 — Cayma beyanı ekranı

- **5.18.1 Aktör · giriş · çıkış.** Müşteri. Giriş: sipariş sayfasının cayma düğmesi (3.3.23). Çıkış: son adımın onayı ve "Vazgeç" → E-16 (3.3.25).
- **5.18.2 İlk görülen:** caymanın açık olduğu kalemler; birincil düğme son adımın onay düğmesidir.
- **Bilgi hiyerarşisi**
  - **5.18.3** (1) İşlemin adı — cayma beyanı · (2) kalem seçimi (5.18.4) · (3) fiziksel kalemde iade bilgisi (5.18.5) · (4) geri ödeme ve — havale hattında — IBAN alanı (5.18.6) · (5) son adım (5.18.7).
  - **5.18.4 Kalem seçimi** — caymanın açık olduğu kalemler seçilebilir listedir (`03 §1.11.5`, §1.11.6): fiziksel kalem sipariş Kargoya verildi'ye geçtikten sonra, penceresi içinde — teslim tarihi girilmemişse açıktır, mal yoldayken de (`03 §2.8.1.1`, §3.3.11) · hizmet kalemi ödeme onayından sonra, "tamamlandı" işaretine ya da Z-14'ün dolmasına kadar (`03 §2.8.2.1`; K-673, K-593). Mutlak istisna işaretli kalem, dijital kalem ve tamamlanmış hizmet listede yer almaz (`03 §1.11.7`, §3.3.3–§3.3.5). **Koşullu istisna işaretli kalemin satırı** kaynağın koşulunu yazar: *"koruyucu ambalajı açılmamışsa cayabilirsiniz"* (`02 §7.3.4`; `03 §5.3.1.1`; K-509). Müşteri bir ya da birden çok kalemi aynı beyanda seçer — cayma tek seferde ya da ardışık beyanlarla yapılır (`02 §7.4.6`); adedi birden büyük kalemde seçilen kalemin satırında adet alanı açılır (OB-12, 2.12.1.8): üst sınırı kalemin caymaya açık adedidir, varsayılanı onun tamamıdır; bir kısmından daha önce cayılmış kalem kalan adediyle listede kalır ve yeni beyan ayrı bir kayıttır (`02 §7.1.3`, §7.1.6; K-787, K-790, K-795).
  - **5.18.5 İade bilgisi** — seçimde fiziksel kalem varsa: firmanın **güncel iade adresi** — beyanla birlikte kayda yazılır ve sonradan değişmez (`02 §3.1.7`, §7.3.5; K-665) · malın beyandan itibaren gönderilmesi gereken süre, gün olarak ve son günün tarihiyle (§2.6.4, §2.6.6; Z-42) · malın, müşterinin seçtiği taşıyıcıyla, iade adresine karşı ödemeli gönderileceği — masrafı teslim alırken firma öder (`02 §7.4.2`, §7.4.4; K-494). Teslim işareti almamış — kargodaki — kalemde bölüm önce malı teslim almazsa kargonun onu firmaya döndürdüğünü söyler (`03 §2.10.3`); süre ve gönderme biçimi mal teslim alınırsa geçerli olarak yazılır — süre beyandan işler (`02 §7.3.5`; K-838). Yalnız hizmet kalemi seçildiyse bölüm yoktur: geri gönderilecek mal yoktur (`02 §7.3.5`; `03 §2.8.2.2`; K-578).
  - **5.18.6 Geri ödeme.** Ekran paranın hangi yoldan ve hangi andan itibaren döneceğini söyler: kart hattında karta, havale hattında müşterinin IBAN'ına (`02 §7.4.5`); süre (Z-16) teslimden önceki caymada ve hizmette beyandan, teslimden sonraki caymada malın firmaya ulaşmasından işler (`02 §7.4.1`). Kısmen ifa edilmiş hizmetten caymada cayılan adetlerin ödenmiş bedelinin tamamı geri ödenir (`02 §7.3.3`; K-578, K-792). Kargoyla gönderilen fiziksel kalemlerin bütün adetleri — önceki beyanlarla birlikte — seçildiyse ekran kargo ücretinin de geri ödeneceğini söyler (`02 §7.4.6`; `03 §3.3.13`; K-789). **IBAN alanı** 5.17.5'in kuralıyla — yalnız havale hattında, zorunlu, boş gelir, aydınlatma bağlantısıyla (OB-14; `02 §7.3.5`, §3.33.5).
  - **5.18.7 Son adım** (OB-04, müşterinin son adımı; §2.4.5): hangi kalemden cayıldığı — kalemler adıyla ve adetle · sonuç cümlesi (K-785) — sayısı seçilen adetlerin toplamıdır (K-795) · "Bu işlem geri alınamaz" — cayma beyanı geri alınmaz ve düzeltilmez (`02 §7.6.7`) · "Cayma beyanını gönder" (K-785) · E-16'ya dönen "Vazgeç". Vazgeçirme metni, bekleme ve ek soru yoktur (K-732, K-744).
  - **5.18.8 Yoktur:** cayma sebebi alanı — cayma sebepsizdir ve ayrı bir form doldurma zorunluluğu yoktur (`02 §7.3.5`, §7.1.1) · iade etiketi, taşıyıcı seçimi ve takip numarası alanı (`02 §7.4.4`) · fotoğraf ve dosya yükleme (`02 §8.4.1`).
- **Aksiyonlar**
  - **5.18.9 Kalemleri ve adetlerini seçmek ve — havalede — IBAN'ı yazmak.** Seçim ya da adet değişince iade bilgisi bölümü, son adımın kalem listesi ve sonuç cümlesi yerinde güncellenir.
  - **5.18.10 Onaylamak** (`03 §2.8.1.2`, §2.8.2.2; 3.3.25). Kalemler cayma beyanını tarih damgasıyla alır ve müşteri E-16'ya döner; sonuç kalemin satırında kalıcı durur — beyanın tarihi ve fiziksel kalemde beyana yazılan iade adresi (5.16.5). Teslim işaretsiz kalemi beyan kapatır ve kapanış kuralı işler (`03 §1.4.3`, §2.8.1.2; `02 §5.6.6`). Kayıt kopyası B-9'la gider — beyanın tarihi, kalemleri ve adetleri, iade adresi (`02 §9.2`; K-790).
  - **5.18.11 "Vazgeç"** → E-16; hiçbir kayıt doğmaz. **Pencere ya da hak o arada kapandıysa** — teslim tarihi geç girildi ve pencere dolmuş görünüyor, hizmet tamamlandı — onay uygulanmaz ve ekran sebebini söyler (5.17.11'in kalıbı; §2.10.2; `03 §3.3.12`).
- **5.18.12 Validasyonlar.** En az bir kalem seçilmeden onaylanmaz; adet 2.12.1.8'in sınırlarındadır; havalede IBAN 5.17.12'nin kuralıyla. Alan envanteri §7.1'dedir — 7.1.9.
- **5.18.13 Durum × rol varyantları.** Kalem tipine göre: fiziksel kalemde iade bilgisi, hizmette iade bilgisi yok; koşullu istisnada koşul satırı. Siparişin durumuna göre: Kargoya verildi, Teslim edilemedi ve Teslim edildi'de fiziksel kalem; ödeme onayından sonra hizmet kalemi (`03 §1.11.5`, §1.11.6). Üye ile misafir alıcı arasında fark yoktur. Tam matris §6.2'dedir — 6.2.18.
- **5.18.14 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur (5.17.14'ün kalıbı). Onay sürerken düğme ikinci kez basılamaz; sonucu belirsiz onay müşteriyi E-16'ya götürür (§2.7.3.3). Pencere kapandıktan sonra ya da mutlak istisna kaleminde cayma isteyen müşterinin yolu iletişim formudur ve değerlendirme firmanındır (`03 §3.3.32`, §5.2.3.1; 5.10.9).
- **5.18.15 Responsive notları.** Tek sütundur; iade adresi dar sınıfta satır kırar, kesilmez. Son adımın parçaları 5.17.15'in kuralıyla birlikte durur.

*Kaynak: `02 §3.1.7`, §3.33.5, §5.6.6, §7.1.1, §7.1.3, §7.3.1–§7.3.5, §7.4.1, §7.4.2, §7.4.4–§7.4.6, §7.6.7, §8.4.1, §9.2 · `03 §1.7.1.5`, §1.11.5–§1.11.7, §2.8.1.1, §2.8.1.2, §2.8.2, §3.3.4, §3.3.7, §3.3.11–§3.3.14, §3.3.21, §3.3.28, §4.1.18, §5.3.1.1 · `10 §2` KP-22, KP-24, KP-74 · K-593, K-673, K-732, K-744, K-785, K-787, K-789, K-790, K-792, K-795, K-838 · devir: K-494 (beyan ekranı), K-503, K-509 (koşul satırı), K-578 (hizmet kaleminin beyanı), K-665 (güncel iade adresi).*

### 5.19 E-19 — Ayıp talebi ekranı

- **5.19.1 Aktör · giriş · çıkış.** Müşteri. Giriş: sipariş sayfasının "sorun bildir"i ve Çözüldü talebin yeniden açma düğmesi (3.3.24). Çıkış: gönderim, yeniden açma ve "Vazgeç" → E-16 (3.3.25) · aydınlatma metninin bağlantısı → E-11 (3.3.44; K-1621).
- **5.19.2 İlk görülen:** talebin açılabileceği kalemler ve açıklama alanı; yeniden açmada talebin kendisi. Birincil düğme hâlin düğmesidir — yeni talepte gönderim, yeniden açmada yeniden açma.
- **Bilgi hiyerarşisi** — iki hâl:
  - **5.19.3 Yeni talep:** (1) kalem seçimi — talebin açık olduğu kalemlerden biri: fiziksel kalemde sipariş Kargoya verildi'ye geçtikten, dijitalde ödeme onayından, hizmette "tamamlandı" işaretinden sonra ve kalemde talep yokken (`03 §1.11.9`, §2.9.1; K-676); bir talep tek kalemi taşır (`02 §5.10`); adedi birden büyük kalemde ayıplı adet de seçilir (OB-12, 2.12.1.8) — varsayılanı birdir, üst sınırı kalemin talebe açık adedidir — iptal, çıkarma, gecikme feshi ve cayma beyanıyla kapanmış adetler düşülür; teslim işaretine bağlı değildir, fiziksel kalemde sipariş Kargoya verildi'ye geçtiği andan sayılır (`02 §7.5.2`; K-793, K-795, K-830). Adedi bir olan kalemde adet alanı görünmez; kalem seçilir ve talep o adedi taşır · (2) sorunun açıklaması — zorunlu (`02 §7.5.2`) · (3) fiziksel kalemde firmanın güncel iade adresi — talebe yazılır (`02 §3.1.7`; `03 §2.9.2`; K-665) · (4) aydınlatma metninin bağlantısı (`02 §3.33.5`) · (5) gönderme düğmesi.
  - **5.19.4 Yeniden açma:** (1) talebin kalemi ve ayıplı adedi — adedi birden büyük kalemde adet alanı mevcut adetle gelir ve artırılabilir, azaltılamaz; üst sınır kalemin talebe açık adedidir (K-830, K-1566) —, ilk açıklaması, açılış tarihi ve Çözüldü rozeti (§2.5.1.5) · (2) yeniden açmanın yeni bir talep açmadığı ve ayıbın geçmişinin tek kayıtta kaldığı (`02 §5.10`) · (3) ek bilginin firmanın e-postasına yazılacağı — firmanın iletişim e-postasıyla; açıklama alanı yoktur (K-783; `03 §2.9.3`'ün kalıbı) · (4) yeniden açma düğmesi.
  - **5.19.5 Yoktur:** fotoğraf ve dosya yükleme — firma kanıtı e-postayla ister (`02 §7.5.2`; §2.12.8.6) · seçimlik hakkın — onarım, değişim, bedel indirimi, sözleşmeden dönme — ekranda seçilmesi; çözüm firmanın müşteriyle sistemin dışında yürüttüğü süreçtir (`02 §7.5.3`; `03 §2.9.4`) · onay adımı — talep geri alınamaz dört işlemden biri değildir (§2.4.2.4).
- **Aksiyonlar**
  - **5.19.6 Talebi göndermek** (`03 §2.9.2`). Onay istemez. Talep Açık doğar ve kalem ve sipariş bağlamıyla panele düşer (`02 §7.5.2`); müşteri E-16'ya döner ve sonuç kalemin satırında kalıcı durur — talebin rozeti ve tarihi; "sorun bildir"in yerinde talebin durumu görünür (`03 §2.9.3`; 5.16.5). Kayıt kopyası B-9'la gider — talebin tarihi, kalemi ve ayıplı adedi, fiziksel kalemde iade adresi (`02 §9.2`; K-790).
  - **5.19.7 Talebi yeniden açmak** (`03 §2.9.6`, §1.11.10). Onay istemez; talep Çözüldü → Açık olur, müşteri E-16'ya döner ve B-9 yeniden açmanın tarihini taşır (K-681).
  - **5.19.8 "Vazgeç"** → E-16; yazılan açıklama saklanmaz.
- **5.19.9 Validasyonlar.** Kalem seçilmeli, adet 2.12.1.8'in sınırlarında olmalı ve açıklama boş olmamalıdır — alan mesajı (OB-12). Alan envanteri §7.1'dedir — 7.1.10.
- **5.19.10 Durum × rol varyantları.** Kalem tipine göre iade adresi satırı fiziksel kalemde vardır. Talep Açık'ken "sorun bildir" yoktur (K-676); Çözüldü'yken yeniden açma Z-18 içinde açıktır; Z-18 dolunca ikisi de sunulmaz ve yol iletişim formudur (`03 §4.1.21`, §5.1.4; 5.10.9). Teslim tarihi girilmemiş fiziksel kalemde süre işlemez (`02 §7.5.2`). Üye ile misafir alıcı arasında fark yoktur. Tam matris §6.2'dedir — 6.2.19.
- **5.19.11 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Gönderim sürerken düğme ikinci kez basılamaz (§2.7.2); gönderim beklenmeyen bir sebeple tamamlanmazsa mesaj düğmenin yanında çıkar ve yazılan açıklama korunur (§2.7.3.1).
- **5.19.12 Responsive notları.** Tek sütundur; açıklama alanı her sınıfta formun tam genişliğindedir.

*Kaynak: K-1566 · `02 §3.1.7`, §3.33.5, §5.10, §7.5.1–§7.5.3, §9.2 · `03 §1.7.1.10`, §1.11.9, §1.11.10, §2.9, §3.3.15, §4.1.21, §5.1.4 · `10 §2` KP-23, KP-74 · K-681, K-783, K-790, K-793, K-795, K-830 · devir: K-553, K-665, K-676.*

### 5.20 E-20 — Kayıt ekranı

- **5.20.1 Aktör · giriş · çıkış.** Ziyaretçi. Giriş: giriş ekranının kayıt bağlantısı (3.3.26), doğrulama bağlantısının iniş ekranı (3.3.34), Google'ın e-postayı doğrulanmamış verdiği dönüş (3.5.9). Çıkış: kaydın gönderilmesi — ekranda kalır (3.3.28) · "Google ile giriş" → Google'ın sayfası (3.3.27) · çerçevenin "Giriş yap"ı (3.1.4) · "e-posta zaten kayıtlı" mesajındaki "Giriş yap" → E-22 (3.3.43; K-1621).
- **5.20.2 İlk görülen:** ad, e-posta ve şifre alanları; birincil düğme kayıttır.
- **Bilgi hiyerarşisi**
  - **5.20.3** (1) Başlık · (2) "Google ile giriş" — Google uygulaması kurulumda tanımlıysa (`02 §3.13.6`; `03 §9.1.1`) · (3) form (OB-12): ad, e-posta, şifre — üçü zorunlu (`02 §3.13.21`, §3.13.15; K-605) · (4) aydınlatma metninin bağlantısı (`02 §3.33.5`) · (5) kayıt düğmesi.
  - **5.20.4 Gönderim sonrası hâli** — formun yerinde, sayfa değişmeden (3.3.28): doğrulama bağlantısının yazılan adrese gönderildiği, hesabın e-posta doğrulanınca açılacağı ve bağlantının geçerli olduğu son gün; altında bağlantıyı yeniden isteyen düğme (`03 §9.1.2`, §9.1.3; metinler K-779). Hâl giriş ve sipariş açmaz: doğrulanmamış kayıt bir bekleme aşamasıdır (`02 §3.13.4`).
  - **5.20.5 Yoktur:** pazarlama onayı kutusu (`02 §3.13.18`) · üyelik sözleşmesi ve onay kutusu (`02 §3.24.4`) · aydınlatmanın onay kutusu (§2.12.1.6) · şifrede büyük harf, rakam ve sembol dayatması (`02 §3.13.15`).
- **Aksiyonlar**
  - **5.20.6 Kaydolmak** (`03 §9.1.2`; 3.3.28). Onay istemez. Geçen kayıt doğrulanmamış bir kayıt açar ve ekran 5.20.4'ün hâline geçer; doğrulama bağlantısı kaydın adresine gider (`02 §9.4`).
  - **5.20.7 Bağlantıyı yeniden istemek** (`03 §9.1.3`; K-659): yeni bağlantı öncekileri geçersiz kılar ve kaydın ömrünü uzatmaz — hâl aynı son günü yineler (K-779). L-9 aşılınca düğmenin yanında nötr limit mesajı çıkar (`03 §3.4.14`; §2.3.5).
  - **5.20.8 "Google ile giriş"** — Google'ın sayfasına (3.3.27); dönüşte hesap doğrulanmış ve şifresiz doğar (`03 §9.1.6`) ya da Google e-postayı doğrulanmamış verdiyse kullanıcı bu ekrana, formun başındaki yönlendirme mesajıyla döner (`03 §9.1.7`; K-697; metni K-779).
- **5.20.9 Validasyonlar** (OB-12; alan envanteri §7.1 — 7.1.11). Ad boş olamaz · e-posta biçimi geçerli olmalıdır · şifre asgari uzunluğu (P-17) karşılamalı ve çok yaygın şifreler listesinde olmamalıdır — ret alan mesajıdır (`03 §3.4.6`) · e-posta bir müşteri hesabına — doğrulanmamış bekleyen kayıt dahil — aitse alan mesajı kaynağın metnini söyler: *"bu e-posta zaten kayıtlı"* ve çerçevenin "Giriş yap"ına götüren bağlantıyı taşır (`02 §3.13.11`; `03 §3.4.3`). Ekran hesabın varlığını burada bilerek ele verir; L-3 sorgulamayı daraltır (`02 §8.1.4`). L-3 aşılınca nötr limit mesajı (`03 §3.4.11`; §2.3.5).
- **Durum × rol varyantları** (tam matris §6.2'de — 6.2.20)
  - **5.20.10 Veri toplayan girişlerin kapısı kapalıyken** — aydınlatma metni tamamlanıp yayına alınmamışsa ya da çerez politikası yayına alınmamışsa (K-850) — form yerinde kapalı olduğunu söyler ve çalışmaz; Google ile yeni hesap da açılmaz (OB-08, §2.8.3; `03 §3.4.12`). Mevcut hesapların girişi etkilenmez.
  - **5.20.11** Google uygulaması kurulumda tanımlı değilse "Google ile giriş" görünmez ve üyelik e-posta ve şifreyle yürür (`03 §10.1.3.3`). Kayıt yalnız müşteri hesabı açar; yönetici hesabı davetle doğar (`02 §10.2.5`; K-588).
- **5.20.12 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Gönderim sürerken düğme ikinci kez basılamaz (§2.7.2); beklenmeyen hatada yazılanlar korunur (§2.7.3.1). E-posta altyapısının kesintisinde bağlantı ulaşmadan kayıt tamamlanmaz; kullanıcı altyapı dönünce bağlantıyı yeniden ister (`03 §10.1.2.5`).
- **5.20.13 Responsive notları.** Tek sütundur; "Google ile giriş" her sınıfta formun üstündedir.

*Kaynak: `02 §3.13.4`–§3.13.6, §3.13.11, §3.13.15, §3.13.18, §3.13.19, §3.13.21, §3.24.4, §3.33.5, §8.1.4, §9.4, §10.2.5 · `03 §1.10.5`, §3.1.1, §3.4.3, §3.4.6, §3.4.7, §3.4.11, §3.4.12, §3.4.14, §6.1.1.3, §6.1.1.9, §7.1.49, §9.1.1–§9.1.3, §9.1.6, §9.1.7, §9.4.7, §10.1.2.5, §10.1.3.3 · `10 §2` KP-25, KP-26, KP-74 · K-588, K-779, K-850 · devir: K-553, K-605 (ad alanı), K-659 (yeniden isteme mesajı), K-697 (yönlendirme mesajı).*

### 5.21 E-21 — Doğrulama bağlantısının iniş ekranı

- **5.21.1 Aktör · giriş · çıkış.** Kullanıcı. Giriş: kaydın doğrulama bağlantısı (3.5.4), hesabın yeni e-posta adresinin doğrulama bağlantısı (3.5.6) ve Google girişinin teyit bağlantısı (3.5.15). Çıkış: giriş → E-22 (3.3.29) · yeniden kayıt → E-20 (3.3.34) · hesap → E-25 (3.3.35).
- **5.21.2 İlk görülen:** geçerli bağlantıda doğrulanacak işlemi söyleyen tek cümle ve işlemin adını taşıyan tek birincil düğme — doğrulama düğmeyle olur, bağlantının açılmasıyla olmaz (K-904); doğrulamadan sonra ve öteki hâllerde bağlantının sonucunu söyleyen tek cümle ve sonraki adımın bağlantısı — ekranın birincil düğmesidir.
- **Bilgi hiyerarşisi** — ekran bağlantının hâline göre altı hâlden birini gösterir (K-780); her hâl yerinde kalıcı mesajdır (§2.3.1.2) ve tek bir sonraki adım taşır. Geçerli kayıt ya da yeni e-posta bağlantısında ekran önce **doğrulama adımını** gösterir — doğrulanacak işlemi söyleyen tek cümle ve işlemin adını taşıyan tek düğme; bağlantının kaç kez açıldığına bakılmaz, açılış doğrulamaz (K-904; 5.28.3'ün kalıbı) — ve 5.21.3 ile 5.21.7 düğmeden sonra görünür:
  - **5.21.3 Kayıt doğrulandı** — doğrulama adımının düğmesinden sonra (K-904): hesabın açıldığı; o e-postaya ait geçmiş misafir siparişleri varsa "Siparişlerim"e düştükleri (`03 §9.1.4`; `02 §3.13.2`). Sonraki adım: giriş (3.3.29) — doğrulama oturum açmaz.
  - **5.21.4 Kayıt bağlantısının süresi dolmuş** — kaynağın metni: *"bağlantı geçersiz, yeniden kayıt olun"*; kayıt silinmiştir ve e-posta yeniden kayda açıktır (`02 §3.13.5`; `03 §3.4.1`, §9.1.5). Sonraki adım: kayıt (3.3.34).
  - **5.21.5 Kayıt bağlantısının yerine yenisi gönderilmiş** — kayıt hâlâ bekliyor: bu bağlantının geçerliliğini yitirdiği ve en son gönderilen bağlantının kullanılacağı (K-659; K-780). Sonraki adım: giriş — doğrulanmamış hesapla girişte bağlantı yeniden istenir (5.22.8).
  - **5.21.6 Kayıt bağlantısı daha önce kullanılmış** — hesabın zaten doğrulandığı. Sonraki adım: giriş.
  - **5.21.7 Yeni e-posta adresi doğrulandı** — doğrulama adımının düğmesinden sonra (K-904): değişikliğin geçerli olduğu, hesabın bundan sonra yeni adresle çalıştığı ve önceki adrese bildirim gittiği; yeni adrese ait geçmiş misafir siparişleri varsa hesaba düştükleri (`03 §9.3.5`). Sonraki adım: oturum açıksa "Hesabım", değilse giriş (3.3.35).
  - **5.21.8 Yeni e-posta bağlantısı geçersiz** — süresi dolmuş, yerine yeni bir istek geçmiş, kullanılmış ya da adres o arada doğrulanmış başka bir hesabın adresi olmuş — bu sebepte ekran adresin başka bir hesaba ait olduğunu söyler (`02 §3.13.14`; K-1080): değişikliğin bu bağlantıyla geçerli olmadığı; hesap önceki adresiyle çalışır ve değişiklik hesap ekranından yeniden başlatılır (`03 §3.4.9`, §4.1.1; K-734). Sonraki adım: 5.21.7'nin bağlantısı.
- **5.21.9 Aksiyonlar:** **doğrulamak** — geçerli bağlantıdaki doğrulama adımının tek düğmesi (Google girişinin teyit bağlantısında düğme *"Google girişini onayla"*dır — 5.21.14); onay penceresi açılmaz, düğme işlemin adını taşır (K-904; 5.28.6'nın kalıbı). Öteki hâllerde yalnız sonraki adımın bağlantısı vardır; ekranın formu ve onay penceresi yoktur. Bağlantının hangi hâlde olduğunun tespiti Teknik Mimari'nin işidir (`05`; K-903).
- **5.21.10 Validasyonlar:** form yoktur.
- **5.21.11 Durum × rol varyantları.** Ekran oturumdan bağımsızdır; yalnız 5.21.7 ve 5.21.8'in sonraki adımı oturuma göre değişir. Yönetici hesabının yeni adres doğrulaması bu ekrana değil E-54'e iner (3.5.6); Google girişinin teyidi yalnız müşteri hesabındadır — panelde Google ile giriş yoktur (`08 §2.3`). Tam matris §6.2'dedir — 6.2.21.
- **5.21.12 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur; tanınmayan bağlantı 5.21.4'ün hâlini gösterir. Doğrulama sürerken düğme ikinci kez basılamaz (§2.7.2); doğrulamanın sonucu belirsiz kalırsa ekran "işlem yapılmadı" demez — bağlantı yeniden açılınca sonucu söyler (§2.7.3.3; 5.28.9'un kalıbı). Sayfa açılamazsa §2.7.3.2.
- **5.21.13 Responsive notları.** Tek sütundur; sınıflar arasında fark yoktur.
- **5.21.14 Google girişinin teyit bağlantısı — doğrulama adımı ve sonucu** (`03 §9.2.2`, §3.4.18, §7.1.55; `02 §3.13.7`; K-1281, K-1282). Geçerli bağlantıda ekran önce **onay adımını** gösterir — *"Bu hesaba Google ile girişi onaylıyor musunuz? Onaylarsanız hesabınıza bundan sonra Google ile de girilebilir; Google ile giriş yapmayı siz denemediyseniz onaylamayın"* tek cümlesi ve *"Google girişini onayla"* adını taşıyan tek düğme; açılış onaylamaz (K-904). Düğmeden sonra: Google girişinin hesaba bağlandığı ve Google ile giriş yapılabileceği; onay oturum açmaz. Sonraki adım: giriş (3.3.29).
- **5.21.15 Google girişinin teyit bağlantısı geçersiz** — süresi dolmuş ya da hesabın e-postası o arada değişmiş: bağlantının geçerli olmadığı ve Google ile yeniden girişte yeni bir bağlantı gönderileceği (geçerli bir bağlantı varsa yenisi gitmez); hesap Google'a bağlanmamıştır. Bağlantı daha önce kullanılmışsa ekran Google girişinin bu bağlantıyla zaten onaylandığını söyler — yeni bağlantı gitmez (5.21.6'nın kalıbı; `02 §3.13.7`). Sonraki adım: giriş (3.3.29).

*Kaynak: `02 §3.13.2`, §3.13.4, §3.13.5, §3.13.14 · `03 §1.10.5`, §3.4.1, §3.4.9, §3.4.18, §4.1.1, §7.1.49, §7.1.51, §7.1.55, §9.1.4, §9.1.5, §9.2.2, §9.3.5 · `10 §2` KP-25 · K-734, K-780, K-903, K-904, K-1281 · K-1080 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün audit'i — doğrulamada adres çakışması; `06 §1.3`) · devir: K-659, K-1282.*

### 5.22 E-22 — Müşteri girişi

- **5.22.1 Aktör · giriş · çıkış.** Ziyaretçi · Üye. Giriş: çerçevenin "Giriş yap"ı (3.1.4), ödeme adımının giriş bağlantısı ve hatırlatması (3.3.16), oturum gerektiren ekranın adresi (3.5.14), doğrulama ve sıfırlama ekranlarının giriş bağlantısı (3.3.29, 3.3.35), sipariş takibinin hatırlatması (3.3.41), kayıt ekranının "e-posta zaten kayıtlı" mesajı (3.3.43; K-1621). Çıkış: girişten sonra dönüş yeri §3.6'dadır — ödeme adımı (§3.6.2), istenen ekran (§3.6.1) ya da geldiği vitrin sayfası (§3.6.3) · kayıt → E-20, "şifremi unuttum" → E-23 (3.3.26) · "Google ile giriş" → Google'ın sayfası (3.3.27).
- **5.22.2 İlk görülen:** e-posta ve şifre alanları; birincil düğme giriştir.
- **Bilgi hiyerarşisi**
  - **5.22.3** (1) Başlık · (2) "Google ile giriş" — Google uygulaması kurulumda tanımlıysa — ve yanında aydınlatma metninin bağlantısı (`02 §3.13.6`, §3.33.5) · (3) form (OB-12): e-posta, şifre, "beni hatırla" — işaretsiz gelir; işaretliyse uzun, değilse kısa oturum açılır (`02 §3.13.12`; Z-4, Z-5) · (4) giriş düğmesi · (5) "şifremi unuttum" ve kayıt bağlantıları.
  - **5.22.4** Ekran yalnız müşteri hesaplarını arar; yönetici panelin kendi girişinden (E-29) girer ve iki kapı birbirinin hesabını aramaz (`02 §10.2.5`; `03 §9.2.1`; K-588).
- **Aksiyonlar**
  - **5.22.5 E-posta ve şifreyle girmek** (`03 §9.2.1`): oturum açılır, tarayıcı o hesap için tanınan tarayıcı olur ve misafir sepeti hesabın sepetiyle birleşir — birleşme bir şey eklediyse dönülen sayfada bir kez söylenir (`03 §2.3.6`; §2.3.1.3). Dönüş §3.6'dadır.
  - **5.22.6 Google ile girmek** (`03 §9.1.6`, §9.2.2; 3.3.27): Google'ın doğrulanmış verdiği e-posta bir müşteri hesabıyla eşleşiyorsa o hesaba girilir ve hesap bundan sonra iki giriş yolunu taşır; eşleşen hesap yoksa hesap doğrulanmış ve şifresiz doğar; doğrulanmamış bekleyen kayda eşleşiyorsa kayıt devralınmaz, silinir ve hesap Google ile doğar (`03 §3.4.16`; K-696). Google e-postayı doğrulanmamış verirse kullanıcı kayda yönlendirilir (3.5.9; `03 §9.1.7`; K-697). Google adres için yetkili değilse (`@gmail.com` değil ve `hd` yok) ve eşleşen hesap Google'a bağlı değilse giriş açılmaz ve ekran teyit mesajını gösterir (5.22.15; `03 §3.4.18`; K-1281). Google ile giriş L-1'e girmez (`03 §6.1.3.5`).
  - **5.22.7 Hatalı giriş.** E-posta ya da şifre yanlışsa formun başında hangi alanın yanlış olduğunu ve hesabın var olup olmadığını söylemeyen tek mesaj çıkar (K-779; `02 §8.1.4`). L-1 aşılınca giriş düğmesinin yanında nötr limit mesajı çıkar; mesaj ekseni söylemez ve hesap kilitlenmez (`03 §3.4.11`, §6.1.1.1; §2.3.5). Daha önce başarıyla girilmiş tarayıcı e-posta ekseninde engellenmez (`03 §6.1.3.2`); engellenen gerçek kullanıcının yolu şifre sıfırlamadır (`03 §6.1.3.3`).
  - **5.22.8 Doğrulanmamış hesapla girmek** (`03 §3.4.2`; K-659): e-posta ve şifre doğruysa ekran doğrulamanın beklendiğini söyler ve bağlantıyı yeniden isteyen düğmeyi gösterir — 5.20.7'nin kuralı ve L-9'la; e-posta ya da şifre yanlışsa 5.22.7'nin mesajı çıkar ve hesabın varlığı açığa çıkmaz (`02 §8.1.4`; metinler K-779). Doğrulama bağlantısının süresi dolmuşsa kayıt silinmiştir; giriş 5.22.7'nin mesajını verir ve yol yeniden kayıttır (`03 §3.4.2`).
- **5.22.9 Validasyonlar.** E-posta ve şifre zorunludur; e-posta biçimi denetlenir — alan mesajı (OB-12). Alan envanteri §7.1'dedir — 7.1.12.
- **Durum × rol varyantları** (tam matris §6.2'de — 6.2.22)
  - **5.22.10 Veri toplayan girişlerin kapısı kapalıyken** "Google ile giriş" görünür kalır: mevcut hesap Google ile girer; yeni hesap açacak giriş yapılmaz ve dönüşte bu ekran formun başında yeni hesabın şu an açılamadığını söyler (OB-08, §2.8.3; `03 §3.4.12`, §9.1.6). Bekleyen kayıt Z-1'in sonuna kadar durur (`03 §3.4.16`).
  - **5.22.11** Google uygulaması tanımlı değilse "Google ile giriş" görünmez (`03 §10.1.3.3`); Google'a ulaşılamazsa, kullanıcı Google'da vazgeçerse ya da akışın değerleri tutmazsa (`SocialLoginFailed`; `08 §2.3`) Google ile giriş tamamlanmaz ve şifresi olan hesap şifreyle girer, şifresi olmayan hesap "şifremi unuttum" ile şifre belirler (`03 §10.1.3.1`, §10.1.3.2); dönüşte bu ekran formun başında yerinde kalıcı mesajla (§2.3.1.2) Google ile girişin tamamlanmadığını, yeniden denenebileceğini ve şifreyle girilebileceğini söyler; mesaj sebebi ayırmaz (K-1559).
  - **5.22.12** Ödeme adımından gelen müşteri girişten sonra ödeme adımına döner ve yazdıkları durur; girişten vazgeçerse de yazdıklarıyla döner (§3.6.2; K-758). Oturumu kendiliğinden kapanmış kullanıcı ekranı oturumun kapandığını söyleyen mesajla görür (§3.6.5).
- **5.22.13 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Giriş sürerken düğme ikinci kez basılamaz (§2.7.2); beklenmeyen hata §2.7.3.1'dir.
- **5.22.14 Responsive notları.** Tek sütundur; "Google ile giriş" her sınıfta formun üstündedir.
- **5.22.15 Google ile girişte teyit istenen hâl** (`03 §3.4.18`; `02 §3.13.7`; K-1281, K-1282): eşleşen hesap vardır, Google bu adresin sahibini doğrulayamamaktadır (`@gmail.com` değil, `hd` yok) ve hesap Google'a bağlı değildir — giriş açılmaz; dönüşte bu ekran formun başında kalıcı mesajla (§2.3.1.2) hesabın e-postasına bir onay bağlantısı gönderildiğini, bağlantıdaki onaydan sonra Google ile yeniden girmek gerektiğini ve şifreyle girilebileceğini söyler. Geçerli bir bağlantı varken aynı mesaj çıkar, yeni e-posta gitmez. Mesaj yalnız Google'ın doğruladığı bir adres için çıkar ve hesabın var olduğunu Google girişinin eşleşen hesaba doğrudan girmesinden fazla ele vermez (`02 §8.1.4`).

*Kaynak: `02 §3.13.4`, §3.13.6, §3.13.7, §3.13.12, §3.13.17, §3.13.19, §3.33.5, §8.1.4, §8.2.6, §10.2.5 · `03 §1.10.5`, §1.10.6, §2.3.6, §2.4.1, §3.4.2, §3.4.7, §3.4.11, §3.4.12, §3.4.16, §4.1.4, §4.1.5, §6.1.1.1, §6.1.3.2, §6.1.3.3, §6.1.3.5, §9.1.3, §9.1.6, §9.1.7, §9.2.1–§9.2.3, §9.2.5, §10.1.3 · `10 §2` KP-26, KP-27, KP-74 · K-696, K-758, K-768, K-779 · devir: K-553, K-588 (iki giriş ekranı), K-659, K-697, K-1281, K-1282.*

### 5.23 E-23 — Şifre sıfırlama ekranları

- **5.23.1 Aktör · giriş · çıkış.** Kullanıcı. Kimlik iki adımı kapsar (konvansiyon 2): sıfırlama isteği ve yeni şifrenin kurulması. Giriş: giriş ekranının "şifremi unuttum"u (3.3.26) · hesap ekranının şifre belirleme bağlantısı (3.3.36) · e-postadaki sıfırlama bağlantısı — geri alma ekranından sonraki dahil (3.5.5, 3.3.33). Çıkış: yeni şifre kurulduktan sonra giriş → E-22 (3.3.29).
- **5.23.2 İlk görülen:** isteme adımında e-posta alanı, kurma adımında yeni şifre alanı; birincil düğme adımın düğmesidir.
- **Bilgi hiyerarşisi**
  - **5.23.3 İsteme adımı:** (1) başlık · (2) e-posta alanı (OB-12) — hesap ekranından gelindiyse hesabın e-postasıyla ön dolu (3.3.36) · (3) gönderme düğmesi. Gönderimden sonra formun yerinde kaynağın nötr metni durur: *"bu adres kayıtlıysa sıfırlama bağlantısını gönderdik"* (`02 §3.13.11`; `03 §9.2.4`, §3.4.4).
  - **5.23.4 Kurma adımı:** (1) başlık — hesabın şifresi yoksa adım şifre belirleme işlevini adlandırır (`02 §3.13.8`; `03 §3.4.8`) · (2) yeni şifre alanı · (3) kurma düğmesi. Kurulduktan sonra adımın yerinde şifrenin kurulduğu, hesabın bütün oturumlarının kapandığı ve giriş bağlantısı durur (`03 §9.2.5`; 3.3.29).
- **Aksiyonlar**
  - **5.23.5 Bağlantıyı istemek** (`03 §9.2.4`). Onay istemez. Ekran adresin kayıtlı olup olmadığını söylemez (`02 §8.1.4`). L-2 aşılınca nötr limit mesajı çıkar (`03 §6.1.1.2`, §6.1.3.4; §2.3.5).
  - **5.23.6 Yeni şifreyi kurmak** (`03 §9.2.5`). Bağlantı tek kullanımlıktır; şifre kurulunca hesabın bütün oturumları kapanır, bu tarayıcı tanınan tarayıcı olur ve öteki işaretler düşer — e-posta ekseninde engellenen kullanıcının çıkış yolu budur (`03 §6.1.3.3`). Google ile açılmış hesap bundan sonra iki giriş yolunu taşır. Kullanıcı yeni şifreyle girer; kurma oturum açmaz.
- **5.23.7 Validasyonlar.** İsteme adımında e-posta biçimi; kurma adımında şifre politikası — asgari uzunluk (P-17) ve çok yaygın şifreler listesi; ret alan mesajıdır (`02 §3.13.15`; `03 §3.4.6`). Alan envanteri §7.1'dedir — 7.1.13.
- **5.23.8 Durum × rol varyantları.** Bağlantı kullanılmış ya da süresi (Z-2) dolmuşsa kurma adımı açılmaz: ekran bağlantının geçersiz olduğunu söyler ve isteme adımına götürür — yeni talep L-2 içindedir (`03 §3.4.5`). Yönetici hesabının sıfırlaması bu ekranda değil panel girişinde (E-29) yürür (3.5.5; `02 §10.2.5`). Geri alma bağlantısından sonraki sıfırlamada şifre eski adrese giden bağlantıyla kurulur (`03 §9.3.6`, §6.2.5.2). Tam matris §6.2'dedir — 6.2.23.
- **5.23.9 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Gönderim sürerken düğme ikinci kez basılamaz (§2.7.2). E-posta altyapısının kesintisinde bağlantı ulaşmaz ve kullanıcı altyapı dönünce yeniden ister — bu kalan risktir (`03 §10.1.2.5`).
- **5.23.10 Responsive notları.** Tek sütundur; sınıflar arasında fark yoktur.

*Kaynak: `02 §3.13.8`–§3.13.11, §3.13.15, §8.1.4, §8.2.6, §10.2.5 · `03 §3.1.1`, §3.4.4–§3.4.6, §3.4.8, §3.4.11, §4.1.2, §6.1.1.2, §6.1.3.3, §6.1.3.4, §6.2.5.2, §7.1.50, §9.2.4, §9.2.5, §9.3.6, §10.1.2.5, §10.1.3.2 · `10 §2` KP-27.*

### 5.24 E-24 — Yeniden doğrulama ekranı

- **5.24.1 Aktör · giriş · çıkış.** Üye. Giriş: hesap ekranının şifre değiştirme, e-posta değiştirme ve hesap silme işlemleri (3.3.30). Çıkış: doğrulamadan sonra hesap ekranına, başlatılan işlemin formuna ya da son adımına (3.3.30) · Google ile doğrulama → Google'ın sayfası (3.3.37) · "Vazgeç" → E-25.
- **5.24.2 İlk görülen:** hangi işlem için doğrulandığı ve şifre alanı — şifresi olmayan hesapta Google ile doğrulama düğmesi; birincil düğme doğrulamadır.
- **Bilgi hiyerarşisi**
  - **5.24.3** (1) Başlatılan işlemin adı — şifre değiştirme · e-posta değiştirme · hesap silme · (2) şifre alanı — hesabın şifresi varsa · (3) Google ile doğrulama düğmesi — hesap Google girişi taşıyorsa; şifreli ve Google girişli hesapta iki yol da görünür (`02 §3.13.13`) · (4) doğrulama düğmesi ve "Vazgeç".
  - **5.24.4** Yeniden doğrulama yalnız başlatılan işlem içindir: üç işlemden başkası onu istemez ve doğrulama bir işlemden ötekine taşınmaz (`02 §3.13.13`; `03 §9.2.6`).
- **Aksiyonlar**
  - **5.24.5 Doğrulamak** (`03 §9.2.6`): şifreyle ya da Google ile; başarıda üye hesap ekranına, işlemin formuna döner (3.3.30). Onay istemez.
- **5.24.6 Validasyonlar.** Şifre zorunludur. Yanlış şifre alan mesajıdır ve deneme L-1'e sayılır; eşik aşılınca o eksende şifreyle yeniden doğrulama ve giriş geçici olarak engellenir, nötr limit mesajı çıkar ve işlem yapılmaz (`03 §3.4.17`, §6.1.1.1; §2.3.5). Google ile doğrulama L-1'e girmez.
- **5.24.7 Durum × rol varyantları.** Şifresi olmayan hesapta Google'a ulaşılamıyorsa üç işlem yapılamaz: ekran sebebini söyler ve şifre belirlemenin yolunu — hesap ekranındaki şifre belirleme bağlantısını — gösterir (`03 §10.1.3.2`; 3.3.36). **Google ile doğrulama tutmazsa** — Google'ın verdiği girişin anı yeniden doğrulamanın başlatıldığı andan önce ya da hiç verilmemiş (Google'daki açık oturumla şifre sormadan dönüş buna girer), ya da Google'ın verdiği e-posta hesabınkiyle eşleşmiyor — işlem yapılmaz: ekran sebebini söyler, Google'da yeniden giriş yapıp tekrar denemenin ve şifre belirlemenin yolunu gösterir (Teknik Mimari `05 §6.1.5`; K-968). Panelde Google ile yeniden doğrulama yoktur; yöneticinin karşılığı E-54'tür (`02 §10.2.5`). Tam matris §6.2'dedir — 6.2.24.
- **5.24.8 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Doğrulama sürerken düğme ikinci kez basılamaz (§2.7.2). Oturum ekrandayken kapanırsa ekran bunu söyler ve girişe götürür; dönüş §3.6.5'tir.
- **5.24.9 Responsive notları.** Tek sütundur; sınıflar arasında fark yoktur.

*Kaynak: `02 §3.13.13`, §8.1.5, §10.2.5 · `03 §3.4.17`, §6.1.1.1, §6.2.5.1, §9.2.6, §9.3.3, §9.3.4, §9.4.1, §10.1.3.2 · K-968 (Aşama 4 — Teknik Mimari'nin kalite döngüsü, `05 §6.1.5`).*

### 5.25 E-25 — Hesap — profil ve güvenlik

- **5.25.1 Aktör · giriş · çıkış.** Üye. Giriş: çerçevenin "Hesabım"ı (3.1.6), hesap ekranlarının iç gezinmesi (3.3.32), oturumsuz gelişte girişten sonra (§3.6.1), doğrulama ve yeniden doğrulama ekranlarından dönüş (3.3.30, 3.3.35, 3.3.37). Çıkış: üç işlem → E-24 → E-25 (3.3.30) · şifre belirleme → E-23 (3.3.36) · iç gezinme → E-26, E-27 (3.3.32) · hesap silmenin sonucu → bu ekranın sonuç hâli (3.3.31); sonuç hâlinden "Sipariş takibi" → E-15, "Ana sayfa" → E-01 (3.3.40; K-1621).
- **5.25.2 İlk görülen:** hesabın adı ve e-postası; birincil düğme yoktur — her bölüm kendi düğmesini taşır.
- **Bilgi hiyerarşisi** — üstte hesap ekranlarının iç gezinmesi: Hesabım · Adres defteri · Siparişlerim (K-768); altında beş bölüm:
  - **5.25.3 (1) Ad** — hesabın adı ve düzenleme; yeniden doğrulama istemez (`02 §3.13.21`; `03 §9.3.1`; K-605).
  - **5.25.4 (2) E-posta** — hesabın e-postası ve e-posta değiştirme düğmesi. **Bekleyen değişiklik** varsa altında yeni adresiyle görünür: doğrulamanın beklendiği, bağlantının geçerli olduğu son gün (§2.6.6) ve bağlantıyı yeniden isteyen düğme; yeni bir adres yazmak e-posta değiştirme düğmesiyle yapılır ve bekleyenin yerine geçer — ayrı bir "vazgeç" işlemi yoktur (K-734; `02 §3.13.14`; `03 §9.3.4`). **Geri alma bağlantısı açıkken** (Z-45) e-posta değiştirme düğmesi kapalıdır ve yerinde sebebi ile bağlantının bitiş tarihi durur (`02 §3.13.14`; metni K-779).
  - **5.25.5 (3) Şifre** — şifresi olan hesapta şifre değiştirme düğmesi · şifresi olmayan, Google ile açılmış hesapta şifre değiştirme yerine şifre belirlemenin yolu: sıfırlama ekranına, e-posta ön dolu götürür (`02 §3.13.10`; `03 §9.3.3`; 3.3.36).
  - **5.25.6 (4) Giriş yolları** — hesabın taşıdığı iki yol, salt okunur: e-posta ve şifre — şifre var ya da yok · Google — bağlı ya da bağlı değil. **Bağlı Google girişini kaldırma işlemi yoktur;** bağ yalnız e-posta değişikliğinin doğrulanmasında ve geri alınmasında sistemce kalkar (K-733, K-1117; `02 §3.13.7`; `03 §9.2.2`). Google'ı bu ekrandan bağlama işlemi de yoktur: bağ, hesabın e-postasıyla Google ile girişte kendiliğinden kurulur (`02 §3.13.7`).
  - **5.25.7 (5) Hesabı sil** — en altta: silmenin sonucu — hesabın adı, giriş bilgileri, oturumları, adres defteri ve sepeti hemen silinir; siparişler sürer ve sipariş e-postasındaki bağlantıyla (hesap silinmeden önce giden e-postanın hesap adresi açılmaz — `02 §3.22.5`) ya da sipariş numarası ve e-postayla izlenir (`02 §3.15.1`, §3.15.2) — ve silmeyi başlatan düğme. Yürüyen sipariş silmeyi engellemez (`03 §3.4.10`). **Geri alma bağlantısı açıkken** düğme kapalıdır ve yerinde sebebi ile bağlantının bitiş tarihi durur (`02 §3.15.6`; `03 §3.4.15`; K-698; metni K-779).
  - **5.25.8 Yoktur:** bildirim tercihi ve pazarlama onayı — işlem bildirimleri kapatılamaz, pazarlama iletisi gönderilmez (`03 §9.5.1`, §9.5.2) · dil seçimi (`03 §9.5.3`) · uygulama içi veri indirme — yol iletişim formunun "KVKK talebi" tipidir (`03 §9.5.5`, §9.4.4; 5.10.9) · iki adımlı doğrulama (`02 §3.13.16`).
- **Aksiyonlar**
  - **5.25.9 Adı değiştirmek** (`03 §9.3.1`) — onay istemez; başarı kısa süreli bildirimle söylenir (§2.3.1.4). Geçmiş siparişin alıcı adına dokunmaz (`02 §3.13.21`).
  - **5.25.10 Şifreyi değiştirmek** (`03 §9.3.3`): E-24'ten sonra bölümün içinde yeni şifre alanı açılır; kaydedilince bölümde şifrenin değiştiği ve öteki oturumların kapandığı yerinde kalıcı mesajla söylenir — değişikliği yapan oturum açık kalır (`02 §3.13.10`; K-695).
  - **5.25.11 E-postayı değiştirmek** (`03 §9.3.4`): E-24'ten sonra bölümün içinde yeni adres alanı açılır; gönderilince yeni adrese doğrulama bağlantısı gider ve değişiklik bekleyen değişiklik olarak görünür (5.25.4). Hesap yeni adres doğrulanana kadar eski adresle çalışır. Yeni adres doğrulanmış başka bir müşteri hesabınınsa değişiklik kabul edilmez — adresi tutan doğrulanmamış bekleyen kayıt hesap sayılmaz ve isteği durdurmaz (`02 §3.13.11`; K-1134) — ve alan mesajı bunu söyler (K-786). Değişiklik geçerli olunca — E-21'de — öteki oturumlar kapanmaz (`02 §3.13.14`).
  - **5.25.12 Bağlantıyı yeniden istemek** — bekleyen değişikliğin bağlantısı; 5.20.7'nin kuralıyla, L-9'la (`03 §6.1.1.9`; K-659).
  - **5.25.13 Hesabı silmek** (`03 §9.4.1`): E-24'ten sonra bölümün içinde son adım açılır (OB-04, müşterinin son adımı; §2.4.5): sonuç cümlesi (K-785) · "Bu işlem geri alınamaz" · "Hesabımı sil" (K-785) · "Vazgeç". Onayla hesap silinir (`03 §9.4.2`) ve ekran **sonuç hâline** geçer (K-781): hesabın silindiği; silinenlerin — ad, giriş bilgileri, oturumlar, adres defteri, sepet —; siparişlerin sürdüğü ve sipariş takibinden — sipariş numarası ve e-postayla — izleneceği; hesabın adresine silindiğine dair bir e-posta gittiği (`02 §3.15.1`; `03 §9.4.3`; K-693). Oturum kapanmıştır: çerçeve hesap alanında "Giriş yap"ı ve "Sipariş takibi"ni gösterir (3.1.5); sonuç hâli bir kez görünür, sayfa yenilenirse ana sayfaya iner (§3.6.4). Sonuç hâli iki bağlantı taşır: "Sipariş takibi" (E-15) ve "Ana sayfa" (E-01) (§3.3.40). Hesabın silindiği kısa süreli bildirimle söylenmez (§2.3.4).
- **5.25.14 Validasyonlar.** Ad boş olamaz · yeni e-posta biçimi geçerli olmalı ve müşteri hesapları içinde tekil olmalıdır (`03 §9.3.4`; K-786) · yeni şifre politikası 5.23.7'dir. L-9 aşılınca nötr limit mesajı (§2.3.5). Alan envanteri §7.1'dedir — 7.1.15.
- **Durum × rol varyantları** (tam matris §6.2'de — 6.2.25)
  - **5.25.15** Hesabın giriş yollarına göre: şifreli · şifresiz Google · ikisi birden — 5.25.5 ve 5.25.6 buna göre değişir. Geri alma bağlantısı açıkken yeni bir değişiklik başlatılamadığı için bekleyen değişiklik satırı ile geri alma engeli birlikte durmaz (`02 §3.13.14`).
  - **5.25.16** Şifresi olmayan hesapta Google'a ulaşılamıyorsa üç işlem yapılamaz (5.24.7).
- **5.25.17 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Her bölümün kaydı kendi yerinde bekler ve düğmesi ikinci kez basılamaz (§2.7.2); beklenmeyen hatada mesaj bölümün içinde çıkar (§2.7.3.1). Silmenin onayı sonuçsuz kalırsa ekran "işlem yapılmadı" demez (§2.7.3.3): yeniden açılan ekran — hesap duruyorsa — hesabı, silindiyse girişi gösterir. Oturum ekrandayken kapanırsa §3.6.5.
- **5.25.18 Responsive notları.** Geniş sınıfta iç gezinme solda dikey listedir, bölümler sağda; dar sınıfta iç gezinme ekranın başında yatay sekmelerdir ve bölümler alt alta durur. Hesabı sil bölümü her sınıfta en alttadır.
- **5.25.19 Ekranın cümleleri (K-1632).** Kaynağı sözünü vermeyen cümleler bu madde sabitler; kodda `AccountTexts`'te durur ve bu listeyle birebirdir. **Form düğmeleri:** ad bölümünde "Adı kaydet" · yeni adres alanının yanında "Doğrulama bağlantısı gönder" · yeni şifre alanının yanında "Şifreyi kaydet". **Şifre belirleme yolu** (5.25.5): şifresi olmayan hesapta şifre değiştirme düğmesinin yerinde "Şifre belirle". **Kalıcı mesajlar:** şifre değişince "Şifreniz değişti; bu oturum dışındaki bütün oturumlarınız kapatıldı." (5.25.10) · şifresi olmayan hesapta şifre değiştirme istenirse "Hesabınızın şifresi yok. Şifre belirleyebilirsiniz." (`07` UC-65 422) · bekleyen e-posta değişikliği yokken bağlantıyı yeniden isteyen "Bekleyen bir e-posta değişikliği yok." (5.25.12). **Bekleyen değişiklik satırı** (5.25.4): "{yeni adres} adresinin doğrulanması bekleniyor; bağlantı {son gün} tarihine kadar geçerli." — son gün 8.2.1'in tarih yazımıyla. **Geri alma bağlantısı açıkken** kapalı düğmenin yerindeki kutunun başlığı "Şu anda yapılamaz" (5.25.4, 5.25.7; sebep ve bitiş tarihi K-779'dadır). **Hesabı sil:** bölüm ve işlem adı "Hesabı sil", onay düğmesi "Hesabımı sil" (K-785); sonuç cümlesi 5.25.7'dekidir (K-785: "Hesabınız ve hesabınızdaki adınız, giriş bilgileriniz, adres defteriniz ve sepetiniz hemen silinecek; siparişleriniz sürer."). **Silmenin sonuç hâli** (5.25.13): başlık ve cümle "Hesabınız silindi" · "Adınız, giriş bilgileriniz, oturumlarınız, adres defteriniz ve sepetiniz silindi." · "Siparişleriniz sürüyor; sipariş numarası ve e-posta adresinizle sipariş takibinden izleyebilirsiniz." · "Hesabınızın e-posta adresine silindiğine dair bir e-posta gönderdik." · iki bağlantı "Sipariş takibi" ve "Ana sayfa". Bu cümleler değişirse `AccountTexts` ve `AccountProfilePageTests` aynı PR'da değişir (D-1452; K-1632).

*Kaynak: `02 §3.13.7`, §3.13.8, §3.13.10, §3.13.13, §3.13.14, §3.13.16, §3.13.21, §3.15.1, §3.15.2, §3.15.6, §5.12, §8.1.5, §9.4 · `03 §1.10.5`, §3.4.6, §3.4.9, §3.4.10, §3.4.15, §4.1.35, §4.1.44, §6.1.1.9, §6.2.5.1, §9.2.2, §9.2.6, §9.3.1, §9.3.3–§9.3.5, §9.4.1–§9.4.3, §9.5, §10.1.2.5 · `10 §2` KP-27, KP-29 · K-659, K-693, K-695, K-732, K-733, K-734, K-744, K-768, K-779, K-781, K-785, K-786 · devir: K-605 (adı değiştirme), K-698 (silme engelinin mesajı); `04 §3.3.31`'in geçici hedefi (silmenin sonuç hâli) · K-1117 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün deep review'ı — doğrulanan e-posta değişikliğinde Google bağı kalkar; `06 §1.3`) · K-1134 (Aşama 5 — Veri modeli aşamasının çakışma taraması — isteği durdurmayan doğrulanmamış bekleyen kayıt; `06 §1.3`).*

### 5.26 E-26 — Adres defteri

- **5.26.1 Aktör · giriş · çıkış.** Üye. Giriş: hesap ekranlarının iç gezinmesi (3.3.32; K-768), oturumsuz gelişte girişten sonra (3.5.14, §3.6.1). Çıkış: iç gezinme → E-25, E-27.
- **5.26.2 İlk görülen:** kayıtlı adresler; birincil düğme adres ekleme düğmesidir.
- **Bilgi hiyerarşisi**
  - **5.26.3** (1) İç gezinme · (2) adres ekleme düğmesi · (3) adres kayıtları — her kayıtta adres adı (ör. Ev, İş), alıcının adı ve soyadı, il, ilçe, açık adres ve doluysa telefon; kayıt başına düzenle ve sil (`02 §3.14.1`, §3.14.6; `03 §9.3.2`).
  - **5.26.4 Adres formu** — OB-13'ün defter varyantı (§2.12.2.2): adres adı ve teslimat adresinin alanları; il kapalı listeden, telefon isteğe bağlı (`02 §3.14.6`; K-561). Form ekranın içinde açılır.
  - **5.26.5** Defterdeki değişiklik ve silme geçmiş siparişe dokunmaz — sipariş adreslerini dondurmuştur (`02 §3.14.5`); ekran bunu formun altında bir cümleyle söyler. Telefonu olmayan kayıt ödeme adımında teslimat adresi olarak seçilince telefon orada istenir (`02 §3.14.6`). Firmanın teslimat yapmadığı ildeki kayıt defterde tutulur; kısıt ödeme adımında işler (`02 §3.20.1`; 5.13.6).
- **Aksiyonlar**
  - **5.26.6 Adres eklemek, düzenlemek, silmek** (`03 §9.3.2`). Onay istemez — adres silme geri alınamaz dört işlemden biri değildir (§2.4.2). Ekleme ve düzenlemenin başarısı kısa süreli bildirimle söylenir; silinen kayıt listeden kalkar ve ayrı bildirim yoktur (5.12.9'un kalıbı). Ödeme adımında yazılan yeni adres üye isterse orada deftere kaydedilir (`03 §9.3.2`; 5.13.14).
- **5.26.7 Validasyonlar.** Adres adı, alıcının adı ve soyadı, il, ilçe ve açık adres zorunludur; telefon isteğe bağlıdır (OB-13; `02 §3.14.6`). Alan envanteri §7.1'dedir — 7.1.16.
- **5.26.8 Durum × rol varyantları.** Aktörle değişen parça yoktur. Tam matris §6.2'dedir — 6.2.26.
- **5.26.9 Boş / yükleniyor / hata durumları.** Adresi olmayan defter boş hâl satırını gösterir: kayıtlı adres olmadığını söyler ve adres ekleme düğmesini taşır (§2.7.1.2). Kayıt sürerken düğme ikinci kez basılamaz (§2.7.2); beklenmeyen hatada form içeriği korunur (§2.7.3.1).
- **5.26.10 Responsive notları.** Geniş sınıfta kayıtlar iki sütunlu kart ızgarasıdır ve iç gezinme 5.25.18'in düzenindedir; dar sınıfta kayıtlar alt alta durur.

*Kaynak: `02 §3.14.1`, §3.14.3, §3.14.5, §3.14.6, §3.20.1 · `03 §9.3.2` · `10 §2` KP-12, KP-27 · K-768 · devir: K-561 (adres formu).*

### 5.27 E-27 — Sipariş geçmişi

- **5.27.1 Aktör · giriş · çıkış.** Üye. Giriş: çerçevenin "Siparişlerim"i (3.1.7), hesap ekranlarının iç gezinmesi (3.3.32), oturumsuz gelişte girişten sonra (3.5.14, §3.6.1). Çıkış: sipariş satırı → E-16 (3.3.20) · iç gezinme → E-25, E-26.
- **5.27.2 İlk görülen:** hesaba bağlı siparişlerin listesi, en yeni önce; birincil düğme yoktur.
- **Bilgi hiyerarşisi**
  - **5.27.3** (1) İç gezinme · (2) sipariş listesi (OB-20) · (3) sayfa gezinmesi — sayfa başına 25 sipariş (K-784); liste bunu aşarsa (§2.13.3).
  - **5.27.4 Satır** (K-784): sipariş numarası · sipariş tarihi · ilk kalemin adı ve öteki kalemlerin sayısı · ödenen ya da ödenecek toplam · iki rozet — Sipariş durumu ve Ödeme durumu, yan yana (§2.5.1; K-777). Satırın tamamı sipariş sayfasını açar.
  - **5.27.5 Listede görünenler:** hesaba bağlı bütün siparişler — hesaba düşmüş misafir siparişleri dahil: hesap açılmadan önce o e-postayla verilenler, hesabı olan kişinin giriş yapmadan verdikleri ve e-posta değişikliğinden sonra yeni adrese bağlananlar (`02 §3.13.2`, §3.13.3, §3.13.14; `03 §9.1.4`, §9.3.5) · müşterinin ya da firmanın iptal ettiği ödenmemiş sipariş. **Görünmeyen:** ödemesi hiç alınmamış ve kendiliğinden iptal edilmiş sipariş — panelde görünür (`02 §3.17.8`; `03 §2.6.1`, §3.2.2.4) · firmanın e-postasını düzelttiği misafir siparişi eski adresin hesabından düşer (`02 §3.13.3`; `10 §2` KP-28).
  - **5.27.6 Yoktur:** arama ve süzgeç (§2.13.2) · listeden iptal, cayma ya da yeniden sipariş — işlemler sipariş sayfasındadır (`03 §5.1.1`).
- **5.27.7 Aksiyonlar:** sipariş satırı → E-16 (3.3.20; `03 §2.6.1`); sayfa değiştirmek ekranın içinde kalır; sipariş sayfasından "Siparişlerim" ile dönen üye listenin birinci sayfasını görür (§2.13.3; K-1208). Onay ve mesaj yoktur.
- **5.27.8 Validasyonlar:** form yoktur.
- **5.27.9 Durum × rol varyantları.** Satırın rozetleri siparişin iki ekseninin bütün değerlerini alır (§2.5.1.1, §2.5.1.2). Hesap silinirse liste de silinir; siparişler hiçbir hesaba yeniden bağlanmaz (`02 §3.15.3`). Tam matris §6.2'dedir — 6.2.27.
- **5.27.10 Boş / yükleniyor / hata durumları.** Siparişi olmayan üyenin listesi boş hâl satırını gösterir: henüz sipariş olmadığını söyler ve ürünlere dönüş yolunu taşır (§2.7.1.2). Liste kendi yerinde yüklenir (§2.7.2); sayfa açılamazsa §2.7.3.2.
- **5.27.11 Responsive notları.** Geniş sınıfta satırlar tablo düzenindedir; dar sınıfta her sipariş bir karttır — numara ve iki rozet üstte, tarih, ilk kalem ve toplam altta; rozetler tek rozete inmez. Liste hiçbir sınıfta yatay kaydırılmaz (§2.1.4).

*Kaynak: `02 §3.13.2`, §3.13.3, §3.13.14, §3.15.3, §3.17.8 · `03 §2.4.9`, §2.5.1.3, §2.6.1, §2.7.1, §3.2.1.1, §3.2.1.15, §3.2.2.4, §9.1.4, §9.3.5, §10.1.2.4 · `10 §2` KP-18, KP-28 · K-766, K-768, K-777, K-784, K-1208 · devir: K-777 (iki rozetin yazımı).*

### 5.28 E-28 — E-posta değişikliğini geri alma ekranı

- **5.28.1 Aktör · giriş · çıkış.** Kullanıcı — adresin önceki sahibi. Giriş: eski adrese giden bildirimdeki "bu değişikliği ben yapmadım" bağlantısı (3.5.7). Çıkış: yeni şifre e-postadaki sıfırlama bağlantısıyla E-23'te kurulur (3.3.33) · çerçeve.
- **5.28.2 İlk görülen:** geçerli bağlantıda geri almanın sonucunu söyleyen tek cümle ve işlemin adını taşıyan tek birincil düğme — geri alma düğmeyle olur (K-839); geri almadan sonra ve geçersiz bağlantıda sonucu söyleyen tek cümle, birincil düğme yoktur — sonraki adım e-postadadır.
- **Bilgi hiyerarşisi** — geri alma adımı ve iki hâl (K-782, K-839):
  - **5.28.3 Geri alındı** — bağlantı Z-45 içindeyse ve henüz kullanılmamışsa — kaç kez açıldığına bakılmaz; açılış geri almaz (K-839) — ekran önce geri alma adımını gösterir: değişikliğin geri alınacağını ve sonucunu söyleyen tek cümle ve işlemin adını taşıyan tek düğme; bağlantının açılması değişikliği geri almaz (K-839). Düğmeye basılınca: hesabın e-postasının önceki adrese döndüğü · hesabın bütün oturumlarının kapandığı · değişiklik süresince bağlanmış Google girişinin kaldırıldığı — varsa · şifrenin geçersizleştiği ve önceki adrese şifre sıfırlama bağlantısı gönderildiği — yeni şifre o bağlantıyla kurulur · değişiklik süresince hesaba bağlanmış siparişlerin hesapta kaldığı (`02 §3.13.14`; `03 §9.3.6`, §6.2.5.2; K-599). Eski adres o arada doğrulanmış başka bir hesabın adresi olmuşsa geri alma uygulanmaz: ekran geri almanın uygulanmadığını, adresin başka bir hesaba ait olduğunu ve firmaya İletişim sayfasından ulaşılabileceğini söyler; bağlantının tüketimi geri döner (6.2.28.3; K-1210).
  - **5.28.4 Bağlantı geçersiz** — süresi dolmuş ya da daha önce kullanılmış: bağlantının geçersiz olduğu ve ürünün içinden geri alma yolu kalmadığı; siparişlere sipariş e-postalarındaki bağlantıyla girilmeye devam edildiği; firmaya İletişim sayfasından ulaşılabileceği — İletişim'e çerçeveden gidilir (`03 §6.2.5.3`, §4.1.44; 3.1.16). Daha önce kullanılmış bağlantı geri almanın yapıldığını söyler.
  - **5.28.5 Yoktur:** ekranda şifre alanı — şifre e-postadaki bağlantıyla kurulur (`03 §9.3.6`; 3.3.33) · değişikliği yapanın kimliği ve yeni adres — bildirim yeni adresi taşımaz (`02 §3.13.14`) · geri alma adımında ek soru ve ayrı onay penceresi — tek düğme işlemin kendisidir (K-839).
- **5.28.6 Aksiyonlar:** **değişikliği geri almak** — geri alma adımının tek düğmesi; onay penceresi açılmaz, düğme işlemin adını taşır (`03 §9.3.6`; K-839). Öteki hâllerde aksiyon yoktur; ekran sonucu söyler. Bildirimin metni Entegrasyon Spesifikasyonu'nun işidir (K-735; §4.4.1).
- **5.28.7 Validasyonlar:** form yoktur.
- **5.28.8 Durum × rol varyantları.** Ekran oturumdan bağımsızdır; geri alma, açık olan oturumu da kapatır. Yönetici hesabının karşılığı E-54'tür (3.5.7; `03 §9.3.7`). Tam matris §6.2'dedir — 6.2.28.
- **5.28.9 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Sayfa açılamazsa §2.7.3.2; geri almanın sonucu belirsiz kalırsa ekran "işlem yapılmadı" demez — bağlantı yeniden açılınca sonucu söyler (§2.7.3.3).
- **5.28.10 Responsive notları.** Tek sütundur; sınıflar arasında fark yoktur.

*Kaynak: `02 §3.13.14`, §8.1.5, §8.2.6 · K-1210 · `03 §1.10.5`, §3.4.13, §4.1.44, §6.2.5.2, §6.2.5.3, §7.1.50, §7.1.52, §9.3.6 · `10 §2` KP-27 · K-735, K-782, K-839 · devir: K-599 (geri alma ekranı), K-735 (geri alma ekranı — ekrandaki iz).*

## 6. Durum × Rol matrisi

> **Ne yazılır:** Her ekran için {ekran × rol × durum} kombinasyonları. Eksik kombinasyonlar burada yakalanır — bir referans projede tek bir detay ekranı 13 durum × 3 rol = ~52 varyant gerektirdi.

**Yazım turunun 5. oturumu (2026-10-04, v0.12).** Matris iki tarafın ekran tanımları (§5, §9) bittikten sonra kuruldu (K-724). Her ekranın "Durum × rol varyantları" alanı ekranın durumla ve aktörle değişen parçalarını yazar; bu bölüm onları tek tabloda {rol × durum} çiftlerine açar ve her çift için ekranın ne gösterdiğini ve hangi aksiyonların açık olduğunu söyler. Durum ve işlem adları kaynakla birebirdir (konvansiyon 8): sipariş durumları `02 §5.4` ve §5.5, işlemler `03 §1.11`'in adlarıdır. Matrisin yakaladığı eksik varyantlar 6.1.7'dedir.

### 6.1 Kapsam ve okunuş — durum taşıyan ekranlar

**6.1.1 Birim ekrandır; her ekran bir bloktur.** Müşteri tarafının bloğu **6.2.n = E-n**'dir (n = 1…28); panelin bloğu **6.3.n**, §9.n'nin ekranıdır — 6.3.1 = E-29 … 6.3.19 = E-47, E-48 düştüğü için 6.3.20 = E-49 … 6.3.25 = E-54 (§4.3). Şablonun "Ekran" sütununu bloğun başlığı taşır. Blok bir tablodur; satır kimliği `6.2.n.k` ya da `6.3.n.k`'dır (konvansiyon 5). Sütunlar: **Rol · Durum · Ne gösterilir · Hangi aksiyonlar aktif · Kaynak.** Ekran tanımının "Durum × rol varyantları" alanı kendi bloğunu gösterir.

**6.1.2 "Durum" sütununun değerleri.** (1) **Varlık durumu** — adıyla, kaynakla birebir: siparişin iki ekseni `Sevkiyat + Ödeme` biçiminde (`Alındı + Bekliyor`; konvansiyon 8), ürün ve varyantın Taslak · Yayında · Arşiv'i, kurumsal içeriğin Taslak · Yayında'sı, ayıp talebinin Açık · Çözüldü'sü, iletişim talebinin Açık · Kapatıldı'sı (`02 §5`). (2) **Kalemin kaydı ve panel işareti** — durum değildir; kalem ve sipariş satırında adıyla anılır (`03 §1.7`). (3) **Hâl** — durum makinesi taşımayan ama ekranı değiştiren koşul, "Hâl:" önekiyle: satış kapısı (açık · kapalı), veri toplayan girişlerin kapısı, ilk kurulum, bağlantının ve davetin geçerliliği, hesabın giriş yolları ve bekleyen değişikliği, oturum, deneme limiti, dış servis kesintisi (`03 §1.10`, §6.1, §10.1). Hâller durum yerine geçmez; bir ekranı hem durum hem hâl değiştiriyorsa ikisi de yazılır. İşlem ekranlarının (E-17, E-18) bloklarında ödeme ekseni işlemi değiştirmiyorsa yalnız sevkiyat ekseni yazılır.

**6.1.3 "Rol" sütununun değerleri** konvansiyon 7'nin adlarıdır — Ziyaretçi · Misafir alıcı · Üye · Müşteri (misafir alıcı ya da üye) · Yönetici · Kullanıcı — ve `02 §1.3`'ün dört aktörüne bağlanır. Vitrinde **Yönetici**, panel oturumu açık tarayıcıda vitrine bakan yöneticidir (§2.9); vitrinde müşteri hesabı sayılmaz (2.9.4). Panel tek roldür; panel bloklarında rol sütunu "Yönetici" ya da — davet, sıfırlama ve e-postadaki bağlantıyla açılan adımda — "Kullanıcı" taşır ve rol varyantı yoktur (konvansiyon 7; `02 §10.2.3`).

**6.1.4 Okunuş.** "Ne gösterilir" ekran tanımının maddesine işaret eder ve onu yinelemez; "Hangi aksiyonlar aktif" işlemi `03 §1.11`'in adıyla ya da ekran tanımının adıyla yazar, işlemin kimliği Kaynak sütunundadır. Bir işlemin açık olduğu aralık `03 §1.11`'dedir; aralığın dışında ekran işlemi **sunmaz** — düğme pasif hâlde de durmaz, hiç yoktur (`03 §1.11` girişi; 5.16.6). "Sunulmaz" yazılan işlem o satırda bilinçli olarak yoktur. Değer yazılmaz, kimlik yazılır (konvansiyon 10).

**6.1.5 Satırlarda yinelenmeyen ortak varyantlar.** Aşağıdakiler her ekranda aynıdır ve bloklar yalnız farkı yazar:
- **6.1.5.1 Yönetici vitrinde** ziyaretçinin gördüğünü görür; sayfanın başında yönetici şeridi durur ve "Panele dön" E-31'e götürür (§2.9.1; 3.7.3). Hesap alanı ve sepet o tarayıcının müşteri oturumuna göredir (2.9.4). Bloklarda Yönetici satırı yalnız taslak önizlemenin ya da "Taslak" etiketinin değiştirdiği ekranlarda vardır (E-04, E-06, E-07, E-08, E-09, E-10); E-05'in Yönetici'yi anan satırı ekranın yöneticiye de aynı olduğunu söyler (5.5.7). Çerçevenin duyuru şeridi de taslak duyuruyu yöneticiye "Taslak" etiketiyle gösterir (2.2.2, 2.9.3); her vitrin ekranında aynı olduğu için blok satırı almaz.
- **6.1.5.2 Satış kapısı** vitrinde yalnız E-04, E-12 ve E-13'ü, veri toplayan girişlerin kapısı yalnız E-10, E-20 ve E-22'yi değiştirir (§2.8); öteki vitrin ekranları iki hâlde aynıdır. Satış kapısının kapanması açık siparişi etkilemez — E-16…E-19 ve E-37 iki hâlde aynıdır (`03 §1.10.8`). Panelde hâl E-31, E-44…E-47'de görünür; öteki panel ekranları iki hâlde aynıdır.
- **6.1.5.3 Yükleniyor ve beklenmeyen hata** her ekranda OB-07'nin kalıbıdır (§2.7.2, §2.7.3); eşzamanlı düzenleme kayıt formlarında OB-10'un kayıt varyantıdır (2.10.1). Bloklar yalnız ekrana özgü boş hâli ve sonucu belirsiz işlemi yazar.
- **6.1.5.4 Genişlik sınıfı** bir varyant değildir: hiçbir içerik ve işlev bir sınıfta gizlenmez (2.1.2); yerleşim farkı ekranın "Responsive notları"ndadır.
- **6.1.5.5 Misafir alıcı ve üye** sipariş sayfasında ve sipariş işlemlerinde aynı ekranı görür; fark girişin yoludur (5.16.18). Fark yalnız E-04, E-10, E-12, E-13 ve E-14'te vardır.

**6.1.6 Durum taşıyan ekranlar.** Matrisin ağırlığı iki ekseni ve kalem kayıtlarını taşıyan iki ekrandadır: müşterinin sipariş sayfası (6.2.16) — iki eksen × kalem tipi × kalem kaydı × misafir ya da üye — ve panelin sipariş ayrıntısı (6.3.9) — iki eksen × yönetici işlemlerinin açık olduğu aralıklar (`03 §1.11.15`–§1.11.41) × kalem kaydı × panel işareti. Durum taşıyan öteki ekranlar: siparişin işlemleri (E-17, E-18, E-19), sipariş listeleri (E-27, E-36), yayın durumu taşıyan katalog ve içerik (E-04, E-05, E-08, E-32, E-33, E-41), talepler (E-38, E-39), hesap ve bağlantı ekranları (E-20…E-25, E-28, E-29, E-30, E-40, E-49, E-50, E-54), satış kapısı ve ilk kurulum (E-12, E-13, E-31, E-44…E-47). Kalan ekranlar bir ya da iki hâlle değişir ve bloğu kısadır.

**6.1.7 Matrisin yakaladığı eksik varyantlar.** Matris kurulurken dört {ekran × durum} çiftinde ekranın ne gösterdiği hiçbir yerde yazılı değildi; dördü öneriyle karara bağlandı ve ekran tanımına yazıldı (§1.3):
- **6.1.7.1** Sipariş sayfası Kısmen geri ödendi ve Geri ödendi'de — ve İptal edildi + Ödendi'de geri ödeme gerçekleşince — geri ödemeyi yalnız ödeme ekseninin rozetiyle gösteriyordu; tutarı, tarihi ve yolu sayfada yoktu (`02 §3.22.4`: sayfa her bilgiyi taşır) → K-826; 5.16.7, 6.2.16.
- **6.1.7.2** Ürün formunun yan sütunu Arşiv'deki üründe hangi bağlantıyı ve geçişleri taşıdığını yazmıyordu → K-827; 9.5.10, 9.5.22, 6.3.5.
- **6.1.7.3** Firma hiçbir ili seçmeden teslimat illerini kaydettiğinde vitrinin il kısıtı satırının ne dediği yazılı değildi (K-773'ün satırı boş liste sayardı) → K-828; 5.4.5, 5.12.3, 5.13.6.
- **6.1.7.4** Taslak ürünün önizlemesinde yöneticinin sepete ekleme düğmesini görüp görmediği yazılı değildi — taslak kalem sepette kalamaz (`02 §3.16.7`) → K-829; 5.4.15, 6.2.4.
Matris ayrıca iki ekran tanımını kaynağa hizaladı — karar gerektirmeyen düzeltmeler: 9.5.22 taslaktaki ürünün arşive alınabildiğini yazmıyordu (`03 §1.8.1`); 9.9.38 kendiliğinden iptal edilmiş ödenmemiş siparişte misafir siparişinin e-posta düzeltmesini saymıyordu — işlemin aralığı kişisel veriler imha edilene kadardır (`03 §1.11.35`).

**6.1.8 Kapsama denetimi (betikle).** `03 §1.11`'in kırk bir işleminin her biri en az bir satırın Kaynak sütunundadır — `03 §1.11.4` ve §1.11.7 "yoktur" diye; 53 ekranın her biri bir blok taşır; Durum sütunundaki sipariş durumu, yayın durumu ve talep durumu adları `02 §5`'in adlarıdır — eş anlamlı yoktur. Betik: §6'nın satırlarından `03 §1.11.n` kimlikleri ve `E-nn` blok başlıkları çıkarılıp beklenen kümeyle `comm` ile karşılaştırılır; eksik 0, fazla 0.

*Kaynak: `02 §1.3`, §5, §10.2.3 · `03 §1.4`–§1.11, §6.1, §10.1 · K-724, K-725, K-740, K-741, K-748, K-762, K-763, K-764, K-773, K-800, K-826, K-827, K-828, K-829 · park satırı K-06 · K-97 (dört aktör).*

### 6.2 Müşteri tarafı

**6.2.1 E-01 — Ana sayfa.** Satış kapısı ana sayfayı değiştirmez (6.1.5.2).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.1.1 | Ziyaretçi · Müşteri | Hâl: tanıtım öncelikli düzen | Kurumsal blok geniş, Hizmetlerimiz, Referanslarımız, ürün vitrini tek satır (5.1.3) | Blokların bağlantıları (5.1.8) | `02 §3.28.1` · K-753 |
| 6.2.1.2 | Ziyaretçi · Müşteri | Hâl: mağaza öncelikli düzen | Ürün vitrini iki satır, kurumsal blok dar, Hizmetlerimiz, Referanslarımız (5.1.4) | Blokların bağlantıları (5.1.8) | K-753, K-755 |
| 6.2.1.3 | Ziyaretçi · Müşteri | Hâl: işaretli kayıt ya da yayında ürün yok — ilk kurulum dahil | Boş blok görünmez; hiç içerik yoksa kurumsal bloğun geri düşüşü (5.1.11) | Görünen blokların bağlantıları | `02 §3.27.22`, §3.28.3 · K-755 |
| 6.2.1.4 | Ziyaretçi · Müşteri | Hâl: satış kapalı | 6.2.1.1 ya da 6.2.1.2 ile aynı; ürün vitrini görünür kalır (5.1.10) | Aynı | `02 §3.1.6` · K-754 |

**6.2.2 E-02 — Kategori sayfası.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.2.1 | Ziyaretçi · Müşteri | Hâl: kategoride ya da alt dallarında yayında ürün var | Kırıntı yolu, süzgeçler, ızgara; tükenmiş ürün "Tükendi", indirimli ürün indirimli kartla (5.2.3, 5.2.8) | Süzmek · ürün kartı → E-04 · sayfa gezinmesi (5.2.5, 5.2.6) | `02 §3.4.3`, §3.5.2 |
| 6.2.2.2 | Ziyaretçi · Müşteri | Hâl: yayında ürün yok ya da süzgecin sonucu boş | Boş hâl satırı — ana sayfaya dönüş ya da süzgeci kaldırma (5.2.9) | Dönüş · süzgeci kaldırmak | `02 §3.28.6` · K-765 |

**6.2.3 E-03 — Arama sonuçları.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.3.1 | Ziyaretçi · Müşteri | Hâl: sonuç var | Aranan sözcük, süzgeçler, ızgara (5.3.3); Arşiv'deki ürün sonuçta yoktur (5.3.4) | Aramayı yenilemek · süzmek · ürün kartı → E-04 (5.3.5) | `02 §3.5.1`, §3.7.6 |
| 6.2.3.2 | Ziyaretçi · Müşteri | Hâl: sonuç yok | Boş hâl satırı — kategori bağlantılarıyla (5.3.8) | Aramayı yenilemek · dönüş | K-765 |

**6.2.4 E-04 — Ürün sayfası.** Ürün durumu Yayında'dır; Taslak ve Arşiv'de adres başka bir sayfa döner (6.2.4.8–6.2.4.10).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.4.1 | Ziyaretçi · Müşteri | Yayında; seçilen varyant satın alınabilir; hâl: satış açık | Galeri, fiyat bloğu, varyant seçimi, adet, teslimat bilgisi — tipe göre (5.4.3–5.4.7) | Varyantı seçmek · adetle sepete eklemek · paylaşmak (5.4.9–5.4.11) | `03 §2.1.6`, §2.1.8, §2.3.1 |
| 6.2.4.2 | Ziyaretçi · Müşteri | Yayında; bir varyant tükenmiş ya da kombinasyon açılmamış; taslak varyant · Arşiv varyant | Tükenmiş varyant "Tükendi" ve seçilemez; açılmamış kombinasyon seçilemez; taslak ve arşivlenmiş varyant görünmez (5.4.6) | Öteki varyantlarla 6.2.4.1 | `02 §3.3.3`, §3.6.3, §3.7.5, §5.1 |
| 6.2.4.3 | Ziyaretçi · Müşteri | Yayında; bütün varyantlar tükenmiş | Sepete ekleme düğmesinin yerinde "Tükendi" (5.4.13) | Paylaşmak; sepete ekleme sunulmaz | `02 §3.6.4` · `03 §2.1.7` |
| 6.2.4.4 | Ziyaretçi · Müşteri | Yayında; hâl: satış kapalı | Ürün görünür; düğmenin yerinde satışın kapalı olduğu (5.4.14) | Varyant seçimi · paylaşmak; sepete ekleme sunulmaz | `02 §3.1.6` · `03 §2.1.9`, §3.2.1.17 |
| 6.2.4.5 | Ziyaretçi · Müşteri | Yayında; adet stoğu ya da P-9 sınırını aşıyor; dijital varyant zaten sepette | Düğmenin yanında yerinde kalıcı mesaj — stok, sınır ya da "Bu ürün zaten sepetinizde" (5.4.10) | Adedi düzeltmek; ekleme o adetle yapılmaz | `03 §3.2.1.6`–§3.2.1.8 |
| 6.2.4.6 | Üye | Yayında; dijital varyantı daha önce almış | "Bu ürünü daha önce aldınız — sipariş sayfanızdan indirebilirsiniz" uyarısı (5.4.10, 5.4.16) | Sepete ekleme açık | `03 §2.3.1`, §3.2.1.9 |
| 6.2.4.7 | Ziyaretçi · Müşteri | Yayında; hâl: firmanın teslimat il kısıtı — fiziksel üründe | Teslimat bilgisinde kısıt satırı; hiçbir il seçili değilse K-828'in satırı (5.4.5) | 6.2.4.1 ile aynı | `02 §3.20.1` · K-773, K-828 |
| 6.2.4.8 | Ziyaretçi · Müşteri | Taslak · ürün silinmiş | E-06 (5.4.15; 3.5.11) | E-06'nın dönüşleri | `02 §3.7.5` · `03 §2.1.11` |
| 6.2.4.9 | Yönetici | Taslak · Yayında; taslak varyant seçildi | Sayfa "Taslak" bandıyla, taslak varyantlar dahil (5.4.15); sepete ekleme düğmesinin yerinde önizleme olduğu (K-829) | "Düzenlemeye dön" → E-33 (3.7.4) · varyant seçimi; sepete ekleme sunulmaz | `02 §3.7.5`, §3.16.7 · K-748, K-829 |
| 6.2.4.10 | Ziyaretçi · Müşteri · Yönetici | Arşiv | E-05 (5.4.15) | E-05'in dönüşleri | `02 §3.7.6` |

**6.2.5 E-05 — Arşivlenmiş ürün sayfası.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.5.1 | Ziyaretçi · Müşteri · Yönetici | Arşiv | Ad, ana görsel, "Bu ürün artık satılmıyor"; fiyat ve sepete ekleme yok (5.5.3, 5.5.4); yöneticiye aynı — arşiv önizleme değildir (5.5.7) | Dönüş bağlantıları (5.5.5) | `02 §3.7.6` · `03 §2.1.10` |
| 6.2.5.2 | Ziyaretçi · Müşteri | Arşiv'den Yayında'ya alındı · kalıcı silindi | Adres E-04'ü ya da E-06'yı döner (5.5.7) | Hedef ekranınkiler | `02 §3.7.7` · `03 §8.1.8` |

**6.2.6 E-06 — "Sayfa bulunamadı" sayfası.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.6.1 | Ziyaretçi · Müşteri | Hâl: var olmayan adres · taslak ya da silinmiş ürün ve içerik · geçersiz erişim anahtarı ya da imha edilmiş siparişin bağlantısı · yayına hiç alınmamış yasal metin | Başlık ve iki dönüş yolu; sebep ayırt edilmez (5.6.3, 5.6.4; 5.11.9, 5.16.20) | Ana sayfaya ve ürünlere dönüş (5.6.5) | `02 §3.30.4` · K-770 |
| 6.2.6.2 | Yönetici | Taslak kaydın adresi, panel oturumu açık | Bu sayfa değil — kayıt "Taslak" bandıyla açılır (5.6.7) | 6.2.4.9, 6.2.8.4 | `02 §3.7.5`, §3.27.25 · K-748 |
| 6.2.6.3 | Yönetici | Taslak kaydın adresi, panel oturumu kapanmış | Bu sayfa (3.7.5) | Dönüş | K-748 |

**6.2.7 E-07 — İçerik liste sayfası.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.7.1 | Ziyaretçi · Müşteri · Yönetici | Tipin Yayında kaydı var | Yayındaki kayıtların kartları, firmanın sırasıyla (5.7.3); Taslak kayıt yöneticiye de listede görünmez — önizlemesi kendi sayfasındadır (5.7.7; 6.1.5.1) | İçerik kartı → E-08 (5.7.5) | `02 §3.27.11`, §3.27.25 · K-748 |
| 6.2.7.2 | Ziyaretçi · Müşteri | Tipin Yayında kaydı yok — adres doğrudan açıldı | Boş hâl satırı — ana sayfaya dönüş; menü öğesi görünmez (5.7.8) | Dönüş | `02 §3.28.4` · K-765 |

**6.2.8 E-08 — İçerik sayfası.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.8.1 | Ziyaretçi · Müşteri | Yayında — Hakkımızda · genel sayfa | Ad, görseller, metin; türe özgü bölge (5.8.3, 5.8.4) | Paylaşmak · video bağlantısı (5.8.7) | `02 §3.27.3`, §3.27.9 |
| 6.2.8.2 | Ziyaretçi · Müşteri | Yayında — hizmet tanıtımı · referans iş | 6.2.8.1 ve "İlgili ürünler" — yalnız Yayında'ki bağlı ürünler; hiçbiri yayında değilse bölge yok (5.8.5) | "Bize ulaşın" → E-10 (hizmet tanıtımı) · ilgili ürün → E-04 · paylaşmak (5.8.7) | `02 §3.27.4`, §3.27.10 · `03 §3.5.3.4` |
| 6.2.8.3 | Ziyaretçi · Müşteri | Taslak · kayıt silinmiş | E-06 (5.8.9) | E-06'nın dönüşleri | `02 §3.27.25` |
| 6.2.8.4 | Yönetici | Taslak | Sayfa "Taslak" bandıyla (5.8.9; §2.9.2) | "Düzenlemeye dön" → E-41 (3.7.4) · 6.2.8.1, 6.2.8.2'nin bağlantıları | `02 §3.27.25` · K-748 |

**6.2.9 E-09 — Sık sorulan sorular sayfası.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.9.1 | Ziyaretçi · Müşteri | Yayında soru var | Yayındaki sorular, firmanın sırasıyla, açık hâlde (5.9.3) | Cevaptaki bağlantılar (5.9.5) | `02 §3.27.6` |
| 6.2.9.2 | Yönetici | Taslak soru var | Taslak soru yerinde "Taslak" etiketiyle (5.9.7; §2.9.3) | 6.2.9.1 | `02 §3.27.25` · K-748 |
| 6.2.9.3 | Ziyaretçi · Müşteri | Yayında soru yok — adres doğrudan açıldı | Boş hâl satırı; menü öğesi görünmez (5.9.8) | Dönüş | `02 §3.28.4` · K-765 |

**6.2.10 E-10 — İletişim sayfası ve formu.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.10.1 | Ziyaretçi · Misafir alıcı | Hâl: veri toplayan girişlerin kapısı açık | Kimlik bloğu, boş form, şubeler (5.10.3–5.10.5) | Formu göndermek · "Haritada aç" (5.10.7) | `02 §3.32.2` · `03 §2.2.8` |
| 6.2.10.2 | Üye | Hâl: kapı açık | 6.2.10.1; ad ve e-posta ön dolu ve düzenlenebilir (5.10.11) | 6.2.10.1 | `02 §3.32.1` |
| 6.2.10.3 | Ziyaretçi · Müşteri | Hâl: gönderim geçti — tuzak alanı dolu gönderim dahil | Formun yerinde gönderim sonrası hâli (5.10.8) | Yeni bir form açan bağlantı | `03 §2.2.9`, §3.5.3.7 · K-772 |
| 6.2.10.4 | Ziyaretçi · Müşteri | Hâl: L-4 aşıldı | Düğmenin yanında nötr limit mesajı; yazılanlar durur (5.10.7) | Gönderim engel kalkınca | `03 §3.5.3.8` · `02 §6.1.5` |
| 6.2.10.5 | Ziyaretçi · Müşteri | Hâl: veri toplayan girişlerin kapısı kapalı | Form yerinde kapalı olduğunu söyler; kimlik bloğu ve şubeler görünür (5.10.12) | Şube bağlantıları; gönderim sunulmaz | `02 §3.32.8` · `03 §3.5.3.9` |
| 6.2.10.6 | Yönetici | Taslak şube var | Şube listesinde "Taslak" etiketiyle (5.10.13) | 6.2.10.1 | `02 §3.27.25` · K-748 |
| 6.2.10.7 | Ziyaretçi · Müşteri | Hâl: şube yok | Şubeler bölgesi görünmez (5.10.14) | 6.2.10.1 | K-765 |

**6.2.11 E-11 — Yasal metin sayfası.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.11.1 | Ziyaretçi · Müşteri | Hâl: aydınlatma metni ya da çerez politikası yayında | Güncel sürümün tam metni (5.11.4) | Metindeki bağlantılar (5.11.7) | `02 §3.33.1`–§3.33.3 |
| 6.2.11.2 | Ziyaretçi · Müşteri | Hâl: metin hiç yayına alınmamış — ilk kurulum | Altbilgide bağlantı yok; adres E-06 döner (5.11.9) | — | `02 §3.33.9` · K-770 |
| 6.2.11.3 | Ziyaretçi · Müşteri | "İşlem rehberi" — her hâl | Ürünün sabit metni; satış kapalıyken de (5.11.5) | Metindeki bağlantılar | `02 §3.24.8` |

**6.2.12 E-12 — Sepet.** Satırların hepsinde rol Ziyaretçi · Müşteri'dir; üyenin sepeti hesabındadır, misafirinki tarayıcıya bağlıdır (5.12.13).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.12.1 | Ziyaretçi · Müşteri | Hâl: satış açık; siparişe girebilecek kalem var; asgari tutar karşılanıyor | Kalemler, il kısıtı satırı (fiziksel kalem ve kısıt varsa), tutarın dökümü (5.12.3–5.12.6) | Adedi değiştirmek · kalemi çıkarmak · kalem → E-04 · ödeme adımına geçmek → E-13 (5.12.8–5.12.11) | `03 §2.3.2`, §2.3.3, §2.3.8 |
| 6.2.12.2 | Ziyaretçi · Müşteri | Kalemin hâli: tükendi · kontenjan doldu · fiyat değişti · stok sepetteki adedin altında · ürünün sınırı aşıldı | Satırda yerinde kalıcı mesaj; kalem siparişe ve tutara girmez (5.12.5) | Adedi değiştirmek · kalemi çıkarmak | `02 §3.16.5`, §3.16.6, §3.16.10 · `03 §2.3.4` |
| 6.2.12.3 | Ziyaretçi · Müşteri | Hâl: fiziksel kalemli sepet asgari tutarın altında | Eksik tutar dökümün altında (5.12.6) | 6.2.12.1'inkiler; ödeme adımına geçiş sunulmaz | `02 §3.18.1` · `03 §3.2.1.11` |
| 6.2.12.4 | Ziyaretçi · Müşteri | Hâl: siparişe girebilecek kalem yok | Geçiş düğmesinin yerinde mesaj (5.12.10) | Adedi değiştirmek · çıkarmak; geçiş sunulmaz | K-594, K-772 |
| 6.2.12.5 | Ziyaretçi · Müşteri | Hâl: satış kapalı | Sepet görünür; geçişin yerinde satışın kapalı olduğu (5.12.14) | Adedi değiştirmek · çıkarmak; geçiş sunulmaz | `02 §3.1.6` · `03 §3.2.1.17` |
| 6.2.12.6 | Ziyaretçi · Müşteri | Hâl: girişte sepet birleşti · kalem vitrinden kalktı · ödeme yöntemi kalmadığı için ödeme adımından dönüldü · sağlayıcıya onaydan sonra bağlanılamadı | İçerik alanının başında bir kez söylenen mesaj (5.12.3, 5.12.15) | 6.2.12.1 | `02 §3.16.4`, §3.16.7 · `03 §10.1.1.1`, §10.1.1.2 |
| 6.2.12.7 | Ziyaretçi · Müşteri | Hâl: ödeme yarıda kaldı · sağlayıcıya erişilemedi | Sepet olduğu gibi durur (5.12.15); sepete dönüşün bir kez söylenen mesajı 6.2.12.6'dadır | 6.2.12.1 — aynı sepetten yeniden denemek | `03 §2.5.1.4`, §3.1.4 |
| 6.2.12.8 | Ziyaretçi · Müşteri | Hâl: teslimat il kısıtı; hiçbir il seçili değil | Kısıt satırı; boş seçimde K-828'in satırı (5.12.3) | 6.2.12.1 | `02 §3.20.1` · K-773, K-828 |
| 6.2.12.9 | Ziyaretçi · Müşteri | Hâl: sepet boş — çıkış yapan üyenin tarayıcısı dahil | Boş hâl satırı; döküm ve geçiş yok (5.12.13, 5.12.16) | Ürünlere dönüş | `03 §2.3.7` · K-765 |

**6.2.13 E-13 — Ödeme adımı.** Ekran satış açıkken ve siparişe girebilecek kalem varken açılır (3.3.14).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.13.1 | Misafir alıcı | Hâl: satış açık | İletişim bölümünde giriş bağlantısı ve e-posta alanı; özette "Siparişiniz şu adrese gönderilecek" ve "Düzelt" (5.13.5, 5.13.9, 5.13.25) | E-postayı yazmak · giriş → E-22 → E-13 · adresleri yazmak · kupon · ödeme yöntemi · kutular · onaylamak → E-14 (5.13.12–5.13.18) | `03 §2.4.1`–§2.4.9 · K-756, K-758 |
| 6.2.13.2 | Misafir alıcı | Hâl: yazılan e-posta kayıtlı bir müşteri hesabının | Alanın altında hatırlatma ve "Giriş yap" — siparişi engellemez (5.13.5) | 6.2.13.1 | `02 §3.13.3` · K-758 |
| 6.2.13.3 | Üye | Hâl: satış açık | Hesabın e-postası; adres defteri ve deftere kaydetme seçimi (5.13.25) | Adres seçmek, yazmak, deftere kaydetmek · kupon · yöntem · kutular · onaylamak (5.13.14–5.13.18) | `03 §2.4.1`, §2.4.2 |
| 6.2.13.4 | Müşteri | Sepette fiziksel kalem yok | Teslimat bölümü, il satırı ve kargo satırı yok; fatura formu doğrudan açık (5.13.26) | 6.2.13.1 ya da 6.2.13.3 | `02 §3.14.4` |
| 6.2.13.5 | Müşteri | Sepette dijital ya da hizmet kalemi var | Üçüncü ya da dördüncü kutu, kalemleri adıyla (5.13.9, 5.13.26) | Kutuları işaretlemek | `02 §3.24.2` · K-771 |
| 6.2.13.6 | Müşteri | Hâl: firmanın teslimat il kısıtı · teslimat yapılmayan ildeki defter kaydı · hiçbir il seçili değil | Bölümün başında kısıt satırı; o ildeki kayıt seçilemez ve sebebini yazar (5.13.6); boş seçimde K-828'in satırı | Başka ilde adres | `02 §3.20.1` · K-773, K-828 |
| 6.2.13.7 | Müşteri | Hâl: ödeme yöntemlerinin hâli — tek yöntem açık · kart sağlayıcısına erişilemiyor · L-8 dolu | Tek yöntem seçili gelir; kullanılamayan yöntem listede kalır ve sebebini yazar (5.13.8) | Kullanılabilen yöntemi seçmek | `03 §2.4.5`, §3.2.1.21 · K-757 |
| 6.2.13.8 | Müşteri | Hâl: hiçbir ödeme yöntemi kullanılamıyor | Sipariş verilemez; müşteri sepete döner (5.13.21) | → E-12 (3.3.15) | `03 §3.2.1.15`, §10.1.1.1 |
| 6.2.13.9 | Müşteri | Hâl: kupon alanı — kapalı · açık · uygulanmış · L-6 aşıldı | OB-17'nin varyantı (5.13.10, 5.13.15) | Uygulamak, değiştirmek, kaldırmak — L-6'da alan kapalı | `03 §2.4.4`, §3.2.1.12, §3.2.1.18 |
| 6.2.13.10 | Müşteri | Hâl: onay anında özet farkı · metin sürümü değişti · siparişe girebilecek kalem kalmadı · toplam asgari tutarın altına düştü | Onay bölümünün başında farkı söyleyen mesaj; kutuların işareti kalkar; kalem kalmadıysa ya da toplam asgari tutarın altına düştüyse sepete dönüş (5.13.20) | Yeniden onaylamak · → E-12 | `02 §3.17.2` · `03 §3.2.1.3`, §3.2.1.4 |
| 6.2.13.11 | Müşteri | Hâl: L-7 eşiği aşıldı | Düğmenin yanında nötr mesaj; sipariş oluşmaz (5.13.21) | Onay sunulmaz | `03 §3.2.1.19` |
| 6.2.13.12 | Müşteri | Hâl: müşteri ekrandayken satış kapandı | Onayda düğmenin yanında satışın kapalı olduğu; sepet korunur (5.13.27) | "Sepete dön" | `03 §3.2.1.17` |
| 6.2.13.13 | Üye | Hâl: oturum ödeme adımında kapandı | Oturumun kapandığı; girişe götürür, dönüşte yazılanlar durur (5.13.28) | Giriş → E-22 → E-13 | K-758 |
| 6.2.13.14 | Müşteri | Hâl: sepete bağlı ödenmemiş önceki sipariş var — havale bekleyen ya da kartta sonucu gelmemiş | Onay bölümünün başında önceki siparişin numarası ve bu onayla kendiliğinden iptal edileceği — yerinde kalıcı mesaj (5.13.9 (a)) | Onaylamak — önceki sipariş iptal edilir (5.13.18) | `03 §2.4.9` · K-837 |

**6.2.14 E-14 — Sipariş teyit ve bekleme ekranı.** Sipariş Alındı + Bekliyor'dadır — yeniden açılan ekranda sipariş değişmişse 6.2.14.5 —; ekran rozet göstermez (5.14.9).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.14.1 | Müşteri | Alındı + Bekliyor — kart | Siparişin alındığı, numara, ödemenin ödeme sayfasındaki sağlayıcı formunda yapılacağı (5.14.3) | Ödeme sayfasını açmak (5.14.6) | `03 §2.4.9`, §2.5.1.1 · K-776 |
| 6.2.14.2 | Üye | Alındı + Bekliyor — havale | Donmuş IBAN, toplam, son ödeme günü; sipariş sayfasına bağlantı (5.14.4) | IBAN'ı kopyalamak · → E-16 (5.14.7) | `03 §2.5.2.1` · K-776 |
| 6.2.14.3 | Misafir alıcı | Alındı + Bekliyor — havale | 6.2.14.2; siparişe ulaşma: e-postadaki bağlantının hatırlatması ve sipariş takibi girişi (5.14.4) | IBAN'ı kopyalamak · → E-15 | `02 §3.22.3` · K-776 |
| 6.2.14.4 | Müşteri | Hâl: sağlayıcıya onaydan sonra bağlanılamadı | Ödeme sayfası açılmaz; sipariş kendiliğinden iptal olur, sepet korunur (5.14.10) | → E-12 | `03 §10.1.1.2` |
| 6.2.14.5 | Müşteri | Hâl: ekran yeniden açıldı — sipariş artık Alındı + Bekliyor değil (Ödendi ya da İptal edildi) | Sağlayıcının sayfasına geçiş ve havale bilgisi sunulmaz; ekran siparişin hâlini gösteren yere götürür (5.14.10) | Üye → E-16 · misafir alıcı → E-15 | `03 §2.4.9`, §2.5.1.3, §3.2.1.16 · K-840 · K-1209 |

**6.2.15 E-15 — Sipariş takibi girişi.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.15.1 | Misafir alıcı — oturumsuz her kullanıcı | Hâl: sorgu yok | İki alan, sorgu düğmesi, iki yolun hatırlatması (5.15.3) | Sorgulamak → E-16 (5.15.4) | `03 §2.6.2` |
| 6.2.15.2 | Misafir alıcı | Hâl: numara ve e-posta eşleşmedi | Formun başında nötr mesaj (5.15.4) | Yeniden sorgulamak | `03 §3.2.2.2` · K-772 |
| 6.2.15.3 | Misafir alıcı | Hâl: L-5 aşıldı | Nötr limit mesajı; hatırlatma yerinde (5.15.4) | E-postadaki bağlantı | `03 §6.1.1.5` · K-602 |
| 6.2.15.4 | Müşteri | Hâl: hesap silinmiş · hesabın e-postası değişmiş · misafir e-postası yanlış yazılmış | Donmuş e-postayla açılır; yanlış yazılmışta açılmaz, yol iletişim formudur (5.15.6) | Sorgulamak · E-10 | `03 §2.6.6`, §3.2.2.1, §9.4.3 |

**6.2.16 E-16 — Sipariş sayfası.** Dört eksen: siparişin iki ekseni (6.2.16.1–6.2.16.10), kalemin tipi ve kaydı (6.2.16.11–6.2.16.24), aktör (6.2.16.25–6.2.16.27) ve sayfayı değiştirmeyen hâller (6.2.16.28–6.2.16.30). Sevkiyat ve ödeme çiftleri `03 §1.4.1`'in izinli çiftleridir; ödeme ekseninin Ödendi · Kısmen geri ödendi · Geri ödendi değerleri işlemleri değiştirmez, yalnız rozeti ve geri ödemeleri (K-826) değiştirir ve aynı satırda yazılır. Bir satırdaki işlem, kalemin tipi ve kaydı izin verdiği sürece açıktır; kalem düzeyindeki sınır 6.2.16.11 ve sonrasındadır. Kalem düzeyindeki işlemler — ayıp talebini yeniden açmak, geri ödeme IBAN'ını girmek ve düzeltmek — siparişin her durumunda 6.2.16.18–6.2.16.22'dedir. Rol bütün satırlarda Müşteri'dir — 6.2.16.25–6.2.16.27 hariç.

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.16.1 | Müşteri | Alındı + Bekliyor — havale | İki rozet; müşteriden beklenen: donmuş IBAN, ödenecek toplam, numara, son ödeme günü (5.16.4); kalemler kayıtsız; teslimat bölgesinde takip bilgisi yok | Siparişi bütünüyle iptal etmek → E-17 · Havale bilgisini görmek — IBAN'ı kopyalamak (5.16.14); kalem iptali, cayma, "sorun bildir" ve indirme sunulmaz (K-505) | `03 §1.11.1`, §1.11.13 · `02 §7.2.2` · K-505 |
| 6.2.16.2 | Müşteri | Alındı + Bekliyor — kart: 3D Secure dönüşünde sonuç gelmemiş ya da son sorgu yanıtsız | Müşteriden beklenen: kart ödemesinin beklendiği; sonuç gelince güncellenir (5.16.4, 5.16.17) | Siparişi bütünüyle iptal etmek → E-17 | `03 §1.11.1`, §2.5.1.2, §2.5.1.4 |
| 6.2.16.3 | Müşteri | İptal edildi + Başarısız | Kalemlerin iptal kaydı; kartta ödemenin gerçekleşmediği ve sepetin durduğu (5.16.4); iptal edilmiş siparişe geç gelen kart ödemesi ve geri ödenmesi geri ödemelerde (5.16.7) | Belgeleri okumak; işlem sunulmaz. Kendiliğinden iptal edilmiş sipariş üyenin listesinde yoktur, e-postadaki bağlantıyla açılır (5.16.17) | `03 §2.5.1.3`, §2.7.1 · `02 §3.17.8`, §6.2.16 |
| 6.2.16.4 | Müşteri | Alındı + Ödendi · Alındı + Kısmen geri ödendi · Alındı + Geri ödendi — fiziksel açık kalemi olmayan sipariş | Dijital kalemde teslim işareti ve indirme düğmesi; hizmet kaleminde teslim işareti beklenir; teslimat bölgesi yok (5.16.8); geri ödemeler (5.16.7) | Hizmet kalemini iptal etmek → E-17 · Hizmet kaleminden caymak → E-18 · Ayıp talebi açmak — dijital kalemde ve tamamlanmış hizmet kaleminde → E-19 · Dijital dosyayı indirmek (6.2.16.11–6.2.16.17) | `03 §1.4.1`, §1.11.3, §1.11.6, §1.11.9, §1.11.14 |
| 6.2.16.5 | Müşteri | Hazırlanıyor + Ödendi · Kısmen geri ödendi · Geri ödendi | Kalemler; teslimat bölgesi kargoya verilmeyi bekler — takip bilgisi yok (5.16.8) | Fiziksel kalemi iptal etmek → E-17 · Hizmet kalemini iptal etmek → E-17 · Hizmet kaleminden caymak → E-18 · Gecikme nedeniyle fesih — Z-11 geçmiş ve teslim tarihi girilmemiş açık fiziksel kalem varken → E-17 · Ayıp talebi açmak — dijitalde ve tamamlanmış hizmette → E-19 · Dijital dosyayı indirmek | `03 §1.11.2`, §1.11.3, §1.11.6, §1.11.8, §1.11.9, §1.11.14 |
| 6.2.16.6 | Müşteri | Kargoya verildi + Ödendi · Kısmen geri ödendi · Geri ödendi | Teslimat: kargo şirketi ve takip numarası, "Takip et" ya da araç beyanı (5.16.8) | Fiziksel kalemden caymak — mal yoldayken de → E-18 · Gecikme nedeniyle fesih → E-17 · Ayıp talebi açmak — fiziksel kalemde de → E-19 · hizmet ve dijital kalemin 6.2.16.5'teki işlemleri · "Takip et"; fiziksel kalem iptali sunulmaz — yol caymadır (`03 §3.3.1`) | `03 §1.11.3`, §1.11.5, §1.11.6, §1.11.8, §1.11.9, §1.11.14 |
| 6.2.16.7 | Müşteri | Teslim edilemedi + Ödendi · Kısmen geri ödendi · Geri ödendi | Teslimat: gönderinin firmaya döndüğü (5.16.8) | 6.2.16.6'nın işlemleri — Fiziksel kalemden caymak, Gecikme nedeniyle fesih, Ayıp talebi açmak; takip bağlantısı | `03 §1.11.5`, §1.11.8, §1.11.9 · `03 §2.5.3.4` |
| 6.2.16.8 | Müşteri | Teslim edildi + Ödendi · Kısmen geri ödendi · Geri ödendi | Teslim tarihi (5.16.8); kalemlerin teslim işareti ve kayıtları | Fiziksel kalemden caymak — teslim tarihinden Z-13 dolana kadar → E-18 · Hizmet kalemini iptal etmek — tamamlanmamışsa → E-17 · Hizmet kaleminden caymak — Z-14 içinde, tamamlanmamışsa → E-18 · Ayıp talebi açmak — Z-18 içinde → E-19 · Dijital dosyayı indirmek; fiziksel kalem iptali ve fesih sunulmaz — sipariş kargoya verilmiş ve fiziksel kalemlerin teslim tarihi girilmiştir (`03 §1.11.2`, §1.11.8) | `03 §1.11.2`, §1.11.3, §1.11.5, §1.11.6, §1.11.8, §1.11.9, §1.11.14 |
| 6.2.16.9 | Müşteri | İptal edildi + Ödendi · İptal edildi + Kısmen geri ödendi — geri ödemenin işlenmesi ya da kalanı bekleniyor | Kalemlerin iptal, çıkarma, fesih ya da cayma kaydı; gerçekleşmiş geri ödemeler (5.16.7); havale hattında IBAN gereken kalemde alan (5.16.12) | Geri ödeme IBAN'ını girmek · Girilmiş IBAN'ı düzeltmek — geri ödeme işlenene kadar; iptal, cayma ve "sorun bildir" sunulmaz — açık kalem yoktur ve hiçbir kalem teslim edilmemiştir | `03 §1.11.11`, §1.11.12, §1.4.1 — h notu |
| 6.2.16.10 | Müşteri | İptal edildi + Geri ödendi · İptal edildi + Kısmen geri ödendi — kalıcı son hâl: bekleyen geri ödeme yoktur; kısmen geri ödenmiş son hâl, gidiş kargosu geri ödenmeyen "gönderi teslim edilemedi — müşteri kaynaklı" iptalidir (`03 §1.4.1` h; `02 §7.2.9`) | 6.2.16.9; gerçekleşmiş geri ödemeler (5.16.7) | Belgeleri okumak; işlem sunulmaz | `03 §1.4.1` · `02 §7.2.9` |
| 6.2.16.11 | Müşteri | Fiziksel ya da hizmet kalemi — adedi birden büyük, bir kısmı kapanmış | Adet ve açık adet birlikte; her kayıt kapsadığı adetle, ardışık kayıtlar ayrı (5.16.5) | Açık adet için kalemin işlemleri sürer; seçilebilecek adet işleme açık adettir (5.17.4, 5.18.4) | `03 §1.7.4` · K-790, K-795 |
| 6.2.16.12 | Müşteri | Kalem kapanmış — iptal kaydı · çıkarma kaydı · gecikme feshi | Kaydın adı, tarihi, adedi (5.16.5) | Kalemde işlem sunulmaz — IBAN alanı ve bekleyen geri ödeme hariç (6.2.16.18–6.2.16.20) | `03 §1.7.1.2`–§1.7.1.4 |
| 6.2.16.13 | Müşteri | Fiziksel kalem — cayma beyanı | Beyanın tarihi, adedi ve beyana yazılan iade adresi — adres sonradan değişmez (5.16.5) | Kalan açık adette caymak — pencere içinde · cayma beyanı taşımayan adette ayıp talebi | `03 §1.7.1.5`, §1.11.5, §1.11.9 · `02 §3.1.7` · K-665 |
| 6.2.16.14 | Müşteri | Fiziksel kalem — iade teslim alma · iade reddi · "mal dönmedi" kapanışı | Kaydın adı ve tarihi; retta sebebi ve malın teslimat adresine firmanın bedeliyle geri gönderileceği (5.16.5) | Kalemde işlem sunulmaz — IBAN alanı ve bekleyen geri ödeme hariç (6.2.16.18–6.2.16.20); reddine itiraz iletişim formundandır (5.10.9) | `03 §1.7.1.6`–§1.7.1.8 · K-657 |
| 6.2.16.15 | Müşteri | Kalemin cayma istisnası — mutlak · koşullu | İstisna ve sebebi; koşullu sebepte koşul (5.16.5) | Mutlakta Fiziksel kalemden caymak sunulmaz; koşulluda açıktır ve E-18 koşulu yazar | `03 §1.11.5`, §3.3.3 · `02 §7.3.4` |
| 6.2.16.16 | Müşteri | Dijital kalem — ödeme onaylı, hak var · hak dolmuş · havalede ödeme bekleniyor | İndirme düğmesi · hak dolunca düğmenin yerinde mesaj · havalede indirme "ödendi" işaretiyle açılır (5.16.13) | Dijital dosyayı indirmek — hak varken; iptal ve cayma yoktur | `03 §1.11.4`, §1.11.7, §1.11.14 · `02 §3.12.1`, §3.12.6 |
| 6.2.16.17 | Müşteri | Hizmet kalemi — "tamamlandı" işaretinden önce · sonra | Önce teslim işareti beklenir; sonra teslim işareti ve tarihi (5.16.5) | Önce: Hizmet kalemini iptal etmek, Hizmet kaleminden caymak — Z-14 içinde; sonra: Ayıp talebi açmak | `03 §1.11.3`, §1.11.6, §1.11.9 · K-673 |
| 6.2.16.18 | Müşteri | Havale hattı — IBAN isteği açık ("IBAN bekleniyor") | Kalemin satırında IBAN alanı ve istenme sebebi; müşteriden beklenen bölgesinde sayı — geç gelen ödemenin geri ödemesinde alan bu bölgenin içinde, kalem satırı olmadan (5.16.4, 5.16.12; K-1075) | Geri ödeme IBAN'ını girmek — birincil düğme | `03 §1.11.11`, §7.1.29–§7.1.34 · K-690, K-1075 |
| 6.2.16.19 | Müşteri | Havale hattı — IBAN girildi, geri ödeme işlenmedi | Alan girilen IBAN'la (5.16.12) | Girilmiş IBAN'ı düzeltmek; işlenince alan kalkar | `03 §1.11.12` |
| 6.2.16.20 | Müşteri | Kart hattı — kart iadesi gerçekleşmedi ve firma havale yolunu açtı | Alan önce kart iadesinin gerçekleşmediğini söyler; IBAN girmek müşterinin seçimidir (5.16.12) | Geri ödeme IBAN'ını girmek — isteğe bağlı; kart iadesinin yeniden denemesi IBAN girilmeden gerçekleşirse alan kapanır (`03 §8.3.3.5`) | `03 §1.11.11`, §2.8.4.3, §8.3.3.5 · K-569 |
| 6.2.16.21 | Müşteri | Ayıp talebi Açık | Talebin rozeti ve açılış tarihi; "sorun bildir"in yerinde talebin durumu (5.16.5) | Talepte işlem sunulmaz — ek bilgi firmanın e-postasına | `03 §2.9.3` · K-676 |
| 6.2.16.22 | Müşteri | Ayıp talebi Çözüldü — Z-18 içinde | Rozet ve tarihler | Ayıp talebini yeniden açmak → E-19 | `03 §1.11.10` · K-681 |
| 6.2.16.23 | Müşteri | Ayıp talebi Çözüldü ya da talep yok — Z-18 dolmuş | Rozet ve tarihler | Yeniden açma ve "sorun bildir" sunulmaz; yol iletişim formudur (5.19.10) | `03 §4.1.21`, §5.1.4 |
| 6.2.16.24 | Müşteri | Fiziksel kalem — teslim tarihi girilmemiş | Teslim işareti yok | Caymak açık — mal yoldayken de · Ayıp talebi açmak — sipariş Kargoya verildi'ye geçtiği andan açık, Z-18 işlemez (5.19.3, 5.19.10) | `03 §1.11.5`, §1.11.9 · K-830 |
| 6.2.16.25 | Üye · Misafir alıcı | Her durum | Aynı sayfa; fark girişin yoludur (5.16.18) | Aynı | `02 §3.22.3` |
| 6.2.16.26 | Müşteri — hesabı silinmiş ya da e-postası değişmiş | Her durum | Aynı sayfa, misafir yolundan ya da e-postadaki bağlantıyla (5.16.18) | Aynı | `03 §2.6.6`, §9.4.3 |
| 6.2.16.27 | Ziyaretçi | Hâl: geçersiz erişim anahtarı · kişisel verileri imha edilmiş sipariş | E-06; siparişin varlığı açığa çıkmaz (5.16.20) | E-06'nın dönüşleri | `02 §3.22.5` · `03 §6.2.4.2` |
| 6.2.16.28 | Müşteri | Hâl: işlemin ekranındayken sipariş değişti | Onay uygulanmaz; sebep ve güncel hâl (5.16.15) | Güncel hâle göre | `02 §3.31.2` |
| 6.2.16.29 | Müşteri | Hâl: satış kapalı · ürün Arşiv'e alındı | Sayfa etkilenmez (5.16.18) | Durumun satırındakiler | `03 §1.10.8` · `02 §3.23.1` |
| 6.2.16.30 | Müşteri | Hâl: sipariş e-postası ulaşmadı · e-posta altyapısı kesik | Sayfa etkilenmez; her bilgiyi taşır (5.16.19) | Durumun satırındakiler | `03 §2.6.5`, §10.1.2.1 |

**6.2.17 E-17 — İptal ve gecikme feshi ekranı.** Ekranın üç işlemi siparişin durumuna göre açılır; kart ve havale hattı yalnız geri ödemede ve IBAN alanında ayrılır (5.17.13). Misafir alıcı ile üye arasında fark yoktur.

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.17.1 | Müşteri | Alındı + Bekliyor — Siparişi bütünüyle iptal etmek | Bütün kalemler salt okunur; geri ödeme satırı ve IBAN yok (5.17.4, 5.17.5) | "Siparişi iptal et" · "Vazgeç" (5.17.6) | `03 §1.11.1`, §2.7.1 |
| 6.2.17.2 | Müşteri | Ödenmiş sipariş — fiziksel kalemde Kargoya verildi'den, hizmet kaleminde "tamamlandı" işaretinden önce — kart hattı: Fiziksel kalemi iptal etmek · Hizmet kalemini iptal etmek | Seçilebilir kalemler, adet alanı; geri ödeme karta, Z-17; seçim kargoya verilmemiş bütün fiziksel adetleri kapsıyorsa kargo ücreti (5.17.4, 5.17.5) | Kalem ve adet seçmek · "Seçilen ürünleri iptal et" · "Vazgeç" | `03 §1.11.2`, §1.11.3 · K-789 |
| 6.2.17.3 | Müşteri | 6.2.17.2'nin durumları — havale hattı: kalem iptali | 6.2.17.2; IBAN alanı zorunlu ve boş (5.17.5) | 6.2.17.2 ve Geri ödeme IBAN'ını girmek | `03 §1.11.2`, §1.11.3, §1.11.11 |
| 6.2.17.4 | Müşteri | Hazırlanıyor · Kargoya verildi · Teslim edilemedi — Gecikme nedeniyle fesih — kart | Kapsam salt okunur: teslim edilmemiş fiziksel kalemlerin işleme açık adetleri; kargo ücreti her durumda; adet alanı yok (5.17.4, 5.17.5) | "Gecikme nedeniyle feshet" · "Vazgeç" | `03 §1.11.8`, §2.7.7 · K-796 |
| 6.2.17.5 | Müşteri | Gecikme feshi — havale | 6.2.17.4; IBAN alanı zorunlu | 6.2.17.4 ve Geri ödeme IBAN'ını girmek | `03 §1.11.8`, §1.11.11 |
| 6.2.17.6 | Müşteri | Hâl: işlem o arada kapandı — sipariş kargoya verildi, kalem tamamlandı ya da başka bir işlemle kapandı | Onay uygulanmaz; sebep ve E-16'nın güncel hâli (5.17.11) | → E-16 | `02 §3.31.2` |
| 6.2.17.7 | Müşteri | Hâl: onay sonuçsuz kaldı | "İşlem yapılmadı" denmez; E-16'ya, sonucu görmeye (5.17.14) | → E-16 | K-745 |

**6.2.18 E-18 — Cayma beyanı ekranı.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.18.1 | Müşteri | Kargoya verildi · Teslim edilemedi — fiziksel kalem teslim işaretsiz | Kalem seçimi ve adet; iade bilgisi — kargonun teslim alınmayan malı firmaya döndürdüğüyle (K-838); geri ödemenin süresi beyandan (5.18.4–5.18.6) | Kalem ve adet seçmek · "Cayma beyanını gönder" · "Vazgeç" | `03 §1.11.5`, §2.8.1.2, §2.10.3 · `02 §7.4.1` · K-838 |
| 6.2.18.2 | Müşteri | Teslim edildi — fiziksel kalem, teslim tarihinden Z-13 içinde | 6.2.18.1; geri ödemenin süresi malın firmaya ulaşmasından (5.18.6) | 6.2.18.1 | `03 §1.11.5` · `02 §7.4.1` |
| 6.2.18.3 | Müşteri | Ödenmiş sipariş — hizmet kalemi, tamamlanmamış ve Z-14 içinde | İade bilgisi yok; kısmen ifa edilmişte cayılan adetlerin bedelinin tamamı (5.18.5, 5.18.6) | 6.2.18.1 | `03 §1.11.6`, §2.8.2.2 · K-792 |
| 6.2.18.4 | Müşteri | Kalemin koşullu istisnası | Satırda kaynağın koşulu (5.18.4) | Seçmek açık | `02 §7.3.4` · K-509 |
| 6.2.18.5 | Müşteri | Havale hattı | IBAN alanı zorunlu ve boş (5.18.6) | Geri ödeme IBAN'ını girmek | `03 §1.11.11` |
| 6.2.18.6 | Müşteri | Seçim kargoyla gönderilen fiziksel kalemlerin bütün adetlerini — önceki beyanlarla birlikte — kapsıyor | Kargo ücretinin de geri ödeneceği (5.18.6) | 6.2.18.1 | `02 §7.4.6` · K-789 |
| 6.2.18.7 | Müşteri | Mutlak istisna · dijital kalem · tamamlanmış hizmet · penceresi geçmiş kalem | Listede yer almaz (5.18.4); yol iletişim formudur (5.18.14) | Sunulmaz | `03 §1.11.7`, §3.3.3–§3.3.6, §3.3.32 |
| 6.2.18.8 | Müşteri | Hâl: pencere ya da hak o arada kapandı | Onay uygulanmaz; sebep (5.18.11) | → E-16 | `03 §3.3.12` |

**6.2.19 E-19 — Ayıp talebi ekranı.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.19.1 | Müşteri | Yeni talep — fiziksel kalem, sipariş Kargoya verildi'ye geçmiş; kalemde talep yok | Kalem, ayıplı adet (varsayılan bir), açıklama, iade adresi, aydınlatma bağlantısı (5.19.3) | Göndermek · "Vazgeç" (5.19.6, 5.19.8) | `03 §1.11.9`, §2.9.2 · K-793 |
| 6.2.19.2 | Müşteri | Yeni talep — dijital kalem ödeme onayından, hizmet kalemi "tamamlandı" işaretinden sonra | 6.2.19.1; iade adresi satırı yok (5.19.10) | 6.2.19.1 | `03 §1.11.9` |
| 6.2.19.3 | Müşteri | Ayıp talebi Çözüldü — Z-18 içinde | Talebin kalemi, adedi, ilk açıklaması, tarihi ve rozeti; açıklama alanı yok (5.19.4) | Yeniden açmak · "Vazgeç" (5.19.7) | `03 §1.11.10`, §2.9.6 · K-783 |
| 6.2.19.4 | Müşteri | Ayıp talebi Açık · Z-18 dolmuş | Ekrana gidilmez — sipariş sayfası düğmeyi sunmaz (5.19.10) | — | K-676 · `03 §4.1.21` |

**6.2.20 E-20 — Kayıt ekranı.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.20.1 | Ziyaretçi | Hâl: veri toplayan girişlerin kapısı açık; Google uygulaması tanımlı | "Google ile giriş", form, aydınlatma bağlantısı (5.20.3) | Kaydolmak · "Google ile giriş" (5.20.6, 5.20.8) | `03 §9.1.1`, §9.1.2 |
| 6.2.20.2 | Ziyaretçi | Hâl: kayıt gönderildi — doğrulanmamış kayıt | Gönderim sonrası hâli, son gün (5.20.4) | Bağlantıyı yeniden istemek (5.20.7) | `03 §9.1.3` · K-779 |
| 6.2.20.3 | Ziyaretçi | Hâl: e-posta bir müşteri hesabına ya da bekleyen kayda ait | Alan mesajı ve "Giriş yap" bağlantısı (5.20.9) | Giriş → E-22 | `02 §3.13.11` · `03 §3.4.3` |
| 6.2.20.4 | Ziyaretçi | Hâl: L-3 ya da L-9 aşıldı | Nötr limit mesajı (5.20.7, 5.20.9) | Engel kalkınca | `03 §3.4.11`, §3.4.14 |
| 6.2.20.5 | Ziyaretçi | Hâl: veri toplayan girişlerin kapısı kapalı | Form kapalı; Google ile yeni hesap açılmaz (5.20.10) | Giriş — mevcut hesaplar | `03 §3.4.12` |
| 6.2.20.6 | Ziyaretçi | Hâl: Google uygulaması tanımlı değil | "Google ile giriş" görünmez (5.20.11) | Kaydolmak | `03 §10.1.3.3` |
| 6.2.20.7 | Ziyaretçi | Hâl: Google e-postayı doğrulanmamış verdi | Formun başında yönlendirme mesajı (5.20.8) | Kaydolmak | `03 §9.1.7` · K-779 |

**6.2.21 E-21 — Doğrulama bağlantısının iniş ekranı.** Ekran oturumdan bağımsızdır; her hâlin tek sonraki adımı vardır (5.21.11). Geçerli bağlantıda doğrulama ekrandaki tek düğmeyle olur (K-904).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.21.1 | Kullanıcı | Hâl: kayıt bağlantısı Z-1 içinde ve kullanılmamış — kaç kez açıldığına bakılmaz | Doğrulama adımı; düğmeden sonra kayıt doğrulandı (5.21.3) | Doğrulamak — tek düğme; sonra giriş → E-22 | `03 §9.1.4` · K-780, K-904 |
| 6.2.21.2 | Kullanıcı | Hâl: kayıt bağlantısının süresi dolmuş · tanınmayan bağlantı | 5.21.4 | Kayıt → E-20 | `03 §9.1.5` |
| 6.2.21.3 | Kullanıcı | Hâl: kayıt bağlantısının yerine yenisi gönderilmiş | 5.21.5 | Giriş → E-22 | K-659, K-780 |
| 6.2.21.4 | Kullanıcı | Hâl: kayıt bağlantısı kullanılmış | 5.21.6 | Giriş → E-22 | K-780 |
| 6.2.21.5 | Kullanıcı · Üye | Hâl: yeni e-posta bağlantısı geçerli ve kullanılmamış — kaç kez açıldığına bakılmaz | Doğrulama adımı; düğmeden sonra yeni e-posta adresi doğrulandı (5.21.7) | Doğrulamak — tek düğme; sonra oturum açıksa E-25, değilse E-22 | `03 §9.3.5` · K-904 |
| 6.2.21.6 | Kullanıcı · Üye | Hâl: yeni e-posta bağlantısı geçersiz | 5.21.8 | 6.2.21.5'in bağlantısı | K-734, K-780 |
| 6.2.21.7 | Kullanıcı | Hâl: Google girişinin teyit bağlantısı geçerli ve kullanılmamış — kaç kez açıldığına bakılmaz | Onay adımı; düğmeden sonra Google girişinin bağlandığı (5.21.14) | Onaylamak — tek düğme; sonra giriş → E-22 | `03 §3.4.18` · K-904, K-1281 |
| 6.2.21.8 | Kullanıcı | Hâl: Google girişinin teyit bağlantısı geçersiz | 5.21.15 | Giriş → E-22 | K-1281 |

**6.2.22 E-22 — Müşteri girişi.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.22.1 | Ziyaretçi · Üye | Hâl: oturum yok | Form, "Google ile giriş" — tanımlıysa (5.22.3) | Girmek · Google ile girmek · "şifremi unuttum" → E-23 · kayıt → E-20 (5.22.5, 5.22.6) | `03 §9.2.1`, §9.2.2 |
| 6.2.22.2 | Ziyaretçi | Hâl: e-posta ya da şifre yanlış | Formun başında tek mesaj (5.22.7) | Yeniden denemek | `02 §8.1.4` · K-779 |
| 6.2.22.3 | Ziyaretçi | Hâl: L-1 aşıldı | Nötr limit mesajı; hesap kilitlenmez (5.22.7) | "şifremi unuttum"; tanınan tarayıcı engellenmez | `03 §6.1.1.1`, §6.1.3.2 |
| 6.2.22.4 | Ziyaretçi | Hâl: doğrulanmamış hesap, e-posta ve şifre doğru | Doğrulamanın beklendiği (5.22.8) | Bağlantıyı yeniden istemek — L-9 | `03 §3.4.2` · K-659, K-779 |
| 6.2.22.5 | Ziyaretçi | Hâl: veri toplayan girişlerin kapısı kapalı | "Google ile giriş" görünür; yeni hesap açacak girişte formun başında mesaj (5.22.10) | Mevcut hesapla girmek | `03 §3.4.12` |
| 6.2.22.6 | Ziyaretçi | Hâl: Google tanımlı değil ya da erişilemiyor | Düğme görünmez ya da giriş tamamlanmaz; giriş ekranı formun başında Google ile girişin tamamlanmadığını söyler (5.22.11) | Şifreyle girmek · "şifremi unuttum" | `03 §10.1.3` |
| 6.2.22.7 | Müşteri | Hâl: ödeme adımından gelindi · oturum kendiliğinden kapandı | Dönüş ödeme adımına, yazılanlar durur; kapanan oturumda mesaj (5.22.12) | Girmek → E-13 ya da istenen ekran | K-758, K-768 |
| 6.2.22.8 | Ziyaretçi | Hâl: Google ile dönüldü, Google adres için yetkili değil ve eşleşen hesap Google'a bağlı değil | Formun başında teyit bağlantısının gönderildiği mesajı (5.22.15) | Şifreyle girmek · "şifremi unuttum" · Google ile yeniden girmek (onaydan sonra) | `03 §3.4.18` · K-1281 |

**6.2.23 E-23 — Şifre sıfırlama ekranları.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.23.1 | Kullanıcı | İsteme adımı | E-posta alanı — hesap ekranından gelindiyse ön dolu (5.23.3) | Bağlantıyı istemek (5.23.5) | `03 §9.2.4` |
| 6.2.23.2 | Kullanıcı | Hâl: istek gönderildi | Kaynağın nötr metni (5.23.3) | — | `02 §3.13.11` |
| 6.2.23.3 | Kullanıcı | Hâl: L-2 aşıldı | Nötr limit mesajı (5.23.5) | Engel kalkınca | `03 §6.1.1.2` |
| 6.2.23.4 | Kullanıcı | Kurma adımı — geçerli bağlantı; hesapta şifre var ya da yok | Yeni şifre alanı; şifresiz hesapta başlık şifre belirlemedir (5.23.4) | Yeni şifreyi kurmak (5.23.6) | `03 §9.2.5`, §3.4.8 |
| 6.2.23.5 | Kullanıcı | Hâl: şifre kuruldu | Kurulduğu, oturumların kapandığı; giriş bağlantısı (5.23.4) | Giriş → E-22 | `03 §9.2.5` |
| 6.2.23.6 | Kullanıcı | Hâl: bağlantı kullanılmış ya da Z-2 dolmuş | Geçersizliği; isteme adımına götürür (5.23.8) | Yeni istek — L-2 içinde | `03 §3.4.5` |

**6.2.24 E-24 — Yeniden doğrulama ekranı.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.24.1 | Üye | Hâl: hesapta şifre var | İşlemin adı, şifre alanı (5.24.3) | Doğrulamak · "Vazgeç" (5.24.5) | `03 §9.2.6` |
| 6.2.24.2 | Üye | Hâl: şifresiz, Google girişli hesap | Google ile doğrulama düğmesi (5.24.3) | Google ile doğrulamak (3.3.37) | `02 §3.13.13` |
| 6.2.24.3 | Üye | Hâl: şifreli ve Google girişli hesap | İki yol (5.24.3) | İkisi | `02 §3.13.13` |
| 6.2.24.4 | Üye | Hâl: L-1 aşıldı | Nötr limit mesajı; işlem yapılmaz (5.24.6) | Google ile doğrulamak — varsa | `03 §3.4.17` |
| 6.2.24.5 | Üye | Hâl: şifresiz hesap, Google'a ulaşılamıyor ya da Google ile doğrulama tutmadı | Sebep ve şifre belirlemenin yolu; tutmayan doğrulamada Google'da yeniden giriş yapıp tekrar denemenin yolu (5.24.7) | Google ile doğrulamak — tutmayan doğrulamada · "Vazgeç" → E-25, oradan şifre belirleme → E-23 (3.3.36) | `03 §10.1.3.2` · `05 §6.1.5` · K-968 |

**6.2.25 E-25 — Hesap — profil ve güvenlik.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.25.1 | Üye | Hâl: şifreli hesap | Beş bölüm; giriş yolları (5.25.3–5.25.7) | Adı değiştirmek · şifre ve e-posta değiştirmek → E-24 · hesabı silmek → E-24 (5.25.9–5.25.13) | `03 §9.3.1`, §9.3.3, §9.3.4, §9.4.1 |
| 6.2.25.2 | Üye | Hâl: şifresiz Google hesabı · ikisi birden | Şifre bölümünde şifre belirlemenin yolu ya da şifre değiştirme; giriş yolları buna göre (5.25.5, 5.25.6) | Şifre belirleme → E-23 (3.3.36) | `02 §3.13.10` · K-733 |
| 6.2.25.3 | Üye | Hâl: bekleyen e-posta değişikliği | Yeni adres, son gün, yeniden isteme düğmesi (5.25.4) | E-postayı değiştirmek — bekleyenin yerine geçer · bağlantıyı yeniden istemek — L-9 | `03 §9.3.4` · K-734 |
| 6.2.25.4 | Üye | Hâl: geri alma bağlantısı açık (Z-45) | E-posta değiştirme ve hesabı sil kapalı; sebep ve bitiş tarihi (5.25.4, 5.25.7) | Adı ve şifreyi değiştirmek | `02 §3.13.14`, §3.15.6 · K-779 |
| 6.2.25.5 | Üye | Hâl: yeni adres doğrulanmış başka bir müşteri hesabının | Alan mesajı; değişiklik başlamaz (5.25.11) | Başka adres | K-786, K-1134 |
| 6.2.25.6 | Üye | Hâl: şifresiz hesap, Google'a ulaşılamıyor | Üç işlem yapılamaz (5.25.16) | Adı değiştirmek · şifre belirleme | `03 §10.1.3.2` |
| 6.2.25.7 | Kullanıcı | Hâl: hesap silindi | Sonuç hâli — bir kez; oturum kapalı (5.25.13) | Çerçevenin geçişleri | `03 §9.4.2` · K-781 |

**6.2.26 E-26 — Adres defteri.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.26.1 | Üye | Hâl: kayıtlı adres var | Kayıtlar (5.26.3); telefonu olmayan ve teslimat dışı ildeki kayıt defterde durur (5.26.5) | Eklemek · düzenlemek · silmek (5.26.6) | `03 §9.3.2` |
| 6.2.26.2 | Üye | Hâl: kayıtlı adres yok | Boş hâl satırı (5.26.9) | Adres eklemek | K-765 |

**6.2.27 E-27 — Sipariş geçmişi.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.27.1 | Üye | Siparişin iki ekseninin bütün değerleri | Satır ve iki rozet (5.27.4, 5.27.9) | Satır → E-16 | `03 §2.6.1` · K-777, K-784 |
| 6.2.27.2 | Üye | İptal edildi + Başarısız — kendiliğinden iptal edilmiş ödenmemiş sipariş · hâl: firmanın e-postasını düzelttiği misafir siparişi | Listede görünmez (5.27.5) | — | `02 §3.17.8`, §3.13.3 |
| 6.2.27.3 | Üye | Hâl: sipariş yok | Boş hâl satırı (5.27.10) | Ürünlere dönüş | K-765 |

**6.2.28 E-28 — E-posta değişikliğini geri alma ekranı.** Ekran oturumdan bağımsızdır (5.28.8).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.2.28.1 | Kullanıcı | Hâl: bağlantı Z-45 içinde ve kullanılmamış — kaç kez açıldığına bakılmaz | Geri alma adımı; düğmeden sonra geri alındı (5.28.3) | Değişikliği geri almak — tek düğme; sonra yeni şifre e-postadaki bağlantıyla → E-23 | `03 §9.3.6` · K-782, K-839 |
| 6.2.28.2 | Kullanıcı | Hâl: süresi dolmuş ya da kullanılmış | Bağlantı geçersiz; kullanılmışta geri almanın yapıldığı (5.28.4) | Çerçeve — İletişim | `03 §6.2.5.3` · K-782 |
| 6.2.28.3 | Kullanıcı | Hâl: geri alma düğmesine basıldı, eski adres o arada doğrulanmış başka bir hesabın adresi oldu | Geri alma uygulanmadı; adresin başka bir hesaba ait olduğu; firmaya İletişim'den ulaşılabileceği (5.28.3) | Çerçeve — İletişim | `02 §3.13.14` · K-1080, K-1210 |

*Kaynak: `02 §3.1.6`, §3.7, §3.13, §3.16, §3.20.1, §3.22, §3.27.25, §3.32, §3.33, §5, §7 · K-1209, K-1210 · `03 §1.4`, §1.7, §1.10.8, §1.11.1–§1.11.14, §2, §3.2–§3.4, §6.1, §9, §10.1 · `10 §2` KP-1…KP-38 · K-732, K-744, K-748, K-753…K-758, K-765, K-770…K-796 (müşteri ekranlarının kararları), K-826, K-828, K-829, K-904 (Aşama 4 — Teknik Mimari workshop'unun 2. oturumu), K-968, K-1281 (Aşama 4 — Teknik Mimari'nin kalite döngüsü, `05 §6.1.5`).*

### 6.3 Panel

Panel tek roldür; rol sütunu Yönetici'dir — panel girişi dahil —, davet, sıfırlama ve e-postadaki bağlantıyla açılan adımlarda Kullanıcı'dır (6.1.3).

**6.3.1 E-29 — Panel girişi ve şifre sıfırlama.** Satış kapısı ve kurulumun durumu ekranı etkilemez (9.1.12).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.1.1 | Yönetici | Giriş adımı — hâl: oturum yok | Form ve sıfırlama bağlantısı (9.1.3) | Girmek → E-31 ya da istenen ekran (9.1.7) | `03 §9.2.7` |
| 6.3.1.2 | Yönetici | Hâl: e-posta ya da şifre hatalı · L-1 aşıldı | K-779'un metni ya da nötr limit mesajı; hesap kilitlenmez (9.1.8) | Yeniden denemek — L-1 aşılmışsa engel kalkınca · tanınan tarayıcıdan girmek · sıfırlama | `03 §6.1.1.1`, §6.1.2.3 · K-779 |
| 6.3.1.3 | Yönetici | Hâl: oturum kendiliğinden kapandı | Oturumun kapandığını söyleyen mesaj (9.1.12) | Girmek → istenen ekran | K-768 |
| 6.3.1.4 | Kullanıcı | Sıfırlama isteği — gönderildi · L-2 aşıldı | Nötr metin ya da nötr limit mesajı (9.1.4, 9.1.9) | Bağlantıyı istemek — L-2 aşılmışsa engel kalkınca | `03 §9.2.8`, §6.1.1.2 |
| 6.3.1.5 | Kullanıcı | Yeni şifre adımı — geçerli bağlantı · kullanılmış ya da Z-2 dolmuş | Alan ve kurma düğmesi; geçersizde sıfırlama isteğine götürür (9.1.5, 9.1.12) | Yeni şifreyi kurmak · yeni istek | `03 §9.2.5`, §3.4.5 |

**6.3.2 E-30 — Yönetici daveti kabul ekranı.** Hâli davetin geçerliliği belirler (`03 §1.10.7`).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.2.1 | Kullanıcı | Hâl: geçerli davet | Davetin adresi salt okunur, ad ve şifre (9.2.3) | Hesabı açmak → E-29 (9.2.6; 3.4.18) | `03 §8.8.2` · K-807 |
| 6.3.2.2 | Kullanıcı | Hâl: kullanılmış · Z-3 dolmuş · geri çekilmiş · yeni davetle, gönderenin kaldırılmasıyla ya da kabuldeki adres çakışmasıyla geçersizleşmiş | Süresi dolmuş davetin mesajı — sebep ayırt edilmez; altında panel girişinin bağlantısı (9.2.4) | Panel girişi → E-29 | `03 §3.5.4.12`, §8.8.4 · K-799, K-1085 |

**6.3.3 E-31 — Panel ana sayfası.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.3.1 | Yönetici | Hâl: ilk kurulum — satış kapalı, kurulum eksik | Uyarılarda satışın kapalı olduğu ve koşullar; kurulum kontrol listesi; sayaçlar sıfır; "Müşteriden beklenenler" yok (9.3.10) | Uyarı ve madde → ayar ekranı (3.4.3, 3.4.4) · sayaç → boş liste (3.4.2) | `02 §10.8.1`, §10.8.2 · K-750 |
| 6.3.3.2 | Yönetici | Hâl: satış açık, kurulum tamam | Uyarı yoksa ilk görülen sayaçlar (9.3.2); kontrol listesi yok | Sayaç → E-36 ya da E-38 · "IBAN bekleniyor" satırı → E-37 (9.3.8) | `02 §10.6.1` |
| 6.3.3.3 | Yönetici | Hâl: satış kapalı — geçici kapatma | Uyarı satırı geçici kapatmayı söyler; kontrol listesi tamamsa görünmez (9.3.11) | Uyarı → E-44 | `02 §3.1.6` · K-799 |
| 6.3.3.4 | Yönetici | Hâl: satış kapalı — koşul karşılanmıyor | Uyarı koşulun adıyla; eksik madde kontrol listesinde (9.3.4, 9.3.11) | Uyarı ve madde → koşulun ekranı | `02 §3.1.5` · K-750, K-752 |
| 6.3.3.5 | Yönetici | Hâl: kanal uyarısı · "firma bildirimleri ulaşmıyor" · "e-posta ulaşmadı" işaretli sipariş · kart iadesi gerçekleşmedi · kart iadesinin sonucu bekleniyor (K-940) | Uyarı satırları K-799'un sırasıyla (9.3.3); koşul kalkınca kalkar (9.3.12) | Kanal uyarısı geçiş taşımaz; ötekiler → E-44 ya da E-36'nın süzülmüş hâli (3.4.3) | K-760, K-761, K-769, K-799 |
| 6.3.3.6 | Yönetici | Hâl: "IBAN bekleniyor" kalemi var · yok | Liste — ilk on satır, kalan süreye göre (9.3.6) · bölüm görünmez | Satır → E-37 · "Tümünü gör" → E-36 (3.4.5) | K-750, K-802 |
| 6.3.3.7 | Yönetici | Hâl: sitenin kesintisinden dönüş | Sayaçlar mevcut durumlardan hesaplanır (9.3.12) | 6.3.3.2 | `03 §10.3.5` |

**6.3.4 E-32 — Ürün listesi.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.4.1 | Yönetici | Ürünlerin Taslak · Yayında · Arşiv'i | Satırda yayın durumu rozeti ve stok durumu; bütün varyantları tükenmiş fiziksel ürün "Tükendi" (9.4.3, 9.4.8) | Aramak · yayın durumuna göre süzmek · satır ve "Yeni ürün" → E-33 (9.4.5, 9.4.6) | `02 §5.1`, §3.6.4 · K-737, K-802 |
| 6.3.4.2 | Yönetici | Hâl: ürün yok · sonuç boş | Boş hâl satırı (9.4.9) | "Yeni ürün" · süzgeci kaldırmak | K-765 |

**6.3.5 E-33 — Ürün formu.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.5.1 | Yönetici | Hâl: yeni ürün, kaydedilmemiş | Boş form; KDV varsayılanla, stok kodu boş bırakılırsa ad girilmişse kayıtta sistemin önerisiyle yazılır — ad boşken öneri gelmez (9.5.23; K-1635) | Kaydetmek — Taslak doğar (9.5.12) | `03 §8.1.1` · K-801, K-885 |
| 6.3.5.2 | Yönetici | Taslak | Yan sütun: rozet ve kapının koşulları (9.5.10) | Kaydetmek · "Önizle" → E-04 bandla · Yayına almak — kapı · Arşive almak · Kalıcı silmek (9.5.13–9.5.16, 9.5.22) | `03 §1.8.1`, §8.1.7–§8.1.9 |
| 6.3.5.3 | Yönetici | Yayında | 6.3.5.2; adres sabitlenmiş (9.5.10) | Kaydetmek — kapıyı bozan kayıt engellenir · "Sitede gör" → E-04 · Taslağa almak · Arşive almak · Kalıcı silmek — son Yayında varyant engeliyle (9.5.12, 9.5.14, 9.5.15) | `03 §1.8.2` · K-799 |
| 6.3.5.4 | Yönetici | Arşiv | 6.3.5.2 | Kaydetmek · "Sitede gör" → E-05 · Yayına almak — kapı · Taslağa almak · Kalıcı silmek (9.5.22; K-827) | `03 §1.8.1` · K-827 |
| 6.3.5.5 | Yönetici | Varyantın Taslak · Yayında · Arşiv'i | Varyant tablosunda rozet (9.5.5) | Varyantın kendi satırından geçişler ve silme — yayındaki ürünün son Yayında varyantında engel (9.5.14, 9.5.15) | `03 §1.8.2` · K-674 |
| 6.3.5.6 | Yönetici | Hâl: tip — fiziksel · dijital · hizmet | Fizikselde stok, zorunlu üretim yeri, kargoya verme süresi; dijitalde dosya ve isteğe bağlı üretim yeri, stok yok; hizmette ifa süresi ve kontenjan (9.5.22) | Tipin alanları | `02 §3.2.2`, §3.6.2, §3.8.5 |
| 6.3.5.7 | Yönetici | Hâl: ödemesi beklenen sipariş varyantın adedini ayırmış | Stok ya da kontenjanın yanında ayrılmış adet ve siparişler (9.5.5) | Sipariş → E-37 (3.4.19); stok ayrılmış adedin altına inmez (9.5.18) | `02 §3.6.7` · K-653 |
| 6.3.5.8 | Yönetici | Hâl: indirim başlamadı · sürüyor · bitti | Satır metni (9.5.8) | İndirimi düzenlemek | `03 §1.10.1` |
| 6.3.5.9 | Yönetici | Hâl: dijital üründe dosyasız yayındaki varyant | İşaret (9.5.9) | Dosya yüklemek; dosyasız bırakan silme engellenir (9.5.19) | `02 §3.7.4` · K-799 |

**6.3.6 E-34 — Kategori ağacı.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.6.1 | Yönetici | Hâl: kategori var — yayında ürünü olan ya da olmayan | Ağaç, alfabetik; yayında ürünü yoksa menüde görünmediğini söyleyen satır (9.6.3, 9.6.9) | Eklemek · yeniden adlandırmak · taşımak · silmek — üçüncü seviyede alt kategori yok (9.6.5–9.6.7) | `03 §8.1.14` · K-805 |
| 6.3.6.2 | Yönetici | Hâl: kategoride ürün ya da alt kategori var | Silme engeli, sayılarla (9.6.7) | Taşımak | `02 §3.4.5` · K-799 |
| 6.3.6.3 | Yönetici | Hâl: kategori yok | Boş hâl satırı (9.6.10) | "Yeni kategori" | K-765 |

**6.3.7 E-35 — Kuponlar.** Kuponun durum makinesi yoktur; geçerlilik hâli satır metnidir (`03 §1.10.2`).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.7.1 | Yönetici | Hâl: başlamadı · geçerli · süresi doldu · hakkı doldu | Satırda hâl ve kullanım (9.7.3) | Düzenlemek — her hâlde; bitiş ileri alınır ya da adet artırılırsa yeniden geçerli (9.7.9) | `03 §8.1.12`, §8.1.13 · K-806 |
| 6.3.7.2 | Yönetici | Hâl: kullanılmış ya da ayrılmış hak var | Formda salt okunur sayılar (9.7.4) | Adet bu sayının altına inmez (9.7.6) | K-654 |
| 6.3.7.3 | Yönetici | Hâl: kupon yok | Boş hâl satırı (9.7.10) | "Yeni kupon" | K-765 |

**6.3.8 E-36 — Sipariş listesi.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.8.1 | Yönetici | Siparişin iki ekseninin bütün değerleri; panel işaretleri | Satırda iki rozet, işaretler ve kalanı en az olan süre (9.8.5) | Aramak · süzmek · satır → E-37 (9.8.9, 9.8.10) | `02 §5.4`, §5.5 · K-802 |
| 6.3.8.2 | Yönetici | Hâl: sayaçtan ya da uyarıdan gelindi | Süzgeç seçili ve adı başta; süreli süzgeçte kalanı en az olan önce (9.8.2, 9.8.7) | Süzgeci kaldırmak | `02 §10.6.1` |
| 6.3.8.3 | Yönetici | İptal edildi + Başarısız — kendiliğinden iptal edilmiş · Alındı + Bekliyor — açık ödenmemiş | Satırda görünür (9.8.12) | Satır → E-37 | `03 §3.2.2.4`, §6.3.1.2 · K-613 |
| 6.3.8.4 | Yönetici | Hâl: sipariş yok · sıfır sayaçtan · sonuç boş | Boş hâl satırı; ilk kaydı açan düğme yok (9.8.13) | Süzgeci kaldırmak | `02 §10.4.1` · K-765 |

**6.3.9 E-37 — Sipariş ayrıntısı.** Dört eksen: siparişin iki ekseni (6.3.9.1–6.3.9.10), kalemin tipi ve kaydı (6.3.9.11–6.3.9.22), panel işaretleri (6.3.9.23–6.3.9.26, 6.3.9.30) ve hâller (6.3.9.27–6.3.9.29). Birincil düğme hattın sıradaki zorunlu adımıdır (9.9.5; K-803); öteki işlemler "Sipariş işlemleri" ve "Düzeltmeler" gruplarındadır. Her durumda açık kalan işlemler satırlarda yinelenmez: siparişin kişisel verisi imha edilene kadar **İç not yazmak** (`03 §1.11.27`; 9.9.11; K-1095), işaretli satırda **E-postayı yeniden göndermek** (`03 §1.11.36`) ve girişsiz verilmiş siparişte, kişisel veriler imha edilene kadar **Misafir siparişinin e-postasını düzeltmek** (`03 §1.11.35`). Satış kapısı ekranı etkilemez (6.1.5.2).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.9.1 | Yönetici | Alındı + Bekliyor — havale | İki rozet; birincil düğmenin yanında donmuş IBAN, toplam, son ödeme günü (9.9.5) | Birincil: Havale "ödendi" işareti — onay; dijital kalemde K-798'in uyarısı (9.9.15) · Siparişi ya da kalemi iptal etmek — yalnız siparişin tamamı · Adresi düzeltmek; kalem iptali ve çıkarma sunulmaz (9.9.38) | `03 §1.11.15`, §1.11.21, §1.11.23 · K-505 · K-798 |
| 6.3.9.2 | Yönetici | Alındı + Bekliyor — kart: sonuç bekleniyor ya da son sorgu yanıtsız | "ödeme sonucu alınamadı" işareti — varsa (9.9.4); birincil düğme yok | Siparişi ya da kalemi iptal etmek — yalnız siparişin tamamı · Adresi düzeltmek | `03 §1.11.21`, §1.11.23, §1.7.3.2 |
| 6.3.9.3 | Yönetici | Alındı + Ödendi · Kısmen geri ödendi · Geri ödendi — fiziksel açık kalemi olmayan sipariş | Birincil: ilk açık hizmet kaleminin tamamlanması, ifa süresinin kalanıyla — yoksa birincil yok (9.9.5) | Hizmet kalemini "tamamlandı" işaretlemek · Siparişi ya da kalemi iptal etmek — kalem ve adet · Kalem çıkarmak ya da adedini azaltmak — teslim işaretine kadar · Başka kanaldan gelen caymayı kaydetmek — hizmet kaleminde · Geri ödemeyi işlemek — tutar bazlı dahil · Geri ödeme için müşteriden IBAN istemek · Adresi düzeltmek — fatura adresi · Durum geçişini düzeltmek — havale işareti, `03 §1.6.2.4`'ün koşuluyla | `03 §1.11.20`–§1.11.23, §1.11.26, §1.11.31, §1.11.34, §1.11.39 |
| 6.3.9.4 | Yönetici | Hazırlanıyor + Ödendi · Kısmen geri ödendi · Geri ödendi | Birincil: "Kargoya ver", sözle ve kalanıyla; aşılmışsa kanuni faiz uyarısı (9.9.5) | Kargoya vermek — onay (9.9.16) · Siparişi ya da kalemi iptal etmek · Kalem çıkarmak · Başka kanaldan gelen gecikme feshi bildirimini kaydetmek — Z-11 geçmişken · Başka kanaldan gelen caymayı kaydetmek — hizmet kaleminde · Hizmet kalemini "tamamlandı" işaretlemek · Geri ödemeyi işlemek · IBAN istemek · Adresi düzeltmek · Durum geçişini düzeltmek | `03 §1.11.16`, §1.11.20–§1.11.23, §1.11.26, §1.11.31, §1.11.34, §1.11.39, §1.11.41 |
| 6.3.9.5 | Yönetici | Kargoya verildi + Ödendi · Kısmen geri ödendi · Geri ödendi | Birincil: "Teslim edildi olarak işaretle" — açık fiziksel kalem varken; fiziksel kalemlerin hepsi cayma ya da gecikme feshiyle kapanmışsa birincil düğme yok, yol "Teslim edilemedi" işareti ve 6.3.9.7 (9.9.5); teslimat bölgesinde takip | Teslim işaretini ve tarihini koymak — sıra sorusuyla (9.9.17) · "Teslim edilemedi" işaretlemek · Başka kanaldan gelen caymayı kaydetmek · Başka kanaldan gelen gecikme feshi bildirimini kaydetmek · hizmet kaleminde iptal, çıkarma ve tamamlama · Geri ödemeyi işlemek · IBAN istemek · Kargo şirketini ve takip numarasını düzeltmek · Durum geçişini düzeltmek — yanlış Kargoya verildi işareti; adres düzeltmesi sunulmaz | `03 §1.11.17`, §1.11.18, §1.11.20–§1.11.22, §1.11.24, §1.11.26, §1.11.31, §1.11.34, §1.11.39–§1.11.41 |
| 6.3.9.6 | Yönetici | Teslim edilemedi + Ödendi · Kısmen geri ödendi · Geri ödendi | Teslimatta gönderinin döndüğü; birincil düğme yalnız açık hizmet kaleminde (9.9.5) | Yeniden göndermek — onay · Siparişi ya da kalemi iptal etmek — geri dönen açık fiziksel kalem · hizmet kaleminde iptal, çıkarma ve tamamlama · Başka kanaldan cayma ve gecikme feshi kaydı · İade malını teslim almak — kargodan dönen feshedilmiş ya da cayılmış mal · Geri ödemeyi işlemek · IBAN istemek · Takip düzeltmesi · Durum geçişini düzeltmek | `03 §1.11.19`–§1.11.22, §1.11.24, §1.11.26, §1.11.28, §1.11.31, §1.11.34, §1.11.39, §1.11.41 |
| 6.3.9.7 | Yönetici | Teslim edilemedi + Ödendi · Kısmen geri ödendi · Geri ödendi — açık kalem yok, hiçbir kalem teslim edilmemiş | "Siparişi kapat" (9.9.18) | Siparişi kapatmak (S9 kapanışı) — onay istemez | `03 §1.11.40` · K-717 |
| 6.3.9.8 | Yönetici | Teslim edildi + Ödendi · Kısmen geri ödendi · Geri ödendi | Birincil düğme yok — açık hizmet kalemi kalmışsa onun tamamlanması | Başka kanaldan gelen caymayı kaydetmek — pencere dışında uyarı ve kutuyla (9.9.20) · iade hattı (6.3.9.14–6.3.9.16) · Geri ödemeyi işlemek · Kart iadesini yeniden denemek ya da havale yolunu açmak · sonucu beklenen kart iadesini "gerçekleşmedi" diye işaretlemek · "Havale gerçekleşmedi" bildirmek · IBAN istemek · Ayıp talebini yürütmek · İndirme hakkını yenilemek · tamamlanmamış hizmet kaleminde iptal, çıkarma ve tamamlama · Teslim tarihini düzeltmek · Takip düzeltmesi · Durum geçişini düzeltmek — erken teslim işareti | `03 §1.11.20`–§1.11.22, §1.11.24–§1.11.26, §1.11.28–§1.11.34, §1.11.37–§1.11.39 |
| 6.3.9.9 | Yönetici | İptal edildi + Başarısız | Salt okunur; geç gelen kart ödemesi ve sistemin geri ödemesi ödeme kaydında (9.9.8, 9.9.38) | Ortak üç işlem (blok girişi) — iç not siparişin kişisel verisi imha edilene kadar yazılır (9.9.11; K-1095); durum düzeltmesi yoktur — ödeme alınmamıştır | `03 §1.6.2.2`, §1.11.27, §1.11.35, §1.11.36 · K-589 |
| 6.3.9.10 | Yönetici | İptal edildi + Ödendi · İptal edildi + Kısmen geri ödendi · İptal edildi + Geri ödendi | Kalemlerin kayıtları; bekleyen geri ödeme kalemde (9.9.6) | Geri ödemeyi işlemek · Kart iadesini yeniden denemek ya da havale yolunu açmak · sonucu beklenen kart iadesini "gerçekleşmedi" diye işaretlemek · "Havale gerçekleşmedi" bildirmek · IBAN istemek · İade malını teslim almak — kargodan dönen mal · Durum geçişini düzeltmek — yanlış firma iptali, yalnız Ödendi'de; kart iadesinin sonucu beklenirken yapılamaz ve engel mesajı çıkar (`03 §1.6.2.2`; K-940) | `03 §1.6.2.2`, §1.11.26, §1.11.28, §1.11.31–§1.11.33, §1.11.39 |
| 6.3.9.11 | Yönetici | Fiziksel kalem — açık, sipariş Kargoya verildi'den önce, ödenmiş | Adet ve açık adet (9.9.6) | Siparişi ya da kalemi iptal etmek — adetle · Kalem çıkarmak ya da adedini azaltmak — kartta onay (9.9.19, 9.9.25) | `03 §1.11.21`, §1.11.22 · K-794 |
| 6.3.9.12 | Yönetici | Kalem kapanmış — iptal kaydı · çıkarma kaydı | Kaydın adı, tarihi, adedi; firma iptalinde sebep (9.9.6) | Kalemde işlem yok — bekleyen geri ödeme ve IBAN isteği hariç (6.3.9.17–6.3.9.19) | `03 §1.7.1.2`, §1.7.1.3 |
| 6.3.9.13 | Yönetici | Gecikme feshi — kargoya verilmemiş · kargodan dönen | Kanuni faiz uyarısıyla; firma iptali uygulanmaz (9.9.6) | Kargodan dönen malda İade malını teslim almak ve "Stoğa ekle" | `03 §1.7.1.4`, §1.11.28 · K-798 |
| 6.3.9.14 | Yönetici | Cayma beyanı — teslimden sonra, mal bekleniyor ("iade malı bekleniyor") | Beyanın damgası, iade adresi, gönderme süresinin kalanı ya da geçtiği; bekleyen adet (9.9.6) | İade malını teslim almak — ulaşma tarihi ve adet · İade malını reddetmek — koşullu istisnada, onay (9.9.27) | `03 §1.11.28`, §1.11.29 · K-656, K-794 |
| 6.3.9.15 | Yönetici | Cayma beyanı — Z-42 geçmiş, ulaşmamış adet var | 6.3.9.14 ve sürenin geçtiği | "Mal dönmedi" kapanışı — adetle (9.9.28) | `03 §1.11.30` · K-596 |
| 6.3.9.16 | Yönetici | İade teslim alma · iade reddi · "mal dönmedi" kapanışı | Kayıtlar; teslim almadan sonra "Stoğa ekle" — varyant silinmişse ve retta yok (9.9.27) | Stoğa eklemek · Ulaşma tarihini düzeltmek (9.9.31) · kapanıştan sonra mal ulaşırsa teslim almak | `03 §1.11.25`, §1.11.28 · K-712, K-791 |
| 6.3.9.17 | Yönetici | Bekleyen geri ödeme — havale, IBAN var | Tutar, adet, IBAN salt okunur, kalan süre (9.9.6) | Geri ödemeyi işlemek — onay · "Havale gerçekleşmedi" bildirmek (9.9.21) | `03 §1.11.31`, §1.11.33 · K-788, K-797 |
| 6.3.9.18 | Yönetici | Bekleyen geri ödeme — havale, IBAN yok ("IBAN bekleniyor") | Düğmenin yerinde IBAN isteğinin beklendiği (9.9.21) | — | `03 §1.11.31` · K-686 |
| 6.3.9.19 | Yönetici | Kart iadesi — başlatıldı · sonucu bekleniyor · gerçekleşti · gerçekleşmedi | Ödeme kaydında sonucu; sonucu bekleniyor'da işaret (6.3.9.30), gerçekleşmedi'de işaret (6.3.9.25); geri ödemenin başlatıldığı an ile kaydın doğduğu an arasında "başlatıldı" sipariş sayfası yenilenene kadar görünmez (9.9.21) | Sonucu bekleniyor'da "Gerçekleşmedi olarak işaretle" · gerçekleşmedi'de Kart iadesini yeniden denemek ya da havale yolunu açmak (9.9.24) | `03 §1.11.32`, §8.3.3.4 · K-940 |
| 6.3.9.20 | Yönetici | Dijital kalem | İndirme sayacı ve hak (9.9.6); iptal ve çıkarma sunulmaz | İndirme hakkını yenilemek (9.9.29) | `03 §1.11.4`, §1.11.22, §1.11.38 |
| 6.3.9.21 | Yönetici | Hizmet kalemi — ödeme onaylı, tamamlanmamış · tamamlanmış | Önce ifa süresinin kalanı; sonra teslim işareti | Önce: Hizmet kalemini "tamamlandı" işaretlemek · iptal · çıkarma · cayma kaydı; ödenmemiş siparişte tamamlama sunulmaz (9.9.26) | `03 §1.11.20`–§1.11.22, §1.11.34 · K-536, K-792 |
| 6.3.9.22 | Yönetici | Ayıp talebi Açık · Çözüldü — Z-18 içinde ya da dolmuş | Talep bölümünde rozet ve tarihler (9.9.7) | Ayıp talebini "çözüldü" işaretlemek ya da yeniden açmak — yeniden açma Z-18 içinde · para gerektiren çözüm: teslim alma, geri ödeme, IBAN isteği (9.9.30) | `03 §1.11.37`, §1.11.28, §1.11.31, §1.11.39 · K-808 |
| 6.3.9.23 | Yönetici | İşaret: "e-posta ulaşmadı" | Altında ulaşmayan e-postalar ve adres hatırlatması (9.9.4) | E-postayı yeniden göndermek — satır ya da hepsi (9.9.33) | `03 §1.11.36`, §1.7.3.1 · K-759, K-761 |
| 6.3.9.24 | Yönetici | İşaret: "ödeme sonucu alınamadı" | Sonucun beklendiği (9.9.4) | İşlem yok — sonuç gelince ya da kurulumun komutuyla olağan geçiş (komut panelden çağrılmaz; ekranda düğmesi yoktur) | `03 §1.7.3.2` · K-1283 |
| 6.3.9.25 | Yönetici | İşaret: "geri ödeme gerçekleşmedi" | K-798'in uyarısı (9.9.4) | Kart iadesini yeniden denemek ya da havale yolunu açmak | `03 §1.11.32`, §1.7.3.3 · K-798 |
| 6.3.9.26 | Yönetici | İşaret: "e-posta düzeltildi" | E-posta geçmişine bağlantı; işaret kalkmaz (9.9.4) | — | `03 §1.7.3.6` · K-585, K-804 |
| 6.3.9.27 | Yönetici | Hâl: yöneticinin gördüğü hâlden sonra sipariş değişti | İşlem uygulanmaz; K-799'un mesajı ve güncel hâl (9.9.34) | Güncel hâle göre yeniden | `02 §3.31.2` · K-587 · K-799 |
| 6.3.9.28 | Yönetici | Hâl: onay isteyen işlem sonuçsuz kaldı | Güncel hâl yeniden yüklenir (9.9.41) | — | K-745 |
| 6.3.9.29 | Yönetici | Hâl: fiziksel kalemsiz sipariş · havale ve kart hattı | Teslimat bölgesi, kargoya verme ve teslim işareti yok; hatta göre IBAN satırları ya da kart iadesinin sonucu (9.9.37) | Tipe ve hatta göre satırlarınki | `03 §1.5` |
| 6.3.9.30 | Yönetici | İşaret: "geri ödeme sonucu bekleniyor" | Uyarı — iade sağlayıcıda gerçekleşmiş olabilir, önce sağlayıcının panelinde bakılır (9.9.4) | Sonucu beklenen kart iadesini "gerçekleşmedi" diye işaretlemek — onay istemez (9.9.24); yeniden deneme ve havale yolu yok | `03 §1.11.32`, §1.7.3.7, §8.3.3.4 · K-940 |

**6.3.10 E-38 — Talepler.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.10.1 | Yönetici | İletişim talebi Açık · Kapatıldı; ayıp talebi Açık · Çözüldü | Satırda tür, öz, tarih, rozet; ayıp talebinde B-9 ulaşmamışsa işaret (9.10.4) | Süzmek · satır → E-39 ya da E-37 (9.10.8, 9.10.9) | `02 §5.10`, §5.13 · K-809 |
| 6.3.10.2 | Yönetici | Hâl: "açık talep" sayacından gelindi | "Açık" süzgeci seçili; satır sayısı sayaca eşit (9.10.11) | Süzgeci kaldırmak | `02 §10.6.1` · K-751 |
| 6.3.10.3 | Yönetici | Hâl: talep yok · sonuç boş · saklama süresi doldu | Boş hâl satırı; süresi dolan talep listeden düşer (9.10.11, 9.10.12) | Süzgeci kaldırmak | `03 §4.1.37` · K-765 |

**6.3.11 E-39 — İletişim talebi ayrıntısı.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.11.1 | Yönetici | İletişim talebi Açık | Konu, ulaşma anı, gönderen, mesaj — yeniden açılmışsa son kapatılış tarihi ve sürenin ondan işlediği; birincil "Talebi kapat" (9.11.3–9.11.6) | Kapatmak · "Siparişlerde ara" · "Üye kaydında ara" (9.11.8, 9.11.9) | `03 §8.6.4.4` · K-810 · K-1099, K-1130 |
| 6.3.11.2 | Yönetici | İletişim talebi Kapatıldı | Son kapatılış tarihi; birincil "Yeniden aç" | Yeniden açmak · iki arama | `02 §3.32.4` |
| 6.3.11.3 | Yönetici | Hâl: başka bir yönetici durumu değiştirdi · talep imha edildi | Güncel durum · "sayfa bulunamadı" (E-06), şeritle (9.11.8, 9.11.12) | Güncel duruma göre kapatmak ya da yeniden açmak · şeridin "Panele dön"ü | K-810 · K-1164 (3), K-1192 |

**6.3.12 E-40 — Üye kaydı görünümü.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.12.1 | Yönetici | Hâl: arama yapılmadı · hesap bulunamadı | Arama alanı · K-811'in satırı (9.12.9, 9.12.14) | Aramak | K-811 |
| 6.3.12.2 | Yönetici | Hâl: doğrulanmamış kayıt · doğrulanmış hesap — şifreli, şifresiz Google ya da ikisi | Hesap, satır metni, giriş yolları, adres defteri, bağlı siparişler (9.12.4–9.12.6) | Hesabı silmek — onay (9.12.10) · bağlı sipariş → E-37 | `03 §9.4.5`, §9.4.6 · K-811 |
| 6.3.12.3 | Yönetici | Hâl: geri alma bağlantısı açık (Z-45) | Silme düğmesi kapalı; sebep ve bitiş tarihi (9.12.7) | Silme sunulmaz | `02 §3.15.6` · K-698, K-811 |
| 6.3.12.4 | Yönetici | Hâl: hesap silindi | Arama alanı ve silmenin yapıldığını söyleyen mesaj (9.12.10) | Aramak | K-811 |

**6.3.13 E-41 — Kurumsal içerik.** Kurumsal taraf satış kapısına bağlı değildir (9.13.15).

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.13.1 | Yönetici | Liste — kayıtların Taslak · Yayında'sı | Yedi grup, rozetler, işaretler, işaretli kayıt sayısı (9.13.3) | Kaydı açmak · grubun "Yeni"si · yukarı ve aşağı (9.13.7, 9.13.11) | `02 §5.2` · K-812, K-846 |
| 6.3.13.2 | Yönetici | Kayıt Taslak | Form ve yan sütun: kapının alanları (9.13.4, 9.13.5) | Kaydetmek · "Önizle" — bandla ya da etiketle · Yayına almak — kapı · Kalıcı olarak silmek — Hakkımızda'da yok (9.13.7–9.13.10) | `03 §8.6.1` · K-584 |
| 6.3.13.3 | Yönetici | Kayıt Yayında | 6.3.13.2; adres sabitlenmiş | Kaydetmek — kapıyı bozan düzenleme engellenir · "Sitede gör" · Taslağa almak · Kalıcı olarak silmek — Hakkımızda'da yok | `03 §3.5.3.11` · K-812 |
| 6.3.13.4 | Yönetici | Duyuru Yayında — tarih aralığının içinde ya da dışında | Satır görünürlüğü söyler (9.13.3, 9.13.14) | 6.3.13.3 | `03 §1.10.4` · K-812 |
| 6.3.13.5 | Yönetici | Hâl: ilk kurulum · grup boş | Hakkımızda ve duyuruda kaydın olmadığı; ötekilerde boş hâl satırı (9.13.15, 9.13.16) | Boş formu açmak · "Yeni" | `02 §3.27.22` · K-765, K-846 |

**6.3.14 E-42 — Ana sayfa ve menü.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.14.1 | Yönetici | Hâl: düzen seçili; menü öğesi görünür ya da görünmüyor | Öğenin satırında görünmeme sebebi (9.14.4, 9.14.10) | Düzeni seçmek · adları ve bağlantıları düzenlemek · kaydetmek (9.14.7) | `02 §3.28.4`, §3.28.6 · K-813 |
| 6.3.14.2 | Yönetici | Hâl: ilk kurulum | Tanıtım öncelikli seçili; varsayılan adlar; İletişim dışında öğeler görünmüyor (9.14.11) | 6.3.14.1 | `02 §3.28.1` · K-813 |

**6.3.15 E-43 — Marka.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.15.1 | Yönetici | Hâl: alan dolu ya da boş — ilk kurulum dahil | Boş bölümde geri düşüş; renk örneği (9.15.3–9.15.6, 9.15.13) | Kaydetmek · görsel yüklemek ve kaldırmak (9.15.9, 9.15.10) | `02 §3.29` · K-742, K-813 |
| 6.3.15.2 | Yönetici | Hâl: marka adı bir kez girilmiş | Alan boşaltılamaz (9.15.12) | Değiştirmek | `02 §3.29.3` |

**6.3.16 E-44 — Firma kimliği ve satış.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.16.1 | Yönetici | Hâl: ilk kurulum — tip seçilmemiş, satış kapalı | "Satış kapalı" ve karşılanmayan koşullar (9.16.11); anahtar "Satışı geçici olarak kapat" (9.16.3; 2.8.2) | Tipi seçmek · kimliği kaydetmek · koşul bağlantıları (3.4.15) · satışı geçici olarak kapatmak — onay (9.16.7) | `02 §10.8.2` · K-815 |
| 6.3.16.2 | Yönetici | Hâl: satış açık | "Satış açık", beş satır; anahtar "Satışı geçici olarak kapat" (9.16.3) | Kimliği kaydetmek · satışı geçici olarak kapatmak — onay (9.16.7) | `03 §8.7.5.1` · K-752, K-814 |
| 6.3.16.3 | Yönetici | Hâl: satış kapalı — geçici kapatma, koşul eksiği olsun ya da olmasın | Sebepler adıyla — ikisi birlikteyse ikisi; anahtar "Satışı yeniden aç" (9.16.3, 9.16.12) | Satışı yeniden açmak — onaysız; koşul eksikse satış kapalı kalır (9.16.8) · kimliği kaydetmek · koşul bağlantıları (3.4.15) | `03 §8.7.5.2` · K-752, K-846 |
| 6.3.16.4 | Yönetici | Hâl: firma tipi değişiyor | Yeni tipin alanları ve satışın kapalı kalacağı notu (9.16.4) | Kaydetmek | `03 §3.5.4.1` · K-815 |
| 6.3.16.5 | Yönetici | Hâl: "firma bildirimleri ulaşmıyor" sürüyor | E-posta alanının yanında K-799'un metni (9.16.4) | Adresi değiştirmek | K-760, K-799 |
| 6.3.16.6 | Yönetici | Hâl: satış kapalı — yalnız koşul karşılanmıyor, geçici kapatma yok | Karşılanmayan koşul adıyla; anahtar "Satışı geçici olarak kapat" (9.16.3; 2.8.2) | Kimliği kaydetmek · koşul bağlantıları (3.4.15) · satışı geçici olarak kapatmak — onay (9.16.7) | `02 §3.1.5`, §3.1.6 · K-752 |

**6.3.17 E-45 — Ödeme yöntemleri.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.17.1 | Yönetici | Hâl: kart tanımlı · tanımsız; havale kapalı — ilk kurulum dahil | Kartın satırı; havale kapalı, IBAN boş (9.17.3, 9.17.12) | Havaleyi açmak ve IBAN girmek (9.17.6) | `03 §8.7.3.1` · K-817 |
| 6.3.17.2 | Yönetici | Hâl: havale açık | IBAN ve hatırlatma satırı (9.17.4) | IBAN'ı değiştirmek — onay · havaleyi kapatmak — onay (9.17.7, 9.17.8) | `03 §8.7.3.2`, §8.7.3.3 · K-814, K-816 |
| 6.3.17.3 | Yönetici | Hâl: kart tanımsız ve havale açık · ikisi kapalı | Satış yalnız havaleyle açık · satış kapısının koşulu karşılanmaz (9.17.11) | Havaleyi kapatırken satışın da kapanacağı onayda | `03 §3.5.4.3`, §3.5.4.4 |

**6.3.18 E-46 — Kargo, süreler ve varsayılanlar.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.18.1 | Yönetici | Hâl: ilk kurulum — iade adresi boş | Değerler `02 §11`'in varsayılanlarıyla; iade adresi boş (9.18.13) | Bölümü kaydetmek · iade adresini ilk kez girmek — onaysız (9.18.9, 9.18.10) | `02 §10.1.3`, §11.1 |
| 6.3.18.2 | Yönetici | Hâl: iade adresi girilmiş | İade adresi; boşaltılamaz (9.18.14) | İade adresini değiştirmek — onay (9.18.10) | K-665, K-814 |
| 6.3.18.3 | Yönetici | Hâl: hiçbir teslimat ili seçili değil | Bölümün satırı (9.18.4) | Kaydetmek — engellenmez | K-817 |

**6.3.19 E-47 — Yasal metinler.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.19.1 | Yönetici | Hâl: ilk kurulum — iki metin hiç yayına alınmamış; aydınlatma tamamlanmamış | Tamamlanma satırı eksikleriyle; vitrinde bağlantı yok (9.19.10) | Taslağı kaydetmek · eksik kimlik alanı → E-44 (3.4.22); aydınlatma metninde yayına alma tamamlanana kadar yok · çerez politikasını yayına almak — onaysız (9.19.7) | `02 §3.33.2`, §3.33.9 · K-818 |
| 6.3.19.2 | Yönetici | Hâl: yayında; taslakta değişiklik yok ya da var | Sürüm ve tarih; farkta K-818'in satırı (9.19.3) | Taslağı kaydetmek · Yayına almak — onaysız, yeni sürüm (9.19.6, 9.19.7) | `03 §8.7.2.2` · K-818 |
| 6.3.19.3 | Yönetici | Üretilen iki metin — her hâl | Güncel sürüm salt okunur; besleyen bir ayar — firma kimliği, kargo ücreti, kargoya verme süresi, teslimat illeri, iade adresi — değişince sürüm artar; ürünle gelen şablon değişince de (K-1027) (9.19.4, 9.18.9, 9.19.11) | — | `03 §8.7.2.3` |

**6.3.20 E-49 — Yönetici hesapları.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.20.1 | Yönetici | Hâl: tek yönetici — ilk kurulum dahil | Tek satır; kaldırma yok (9.20.13, 9.20.14) | "Yönetici davet et" | `02 §10.2.2` · K-846 |
| 6.3.20.2 | Yönetici | Hâl: birden çok yönetici | Kendi satırında kaldırma yok (9.20.3) | Yöneticiyi kaldırmak — onay (9.20.10) | `03 §8.8.5` · K-814 |
| 6.3.20.3 | Yönetici | Hâl: geçerli davet — e-postası ulaştı ya da ulaşmadı | Davet satırı ve son gün; ulaşmadıysa işaret — yeniden gönder yok (9.20.4) | Daveti geri çekmek · yeni davet göndermek (9.20.8, 9.20.9) | `03 §8.8.3` · K-820 |
| 6.3.20.4 | Yönetici | Hâl: aynı anda karşılıklı kaldırma — son yönetici | Engel (9.20.11) | — | `03 §3.5.4.11` · K-820 |
| 6.3.20.5 | Yönetici | Hâl: kaldırılan yönetici paneldeyken | Oturumu kapanır; bir sonraki işlemde E-29 (9.20.10) | — | K-768 |

**6.3.21 E-50 — Yöneticinin kendi hesabı.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.21.1 | Yönetici | Hâl: değişiklik yok | Üç bölüm (9.21.3–9.21.5) | Adı değiştirmek · e-postayı ve şifreyi değiştirmek → E-54 (9.21.7–9.21.10) | `03 §9.3.7` |
| 6.3.21.2 | Yönetici | Hâl: bekleyen e-posta değişikliği | Yeni adres ve son gün (9.21.4) | Bağlantıyı yeniden istemek — L-9 (9.21.9) | K-734 |
| 6.3.21.3 | Yönetici | Hâl: geri alma bağlantısı açık (Z-45) | "E-postayı değiştir" kapalı; sebep ve bitiş tarihi (9.21.4) | Adı ve şifreyi değiştirmek | K-819, K-846 |

**6.3.22 E-51 — Satış özeti.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.22.1 | Yönetici | Hâl: seçili dönemde sipariş var | Sayılar, ölçüler, dağılımlar (9.22.4–9.22.6) | Dönem seçmek (9.22.8) | `02 §10.6.2` · K-821 |
| 6.3.22.2 | Yönetici | Hâl: siparişsiz dönem · ilk kurulum · payda sıfır | Sayılar sıfır; oranlar "Değerlendirilemez" (9.22.5, 9.22.11) | Dönem seçmek | `02 §10.6.3` · K-490, K-821 |
| 6.3.22.3 | Yönetici | Hâl: satış hiç açılmadı | Ölçüm penceresi seçeneği görünmez (9.22.3) | Öteki dönemler | `02 §10.6.3` · K-486 |

**6.3.23 E-52 — İşlem izi.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.23.1 | Yönetici | Hâl: satır var | Satırlar en yeni önce; kaldırılmış yönetici adıyla (9.23.3, 9.23.4) | Süzmek (9.23.8) | `02 §10.3` · K-822 |
| 6.3.23.2 | Yönetici | Hâl: süzgecin sonucu boş · ilk işlemlerden önce | Boş hâl satırı (9.23.11) | Süzgeci kaldırmak | K-765 |

**6.3.24 E-53 — Dışa aktarma.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.24.1 | Yönetici | Hâl: dışa aktarılacak kayıt var | Sorumluluk satırı ve üç bölüm (9.24.2–9.24.5) | Dışa aktarmak (9.24.7) | `03 §8.9.5` · K-823 |
| 6.3.24.2 | Yönetici | Hâl: aralıkta dosyaya girecek (ödemesi tamamlanmış) sipariş yok (9.24.3 (1)'in kümesi) · üye ya da talep yok | Dosya üretilmez; bölümde mesaj (9.24.7, 9.24.10) | Aralığı değiştirmek | K-823 |

**6.3.25 E-54 — Yönetici hesabının doğrulama ekranları.**

| # | Rol | Durum | Ne gösterilir | Hangi aksiyonlar aktif | Kaynak |
|---|---|---|---|---|---|
| 6.3.25.1 | Yönetici | Yeniden doğrulama — hâl: oturum açık | İşlemin adı ve şifre (9.25.3) | Doğrulamak → E-50 (9.25.7) | `03 §9.2.6` · K-819 |
| 6.3.25.2 | Yönetici | Hâl: L-1 aşıldı · oturum kapandı | Nötr limit mesajı · girişe götürür (9.25.9, 9.25.11) | — | `03 §6.1.1.1` |
| 6.3.25.3 | Kullanıcı | Hâl: yeni adres doğrulandı · bağlantı geçersiz | Geçerli bağlantıda önce doğrulama adımı ve tek düğme; 9.25.4'ün iki hâli | Doğrulamak; sonra oturum açıksa E-50, değilse E-29 | K-780, K-819, K-904 |
| 6.3.25.4 | Kullanıcı | Hâl: geri alındı · geri alma uygulanmadı (adres başka hesapta) · geri alma bağlantısı geçersiz | Geçerli bağlantıda önce geri alma adımı ve tek düğme; 9.25.5'in üç hâli | Değişikliği geri almak; sonra yeni şifre e-postadaki bağlantıyla E-29'da | K-782, K-819, K-839, K-1210, K-1218 |

*Kaynak: `02 §3.1.5`, §3.1.6, §5.1, §5.2, §5.10, §5.13, §10 · K-1164, K-1192 · `03 §1.4`–§1.11, §3.5, §8, §9.2, §9.3.7, §9.4.5, §9.4.6, §10.3.5 · `10 §2` KP-39…KP-65 · `10 §4.1` ÖK-8…ÖK-11 · K-750, K-752, K-797…K-823, K-827, K-885, K-904, K-940, K-1027 · K-1095, K-1210, K-1218, K-1283 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün audit'i — imha edilmiş siparişe iç not; `06 §1.3`).*

## 7. Form ve validasyon envanteri

**Yazım turunun 5. oturumu (2026-10-04, v0.12).** Envanter iki tarafın ekran tanımlarından sonra kuruldu (K-724) ve ekran tanımlarının "Validasyonlar" alanlarıyla birebirdir: her form bir bloktur, her alan bir satırdır. Sütunlar: **Alan · Zorunluluk · Kural · Hata mesajı · Limit.** Kural `02`'nin bölüm ya da parametre kimliğiyle gösterilir; değer yazılmaz (konvansiyon 10). Hata mesajı sütunu mesajın yerini (OB-03 — 2.3.1.1 alan mesajı, 2.3.1.2 yerinde kalıcı mesaj, 2.3.5 nötr limit mesajı) ve metni sabitlenmişse metnin kararını söyler; metni sabitlenmemiş alan mesajı 7.3.1'in kalıbıdır. Alan türlerinin ortak kuralları — e-posta, şifre, telefon, IBAN, tutar, tarih, karakter tavanları, görsel — 7.3.2'de bir kez yazılır ve bloklar o satıra işaret eder; deneme limitlerinin formlardaki karşılığı 7.3.3'tedir. Ortak form bileşenleri §2.12'dedir.

### 7.1 Müşteri tarafının formları

**7.1.1 E-02 · E-03 — süzgeç ve arama** (5.2.7, 5.3.6).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.1.1 | Fiyat aralığı — alt ve üst değer | İsteğe bağlı | Tutar (7.3.2.8); alt değer üst değerden büyük olamaz — süzgeç uygulanmaz (5.2.7; OB-12) | Alan mesajı | — |
| 7.1.1.2 | Stok durumu | Seçim | Varsayılan tükenmiş ürünleri de gösterir (`03 §2.1.4`) | — | — |
| 7.1.1.3 | Arama sözcüğü (E-03 ve çerçevenin araması) | Zorunlu | Boş arama gönderilmez; ürün adında, büyük-küçük harfe ve Türkçe karaktere duyarsız (`02 §3.5.1`; 7.3.2.17) | Gönderim yapılmaz | — |

**7.1.2 E-04 — sepete ekleme** (5.4.12).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.2.1 | Varyantın seçenek boyutları | Zorunlu — ürün seçenek taşıyorsa | Her boyut seçilmeden ekleme yapılmaz; tükenmiş ve açılmamış kombinasyon seçilemez (`02 §3.3.3`) | Alan mesajı — seçilmemiş boyut | — |
| 7.1.2.2 | Adet | Zorunlu — dijital üründe yok | Adet (7.3.2.10); üst sınır stok ve P-9 (`02 §3.16.8`, §3.16.9) | Yerinde kalıcı — 5.4.10'un metinleri | — |

**7.1.3 E-10 — iletişim formu** (5.10.5, 5.10.10).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.3.1 | Ad | Zorunlu — üyede ön dolu | Ad (7.3.2.3) | Alan mesajı | L-4 (formun gönderimi) |
| 7.1.3.2 | E-posta | Zorunlu — üyede ön dolu | E-posta (7.3.2.1) | Alan mesajı | L-4 |
| 7.1.3.3 | Telefon | İsteğe bağlı | Telefon (7.3.2.4) | Alan mesajı | L-4 |
| 7.1.3.4 | Konu tipi | Zorunlu | Kapalı liste (`02 §3.32.3`; 7.3.2.16) | Alan mesajı | L-4 |
| 7.1.3.5 | Mesaj | Zorunlu | Uzun metin (7.3.2.15) | Alan mesajı | L-4 |
| 7.1.3.6 | Görünmez tuzak alan | — | Ziyaretçiye görünmez; doluysa gönderim sessizce düşer (`02 §3.32.7`) | Mesaj yok — gönderim sonrası hâli gösterilir | — |

**7.1.4 E-12 — sepetin adet alanı** (5.12.12).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.4.1 | Kalemin adedi | Zorunlu — dijital kalemde yok | Adet (7.3.2.10); artırma sepete eklemenin denetiminden geçer (`03 §2.3.3`) | Yerinde kalıcı — kalemin satırında, 5.12.5'in metinleri | — |

**7.1.5 E-13 — ödeme adımı** (5.13.22–5.13.24). Eksik ya da hatalı bölüm varken onaya basılırsa sipariş oluşmaz, hatalar birlikte işaretlenir ve ekran ilk eksiğe gider (5.13.18; 7.3.5). Yeni adres deftere kaydedilirse (7.1.5.4) defter girdisinin adı alıcının adıdır; ayrı ad alanı yoktur (K-1621).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.5.1 | İletişim e-postası | Zorunlu — misafir alıcıda; üyede alan yok | E-posta (7.3.2.1); doğrulama kodu ve ikinci yazım yok (`02 §3.24.5`) | Alan mesajı; kayıtlı adreste hatırlatma — engel değil (5.13.5) | — |
| 7.1.5.2 | Teslimat adresi — alıcının adı ve soyadı, il, ilçe, açık adres | Zorunlu — fiziksel kalem varsa; üyede defterden seçim ya da yeni adres | Adres (7.3.2.5); il teslimat yapılan illerden biri (`02 §3.20.1`) | Alan mesajı; il için K-772'nin metni | — |
| 7.1.5.3 | Teslimat telefonu | Zorunlu — fiziksel kalem varsa; telefonu olmayan defter kaydında burada istenir | Telefon (7.3.2.4) | Alan mesajı | — |
| 7.1.5.4 | Yeni adresi deftere kaydetme | İsteğe bağlı — üyede | Kendiliğinden işaretlenmez (K-680) | — | — |
| 7.1.5.5 | "Teslimat adresimle aynı" | İşaretli gelir — fiziksel kalem varsa | Kaldırılınca fatura formu açılır (K-756) | — | — |
| 7.1.5.6 | Fatura adresi — alıcının adı ve soyadı, il, ilçe, açık adres | Zorunlu — işaret kaldırıldıysa ya da fiziksel kalem yoksa | Adres (7.3.2.5); telefon, posta kodu, T.C. kimlik numarası yok (`02 §3.14.6`) | Alan mesajı | — |
| 7.1.5.7 | Kupon kodu | İsteğe bağlı | Büyük-küçük harf ayrımsız; `02 §3.10`'un koşulları; en fazla bir kod (`02 §3.10.1`) | Alan mesajı — geçersiz kod (`03 §3.2.1.12`); asgari tutarın altındaki geçerli kodda ayrı mesaj (5.13.15; K-845) | L-6 |
| 7.1.5.8 | Ödeme yöntemi | Zorunlu | Kullanılamayan yöntem seçilemez (5.13.8) | Alan mesajı | L-8 (havale) |
| 7.1.5.9 | Onay kutuları — iki kutu; dijital ve hizmet kalemi kutusu | Zorunlu — sepete göre üçüncü ve dördüncü | İşaretli gelmez; metin sürümü değişirse ya da özet farkı Ön Bilgilendirme Formu'nun içeriğini değiştirirse yasal metinlerin kutularının işareti kalkar (§2.12.7.3; `02 §3.24.1`, §3.24.2; K-756, K-833) | Alan mesajı — eksik kutu, ekran ilk eksiğe gider | — |
| 7.1.5.10 | Onay — siparişin kendisi | — | Sepet onay anında yeniden değerlendirilir (5.13.20) | Yerinde kalıcı — özet farkı, satış kapalı, L-7 (5.13.20, 5.13.21) | L-7 |

**7.1.6 E-15 — sipariş takibi girişi** (5.15.5).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.6.1 | Sipariş numarası | Zorunlu | Numara tek başına açmaz (`02 §3.22.3`) | Alan mesajı — boşsa; eşleşmeyen sorguda formun başında K-772'nin nötr metni | L-5 |
| 7.1.6.2 | E-posta | Zorunlu | E-posta (7.3.2.1) | Alan mesajı; eşleşmeyen sorgu 7.1.6.1 | L-5 |

**7.1.7 E-16 — geri ödeme IBAN'ı** (5.16.16).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.7.1 | IBAN — istekle açılan alan ya da beyanda verilen IBAN'ın düzeltmesi | Zorunlu — IBAN isteğinde; kart iadesi gerçekleşmeyip havale yolu açıldığında isteğe bağlı | IBAN (7.3.2.7); geri ödeme işlenene kadar düzeltilir (`02 §7.4.5`) | Alan mesajı | — |

**7.1.8 E-17 — iptal ve gecikme feshi** (5.17.12).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.8.1 | Kalem seçimi | Zorunlu — kalem iptalinde en az bir kalem; siparişin iptalinde ve fesihte seçim yok | Yalnız iptale açık kalemler (`03 §1.11.2`, §1.11.3) | Alan mesajı — eksik seçim | — |
| 7.1.8.2 | Adet | Zorunlu — adedi birden büyük seçilmiş kalemde; fesihte yok | Adet (7.3.2.10); üst sınır iptale açık adet, varsayılan tamamı (2.12.1.8; K-795, K-796) | Alan mesajı | — |
| 7.1.8.3 | IBAN — beyanla giriş | Zorunlu — ödenmiş havale siparişinde; kart hattında yok | IBAN (7.3.2.7); boş gelir (`02 §7.4.5`) | Alan mesajı | — |

**7.1.9 E-18 — cayma beyanı** (5.18.12).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.9.1 | Kalem seçimi | Zorunlu — en az bir kalem | Yalnız caymaya açık kalemler (`03 §1.11.5`, §1.11.6) | Alan mesajı | — |
| 7.1.9.2 | Adet | Zorunlu — adedi birden büyük seçilmiş kalemde | Adet (7.3.2.10); üst sınır caymaya açık adet, varsayılan tamamı (2.12.1.8) | Alan mesajı | — |
| 7.1.9.3 | IBAN — beyanla giriş | Zorunlu — havale hattında | IBAN (7.3.2.7) | Alan mesajı | — |

**7.1.10 E-19 — ayıp talebi** (5.19.9).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.10.1 | Kalem | Zorunlu — tek kalem | Talebin açık olduğu kalemlerden biri (`03 §1.11.9`; `02 §5.10`) | Alan mesajı | — |
| 7.1.10.2 | Ayıplı adet | Zorunlu — adedi birden büyük kalemde | Adet (7.3.2.10); varsayılan bir, üst sınır kalemin talebe açık adedi — teslim işaretine bağlı değil (5.19.3; K-793, K-830); yeniden açmada varsayılan ve alt sınır mevcut ayıplı adettir, adet artırılabilir, azaltılamaz (5.19.4; K-1566) | Alan mesajı | — |
| 7.1.10.3 | Sorunun açıklaması | Zorunlu — yeni talepte; yeniden açmada alan yok (K-783) | Uzun metin (7.3.2.15); dosya eki yok (`02 §7.5.2`) | Alan mesajı | — |

**7.1.11 E-20 — kayıt** (5.20.9).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.11.1 | Ad | Zorunlu | Ad (7.3.2.3; `02 §3.13.21`) | Alan mesajı | L-3 (kayıt) |
| 7.1.11.2 | E-posta | Zorunlu | E-posta (7.3.2.1); müşteri hesaplarında — bekleyen kayıt dahil — tekil (`02 §3.13.11`) | Alan mesajı — kayıtlı adreste kaynağın metni "bu e-posta zaten kayıtlı" ve "Giriş yap" bağlantısı | L-3 |
| 7.1.11.3 | Şifre | Zorunlu | Şifre (7.3.2.2) | Alan mesajı | L-3 |
| 7.1.11.4 | Bağlantıyı yeniden istemek — gönderim sonrası hâli | — | Yeni bağlantı kaydın ömrünü uzatmaz (K-659) | Yerinde kalıcı — K-779'un ikinci metni | L-9 |

**7.1.12 E-22 — müşteri girişi** (5.22.9).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.12.1 | E-posta | Zorunlu | E-posta (7.3.2.1); yalnız müşteri hesapları aranır (`02 §10.2.5`) | Alan mesajı — boş ya da biçim; yanlış bilgide formun başında K-779'un dördüncü metni | L-1 |
| 7.1.12.2 | Şifre | Zorunlu | — | Alan mesajı — boş; yanlış bilgide 7.1.12.1 | L-1 |
| 7.1.12.3 | "Beni hatırla" | İsteğe bağlı — işaretsiz gelir | Oturumun süresini seçer (Z-4, Z-5) | — | — |
| 7.1.12.4 | Bağlantıyı yeniden istemek — doğrulanmamış hesapla giriş (5.22.8) | — | 7.1.11.4'ün kuralı | Yerinde kalıcı — 7.1.11.4'ün mesajı | L-9 |

**7.1.13 E-23 — şifre sıfırlama** (5.23.7).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.13.1 | E-posta — isteme adımı | Zorunlu | E-posta (7.3.2.1); adresin kayıtlı olup olmadığı söylenmez (`02 §8.1.4`) | Alan mesajı — biçim; gönderimden sonra kaynağın nötr metni | L-2 |
| 7.1.13.2 | Yeni şifre — kurma adımı | Zorunlu | Şifre (7.3.2.2) | Alan mesajı | — |

**7.1.14 E-24 — yeniden doğrulama** (5.24.6).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.14.1 | Şifre | Zorunlu — şifreli hesapta; Google ile doğrulamada alan yok | Hesabın şifresi | Alan mesajı — yanlış şifre | L-1 (Google ile doğrulama girmez) |

**7.1.15 E-25 — hesap** (5.25.14).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.15.1 | Ad | Zorunlu | Ad (7.3.2.3); yeniden doğrulama istemez | Alan mesajı | — |
| 7.1.15.2 | Yeni e-posta | Zorunlu — e-posta değiştirmede | E-posta (7.3.2.1); müşteri hesapları içinde tekil (`03 §9.3.4`) | Alan mesajı — başka hesaptaki adreste K-786'nın metni | L-9 (bekleyen değişikliğin isteği) |
| 7.1.15.3 | Yeni şifre | Zorunlu — şifre değiştirmede | Şifre (7.3.2.2) | Alan mesajı | — |
| 7.1.15.4 | Bağlantıyı yeniden istemek — bekleyen değişiklik | — | 7.1.11.4'ün kuralı | Yerinde kalıcı — K-779'un ikinci metni | L-9 |

**7.1.16 E-26 — adres defteri** (5.26.7).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.1.16.1 | Adres adı | Zorunlu | Kısa metin, P-27 (7.3.2.14) — serbest (ör. Ev, İş) (`03 §9.3.2`) | Alan mesajı | — |
| 7.1.16.2 | Alıcının adı ve soyadı, il, ilçe, açık adres | Zorunlu | Adres (7.3.2.5) | Alan mesajı | — |
| 7.1.16.3 | Telefon | İsteğe bağlı | Telefon (7.3.2.4) | Alan mesajı | — |

*Kaynak: K-1566 · `02 §3.3.3`, §3.5, §3.10, §3.13, §3.14.6, §3.16.8, §3.16.9, §3.20.1, §3.22.3, §3.24, §3.32, §5.10, §7.4.5, §7.5.2, §8.1.4, §8.2, §10.2.5 · `03 §2.1.4`, §2.3.3, §2.4, §3.2.1, §3.2.2, §3.4, §6.1, §9.2, §9.3 · `10 §2` KP-72 · K-659, K-680, K-756, K-772, K-779, K-783, K-786, K-793, K-795, K-796, K-806, K-830, K-833, K-845 · devir: K-301 (form alanları), K-304 (formda görünmez alan).*

### 7.2 Panelin formları

**7.2.1 E-29 — panel girişi ve şifre sıfırlama** (9.1.11).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.1.1 | E-posta — giriş adımı | Zorunlu | E-posta (7.3.2.1); yalnız yönetici hesapları aranır | Alan mesajı; yanlış bilgide formun başında K-779'un dördüncü metni | L-1 — panele muafiyet yok |
| 7.2.1.2 | Şifre — giriş adımı | Zorunlu | — | Alan mesajı | L-1 |
| 7.2.1.3 | "Beni hatırla" | İsteğe bağlı — işaretsiz gelir | Z-4, Z-5 | — | — |
| 7.2.1.4 | E-posta — sıfırlama isteği | Zorunlu | E-posta (7.3.2.1) | Alan mesajı; gönderimden sonra nötr metin | L-2 |
| 7.2.1.5 | Yeni şifre | Zorunlu | Şifre (7.3.2.2; `02 §10.2.4`) | Alan mesajı | — |

**7.2.2 E-30 — davet kabulü** (9.2.7).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.2.1 | E-posta | Salt okunur | Davetin adresi (`02 §10.2.1`) | — | — |
| 7.2.2.2 | Ad | Zorunlu | Ad (7.3.2.3; K-736) | Alan mesajı | — |
| 7.2.2.3 | Şifre | Zorunlu | Şifre (7.3.2.2) | Alan mesajı | — |

**7.2.3 Panel listelerinin araması ve süzgeçleri** — E-32, E-36, E-38, E-40, E-52 (9.4.7, 9.8.11, 9.10.10, 9.12.12, 9.23.9).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.3.1 | E-32 — ürün adı araması · yayın durumu süzgeci | İsteğe bağlı | Arama alanı (7.3.2.17) (K-737) | Biçim denetimi yok — sonuç boşsa boş hâl satırı | — |
| 7.2.3.2 | E-36 — sipariş numarası ya da iletişim e-postası · üç süzgeç | İsteğe bağlı | Tam eşleşme; e-postada büyük-küçük harf ayrımı yok (K-802) | 7.2.3.1 | — |
| 7.2.3.3 | E-38 — tür ve durum süzgeci | İsteğe bağlı | Kapalı değerler (K-809) | — | — |
| 7.2.3.4 | E-40 — e-posta araması | Zorunlu — arama için | E-posta (7.3.2.1); müşteri hesaplarında tam eşleşme (K-811) | Alan mesajı — biçim; bulunamazsa K-811'in satırı | — |
| 7.2.3.5 | E-52 — tarih aralığı · yönetici | İsteğe bağlı | Tarih aralığı (7.3.2.12) — ileri tarih yok; yönetici kapalı listeden (K-822) | Alan mesajı | — |

**7.2.4 E-33 — ürün formu** (9.5.21). Zorunlu alanı boşaltan ya da yayın kapısını bozan kayıt kaydedilmez (2.12.1.5); yayın kapısının koşulları ayrıca yan sütundadır (9.5.10).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.4.1 | Tip | Zorunlu | Fiziksel ürün · dijital ürün · hizmet (`02 §3.2.2`) | Alan mesajı | — |
| 7.2.4.2 | Ad | Zorunlu | Kısa metin, P-27 (7.3.2.14) | Alan mesajı | — |
| 7.2.4.3 | Kategoriler ve ana kategori | Yayın için zorunlu — ana kategori | Ağaçtan çoklu seçim, biri ana (`02 §3.4.4`) | Yan sütunda kapının koşulu (K-799) | — |
| 7.2.4.4 | Açıklama | İsteğe bağlı | Uzun metin, kapalı biçim seti (`02 §3.11.6`) | — | — |
| 7.2.4.5 | Görseller ve alternatif metin | İsteğe bağlı | Görsel (7.3.2.18) — P-22, P-23, P-24; alternatif metin boşsa üretilir (K-564) | Alan mesajı | — |
| 7.2.4.6 | Seçenek boyutları ve değerleri | İsteğe bağlı | En fazla P-21 boyut (`02 §3.3.2`) | Alan mesajı | — |
| 7.2.4.7 | Varyantın stok kodu | Zorunlu | Tekil; yeni varyantta ad girilince sistemin önerisiyle gelir — ad boşken öneri gelmez (K-801, K-885) | Alan mesajı | — |
| 7.2.4.8 | Varyantın fiyatı | Zorunlu | Tutar (7.3.2.8); sıfırdan büyük (`02 §3.8.4`); indirim yürürken indirimli fiyatı sıfıra inecek fiyat reddedilir (`02 §3.9.1`) | Alan mesajı — K-799'un metinleri | — |
| 7.2.4.9 | Stok · kontenjan | Zorunlu — fizikselde stok; hizmette kontenjan isteğe bağlı, boşsa sınırsız; dijitalde yok | Tam sayı; ayrılmış adedin altına inemez (`02 §3.6.2`, §3.6.7) | Yerinde kalıcı — K-799'un metni ve siparişler (K-653) | — |
| 7.2.4.10 | Varyant görseli · dijital dosya | İsteğe bağlı — dijitalde yayındaki varyant için dosya zorunlu | Görsel ve dosya (7.3.2.18) — P-26 | Alan mesajı; dosyasız bırakan silmede yerinde kalıcı (K-799) | — |
| 7.2.4.11 | KDV oranı | Zorunlu — varsayılanla gelir (P-10) | Yüzde (7.3.2.9) — `02 §3.8.2` | Alan mesajı | — |
| 7.2.4.12 | Üretim yeri | Zorunlu — fizikselde; dijitalde isteğe bağlı | Ülke listesinden seçilir — liste ürünle gelir (`02 §3.8.5`; K-1023) | Alan mesajı | — |
| 7.2.4.13 | Ölçü birimi ve varyantın net miktarı | İsteğe bağlı — birim ürün düzleminde seçilir; seçilirse her varyantın net miktarı zorunludur, seçilmemişse net miktar alanı yoktur (`02 §3.8.5`; K-1019, K-1020) | Birim kapalı listeden seçilir — liste `02 §3.8.5`'tedir (K-1018), kod adları Veri Modeli'ndedir; yanında K-798'in hatırlatması (K-573) ve birim değişirse var olan net miktarların yeni birimle okunacağını söyleyen satır (K-1020); net miktar varyant tablosunun sütunudur (9.5.5) — sıfırdan büyük sayı; ondalık ölçeği K-1013'tedir (`06` `NetQuantity`), ayırıcı biçimi 8.2.3'tedir | Alan mesajı | — |
| 7.2.4.14 | Kargoya verme süresi — ürün düzeyi | İsteğe bağlı — boşsa firma varsayılanı (P-6) | İş günü; P-5'in çiti (7.3.2.11) | Alan mesajı — çit dışı değer sebebiyle (2.12.1.4) | — |
| 7.2.4.15 | İfa süresi | Yayın için zorunlu — hizmette (P-44) | Gün (7.3.2.11); P-44'ün alt çiti | Alan mesajı; yayın kapısı (K-799) | — |
| 7.2.4.16 | Bir siparişte en fazla adet | İsteğe bağlı (P-9) | Tam sayı; P-9'un çiti | Alan mesajı | — |
| 7.2.4.17 | Cayma istisnası ve sebebi | İsteğe bağlı — işaretlenince sebep zorunlu | Kapalı liste (`02 §7.3.4`; K-509) | Alan mesajı | — |
| 7.2.4.18 | İndirim — yüzde, başlangıç, bitiş | İsteğe bağlı — yüzde girilince iki tarih zorunlu | Yüzde (7.3.2.9) — üst sınırı `02 §3.9.1`'dedir; tarih aralığı (7.3.2.12) — ileri tarih serbest; indirimli fiyat referansın altına inmeli ve sıfıra inmemeli (`02 §3.9.1`, §3.9.5) | Yerinde kalıcı — K-799'un metinleri | — |

**7.2.5 E-34 — kategori** (9.6.8).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.5.1 | Ad | Zorunlu | Kısa metin — ad P-27 (7.3.2.14) | Alan mesajı | — |
| 7.2.5.2 | Yeni üst kategori — taşıma | Seçim | Seviye sayısı P-20'yi aşmaz; kendi alt dalına taşınmaz (`02 §3.4.6`) | Yerinde kalıcı — K-799'un metinleri | — |

**7.2.6 E-35 — kupon** (9.7.8).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.6.1 | Kod | Zorunlu | Kod (7.3.2.19) — kuponlar arasında tekil, büyük-küçük harf ayrımsız (K-806) | Alan mesajı — K-799'un metni | — |
| 7.2.6.2 | Tür | Zorunlu | Kapalı liste (7.3.2.16): yüzde ya da sabit tutar (`02 §3.10.2`) | Alan mesajı | — |
| 7.2.6.3 | Değer | Zorunlu | Tutar (7.3.2.8) ya da yüzde (7.3.2.9); sıfırdan büyük; yüzdesel kuponun üst sınırı `02 §3.10.4`'tedir | Alan mesajı — K-799'un metni | — |
| 7.2.6.4 | Asgari sepet tutarı | Zorunlu — sabit tutarlı kuponda; yüzdeselde isteğe bağlı | Tutar (7.3.2.8); sabit tutarlıda kupon tutarından büyük | Alan mesajı — K-799'un metni | — |
| 7.2.6.5 | Başlangıç ve bitiş | Zorunlu | Tarih aralığı (7.3.2.12) — ileri tarih serbest | Alan mesajı | — |
| 7.2.6.6 | Toplam kullanım adedi | Zorunlu | Adet (7.3.2.10); kullanılmış ve ayrılmış hakların altına inemez (`02 §3.10.6`) | Alan mesajı — K-799'un metni | — |

**7.2.7 E-37 — kargoya verme ve yeniden verme** (9.9.16, 9.9.36).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.7.1 | Kargo şirketi | Zorunlu — araç beyanı seçilmediyse | Ürünle gelen liste ya da "Diğer" ve şirketin adı (`02 §3.20.7`) | Alan mesajı — K-799'un metni | — |
| 7.2.7.2 | Takip numarası | Zorunlu — kargo şirketiyle | Takip numarası (7.3.2.20) | Alan mesajı — K-799'un metni; biçim hatasında 7.3.2.20'nin metni | — |
| 7.2.7.3 | "Kendi aracımızla teslim" | Seçim | 7.2.7.1 ve 7.2.7.2'nin yerine geçer (`02 §3.20.8`) | — | — |

**7.2.8 E-37 — teslim tarihi ve ulaşma tarihi** (9.9.17, 9.9.31, 9.9.36).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.8.1 | Teslim tarihi — işaret ve düzeltme | Zorunlu | Olay tarihi (7.3.2.11) — ileri, kargoya verildiği günden önce ya da düzeltmede kayıtlı iade ulaşma tarihinden sonra olamaz (K-554) | Alan mesajı — K-799'un metni; sebebi söyler, bu yüzden iki cümledir: ileri tarihte "Teslim tarihi ileri bir tarih olamaz.", kargoya verildiği günden önceki tarihte "Teslim tarihi siparişin kargoya verildiği günden önce olamaz." (K-1637); düzeltme ekranı da aynı iki cümleyi yazar | — |
| 7.2.8.2 | Sıra sorusu | Zorunlu — tarih bir cayma beyanının günüyle çakışırsa | Teslim beyandan önce mi sonra mı (2.12.5.2; K-608) | Alan mesajı | — |
| 7.2.8.3 | Ulaşma tarihi — teslim almada ve düzeltmede | Zorunlu | Olay tarihi (7.3.2.11) — ileri ya da teslim tarihinden önce olamaz; kargodan dönen malda alt sınır yok (`03 §2.10.3`) | Alan mesajı — K-799'un metni | — |

**7.2.9 E-37 — firma iptali** (9.9.19, 9.9.36).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.9.1 | Kapsam — kalemler | Zorunlu — ödemeden sonra en az bir kalem; ödeme beklenirken siparişin tamamı, seçim yok | İptale açık kalemler (`03 §1.11.21`) | Alan mesajı | — |
| 7.2.9.2 | Adet | Zorunlu — adedi birden büyük seçilmiş kalemde | Adet (7.3.2.10) — varsayılan tamamı (K-794) | Alan mesajı | — |
| 7.2.9.3 | Sebep | Zorunlu | Kapalı liste (OB-15; `03 §8.3.1.1`) | Onay açılmaz — alan mesajı | — |
| 7.2.9.4 | Açıklama | Zorunlu — "diğer"de | Uzun metin | Alan mesajı | — |

**7.2.10 E-37 — başka kanaldan gelen bildirimin kaydı** (9.9.20, 9.9.36).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.10.1 | Bildirimin türü | Zorunlu | Cayma ya da gecikme feshi | — | — |
| 7.2.10.2 | Kalem ve adet — cayma | Zorunlu — en az bir kalem | Kargoya verilmiş fiziksel ve ödemesi onaylanmış hizmet kalemi; adet (7.3.2.10) (K-604, K-787) | Alan mesajı; kargoya verilmemiş kalemde yolun "müşteriyle anlaşıldı" iptali olduğu | — |
| 7.2.10.3 | Bildirimin firmaya ulaştığı tarih | Zorunlu | Olay tarihi (7.3.2.11) — ileri tarih ve kabul süresinin dışı reddedilir (`03 §8.4.8`) | Alan mesajı — K-799'un metinleri | — |
| 7.2.10.4 | Bildirimin siparişin iletişim e-postasından geldiğini söyleyen seçenek ve IBAN | İsteğe bağlı — işaretlenince IBAN alanı açılır | IBAN (7.3.2.7); işaretsizse kayıt IBAN'sız (`02 §10.4.10`); denetimden geçmeyen IBAN ret değildir, kayıt IBAN'sız açılır ve kalem IBAN'ı sipariş sayfasından ister (`02 §10.4.10`) | — | — |
| 7.2.10.5 | Ayrı onayın kutusu | Zorunlu — tarih pencerenin dışındaysa ya da kalem mutlak istisnalıysa | K-798'in metni; işaretlenmeden onay penceresi açılmaz (K-709) | Onay açılmaz | — |
| 7.2.10.6 | Sıra sorusu | Zorunlu — tarih kalemin teslim günüyse | 7.2.8.2 | Alan mesajı | — |

**7.2.11 E-37 — kalem çıkarma ve "mal dönmedi" kapanışı** (9.9.25, 9.9.28).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.11.1 | Çıkarılan adet | Zorunlu — adedi birden büyük kalemde | Adet (7.3.2.10) — üst sınır açık adet; sebep listesi yok (`03 §8.4.2`) | Alan mesajı | — |
| 7.2.11.2 | Kapatılan adet — "mal dönmedi" | Zorunlu — adedi birden büyük beyanda | Adet (7.3.2.10) — üst sınır ve varsayılan ulaşmamış adet (K-794) | Alan mesajı | — |

**7.2.12 E-37 — iade teslim alma ve ret** (9.9.27).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.12.1 | Ulaşma tarihi | Zorunlu | 7.2.8.3 | Alan mesajı | — |
| 7.2.12.2 | Ulaşan adet | Zorunlu — adedi birden büyük beyanda | Adet (7.3.2.10) — varsayılan henüz ulaşmamış adet; ayıpta talebin teslim alınmamış ayıplı adedi (K-794, K-808) | Alan mesajı | — |
| 7.2.12.3 | Teslim al ya da "iade reddedildi — koruyucu ambalaj açılmış" | Zorunlu — koşullu istisna sebebi kaleme donmuşsa | Ret onay ister (K-656) | — | — |
| 7.2.12.4 | Stoğa eklenen adet | Seçim — teslim alınan adet kadar | Varyant silinmişse ve retta yok (K-791) | — | — |

**7.2.13 E-37 — tutar bazlı geri ödeme ve IBAN isteği** (9.9.22, 9.9.23).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.13.1 | Tutar | Zorunlu | Tutar (7.3.2.8); ödenmiş ve geri ödenmemiş tutarı aşamaz (`02 §5.5`) | Alan mesajı | — |
| 7.2.13.2 | Bağlı kalem | İsteğe bağlı | Siparişin kalemlerinden biri; kalemde açık "mal dönmedi" kapanışı varsa kapanış da seçilir ve geri ödeme ona bağlanır (9.9.22; `02 §10.4.9`; K-1105) | — | — |
| 7.2.13.3 | IBAN isteğinin kalemi | Zorunlu | Havale hattında IBAN'ı olmayan geri ödeme için (`03 §8.3.3.6`) | Alan mesajı | — |

**7.2.14 E-37 — düzeltmeler** (9.9.31, 9.9.36). Hiçbiri onay istemez; formun başında teyit hatırlatması — K-798'in metni — adres ve misafir e-postası düzeltmesinde durur.

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.14.1 | Teslimat ve fatura adresi, teslimat telefonu | Zorunlu — adresin alanları | Adres (7.3.2.5), telefon (7.3.2.4) — OB-13'ün panelde düzeltme varyantı | Alan mesajı | — |
| 7.2.14.2 | Kargo şirketi ve takip numarası | Zorunlu | 7.2.7 | Alan mesajı | — |
| 7.2.14.3 | Durum düzeltmesi — dönülecek durum, sebep, açıklama | Zorunlu — sebep; "diğer"de açıklama | Kapalı liste (OB-15; `03 §8.4.5`); yapılamayan düzeltme engellenir (K-703) | Yerinde kalıcı — K-799'un metinleri | — |
| 7.2.14.4 | Misafir siparişinin yeni e-postası | Zorunlu | E-posta (7.3.2.1) | Alan mesajı | — |

**7.2.15 E-37 — iç not** (9.9.11, 9.9.32).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.15.1 | İç not | İsteğe bağlı | Tek serbest metin; müşteriye görünmez (`02 §10.4.7`) | — | — |

**7.2.16 E-41 — kurumsal içerik** (9.13.4, 9.13.13). "Yayın için zorunlu" alan kaydı engellemez, yayını engeller; adsız taslak kaydedilmez — Hakkımızda ve duyuru dışında (`02 §3.27.24`).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.16.1 | Ad · başlık · soru | Yayın için zorunlu; taslakta kayıt için de — Hakkımızda ve duyuru dışında | Kısa metin — ad ve başlık P-27, soru P-28 (7.3.2.14) | Alan mesajı; yayın engelinde K-812'nin metni | — |
| 7.2.16.2 | Kısa açıklama · kısa tanıtım · çalışma saatleri | Yayın için zorunlu — Hakkımızda'nın kısa tanıtımı; ötekiler isteğe bağlı | P-28, P-29 | Alan mesajı | — |
| 7.2.16.3 | Uzun metin — Hakkımızda, hizmet, referans, SSS cevabı, genel sayfa | Yayın için zorunlu — SSS cevabı; ötekiler isteğe bağlı | Kapalı biçim seti (`02 §3.11.6`) | Alan mesajı | — |
| 7.2.16.4 | Duyuru metni | Yayın için zorunlu | P-30 | Alan mesajı | — |
| 7.2.16.5 | Şubenin adı ve adresi — il | Yayın için zorunlu | İl kapalı listeden (7.3.2.6) | Alan mesajı | — |
| 7.2.16.6 | Şubenin telefonu | İsteğe bağlı | Telefon (7.3.2.4) | Alan mesajı | — |
| 7.2.16.7 | Bağlantı — duyurunun, şubenin haritası | İsteğe bağlı | Bağlantı (7.3.2.13) | Alan mesajı | — |
| 7.2.16.8 | Duyurunun başlangıcı ve bitişi | İsteğe bağlı | Tarih aralığı (7.3.2.12) — ileri tarih serbest | Alan mesajı | — |
| 7.2.16.9 | Görseller ve alternatif metin | İsteğe bağlı | Görsel (7.3.2.18) — P-22, P-23, P-25 | Alan mesajı | — |
| 7.2.16.10 | İlgili ürünler · "ana sayfada göster" · "menüde göster" | İsteğe bağlı | Katalogdan arayarak seçim; işaretler sıradan bağımsız | — | — |

**7.2.17 E-42 — ana sayfa ve menü** (9.14.9).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.17.1 | Ana sayfa düzeni | Zorunlu — kurulumda seçili gelir | Kapalı seçenek listesi (K-813) | — | — |
| 7.2.17.2 | Menü adları | Zorunlu | Kısa metin, P-27 (7.3.2.14); boş kaydedilmez | Alan mesajı — K-813'ün metni | — |
| 7.2.17.3 | Sosyal bağlantılar | İsteğe bağlı | Bağlantı (7.3.2.13) | Alan mesajı | — |
| 7.2.17.4 | WhatsApp numarası | İsteğe bağlı | Telefon (7.3.2.4) | Alan mesajı | — |

**7.2.18 E-43 — marka** (9.15.12).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.18.1 | Marka adı | Zorunlu — bir kez girildikten sonra boşaltılamaz | Kısa metin (`02 §3.29.3`) | Alan mesajı | — |
| 7.2.18.2 | Logo · site simgesi | İsteğe bağlı | Görsel (7.3.2.18) — P-22, P-23 | Alan mesajı | — |
| 7.2.18.3 | Marka rengi | İsteğe bağlı — boşaltılabilir | Tek renk seçimi (K-813) | — | — |
| 7.2.18.4 | Platform imzası | Seçim — açık gelir | `02 §3.29.6` | — | — |

**7.2.19 E-44 — firma kimliği** (9.16.10). Dolu zorunlu alan boşaltılamaz; ürün numaraların doğruluğunu denetlemez (`02 §3.1.2`).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.19.1 | Firma tipi | Zorunlu | Kapalı liste — Esnaf · Gerçek kişi tacir · Tüzel kişi (`02 §3.1.3`) | Alan mesajı | — |
| 7.2.19.2 | Tipin zorunlu alanları | Zorunlu — seçili tipe göre | `02 §3.1.3` | Alan mesajı | — |
| 7.2.19.3 | Adres — il, ilçe, açık adres | Zorunlu | İl kapalı listeden (7.3.2.6) | Alan mesajı | — |
| 7.2.19.4 | Telefon | Zorunlu | Telefon (7.3.2.4) | Alan mesajı | — |
| 7.2.19.5 | E-posta · KEP adresi | Zorunlu | E-posta (7.3.2.1); ürün KEP'in geçerliliğini doğrulamaz (K-627) | Alan mesajı | — |
| 7.2.19.6 | Meslek odası · meslekle ilgili davranış kuralları · işletme adı ya da tescilli marka | Meslek odası ve davranış kuralları zorunlu (K-1568); işletme adı ya da marka isteğe bağlı | Davranış kuralları bağlantı (7.3.2.13) ya da kısa metin; ürün odanın ve kuralların doğruluğunu denetlemez | Alan mesajı | — |
| 7.2.19.7 | ETBİS doğrulama bilgisi | İsteğe bağlı | Bağlantı (7.3.2.13) (K-815) | Alan mesajı | — |

**7.2.20 E-45 — ödeme yöntemleri** (9.17.10).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.20.1 | Havale açık ya da kapalı | Seçim | IBAN'sız açılmaz (`03 §3.5.4.2`) | Alan mesajı — K-817'nin metni | — |
| 7.2.20.2 | Firmanın IBAN'ı | Zorunlu — havale açıkken; boşaltılamaz | IBAN (7.3.2.7) (K-817) | Alan mesajı | — |

**7.2.21 E-46 — kargo, süreler ve varsayılanlar** (9.18.12). Her bölüm kendi kaydıyla denetlenir (K-752).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.21.1 | Kargo ücreti (P-1) | Zorunlu — kurulumda dolu | Tutar (7.3.2.8) — sıfır ya da sıfırdan büyük | Alan mesajı | — |
| 7.2.21.2 | Ücretsiz kargo eşiği (P-3) · asgari sipariş tutarı (P-4) | İsteğe bağlı — boşken özellik kapalı | Tutar (7.3.2.8) | Alan mesajı | — |
| 7.2.21.3 | Teslimat illeri | Seçim — varsayılan tüm Türkiye | Hiçbiri seçili değilse kayıt engellenmez, satır uyarır (K-817) | Yerinde kalıcı — K-817'nin metni | — |
| 7.2.21.4 | Kargoya verme süresi (P-5) · havale ödeme süresi (P-7) | Zorunlu — kurulumda dolu | İş günü; çitler (7.3.2.11; `03 §3.5.4.5`) | Alan mesajı — K-817'nin iki çit metni | — |
| 7.2.21.5 | İndirme hakkı (P-8) · KDV oranı varsayılanı (P-10) | Zorunlu — kurulumda dolu | İndirme hakkı P-8'in çitinde | Alan mesajı | — |
| 7.2.21.6 | İade adresi — alıcının adı, il, ilçe, açık adres | Zorunlu — girildikten sonra boşaltılamaz | Adres (7.3.2.5) — il kapalı listeden | Alan mesajı | — |
| 7.2.21.7 | İade adresinin telefonu | İsteğe bağlı | Telefon (7.3.2.4) (K-817) | Alan mesajı | — |

**7.2.22 E-47 — yasal metinler** (9.19.9).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.22.1 | Aydınlatma metni · çerez politikası | Zorunlu — boşaltılamaz | Kapalı biçim seti (`02 §3.11.6`, §3.33.2; K-818) | Alan mesajı | — |
| 7.2.22.2 | Barındırma ve e-posta altyapısının konumu | Zorunlu — aydınlatmanın tamamlanması için | `02 §3.33.2` | Yerinde kalıcı — tamamlanma satırı (K-818) | — |

**7.2.23 E-49 — yönetici daveti** (9.20.12).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.23.1 | Davet edilen e-posta | Zorunlu | E-posta (7.3.2.1); yönetici hesapları içinde kullanılmamış; müşteri hesabının adresi engel değil (`02 §10.2.5`) | Alan mesajı — K-820'nin metni; geçerli davet varsa formda K-820'nin satırı | — |

**7.2.24 E-50 — yöneticinin kendi hesabı** (9.21.11).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.24.1 | Ad | Zorunlu | Ad (7.3.2.3; K-736) | Alan mesajı | — |
| 7.2.24.2 | Yeni e-posta | Zorunlu — değiştirmede | E-posta (7.3.2.1); yönetici hesapları içinde tekil | Alan mesajı — K-819'un metni | L-9 (bekleyen değişikliğin isteği) |
| 7.2.24.3 | Yeni şifre | Zorunlu — değiştirmede | Şifre (7.3.2.2) | Alan mesajı | — |
| 7.2.24.4 | Bağlantıyı yeniden istemek | — | 7.1.11.4'ün kuralı | Yerinde kalıcı — K-779'un ikinci metni | L-9 |

**7.2.25 E-51 · E-53 — dönem ve dışa aktarma aralığı** (9.22.9, 9.24.8).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.25.1 | E-51 — dönem | Seçim — "Son 30 gün" seçili gelir | Hazır dönemler; "Ölçüm penceresi" satış hiç açılmadıysa yok (K-821) | — | — |
| 7.2.25.2 | E-51 — özel aralık · E-53 — sipariş aralığı | Zorunlu — iki tarih | Tarih aralığı (7.3.2.12) — ileri tarih yok | Alan mesajı | — |

**7.2.26 E-54 — yeniden doğrulama** (9.25.9).

| # | Alan | Zorunluluk | Kural | Hata mesajı | Limit |
|---|---|---|---|---|---|
| 7.2.26.1 | Şifre | Zorunlu | Hesabın şifresi; yalnız şifreyle (`02 §10.2.5`) | Alan mesajı — yanlış şifre | L-1 |

*Kaynak: K-1568 · `02 §3.1.2`, §3.1.3, §3.2.2, §3.3.2, §3.4, §3.6, §3.8, §3.9, §3.10, §3.11, §3.20.7, §3.20.8, §3.27, §3.29, §3.33.2, §5.5, §7.3.4, §8.2, §10.2, §10.4 · `03 §3.5`, §8.1–§8.4, §8.7, §8.8 · K-509, K-554, K-564, K-573, K-604, K-608, K-627, K-653, K-656, K-703, K-709, K-736, K-737, K-752, K-779, K-787, K-791, K-794, K-798, K-799, K-801, K-802, K-806, K-808, K-809, K-811…K-813, K-815, K-817…K-822, K-885, K-1013, K-1018, K-1019, K-1020, K-1023 · K-1105 (Aşama 5 — Veri modeli aşamasının etki yansıtması — tutar bazlı geri ödemenin formunda kapanışın seçimi; `06 §1.3`).*

### 7.3 Ortak alan kuralları

**7.3.1 Zorunluluk ve alan mesajının kalıbı.** Metin alanının baştaki ve sondaki boşluğu yok sayılır; yalnız boşluktan oluşan değer boştur ve zorunlu alanda "boş olamaz" mesajını alır (K-1214 (1)). Her alan görünür etiket taşır; zorunlu ve isteğe bağlı alan metinle ayırt edilir (2.12.1.1). Panel formlarında yayının koşulu olan alan "yayın için zorunlu" diye etiketlenir ve kaydı değil yayını engeller (K-584). Metni bir kararla sabitlenmemiş alan mesajı alanın etiketine bağlıdır ve iki şeyi söyler: alanın adı ve neyin eksik ya da yanlış olduğu — boş zorunlu alan, biçim, sınır; sınırın değeri parametrenin değeridir ve mesajda görünür, bu dokümanda yazılmaz (2.12.1.4; konvansiyon 9). Hitap K-772'nin kuralıdır (8.2.9).

**7.3.2 Alan türlerinin kuralları.** Bloklar bu satırlara işaret eder; kural kaynağında kalır (konvansiyon 12).

| # | Alan türü | Kural | Hata mesajı | Kullanıldığı formlar |
|---|---|---|---|---|
| 7.3.2.1 | E-posta | Tek adres; yerel kısım, "@" ve alan adı; yerel kısım noktayla başlamaz, noktayla bitmez ve art arda iki nokta içermez (D-379; gönderim tarafının adres denetimiyle aynı küme); baştaki ve sondaki boşluk yok sayılır (K-825). Hesabın tekilliği kendi hesap türü içindedir (`02 §10.2.5`) | Alan mesajı | 7.1.3, 7.1.5, 7.1.6, 7.1.11–7.1.13, 7.1.15, 7.2.1, 7.2.3, 7.2.14, 7.2.19, 7.2.23, 7.2.24 |
| 7.3.2.2 | Şifre | Asgari uzunluk P-17; çok yaygın şifreler listesi ürünle gelir; büyük harf, rakam ve sembol dayatılmaz (`02 §3.13.15`, §10.2.4) | Alan mesajı (`03 §3.4.6`) | 7.1.11, 7.1.13, 7.1.15, 7.2.1, 7.2.2, 7.2.24 |
| 7.3.2.3 | Ad — hesabın ya da gönderenin adı | Boş olamaz (`02 §3.13.21`, §3.32.2; K-736) | Alan mesajı | 7.1.3, 7.1.11, 7.1.15, 7.2.2, 7.2.24 |
| 7.3.2.4 | Telefon | Türkiye numarası: alan koduyla on hane; başta "0" ya da "+90" kabul edilir; boşluk, tire ve parantez yok sayılır (K-825; `10 §4.2` SK-8) | Alan mesajı | 7.1.3, 7.1.5, 7.1.16, 7.2.14, 7.2.16, 7.2.17, 7.2.19, 7.2.21 |
| 7.3.2.5 | Adres | Alıcının adı ve soyadı, il, ilçe, açık adres — dördü zorunlu; ilçe serbest metin; posta kodu ve T.C. kimlik numarası yok (`02 §3.14.6`); teslimat adresinde il teslimat yapılan illerden biri (`02 §3.20.1`) | Alan mesajı; il için K-772'nin metni | 7.1.5, 7.1.16, 7.2.14, 7.2.21 |
| 7.3.2.6 | İl | Kapalı liste; serbest metin kabul etmez (`02 §3.14.3`; 2.12.1.3) | Alan mesajı | 7.1.5, 7.1.16, 7.2.14, 7.2.16, 7.2.19, 7.2.21 |
| 7.3.2.7 | IBAN | Girişte biçim ve sağlama basamağıyla denetlenir; boşluklar yok sayılır (`02 §7.4.5`; K-817, K-825); yanında aydınlatma bağlantısı — müşteri tarafında (`02 §3.33.5`) | Alan mesajı | 7.1.7–7.1.9, 7.2.10, 7.2.20 |
| 7.3.2.8 | Tutar | Kuruş hassasiyeti — en çok iki ondalık; fiyat sıfırdan büyük (`02 §3.8.4`); ayar tutarları sıfır ya da büyük; üst sınır `06 §2.5`'teki para türünün sınırıdır, aşımda alan mesajı (K-1214); biçim 8.2.4. **Varyantın net miktarı** (7.2.4.13) bu satırın tutarı değildir: sıfırdan büyük, en çok üç ondalık, üst sınır `numeric(12,3)`; biçim 8.2.3 (K-1632) | Alan mesajı — fiyatta K-799'un metinleri; net miktarda "{alan} sıfırdan büyük bir sayı olmalıdır; en çok üç ondalık yazılabilir ve en çok {üst sınır} olabilir." (K-1632) | 7.1.1, 7.2.4, 7.2.6, 7.2.13, 7.2.21 |
| 7.3.2.9 | Yüzde | En çok iki ondalık — oranların tek ölçeği yüzdedir (K-1013); indirim ve yüzdesel kupon sıfırdan büyük, %100'den küçük (`02 §3.9.1`, §3.10.4); KDV oranı ve varsayılanı sıfır ya da büyük, %100'den küçük (`02 §3.8.2`; K-1013); biçim 8.2.3 | Alan mesajı | 7.2.4, 7.2.6, 7.2.21 |
| 7.3.2.10 | Adet | Tam sayı; birden küçük ve üst sınırı aşan değer reddedilir; dijital kalemde ve adedi bir olan kalemde alan yok (2.12.1.8) | Alan mesajı; sepette 5.4.10 ve 5.12.5'in yerinde kalıcı metinleri | 7.1.2, 7.1.4, 7.1.8–7.1.10, 7.2.6, 7.2.9–7.2.12 |
| 7.3.2.11 | Süre ve olay tarihi | Süre gün ya da iş günü olarak, çitin içinde (2.12.1.4); olay tarihi geçmişe dönük, ileri tarih reddedilir, alt sınırı olan tarih sınırın altında reddedilir (2.12.5.1); biçim 8.2.1 | Alan mesajı — çit ve tarih için K-799 ve K-817'nin metinleri | 7.2.4, 7.2.8, 7.2.10, 7.2.12, 7.2.21 |
| 7.3.2.12 | Tarih aralığı | Bitiş başlangıçtan önce olamaz; ileri tarih indirimde, kuponda ve duyuruda serbest, rapor ve iz süzgeçlerinde reddedilir (2.12.5.3; 9.22.9, 9.23.9, 9.24.8) | Alan mesajı | 7.2.3, 7.2.4, 7.2.6, 7.2.16, 7.2.25 |
| 7.3.2.13 | Bağlantı | "http://" ya da "https://" ile başlayan tam adres (K-825) | Alan mesajı | 7.2.16, 7.2.17, 7.2.19 |
| 7.3.2.14 | Kısa metin — karakter tavanlı | Ürün adı, kategori adı, adres defteri girdisinin adı, menü adları ve kurumsal içerikte ad ya da başlık P-27; SSS sorusu, kısa açıklama ve çalışma saatleri P-28; Hakkımızda kısa tanıtımı P-29; duyuru metni P-30 (`02 §3.4.1`, §3.11.5, §3.27.15) | Alan mesajı | 7.1.16, 7.2.4, 7.2.5, 7.2.16, 7.2.17 |
| 7.3.2.15 | Uzun metin | Tavan yok; kapalı biçim seti yalnız `02 §3.11.6`'nın saydığı alanlarda; öteki uzun metinler — panelde de — ve müşteri formları düz metin | Alan mesajı — boş zorunlu alan | 7.1.3, 7.1.10, 7.2.4, 7.2.9, 7.2.16, 7.2.22 |
| 7.3.2.16 | Kapalı liste | Liste ürünle gelir; firma düzenlemez; serbest metin kabul etmez (2.12.1.3) | Alan mesajı | 7.1.3, 7.2.3, 7.2.4, 7.2.6, 7.2.7, 7.2.9, 7.2.10, 7.2.14, 7.2.19 |
| 7.3.2.17 | Arama alanı | Serbest metin; biçim denetimi yok; en çok P-27 karakter (ürün adının tavanı), fazlası kırpılır; vitrinde Türkçe karakter ve büyük-küçük harf duyarsız (`10 §2` KP-2), panelde 7.2.3'ün kuralları | Sonuç boşsa boş hâl satırı (K-765) | 7.1.1, 7.2.3 |
| 7.3.2.18 | Görsel ve dosya | Biçim P-22, tek dosya P-23, adet P-24 ya da P-25, dijital dosya P-26 (2.12.8.3) · kaydedilmeden bir günden eski kalıp silinmiş yükleme (2.12.8.7) | Alan mesajı | 7.2.4, 7.2.16, 7.2.18 |
| 7.3.2.19 | Kupon kodu | Büyük-küçük harf ayrımsız eşleşir; panelde kuponlar arasında tekil (K-806) | Alan mesajı | 7.1.5, 7.2.6 |
| 7.3.2.20 | Takip numarası | En çok 64 karakter; harf, rakam, boşluk, "-" ve "/"; en az bir rakam ("abc" takip numarası değildir) — boşsa zorunluluk 7.2.7.2'nindir (K-1648) | Alan mesajı | 7.2.7, 7.2.14 |

**7.3.3 Deneme limitlerinin formlardaki karşılığı** (`02 §8.2`; `03 §6.1`; `10 §2` KP-72). Limit aşılınca yalnız o işlem geçici olarak engellenir ve engellenen düğmenin yanında nötr limit mesajı (`02 §6.1.5`) yerinde kalıcı mesaj olarak çıkar — 2.3.5; eşik ve pencere `02 §11.2`'dedir.

| # | Limit | Sayıldığı form ve işlem | Ekranda | Engelden sonraki yol | Kaynak |
|---|---|---|---|---|---|
| 7.3.3.1 | L-1 | Şifreyle giriş (7.1.12, 7.2.1) · şifreyle yeniden doğrulama (7.1.14, 7.2.26) | Giriş ya da doğrulama düğmesinin yanında; eksen ve kalan deneme söylenmez | Tanınan tarayıcı e-posta ekseninde engellenmez; şifre sıfırlama; müşteride Google ile giriş ve doğrulama limite girmez | `03 §6.1.1.1`, §6.1.3 |
| 7.3.3.2 | L-2 | Şifre sıfırlama isteği (7.1.13, 7.2.1) | Gönderme düğmesinin yanında | Engel kalkınca yeniden istemek | `03 §6.1.1.2` |
| 7.3.3.3 | L-3 | Hesap kaydı (7.1.11) | Kayıt düğmesinin yanında | Engel kalkınca | `03 §3.4.11` |
| 7.3.3.4 | L-4 | İletişim formunun gönderimi (7.1.3) | Gönderme düğmesinin yanında; yazılanlar durur | Engel kalkınca | `03 §3.5.3.8` |
| 7.3.3.5 | L-5 | Başarısız sipariş takibi sorgusu (7.1.6) | Sorgu düğmesinin yanında; iki yolun hatırlatması yerinde kalır | Sipariş e-postasındaki bağlantı; üyede sipariş geçmişi | `03 §6.1.1.5` · K-602 |
| 7.3.3.6 | L-6 | Geçersiz kupon kodu (7.1.5.7) | Kupon alanı kapanır ve mesajı kendi yerinde taşır (2.12.6.3) | Sipariş kuponsuz sürer | `03 §3.2.1.18` |
| 7.3.3.7 | L-7 | Kendiliğinden iptal edilen ödenmemiş siparişler — siparişin onayı (7.1.5.10) | Onay düğmesinin yanında; sipariş oluşmaz | Engel kalkınca; sepet durur | `03 §3.2.1.19` |
| 7.3.3.8 | L-8 | Açık ödenmemiş sipariş tavanı — havale yöntemi (7.1.5.8) | Havale listede kalır, seçilemez, nötr mesajı yanında; kart açık kalır (5.13.8) | Kartla ödemek | `03 §3.2.1.21` |
| 7.3.3.9 | L-9 | Doğrulama bağlantısının yeniden istenmesi — kayıt ve e-posta değişikliği (7.1.11.4, 7.1.12.4, 7.1.15.4, 7.2.24.4) · bekleyenin yerine geçen yeni e-posta isteği (7.1.15.2, 7.2.24.2) | İsteme düğmesinin yanında; önceki bağlantı ömrü içinde geçerli kalır | Gelen son bağlantıyı açmak | `03 §3.4.14`, §6.1.1.9 · K-659 |

**7.3.4 Engelin dili.** Nötr mesaj kalan deneme sayısını, engelin süresini ve ekseni söylemez; hesap kilitlenmez ve engel kendiliğinden kalkar (`02 §6.1.5`, §8.2.1). Ekran sayaç ya da geri sayım göstermez. Engellenen formun yazılanları durur.

**7.3.5 Gönderimin davranışı.** Gönderimde hatalı alanlar birlikte işaretlenir, formun başında hata sayısını söyleyen özet çıkar ve odak ilk hatalı alana gider; yazılanlar silinmez (2.3.2). Gönderim sürerken düğme ikinci kez basılamaz (2.7.2); beklenmeyen hatada form içeriği korunur (2.7.3.1). Üyenin formları hesabın bilgisiyle ön dolu gelir (2.12.1.7); yeni bir kişisel veri alanı açan formda aydınlatma bağlantısı görünür ve onay kutusu yoktur (2.12.1.6).

*Kaynak: `02 §3.5.1`, §3.8.4, §3.9.5, §3.10.4, §3.11.5, §3.11.6, §3.13.15, §3.14.3, §3.14.6, §3.20.1, §3.27.15, §6.1.5, §7.4.5, §8.2, §10.2.4, §10.2.5, §11.2 · `03 §3.4.6`, §6.1 · `10 §2` KP-2, KP-72 · `10 §4.2` SK-8 · K-584, K-602, K-659, K-736, K-743, K-765, K-772, K-799, K-806, K-817, K-825, K-1013, K-1214 · devir: K-328 (form limiti).*

## 8. Lokalizasyon etkileri

> **Ne yazılır:** Çoklu dil desteğinin **bilgi mimarisine** etkisi — metin uzunluk farkları, tarih/sayı biçimleri, yazı yönü. Bu yüzeysel bir konu değildir; layout ve bileşen boyutlarını etkiler.

**Yazım turunun 5. oturumu (2026-10-04, v0.12).** Ürün tek dillidir; bölüm çoklu dilin "yoktur"unu kaynağıyla yazar (8.1) ve Türkçenin arayüze etkisini — biçimler (8.2), uzun metnin yerleşimi (8.3) — sabitler. Biçimlerin hiçbiri `02`'de ayrı bir kural olarak geçmez (karar kaydı §10.3 UI8-01'in taraması); yazımın bulduğu bu boşluk K-824'te karara bağlandı, alan kuralları K-825'tedir (§7.3).

### 8.1 Tek dil ve dil seçiminin yokluğu

**8.1.1 Site çok dilli değildir; tek dil Türkçedir** (`10 §3` KD-20). Dil bir ayar değildir: arayüz, yasal metinler ve e-postalar Türkçedir (`10 §4.2` SK-2). Vitrinde, hesap ekranında (5.25.8; `03 §9.5.3`) ve panelde dil seçimi **yoktur**; tarayıcının dil ayarı arayüzü değiştirmez.

**8.1.2 Bilgi mimarisine etkisi yoktur.** İçerik kayıtları, ürün alanları ve menü adları dil başına alan taşımaz; adresler dil öneki taşımaz. Yazı yönü tektir — soldan sağa. Tek pazar Türkiye ve tek para birimi TRY'dir (`10 §4.2` SK-8; `02 §12.1.1`); para birimi seçimi ve kur gösterimi yoktur.

**8.1.3** Çoklu dil yol haritası adayıdır (`10 §3` KD-20; SK-2'nin kalkma koşulu); ekran tasarımı ona hazırlık yapmaz — dil seçici için yer ayrılmaz.

*Kaynak: `02 §12.1.1` · `03 §9.5.3` · `10 §3` KD-20 · `10 §4.2` SK-2, SK-8.*

### 8.2 Türkçenin biçimleri — tarih, sayı, para

Biçimler vitrinde, panelde ve ekranların gösterdiği her metinde aynıdır (K-824). E-postadaki biçim Entegrasyon Spesifikasyonu'nun işidir.

| # | Öğe | Gösterim | Alana giriş | Kaynak |
|---|---|---|---|---|
| 8.2.1 | Tarih | Gün, ayın Türkçe adı ve dört haneli yıl: "4 Ekim 2026"; gün başında sıfır yoktur, gün adı yazılmaz. Aralık iki tarihle: "1 Ekim 2026 – 31 Ekim 2026" | Gün.ay.yıl — "04.10.2026" — ya da takvimden seçim (OB-16) | K-824 · 2.12.5.4 |
| 8.2.2 | Saat; tarih ve saat | Yirmi dört saat, saniyesiz: "14:30"; birlikte "4 Ekim 2026, 14:30". Tek saat dilimi Türkiye saatidir ve saat dilimi yazılmaz (`02 §4.1.1`) | Saat girilmez — saat yalnız kayıtların damgasıdır | K-824 · `02 §4.1.1` |
| 8.2.3 | Sayı ve yüzde | Binlik ayırıcı nokta, ondalık ayırıcı virgül: "1.250", "0,5"; yüzde işareti sayının önünde, bitişik: "%20" (`02 §3.9.1`'in "%100" yazımı) | Ondalık ayırıcı virgüldür; binlik ayırıcı girilmez | K-824 |
| 8.2.4 | Tutar | Tutar, bir boşluk ve "TL": kuruşu olan tutar iki ondalıkla "266,67 TL", kuruşu olmayan ondalıksız "1.200 TL" (`02 §3.8.4`, §3.17.2'nin yazımı). "₺" simgesi ve "TRY" kodu arayüzde kullanılmaz. Dökümde düşülen tutar — indirim, kupon payı — eksi işaretiyle yazılır | 8.2.3'ün kuralıyla; "TL" yazılmaz | K-824 · `10 §4.2` SK-8 |
| 8.2.5 | Süre | Gün sayısı ve son günün tarihi (2.6.6): "3 gün", iş günüyle sayılanda "2 iş günü" (`02 §4.1.2`, §3.20.4'ün yazımı) | Gün ya da iş günü sayısı (7.3.2.11) | K-767 |
| 8.2.6 | Telefon ve IBAN | Telefon alan koduyla gruplanır: "0532 123 45 67"; IBAN dörderli gruplarla — dar sınıfta satır kırmadan tek blok (5.14.11, 9.17.15); kopyalama düğmesi boşluksuz değeri kopyalar | 7.3.2.4, 7.3.2.7 — boşluk yok sayılır | K-824, K-825 |
| 8.2.7 | Değerin cümledeki yeri ve ekler | Süslü parantezli değer ek almayacak biçimde kurulur — "{il} iline", "{tarih} tarihine" (K-772'nin kalıbı); tutara gelen ek "TL"ye kesme işaretiyle, okunuşuna göre: "TL'den", "TL'ye", "TL'lik" (`02 §3.17.2`; K-772) | — | K-772, K-824 |
| 8.2.8 | Sayı ve çoğul | Sayıdan sonra ad tekildir: "3 ürün", "{n} adet"; kapsamı birden çok kalem olan sabit metin çoğul söylenir (K-771) | — | K-771 |
| 8.2.9 | Hitap | Sepet, ödeme adımı, formlar, hesap ve sipariş ekranları "siz" der (K-779, K-785; sepet K-772'de "sen"di, K-1659 ile "siz"); panel yöneticiye "siz" der (K-798, K-814). Ürün sayfasının sepete ekleme mesajları kaynağın metnidir ve hitabı kaynağı izler — 5.4.10'da aynı düğmenin yanında iki hitap yan yana durur (`02 §6.2.8`, §6.2.9) | — | K-772, K-779, K-785, K-798, K-814, K-1659 · `02 §6.2.8`, §6.2.9 |
| 8.2.10 | Büyük-küçük harf, Türkçe karakter ve alfabetik sıra | Vitrinin araması büyük-küçük harfe ve Türkçe karaktere duyarsızdır (`10 §2` KP-2); e-posta araması ve kupon kodu büyük-küçük harf ayrımsızdır (K-802, K-806, K-811); alfabetik sıra Türkçe alfabenin sırasıdır — "ç" "c"den, "ı" "h"den sonra gelir (K-805); kimlik karşılaştırması — e-posta, kupon kodu ve harf ayrımsız tekil olan stok kodu (`02 §3.3.4`) — Türkçe dönüşüm kuralını kullanmaz: "I", "İ", "ı" ve "i" aynı harf sayılır (K-1016) | Büyük-küçük harf dönüşümü Türkçe kuralına göredir: "i" ↔ "İ", "ı" ↔ "I" | K-802, K-805, K-806, K-811, K-824, K-1016 |

*Kaynak: `02 §3.8.2`, §3.8.4, §3.17.2, §3.20.4, §4.1.1, §4.1.2, §12.1.1 · `10 §2` KP-2 · `10 §4.2` SK-8 · K-767, K-771, K-772, K-779, K-785, K-798, K-802, K-805, K-806, K-811, K-814, K-824, K-825, K-1016 · devir: `04 §2.12.5.4`'ün geçici hedefi (tarihin yazım biçimi), K-772 (değerin biçimi).*

### 8.3 Metin uzunluğunun yerleşime etkisi

**8.3.1 Tavanlar yerleşimin dayanağıdır.** Kısa alanların karakter tavanı (P-27…P-30; 7.3.2.14) kartın, satırın ve şeridin ölçüsünü belirler; tavanı olmayan metin — açıklama, uzun içerik metni, yasal metin, iletişim mesajı — sayfanın akışında satır kırar.

**8.3.2 Metin kesilmez, satır kırar — üç istisna dışında** (K-824). Kesilen metnin tamamı başka bir yerde okunur:

| # | Kesilen | Nasıl | Tamamı nerede | Kaynak |
|---|---|---|---|---|
| 8.3.2.1 | Uzun marka adı — vitrinin üst bölümü, dar sınıf | Tek satırda | Sekme başlığında ve altbilgide | 2.2.4 · K-746 |
| 8.3.2.2 | Ürün adı — ürün kartı | İki satırda | Ürün sayfasında | 2.11.1 · K-741 |
| 8.3.2.3 | Yöneticinin adı — panelin üst satırı | Tek satırda | E-50'de ve yönetici listesinde | 2.2.8 · K-749 |

**8.3.3 Satır kıran metinler** — kesilmez ve yatay kaydırma doğurmaz: altbilginin unvanı ve adresi (2.2.5) · İletişim sayfasının kimlik bloğu (5.10.15) · kırıntı yolu (5.2.11) · beyandaki iade adresi (5.18.15) · panelin uyarı satırları (9.3.14) · kategori adı (9.6.11) · iletişim talebinin mesajı (9.11.13) · işlem izinin değerleri (9.23.12) · yasal metinler (5.11.11, 9.19.13) · tablo hücreleri — tablo yatay kaydırılmaz, dar sınıfta karta döner (2.13.4).

**8.3.4 Düğme ve işaret metinleri kesilmez** (K-824). İşlemin adını taşıyan uzun düğme metni — "Siparişi onayla — ödeme yükümlülüğü doğar", "Gecikme nedeniyle feshet" — dar sınıfta satır kırar ve düğme tam genişliğe yayılır; rozet ve panel işareti metni kısaltılmaz (2.5.1, 2.5.3). Hiçbir sınıfta metin bir simgeyle yer değiştirmez.

**8.3.5 Kırılmayan bloklar:** IBAN, sipariş numarası ve tutar tek parça durur — satır kırarsa blok olarak alta iner, kendi içinde bölünmez (5.14.11, 5.16.21, 9.17.15; K-824).

*Kaynak: `02 §3.11.5`, §3.27.15 · `10 §2` KP-71 · K-741, K-746, K-747, K-749, K-756, K-824 · devir: `04 §2.2.4`, §2.11.1, §2.2.8 (kesilme kuralının yerleri).*

## 9. Yönetim (admin) ekranları

**Yazım turunun 3. oturumu (2026-10-04, v0.10).** Panelin ilk dokuz ekranı (E-29…E-37) — panel girişi ve şifre sıfırlama, davet kabulü, panel ana sayfası, katalog ekranları, sipariş listesi ve sipariş ayrıntısı — §5'in biçimiyle yazıldı: sekiz alan, ekranın içinde alanlardan bağımsız tek sıralı madde numarası (`04 §9.n.k`; konvansiyon 5) ve Kaynak satırı; ilk madde aktörü ve §3'ün giriş-çıkış satırlarını, ikinci madde ilk görüleni taşır. Panelin dört özelliği bütün tanımlarda işler: panel geniş sınıftan tasarlanır, dar sınıfta tablolar kart listesine döner ve hiçbir işlev bir sınıfta gizlenmez (§2.1.2; K-741) · yöneticinin onayı penceredir (OB-04, §2.4.4) · panel tek roldür ve rol varyantı yoktur (konvansiyon 7) · bir yönetici işleminin müşteriye giden bildirimi ve işlem izi ekranda anlatılmaz; ekranda bıraktığı iz — kalemin kaydı, rozet, işaret, e-posta geçmişinin satırı — yazılır (konvansiyon 15; `03 §7`). "Durum × rol varyantları" alanının tam matrisi §6.3'tedir — blok 6.3.n = §9.n'nin ekranı (6.1.1). Ekranların kaynak satırları §1.2'nin ikinci betiğiyle listelendi ve Kullanıcı Akışları'nda, Ürün Gereksinimleri'nde ve MVP Kapsamı'nda tam metinle okundu; matrisin bu okumada düzelen satırları §1.2'nin notundadır. Yazımın bulduğu boşluklar K-797…K-808'dir (§1.3).

**Yazım turunun 4. oturumu (2026-10-04, v0.11).** Panelin kalan on altı ekranı (E-38…E-47, E-49…E-54) aynı biçimle yazıldı ve §9 tamamlandı; alt bölüm numaraları başlık notunun alt bölüm haritasındadır — E-48 düştüğü için §9.20 E-49'dur (§4.3). Ayar ekranları ilk kurulumdaki ve satış kapalıyken hâllerini kurulum kontrol listesiyle (9.3.4) ve E-44'ün "Satış durumu" bölümüyle aynı adlarla yazar. Ekranların kaynak satırları §1.2'nin ikinci betiğiyle listelendi ve okundu; matrisin bu okumada düzelen satırları §1.2'nin 4. oturum notundadır. Yazılan ekranlar sipariş başına yeni bir zorunlu elle adım eklemez — talebin kapatılması, üye hesabının silinmesi, içerik, ayar, yönetici ve rapor işlemleri sipariş hattının adımı değildir; hat başına sayılar değişmez (`02 §10.5`; `03 §8.5.7`; K-404). Yazımın bulduğu boşluklar K-809…K-823'tür (§1.3).

> **Not:** Panel 25 ekrandır — toplam 53 ekranın yarısına yakın (§4.3); ikincil endişe olarak ele alınmaz.

### 9.1 E-29 — Panel girişi ve şifre sıfırlama

- **9.1.1 Aktör · giriş · çıkış.** Yönetici · Kullanıcı — şifresini unutan ve sıfırlama bağlantısını açan yönetici. Kimlik üç adımı kapsar (konvansiyon 2): giriş, sıfırlama isteği ve yeni şifrenin kurulması. Giriş: panelin adresi ve oturum gerektiren panel ekranının adresi (3.5.14, §3.6.1) · çıkış (3.2.22, §3.6.4) · kendiliğinden kapanan oturum (§3.6.5) · e-postadaki sıfırlama bağlantısı — kurma adımına (3.5.5) · davet kabulünden sonra, davetin adresi ön dolu (3.4.18). Çıkış: girişten sonra E-31 ya da istenen panel ekranı (3.4.1, §3.6.1).
- **9.1.2 İlk görülen:** e-posta ve şifre alanları; birincil düğme giriştir. Ekran panel çerçevesini taşımaz (§2.2.9).
- **Bilgi hiyerarşisi** — üç adım; düzen müşteri tarafındaki giriş ve sıfırlama ekranlarının kalıbıdır (5.22.3, 5.23.3, 5.23.4), kurallar `02 §10.2.4` gereği aynıdır:
  - **9.1.3 Giriş adımı:** (1) panelin girişi olduğunu söyleyen başlık (§2.2.9) · (2) form (OB-12): e-posta, şifre ve "beni hatırla" — işaretsiz gelir; işaretliyse uzun, değilse kısa oturum açılır (`03 §9.2.7`; Z-4, Z-5) · (3) giriş düğmesi · (4) şifre sıfırlamaya götüren bağlantı.
  - **9.1.4 Sıfırlama isteği adımı:** e-posta alanı ve gönderme düğmesi; gönderimden sonra formun yerinde kaynağın nötr metni durur: *"bu adres kayıtlıysa sıfırlama bağlantısını gönderdik"* (`03 §9.2.4`, §9.2.8).
  - **9.1.5 Yeni şifre adımı:** e-postadaki bağlantıyla açılır (3.5.5): yeni şifre alanı ve kurma düğmesi; kurulduktan sonra adımın yerinde şifrenin kurulduğu, hesabın bütün oturumlarının kapandığı ve giriş adımına dönen bağlantı durur (`03 §9.2.5`, §9.2.8).
  - **9.1.6 Yoktur:** Google ile giriş, kayıt bağlantısı ve kendi kendine yönetici kaydı (`02 §10.2.1`, §10.2.5; `03 §9.2.7`) · iki adımlı doğrulama (`02 §10.2.4`) · müşteri hesabının aranması — panel girişi yalnız yönetici hesaplarını arar; aynı adresin müşteri hesabı bu ekranda bulunmaz (`02 §10.2.5`) · ürünün içinden erişim kurtarma — hiçbir yönetici panele giremiyorsa yol kurulum tarafıdır (`02 §10.2.7`; `03 §10.4.4`).
- **Aksiyonlar**
  - **9.1.7 Girmek** (`03 §9.2.7`): oturum açılır, tarayıcı o yönetici hesabı için tanınan tarayıcı olur ve yönetici E-31'e ya da istediği panel ekranına iner (3.4.1). Vitrinin hesap alanı ve sepeti panel girişinden etkilenmez (§2.9.4). Onay istemez.
  - **9.1.8 Hatalı giriş.** E-posta ya da şifre yanlışsa formun başında K-779'un metni çıkar — "E-posta adresi ya da şifre hatalı." —; hangi alanın yanlış olduğunu ve hesabın var olup olmadığını söylemez (`02 §8.1.4`). L-1 aşılınca giriş düğmesinin yanında nötr limit mesajı çıkar; panel girişine muafiyet yoktur ve hesap kilitlenmez (`03 §6.1.1.1`, §6.1.2.3; §2.3.5). Tanınan tarayıcı e-posta ekseninde engellenmez; engellenen yöneticinin yolu tanınan tarayıcısından girmek ya da şifresini sıfırlamaktır (`03 §6.1.3.2`, §10.4.2).
  - **9.1.9 Sıfırlama bağlantısını istemek** (`03 §9.2.8`): onay istemez; ekran adresin bir yönetici hesabına ait olup olmadığını söylemez (`02 §8.1.4`); L-2 aşılınca nötr limit mesajı çıkar (`03 §6.1.1.2`). Bağlantı yöneticinin kendi adresine gider (`03 §10.4.1`).
  - **9.1.10 Yeni şifreyi kurmak** (`03 §9.2.5`, §9.2.8): bağlantı tek kullanımlıktır; şifre kurulunca hesabın bütün oturumları kapanır ve bu tarayıcı tanınan tarayıcı olur (`03 §1.10.6`). Kurma oturum açmaz; yönetici yeni şifreyle girer.
- **9.1.11 Validasyonlar.** E-posta ve şifre zorunludur, e-posta biçimi denetlenir; yeni şifrede şifre politikası — P-17 ve yaygın şifreler listesi (`02 §3.13.15`, §10.2.4). Ret alan mesajıdır (OB-12). Alan envanteri §7.2'dedir — 7.2.1.
- **9.1.12 Durum × rol varyantları.** Panel tek roldür. Bağlantı kullanılmış ya da süresi (Z-2) dolmuşsa yeni şifre adımı açılmaz: ekran bağlantının geçersiz olduğunu söyler ve sıfırlama isteği adımına götürür (5.23.8'in kalıbı; `03 §3.4.5`). Kendiliğinden kapanan oturumla gelen yönetici ekranı oturumun kapandığını söyleyen mesajla görür (§3.6.5). Satış kapısı ve kurulumun durumu ekranı etkilemez. Tam matris §6.3'tedir — 6.3.1.
- **9.1.13 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Giriş ve gönderim sürerken düğme ikinci kez basılamaz (§2.7.2); beklenmeyen hata §2.7.3.1'dir. E-posta altyapısının kesintisinde sıfırlama bağlantısı ulaşmaz ve yönetici altyapı dönünce yeniden ister — bu kalan risktir (`03 §10.1.2.5`). Google'ın kesintisi panel girişini etkilemez (`03 §10.1.3.4`).
- **9.1.14 Responsive notları.** Tek sütundur; sınıflar arasında fark yoktur.

*Kaynak: `02 §3.13.15`, §8.1.3, §8.1.4, §8.1.7, §8.2.4, §8.2.6, §10.2.1, §10.2.4, §10.2.5, §10.2.7 · `03 §1.10.6`, §3.4.5, §6.1.1.1, §6.1.1.2, §6.1.2.3, §6.1.3.2, §7.1.50, §7.3.43, §9.2.4, §9.2.5, §9.2.7, §9.2.8, §10.1.2.5, §10.1.3.4, §10.4.1, §10.4.2, §10.4.4 · K-768, K-779 · devir: K-588 (iki giriş ekranı).*

### 9.2 E-30 — Yönetici daveti kabul ekranı

- **9.2.1 Aktör · giriş · çıkış.** Kullanıcı — davetli. Giriş: davet e-postasındaki bağlantı (3.5.10). Çıkış: hesap açıldıktan sonra panel girişi, davetin adresi ön dolu (3.4.18; K-807) · geçersiz bağlantıda mesajın altındaki panel girişi bağlantısı (9.2.4; 3.4.18).
- **9.2.2 İlk görülen:** hesabın açılacağı e-posta adresi ile ad ve şifre alanları; birincil düğme hesabı açmaktır. Ekran panel çerçevesini taşımaz (§2.2.9).
- **Bilgi hiyerarşisi** — iki hâl:
  - **9.2.3 Geçerli davet:** (1) panelin daveti olduğunu söyleyen başlık · (2) davetin gönderildiği e-posta adresi — salt okunurdur; hesap bu adresle doğar (`02 §10.2.1`) · (3) form (OB-12): ad — zorunlu (K-736) — ve şifre · (4) hesabı açan düğme.
  - **9.2.4 Geçersiz bağlantı** — kullanılmış, süresi (Z-3) dolmuş, geri çekilmiş, aynı adrese giden yeni bir davetle, daveti gönderenin kaldırılmasıyla ya da adresin davetten sonra bir yönetici hesabının adresi olmasıyla geçersizleşmiş (`02 §10.2.6`; K-1085): hesap açılmaz ve ekran süresi dolmuş davetin mesajını gösterir — metni K-799'dadır ve yeni davetin mevcut bir yöneticiden isteneceğini söyler (`02 §6.9.12`; `03 §3.5.4.12`, §8.8.4). Mesaj geçersizliğin sebebini ayırt etmez; bağlantıyı açan kişiye firma hakkında bilgi verilmez (`03 §7.2.20`). Mesajın altında panel girişinin bağlantısı durur (E-29; 3.4.18) — hesabı zaten açılmış yönetici oradan girer.
  - **9.2.5 Yoktur:** Google ile hesap açma ve kendi kendine kayıt (`02 §10.2.5`; `03 §8.8.2`) · e-posta adresinin bu ekranda değiştirilmesi — hesap davetin adresiyle doğar; yönetici adresini sonra kendi hesabından değiştirir (E-50; 9.21.8).
- **Aksiyonlar**
  - **9.2.6 Hesabı açmak** (`03 §8.8.2`): onay istemez. Hesap o anda doğar; şifre kuralları müşteriyle aynıdır (`02 §10.2.4`). Adres bir müşteri hesabına aitse de ayrı bir yönetici hesabı doğar ve iki hesap bağlanmaz (`02 §10.2.5`). Davetliye ayrıca bildirim gitmez (`03 §7.2.26`); hesabın açılması işlem izine yazılır (`02 §10.3.1`). Ekran hesabın açıldığını söyler ve panel girişine götürür; açma oturum açmaz, yönetici şifresiyle girer (K-807).
- **9.2.7 Validasyonlar.** Ad boş olamaz; şifre politikası (P-17, yaygın şifreler) işler — ret alan mesajıdır (OB-12; `02 §3.13.15`). Alan envanteri §7.2'dedir — 7.2.2.
- **9.2.8 Durum × rol varyantları.** Ekran oturumdan bağımsızdır; hâli davetin geçerliliği belirler (`03 §1.10.7`). Satış kapısı ekranı etkilemez. Tam matris §6.3'tedir — 6.3.2.
- **9.2.9 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Gönderim sürerken düğme ikinci kez basılamaz (§2.7.2); hesap beklenmeyen bir sebeple açılamazsa form korunur ve aynı düğmeyle yeniden denenir (§2.7.3.1) — bağlantı o arada kullanılmış ya da geçersizleşmişse — adres o arada bir yönetici hesabının adresi olmuşsa dahil (K-1085) — ekran 9.2.4'ün hâlini gösterir. Davet e-postası altyapının kesintisinde ulaşmazsa yol yeni davettir (`03 §10.1.2.5`).
- **9.2.10 Responsive notları.** Tek sütundur; sınıflar arasında fark yoktur.

*Kaynak: `02 §3.13.15`, §6.9.12, §10.2.1, §10.2.4, §10.2.5, §10.2.6, §10.3.1, §1.2 — Yönetici daveti · `03 §1.10.5`, §1.10.7, §3.5.4.12, §4.1.3, §7.1.53, §7.2.20, §7.2.26, §7.3.40, §8.8.2, §8.8.4, §10.1.2.5, §10.4.3 · `10 §2` KP-62 · K-736, K-799, K-807 · K-1085 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün audit'i — kabuldeki adres çakışması; `06 §1.3`) · §1.3 GAP-8.*

### 9.3 E-31 — Panel ana sayfası

- **9.3.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün "Ana sayfa"sı (3.2.1), panel girişi (3.4.1), vitrindeki "Panele dön" (3.7.3). Çıkış: sayaçlar — E-36'nın ya da E-38'in süzülmüş hâli (3.4.2) · uyarı satırları (3.4.3) · kurulum kontrol listesinin maddeleri (3.4.4) · "Müşteriden beklenenler"in satırları ve "Tümünü gör" (3.4.5) · çerçevenin geçişleri (§3.2).
- **9.3.2 İlk görülen:** varsa uyarılar, yoksa kurulum kontrol listesi, o da yoksa bekleyen işlerin sayaçları. Ekranın birincil düğmesi yoktur; her satır ve her sayaç kendi ekranına götürür (K-750).
- **Bilgi hiyerarşisi** — panel çerçevesinin (OB-02) içinde yukarıdan aşağıya dört bölüm; boş bölüm görünmez (K-750; §2.7.1.1):
  - **9.3.3 (1) Uyarılar** — koşulu sürerken görünen, çözüleceği ekrana götüren satırlar, şu sırayla (2.5.5; K-799): satışın kapalı olduğu ve sebebi — geçici kapatma ya da karşılanmayan koşul, adıyla (§2.8.2) · kanal uyarısı — *"e-posta gönderilemiyor — kurulum ayarını kontrol edin"* (`03 §10.1.2.3`); geçiş taşımaz, çözümü kurulum ayarıdır (K-769) · "firma bildirimleri ulaşmıyor" uyarısı — bildirimlerin gittiği adresle (K-760) · "e-posta ulaşmadı" işaretli siparişlerin sayısını söyleyen satır — bekleyen iş sayacı değildir (K-761) · kart iadesinin gerçekleşmediği uyarısı — sayısıyla (`03 §8.3.3.4`) · kart iadesinin sonucunun sağlayıcıdan beklendiği uyarısı — sayısıyla; iadenin sağlayıcıda gerçekleşmiş olabileceğini ve önce sağlayıcının panelinde bakılacağını söyler (`03 §8.3.3.4`; K-940). Satırların metni K-799'da — sonucu beklenen iadenin uyarısı içeriğiyle buradadır (K-940) —, götürdükleri yer 3.4.3'tedir.
  - **9.3.4 (2) Kurulum kontrol listesi** — satışın açılması için eksik maddeler adıyla (`02 §10.8.2`; `03 §8.7.1.1`; `10 §4.1` ÖK-8…ÖK-11): firma tipinin zorunlu kimlik alanları — KEP adresi, meslek odası ve davranış kuralları dahil · en az bir açık ödeme yöntemi — havale açıksa IBAN · aydınlatma metni ve çerez politikası — ikisi de yayında; maddenin altında, iki metin de yayına alınana — aydınlatma tamamlanıp — kadar iletişim formunun, hesap kaydının ve yeni hesap açan Google ile girişin de kapalı olduğu yazar (OB-08, §2.8.3; K-850) · iade adresi. Tamamlanan madde listeden düşer; hepsi tamamlanınca bölüm kaybolur (K-1621). Sihirbaz ve adım sırası yoktur; kurulumun dış ön koşulları (ÖK-1…ÖK-7) listede değildir.
  - **9.3.5 (3) Bekleyen işler** — altı sayaç, `02 §10.6.1`'in sırasıyla ve adlarıyla (OB-06, 2.6.1): ödeme onayı bekleyen · kargoya verilecek — geri dönen Teslim edilemedi siparişleri dahil · teslim işareti bekleyen · tamamlanmayı bekleyen hizmet · açık talep · iade ve geri ödeme bekleyen — sağlayıcıda gerçekleşmeyen ve sonucu sağlayıcıdan beklenen kart iadesi dahil (K-940). Sıfır olan sayaç da görünür ve sıfır yazar. Sayaç kalan süre göstermez; süreler listede ve siparişte görünür (2.6.3).
  - **9.3.6 (4) Müşteriden beklenenler** — "IBAN bekleniyor" listesi (2.6.2; K-750): kalemler satır satır — sipariş numarası, kalemin adı — geç gelen ödemenin geri ödemesinde kalem yoktur, kalemin adı yerine "geç gelen ödemenin geri ödemesi" yazar (`02 §7.2.8`; K-1108) —, isteğin sebebi ve tarihi; süresi olan hatta geri ödemenin kalan süresi —; kalan süresi en az olan önce, süre sayacı olmayan satırlar — ayıp talebinin çözümü, tutar bazlı geri ödeme ve geç gelen ödemenin geri ödemesi — onların ardından isteğin tarihiyle (`02 §10.6.1`; K-716). İlk on satır gösterilir; tamamı sipariş listesinin "IBAN bekleniyor" süzgecindedir (9.8.4). Liste sayaç değildir ve bekleyen işlerde sayılmaz — iş müşteridedir (K-525).
  - **9.3.7 Yoktur:** satış özeti — Raporlar'dadır (K-750) · yedinci sayaç (`02 §10.6.1`) · bekleyen işlerin e-postayla hatırlatılması (`02 §10.6.1`) · ayrı bir "bekleyen işler" ekranı — sayaç var olan listenin süzülmüş hâline götürür (`02 §10.6.1`) · kurulum sihirbazı ve örnek içerik (`02 §10.8.1`, §10.8.2).
- **Aksiyonlar**
  - **9.3.8** Uyarı satırı → 3.4.3'ün hedefi · kontrol listesi maddesi → kendi ayar ekranı (3.4.4) · sayaç → süzülmüş liste (3.4.2) · "IBAN bekleniyor" satırı → E-37 · "Tümünü gör" → E-36'nın "IBAN bekleniyor" süzgeci (3.4.5). Hiçbiri onay istemez; ekranın kendi işlemi ve mesajı yoktur.
- **9.3.9 Validasyonlar:** form yoktur.
- **Durum × rol varyantları** (tam matris §6.3'te — 6.3.3)
  - **9.3.10 İlk kurulumda** site boştur (`02 §10.8.1`; `10 §2` KP-65): sayfa uyarılarda satışın kapalı olduğunu ve karşılanmayan koşulları, altında kurulum kontrol listesini gösterir; sayaçlar sıfırdır; "Müşteriden beklenenler" görünmez (K-750).
  - **9.3.11 Satış kapalıyken** (OB-08, 2.8.2): uyarı satırı sebebi adıyla söyler; geçici kapatmada kontrol listesi tamamlanmış olsa da satır durur — anahtarın yeri E-44'tür. Açık siparişler etkilenmez: sayaçlar ve liste işlemeye devam eder (`03 §1.10.8`, §8.7.1.2).
  - **9.3.12** Uyarı koşulu kalkınca kendiliğinden kalkar (2.5.5): "firma bildirimleri ulaşmıyor" firmaya giden bir sonraki bildirim ulaşınca ya da iletişim e-postası değiştirilince kalkar (K-760); kanal uyarısıyla birlikte de görünebilir. Sitenin kesintisinden dönüşte sayaçlar mevcut durumlardan hesaplanır ve güncel hâli gösterir (`03 §10.3.5`).
- **9.3.13 Boş / yükleniyor / hata durumları.** Boş bölüm görünmez (§2.7.1.1); bekleyen işler bölümü hiçbir zaman boş değildir — sayaçlar sıfır yazar (§2.7.1.3). Bölümler kendi yerlerinde yüklenir (§2.7.2); sayfa açılamazsa panel çerçevesinin içinde §2.7.3.2.
- **9.3.14 Responsive notları.** Dar sınıfta dört bölüm aynı sırayla alt alta gelir ve sayaçlar ikişerli dizilir (K-750); orta sınıfta sayaçlar üçerli, geniş sınıfta tek sırada durur. Uyarı satırları satır kırar, kesilmez. Sayaçtan siparişe en çok üç adımdır (2.1.2; K-741).

*Kaynak: K-1568 · `02 §3.1.5`, §3.1.6, §3.33.9, §6.1.1, §6.9, §9.1.6, §10.6.1, §10.8.1, §10.8.2 · `03 §1.7.3`, §3.3.24, §3.3.26, §3.5.2.3, §3.5.2.10, §3.5.4.1, §3.5.4.4, §3.5.4.10, §4.1.29, §4.2.10, §6.3.1.1, §7.1.29–§7.1.34, §7.2.15, §8.6.4.1, §8.7.1.1, §8.7.1.2, §8.9.1, §10.1.2.2, §10.1.2.3, §10.3.5 · `10 §2` KP-38, KP-50, KP-65, KP-68 · `10 §4.1` ÖK-8…ÖK-11 · K-716, K-741, K-750, K-760, K-761, K-769, K-799, K-802, K-850, K-940 · devir: K-491, K-498, K-522 (kanal uyarısının metni), K-525, K-535, K-540, K-576 (kapı uyarıları), K-581, K-613 · K-1108 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün deep review'ı — "IBAN bekleniyor" listesinin kalemsiz satırı; `06 §1.3`).*

### 9.4 E-32 — Ürün listesi

- **9.4.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Katalog › Ürünler'i (3.2.4) · ürün formundan listeye dönüş (3.4.20). Çıkış: "Yeni ürün" ve ürün satırı → E-33 (3.4.10).
- **9.4.2 İlk görülen:** ürünler en yeni eklenen önce, arama alanı ve yayın durumu süzgeciyle; birincil düğme "Yeni ürün".
- **Bilgi hiyerarşisi**
  - **9.4.3** (1) Başlık ve "Yeni ürün" · (2) arama — ürün adıyla — ve yayın durumu süzgeci: Taslak · Yayında · Arşiv (K-737; 2.13.2) · (3) tablo (OB-20) — satır: ana görsel, ürün adı, tip, yayın durumu rozeti (2.5.1.3), varyant sayısı, fiyat — varyantların fiyatı ayrışıyorsa en düşük ve en yüksek —, stok durumu: fiziksel üründe toplam stok ya da "Tükendi", hizmette kontenjan ya da sınırsız olduğu, dijital üründe boş (K-802) · (4) sayfa gezinmesi — sayfa başına 25 kayıt (§2.13.3).
  - **9.4.4 Yoktur:** satırda işlem — yayın durumu geçişleri ve kalıcı silme ürün formundadır (K-802) · stok durumu, kategori ve tip süzgeci (K-737) · ürünlerin elle sıralanması, CSV ile içe aktarma ve listeden toplu fiyat ve stok güncellemesi (`02 §10.7.2`; `03 §8.1.15`).
- **Aksiyonlar**
  - **9.4.5 Aramak ve süzmek** — liste ilk sayfasına döner (§2.13.3); arşivdeki ve taslaktaki ürün yalnız burada aranarak bulunur — vitrinin araması onu göstermez (K-737). Onay ve mesaj yoktur.
  - **9.4.6** "Yeni ürün" → E-33'ün boş formu; yeni ürün ilk kayıtta Taslak doğar (`03 §8.1.1`) · ürün satırı → E-33 (3.4.10).
- **9.4.7 Validasyonlar.** Arama alanı serbest metindir; biçim denetimi yoktur.
- **9.4.8 Durum × rol varyantları.** Satır ürünün yayın durumunu rozetle taşır; varyantların ayrı durumu ürün formundadır. Bütün varyantları tükenmiş fiziksel ürün satırda "Tükendi" yazar ve listede kalır (`02 §3.6.4`). Satış kapısı listeyi etkilemez. Tam matris §6.3'tedir — 6.3.4.
- **9.4.9 Boş / yükleniyor / hata durumları.** Hiç ürün yoksa boş hâl satırı "Yeni ürün"le ilk kaydı açtırır (§2.7.1.2); arama ya da süzgecin sonucu boşsa satır aramayı ve süzgeci kaldırma yolunu taşır. Tablo kendi yerinde yüklenir (§2.7.2); sayfa açılamazsa §2.7.3.2.
- **9.4.10 Responsive notları.** Orta sınıfta tip ve varyant sayısı satırın altına iner; dar sınıfta kart listesidir — kart ana görseli, ürün adını, yayın durumu rozetini ve stok durumunu taşır; birincil işlemi formu açmaktır (§2.13.4; K-802).

*Kaynak: `02 §3.6.4`, §3.7, §5.1, §6.6, §10.1.2, §10.7.2 · `03 §8.1.1`, §8.1.8, §8.1.15 · `10 §2` KP-39, KP-40 · K-737, K-766, K-802 · §1.3 GAP-9.*

### 9.5 E-33 — Ürün formu

- **9.5.1 Aktör · giriş · çıkış.** Yönetici. Giriş: ürün listesinin "Yeni ürün"ü ve ürün satırı (3.4.10) · "Taslak" bandının "Düzenlemeye dön"ü (3.7.4). Çıkış: "Önizle" ya da "Sitede gör" → E-04, arşivdeki üründe E-05 (3.4.11, 3.7.2) · stok alanının yanındaki sipariş → E-37 (3.4.19) · listeye dönüş → E-32 (3.4.20).
- **9.5.2 İlk görülen:** ürünün adı, tipi ve yayın durumu rozeti; birincil düğme "Kaydet". Yayın durumunun geçişleri ve kalıcı silme ikincil düğmelerdir.
- **Bilgi hiyerarşisi** — bölümlü form (OB-12); geniş sınıfta yayın durumu solda yan sütunda, bölümler yanında — yan sütun işaretlemede formdan önce gelir, görsel sıra sekme sırasıdır (K-1665):
  - **9.5.3 (1) Temel bilgiler:** tip — fiziksel ürün, dijital ürün, hizmet; ürün düzlemindedir ve varyantlar devralır (`02 §3.2.2`, §3.2.3) · ad (P-27) · kategoriler — ağaçtan birden çok seçim, biri ana kategori; ağaç E-34'ün sırasıyla gelir (`02 §3.4.4`; K-805) · açıklama — kapalı metin biçimi setiyle (`02 §3.11.6`).
  - **9.5.4 (2) Görseller** (OB-19, galeri): yükleme, elle sıra, ana görsel işareti ve görsel başına isteğe bağlı alternatif metin; alan boşken sistemin üreteceği metni gösterir (`02 §3.11.2`, §3.11.4; K-564).
  - **9.5.5 (3) Seçenekler ve varyantlar:** en fazla iki seçenek boyutu ve değerleri (P-21; `02 §3.3.2`) · varyant tablosu — her satır gerçekten açılmış bir kombinasyondur: seçenek değerleri · stok kodu (K-801) · KDV dahil fiyat (`02 §3.8.1`) · ürüne ölçü birimi seçildiyse net miktar — sütun başlığı birimin adını taşır, "Net miktar (gram)" (`02 §3.8.5`; K-1019, K-1020) · fiziksel üründe stok, hizmette isteğe bağlı kontenjan — boşsa sınırsız —, dijitalde stok alanı yoktur (`02 §3.6.2`) · stok ya da kontenjanın yanında ödemesi beklenen siparişlerin ayırdığı adet ve onu tutan siparişler, siparişe giden bağlantıyla (`02 §3.6.7`; K-653) · varyantın yayın durumu rozeti · isteğe bağlı varyant görseli · dijitalde varyantın dosyası. Açılmamış kombinasyonun satırı yoktur; vitrinde görünür ama seçilemez (`02 §3.3.3`). Seçeneği olmayan ürün tek varyantlıdır ve tablo tek satırdır (`02 §3.3.1`).
  - **9.5.6 (4) Fiyat etiketi ve vergi:** KDV oranı — ürün düzleminde; yeni üründe E-46'nın varsayılanıyla (P-10) gelir (`02 §3.8.2`) · üretim yeri — fiziksel üründe zorunlu, dijital üründe isteğe bağlı (`02 §3.8.5`) · üretim yeri ülke listesinden (K-1023) · ölçü birimi — isteğe bağlı; yanında K-798'in ölçü birimi hatırlatması durur (K-573); seçilirse her varyant net miktarını varyant tablosunda taşır (9.5.5; K-1019) · fiyatın başlangıç tarihi ve yerli üretim logosu sistemin gösterdiği bilgilerdir, formda alanları yoktur (`02 §3.8.5`).
  - **9.5.7 (5) Teslim ve cayma:** fiziksel üründe kargoya verme süresi (P-6; çiti P-5) · hizmette ifa süresi — zorunlu (P-44) · ürün başına "bir siparişte en fazla" adet — isteğe bağlı (P-9) · cayma istisnası işareti ve kapalı listeden sebebi — mutlak ya da koşullu, listenin metinleri Yönetmelik bentlerinindir (`02 §7.3.4`; K-509). Bu alanların değişikliği yalnız yeni siparişlere işler ve bölüm bunu bir cümleyle söyler (`02 §3.23.1`; `03 §8.1.4`).
  - **9.5.8 (6) İndirim:** yüzde, başlangıç ve bitiş (OB-16, tarih aralığı) · her varyant için sistemin hesapladığı referans fiyat ve indirimli fiyat, salt okunur (`02 §3.9.3`) · indirimin hâli — başlamadı, sürüyor ya da bitti — satır metniyle (`03 §1.10.1`).
  - **9.5.9 (7) Dijital dosya** — dijital üründe: ürün düzleminde tek dosya; varyant kendi dosyasını taşıyabilir (OB-19; P-26; `02 §3.12.2`) · yayındaki dosyasız varyant işaretlidir (`02 §3.7.4`) · dosya güncellenince geçmiş alıcıların da yeni hâli indirdiği ve indirmenin haktan düştüğü bir cümleyle söylenir (`02 §3.12.7`, §3.12.8).
  - **9.5.10 (8) Yayın durumu yan sütunu:** ürünün yayın durumu rozeti (2.5.1.3) · yayın kapısının koşulları — karşılanmayan adıyla: ad, ana kategori, tip, en az bir Yayında varyant; dijitalde her yayındaki varyantın dosyası, hizmette ifa süresi (`02 §3.7.3`, §3.7.4) · "Önizle" (taslak ürün) ya da "Sitede gör" (yayındaki ve arşivdeki ürün — arşivde E-05'i açar; K-827) · durum geçişlerinin düğmeleri — yayına al, taslağa al, arşive al — ve kalıcı silme · yayındaki ürünün adresi — ilk yayında sabitlenir (`02 §3.30.2`).
  - **9.5.11 Yoktur:** ileri tarihli yayın (`02 §3.7.1`) · ürünlerin elle sıralanması (`02 §3.5.3`) · garanti bilgisi alanı (`02 §3.11.7`) · referans fiyatın elle girilmesi (`02 §3.9.3`) · ürün içe aktarma ve toplu güncelleme (`02 §10.7.2`).
- **Aksiyonlar**
  - **9.5.12 Kaydetmek** (`03 §8.1.1`–§8.1.6): yeni ürün ilk kayıtta Taslak doğar; başarı kısa süreli bildirimle söylenir (2.3.1.4). Zorunlu alanı boşaltan ya da yayın kapısını bozan kayıt kaydedilmez ve engel yerinde söylenir (2.12.1.5; K-799). Fiyat değişikliği fiyat geçmişine yazılır; fiyat düzenlemesi ve stok girişi işlem izine yazılmaz (`03 §8.1.3`, §8.1.10). Onay istemez.
  - **9.5.13 Yayına almak** (`03 §8.1.7`): kapı eksikse ürün yayına alınmaz ve eksik koşullar yan sütunda adıyla gösterilir — dijitalde dosyası eksik varyant, hizmette ifa süresi (K-799). Onay istemez; yayın durumu değişikliği işlem izine yazılır.
  - **9.5.14 Taslağa ve arşive almak** (`03 §8.1.8`): ürünün ve varyantın — varyantın kendi satırından — geçişleri serbesttir; yayındaki ürünün son Yayında varyantının arşive ya da taslağa alınması engellenir ve K-799'un mesajı önce ürünü taslağa ya da arşive almayı söyler (`03 §1.8.2`). Vitrinden kalkan kalem sepetlerden çıkar ve müşteriye bir kez söylenir (`03 §2.3.5`). Onay istemez.
  - **9.5.15 Kalıcı silmek** (`03 §8.1.9`): ürün yan sütundan, varyant kendi satırından silinir. Onay penceresi (OB-04, geri alınamaz — 2.4.2.2) silinen kayda bağlı açık siparişlerin sayısını söyler; silme engellenmez ve açık sipariş donmuş kalemiyle sürer (K-655; cümlesi K-797). Yayındaki ürünün son Yayında varyantı silinmez (K-674; K-799).
  - **9.5.16 Önizlemek** → E-04 (3.4.11): taslak ürün "Taslak" bandıyla açılır (§2.9.2); önizleme kaydedilmiş hâli gösterir.
  - **9.5.17 İndirim tanımlamak** (`03 §8.1.11`): indirimli fiyat bir varyantta referansın altına inmiyorsa, %100 girildiyse ya da yuvarlanmış indirimli fiyat bir varyantta sıfıra iniyorsa indirim kaydedilmez ve sebebi yerinde söylenir (`02 §3.9.1`, §3.9.5; K-600; K-799).
  - **9.5.18 Stoğu ya da kontenjanı girmek** (`03 §8.1.3`): ayrılmış adedin altına inen değer reddedilir; mesaj ayrılmış adedi ve onu tutan siparişleri gösterir; malı gerçekten olmayan firma siparişi E-37'de firma iptaliyle kapatır (K-653; 3.4.19). Artırmak ve kontenjanı boşaltmak serbesttir.
  - **9.5.19 Dosya yüklemek ve silmek** (`03 §8.1.6`): yükleme ilerlemeyi gösterir ve sürerken form kaydedilemez (2.12.8.4); yayındaki bir varyantı dosyasız bırakacak silme engellenir (K-799). Dosya güncellemesi bildirim üretmez (`03 §3.5.2.8`).
  - **9.5.20 Eşzamanlı düzenleme** (OB-10, kayıt varyantı; `02 §3.31.1`): ikinci kaydeden kaydın o arada değiştiğini görür ve iki yoldan birini seçer — güncel hâli açmak ya da uyarıyı görerek üzerine yazmak; metinler K-800'dedir.
- **9.5.21 Validasyonlar.** Ad zorunlu ve P-27 ile sınırlı · fiyat sıfırdan büyük ve en çok iki ondalıklı (`02 §3.8.4`); indirim yürürken yuvarlanmış indirimli fiyatı sıfıra inecek fiyat reddedilir ve sebebi yerinde söylenir — mesajı K-799'dadır (`02 §3.9.1`; `03 §3.5.1.13`) · stok kodu zorunlu ve tekil (K-801) · stok tam sayı ve ayrılmış adedin altında olamaz · kargoya verme süresi P-5'in çitinde, ifa süresi P-44'ün çitinde · görsel ve dosya P-22…P-26'nın sınırlarında (2.12.8.3) · en fazla iki seçenek boyutu · fiziksel üründe üretim yeri zorunlu · ölçü birimi seçiliyse her varyantın net miktarı sıfırdan büyük ve en çok üç ondalıklı — boş net miktarlı varyant alan mesajıyla gösterilir (K-1020). Ret alan mesajıdır, yayın kapısının ve engellerin mesajı yerinde kalıcıdır (K-799). Alan envanteri §7.2'dedir — 7.2.4.
- **9.5.22 Durum × rol varyantları.** Tipe göre alanlar değişir: fiziksel üründe stok, zorunlu üretim yeri ve kargoya verme süresi; dijital üründe dosya ve isteğe bağlı üretim yeri, stok alanı yok (`02 §3.8.5`); hizmette ifa süresi ve kontenjan (`02 §3.2.2`, §3.6.2). Yayın durumuna göre yan sütunun düğmeleri değişir (`03 §1.8.1`): taslakta "Önizle", yayına alma ve arşive alma · yayında "Sitede gör", taslağa ve arşive alma · arşivde "Sitede gör", yayına alma ve taslağa alma; arşivdeki ürünün adresi herkese "Bu ürün artık satılmıyor" sayfasını döner ve "Sitede gör" onu açar (E-05; `02 §3.7.6`; K-827). Tam matris §6.3'tedir — 6.3.5.
- **9.5.23 Boş / yükleniyor / hata durumları.** Yeni ürünün formu boş gelir: KDV oranı varsayılanla; stok kodu alanı boştur; ad girilmişse kayıtta sistemin önerisi yazılır, kayıttan sonra alanda görünür ve değiştirilebilir (formda yazarken önerilmez; K-1635) — ad boşken öneri gelmez ve alan zorunlu kalır (K-801, K-885, K-1189 (3)). Görsel ve dosya yüklemesi kendi yerinde ilerler (2.12.8.4); kayıt beklenmeyen bir sebeple tamamlanamazsa form korunur (§2.7.3.1); sayfa açılamazsa §2.7.3.2.
- **9.5.24 Responsive notları.** Dar ve orta sınıfta tek sütundur; yan sütunun yayın durumu ve kapı koşulları formun başına gelir. Varyant tablosu dar sınıfta varyant kartlarına döner — kart seçenek değerlerini, fiyatı, stoğu ve yayın durumunu taşır, öteki alanlar kart açılınca gelir (§2.13.4). Hiçbir alan bir sınıfta gizlenmez.

*Kaynak: `02 §3.2.2`, §3.2.3, §3.3.1–§3.3.4, §3.4.4, §3.5.3, §3.6.2, §3.6.4, §3.6.7, §3.7.1, §3.7.3–§3.7.8, §3.8.1, §3.8.2, §3.8.4, §3.8.5, §3.9.1, §3.9.3, §3.9.5, §3.11.2, §3.11.4, §3.11.6, §3.11.7, §3.12.2, §3.12.7, §3.12.8, §3.23.1, §3.30.2, §3.31.1, §5.1, §5.11, §6.6, §7.3.4, §10.1.2, §10.1.3, §10.7.2, §11.1 · `03 §1.4.4`, §1.8.1, §1.8.2, §1.10.1, §2.3.5, §3.5.1.1, §3.5.1.4–§3.5.1.7, §3.5.1.9–§3.5.1.14, §3.5.1.16, §3.5.2.8, §4.1.23, §4.1.27, §6.3.1.1, §8.1.1–§8.1.11 · `10 §2` KP-39–KP-45, KP-76 · K-737, K-797, K-798, K-799, K-800, K-801, K-805, K-827, K-885 · devir: K-509 (sebep listesi), K-511 (fiyat etiketi alanları), K-538 (yayın kapısının engeli), K-564 (üretilen alternatif metin), K-573 (ölçü birimi hatırlatması), K-600 (sıfır fiyat ve %100 indirim), K-653 (ayrılmış adet), K-655 (silme onayı), K-674 (son varyantın silinmesi); `02 §3.3.4`'ün stok kodu devri — K-801 · K-1019, K-1020 (Aşama 5 — Veri modeli aşamasının workshop'unun 2. oturumu — net miktar varyant tablosunda), K-1023 (üretim yerinin listesi).*

### 9.6 E-34 — Kategori ağacı

- **9.6.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Katalog › Kategoriler'i (3.2.5). Çıkış: çerçevenin geçişleri (§3.2). Ürünün kategorilere asılması ürün formundadır (9.5.3).
- **9.6.2 İlk görülen:** kategori ağacı; birincil düğme "Yeni kategori" — birinci seviyede kategori açar.
- **Bilgi hiyerarşisi**
  - **9.6.3** (1) Başlık ve "Yeni kategori" · (2) ağaç — en fazla üç seviye (P-20; `02 §3.4.1`); aynı seviyedeki kategoriler adlarının alfabetik sırasıyla dizilir (K-805). Her düğüm: kategorinin adı · doğrudan asılı ürün sayısı ve alt kategori sayısı · yayında ürünü yoksa — alt dallarında da — vitrin menüsünde görünmediğini söyleyen satır metni (`02 §3.28.6`) · düğümün işlemleri: alt kategori ekle — üçüncü seviyede yoktur —, yeniden adlandır, taşı, sil.
  - **9.6.4 Yoktur:** kategorilerin elle sıralanması (K-805) · üç seviyeden derin dal (`02 §3.4.1`) · ürünün bu ekrandan asılması — asma ürün formundadır (`02 §3.4.4`).
- **Aksiyonlar**
  - **9.6.5 Eklemek ve yeniden adlandırmak** (`03 §8.1.14`): ad girilir; başarı kısa süreli bildirimle söylenir (2.3.1.4). Onay istemez.
  - **9.6.6 Taşımak** (`03 §8.1.14`): düğüm için yeni üst kategori ya da birinci seviye bir seçim listesinden seçilir — işlem klavyeyle de yapılır (§2.1.4). Üç seviyeyi aşacak ya da kategoriyi kendi alt dalına götürecek taşıma yapılmaz ve sebebi yerinde söylenir (`02 §3.4.6`; K-799). Onay istemez.
  - **9.6.7 Silmek** (`03 §8.1.14`): içinde ürün ya da alt kategori bulunan kategori silinmez; engel, engelleyenlerin sayısıyla yerinde söylenir ve önce taşımayı önerir (`02 §3.4.5`; K-799). Boş kategori silinir; onay istemez — kalıcı silme onayları kaynakta sayılıdır ve kategoriyi saymaz (2.4.2).
- **9.6.8 Validasyonlar.** Ad zorunludur ve P-27'nin karakter tavanını aşamaz — alan mesajı (OB-12). Alan envanteri §7.2'dedir — 7.2.5.
- **9.6.9 Durum × rol varyantları.** Kategorinin durumu yoktur; menüdeki görünürlüğü yayındaki ürünlerden okunur ve düğümün satır metni bunu söyler (9.6.3). Yayında ürünü olmayan kategorinin adresi vitrinde boş kategori sayfası döner (E-02; `02 §3.28.6`). Tam matris §6.3'tedir — 6.3.6.
- **9.6.10 Boş / yükleniyor / hata durumları.** Hiç kategori yoksa boş hâl satırı "Yeni kategori"yle ilk kaydı açtırır (§2.7.1.2); ürün ana kategorisi olmadan yayına alınamadığı için satır bunu da söyler (`02 §3.7.3`). Sayfa açılamazsa §2.7.3.2.
- **9.6.11 Responsive notları.** Dar sınıfta ağaç katlanarak açılır, düğümün işlemleri düğümün kendi menüsündedir ve taşıma seçim listesiyle yapılır — sürükle-bırak gerekmez. Uzun kategori adı satır kırar.

*Kaynak: `02 §3.4.1`, §3.4.4–§3.4.6, §3.7.3, §3.28.6, §6.6.2, §6.6.3, §10.1.2 · `03 §2.1.2`, §3.5.1.2, §3.5.1.3, §8.1.14 · `10 §2` KP-41 · K-799, K-805.*

### 9.7 E-35 — Kuponlar

- **9.7.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Katalog › Kuponlar'ı (3.2.6). Çıkış: çerçevenin geçişleri (§3.2). Kupon listesi ve kuponun formu aynı ekrandadır.
- **9.7.2 İlk görülen:** kupon listesi, en yeni eklenen önce; birincil düğme "Yeni kupon".
- **Bilgi hiyerarşisi**
  - **9.7.3 (1) Liste** (OB-20; K-802): satır — kod · tür ve değer — yüzde ya da tutar · asgari sepet tutarı · geçerlilik aralığı · kullanım — kullanılmış, ayrılmış ve toplam adet · geçerlilik hâli: başlamadı · geçerli · süresi doldu · hakkı doldu. Hâl bir satır metnidir, rozet değildir — kuponun durum makinesi yoktur (`03 §1.10.2`).
  - **9.7.4 (2) Kuponun formu** — listenin satırı ya da "Yeni kupon" ekranın içinde açar (OB-12): kod — kuponlar arasında tekil, büyük-küçük harf ayrımı olmadan (K-806) · tür — yüzde ya da sabit tutar (`02 §3.10.2`) · değer · asgari sepet tutarı — sabit tutarlı kuponda zorunlu, yüzdeselde isteğe bağlı (`02 §3.10.4`) · başlangıç ve bitiş (OB-16, tarih aralığı) · toplam kullanım adedi — kişiye özel kod adedi 1 olan koddur (`02 §3.10.5`) · kullanılmış ve ayrılmış hakların sayısı, salt okunur (`02 §3.10.6`; K-654).
  - **9.7.5 Yoktur:** kuponun silinmesi — kampanya bitiş tarihi öne çekilerek durdurulur (K-806; `03 §8.1.13`) · arama ve süzgeç (K-737) · siparişe ikinci kod (`02 §3.10.1`).
- **Aksiyonlar**
  - **9.7.6 Kuponu kaydetmek** (`03 §8.1.12`, §8.1.13): başarı kısa süreli bildirimle söylenir (2.3.1.4); onay istemez. Değişiklik yalnız yeni siparişlere işler; onaylanmış siparişteki kupon payı donmuştur (`02 §3.10.3`; K-806). Kullanım adedi kullanılmış ve ayrılmış hakların toplamının altına indirilemez; K-799'un mesajı kampanyayı durdurmanın yolunu da söyler (K-654). Kampanyayı durdurmak bitiş tarihini öne çekmektir: yeni siparişte kupon kabul edilmez, ayrılmış haklar onaylanmış siparişlerde kalır.
  - **9.7.7 Eşzamanlı düzenleme** — OB-10'un kayıt varyantı (`02 §3.31.1`; K-800).
- **9.7.8 Validasyonlar.** Kod zorunlu ve tekil (K-806) · değer sıfırdan büyük · yüzdesel kupon %100'e ulaşamaz · sabit tutarlı kuponun asgari sepet tutarı kupon tutarından büyük · bitiş başlangıçtan önce olamaz · kullanım adedi tam sayı ve 9.7.6'nın sınırında (`02 §3.10.4`, §3.10.6; `03 §3.5.1.8`, §3.5.1.15). Ret alan mesajıdır; metinleri K-799'dadır. Alan envanteri §7.2'dedir — 7.2.6.
- **9.7.9 Durum × rol varyantları.** Geçerlilik hâli tarih aralığından ve kalan haktan okunur (`03 §1.10.2`; Z-22); süresi ya da hakkı dolmuş kupon düzenlenebilir — bitiş ileri alınır ya da adet artırılırsa yeniden geçerli olur. Tam matris §6.3'tedir — 6.3.7.
- **9.7.10 Boş / yükleniyor / hata durumları.** Hiç kupon yoksa boş hâl satırı "Yeni kupon"la ilk kaydı açtırır (§2.7.1.2). Kayıt beklenmeyen bir sebeple tamamlanamazsa form korunur (§2.7.3.1); sayfa açılamazsa §2.7.3.2.
- **9.7.11 Responsive notları.** Geniş sınıfta form listenin yanında açılır; orta ve dar sınıfta listenin yerine gelir ve listeye dönüş taşır. Dar sınıfta liste kart listesidir — kart kodu, değeri, geçerlilik hâlini ve kullanımı taşır (§2.13.4; K-802).

*Kaynak: `02 §3.10.1`–§3.10.6, §5.11, §6.6.8, §6.6.15, §10.1.2 · `03 §1.4.4`, §1.10.2, §3.5.1.8, §3.5.1.15, §4.1.25, §8.1.12, §8.1.13 · K-737, K-799, K-800, K-802, K-806 · devir: K-565 (kupon formu), K-654 (kullanılmış ve ayrılmış haklar).*

### 9.8 E-36 — Sipariş listesi

- **9.8.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Siparişler'i (3.2.2) · ana sayfanın sayaçları — beşinin süzülmüş hâli (3.4.2) · ana sayfanın "e-posta ulaşmadı" ve kart iadesi uyarı satırları (3.4.3) · "Müşteriden beklenenler"in "Tümünü gör"ü (3.4.5) · sipariş ayrıntısından listeye dönüş (3.4.20) · iletişim talebi ayrıntısının "Siparişlerde ara"sı (3.4.21). Çıkış: sipariş satırı → E-37 (3.4.6).
- **9.8.2 İlk görülen:** siparişler en yeni önce; sayaçtan ya da uyarıdan gelindiyse süzgeç seçili ve adı listenin başında durur. Ekranın birincil düğmesi yoktur; satır siparişi açar (K-802).
- **Bilgi hiyerarşisi**
  - **9.8.3 (1) Arama** — tek alan: sipariş numarası ya da siparişin iletişim e-postası (`03 §8.2.11`; K-714). Değer tam eşleşmeyle aranır; e-postada büyük-küçük harf ayrımı yoktur (K-802). Teyit akışları, iletişim talebindeki numara ve telefonla ulaşan müşteri siparişe bu yoldan varır (`03 §6.2.1.2`).
  - **9.8.4 (2) Süzgeçler** (K-802): Sipariş durumu — altı değer, birden çok seçilebilir · Ödeme durumu — beş değer, birden çok seçilebilir · bekleyen iş ve işaret — tek seçim: ödeme onayı bekleyen · kargoya verilecek · teslim işareti bekleyen · tamamlanmayı bekleyen hizmet · iade ve geri ödeme bekleyen · "IBAN bekleniyor" · "e-posta ulaşmadı". İlk beşi ana sayfanın aynı adlı sayaçlarının kapsamını süzer (`02 §10.6.1`); "açık talep" sayacı Talepler'e götürür (3.4.2). Arama ile süzgeçler birlikte uygulanır.
  - **9.8.5 (3) Tablo** (OB-20; K-802) — satır: sipariş numarası · sipariş tarihi · alıcı adı ve iletişim e-postası · kalemler — ilk kalemin adı ve kalan kalem sayısı · toplam · ödeme yöntemi · Sipariş durumu ve Ödeme durumu rozetleri, yan yana (2.5.1.1, 2.5.1.2; K-777) · panel işaretleri — "e-posta ulaşmadı", "ödeme sonucu alınamadı", "geri ödeme gerçekleşmedi", "geri ödeme sonucu bekleniyor" (K-940), "e-posta düzeltildi" (2.5.3) · süre — siparişte işleyen sürelerden kalanı en az olanı, adıyla; aşılmışsa aşım (2.6.3, 2.6.6).
  - **9.8.6 (4) Sayfa gezinmesi** — sayfa başına 25 sipariş (§2.13.3).
  - **9.8.7 Sıra** (K-802): en yeni önce. Süreli bir bekleyen iş süzgecinde — kargoya verilecek, tamamlanmayı bekleyen hizmet, iade ve geri ödeme bekleyen, "IBAN bekleniyor" — kalan süresi en az olan önce, süresi aşılmış sipariş en başta; süre sayacı olmayan satır sonda. Sıra firmanın yükümlülük sürelerinden kurulur; müşterinin iade malını gönderme süresi (Z-42) sıraya girmez — dolunca firmanın yapacağı bir işlem başlamaz (K-1637). Ziyaretçiye ve yöneticiye sıralama seçeneği sunulmaz.
  - **9.8.8 Yoktur:** toplu işlem — toplu kargoya verme, toplu durum değişikliği, toplu yeniden gönderim (`02 §10.7.2`; K-761) · satırdan işlem — işlemler siparişin ayrıntısındadır; zamana duyarlı iş sayaç → liste → sipariş yolunda en çok üç adımdır (2.1.2; K-741) · tarih aralığı, ödeme yöntemi ve tutar süzgeci (K-714, K-802) · elle sipariş oluşturma (`02 §10.4.1`) · listeden dışa aktarma — Raporlar'dadır (E-53; `02 §10.7.1`).
- **Aksiyonlar**
  - **9.8.9 Aramak ve süzmek** — liste ilk sayfasına döner; seçili süzgeçlerin adı listenin başında durur ve tek dokunuşla kaldırılır (§2.13.3). Onay ve mesaj yoktur.
  - **9.8.10 Siparişi açmak** — satır → E-37 (3.4.6); listeye dönüş bırakılan sayfayı, aramayı ve süzgeci bulur (3.4.20).
- **9.8.11 Validasyonlar.** Arama alanı serbest metindir; biçim denetimi yoktur — eşleşme yoksa boş hâl satırı çıkar.
- **9.8.12 Durum × rol varyantları.** Kendiliğinden iptal edilmiş ödenmemiş sipariş müşterinin listesinde görünmez, burada İptal edildi + Başarısız rozetleriyle görünür (`03 §3.2.2.4`, §3.2.1.19). Açık ödenmemiş siparişler "ödeme onayı bekleyen" ve Bekliyor süzgeçleriyle görülür; şüpheli olanlar siparişin ayrıntısında firma iptaliyle kapatılır (`03 §6.3.1.2`; K-613). Teslim edilemedi siparişleri "kargoya verilecek" süzgecindedir (`03 §3.5.2.3`; K-535). Satış kapısının durumu listeyi etkilemez (`03 §1.10.8`). Tam matris §6.3'tedir — 6.3.8.
- **9.8.13 Boş / yükleniyor / hata durumları.** Hiç sipariş yoksa boş hâl satırı neyin olmadığını söyler; ilk kaydı açan düğme yoktur — siparişler vitrinden gelir (§2.7.1.2; `02 §10.4.1`); satırın çıkış yolu "Ana sayfaya dön" bağlantısıdır ve panelin ana sayfasına (E-31) götürür (3.4.26). Arama ya da süzgecin sonucu boşsa satır aramayı ve süzgeci kaldırma yolunu taşır; sıfır sayaçtan gelinen liste boş hâl satırıyla açılır (3.4.2). Tablo kendi yerinde yüklenir (§2.7.2); sayfa açılamazsa §2.7.3.2.
- **9.8.14 Responsive notları.** Geniş sınıfta tablodur. Orta sınıfta alıcı, kalemler ve ödeme yöntemi satırın altına iner. Dar sınıfta kart listesidir ve kart dört bilgiyi şu öncelikle taşır: (1) sipariş numarası ve tarihi · (2) iki rozet · (3) işaretler · (4) toplam ve süre; kartın birincil işlemi siparişi açmaktır, alıcı ve kalemler ayrıntıdadır (§2.13.4; K-741, K-802). Arama ve süzgeçler dar sınıfta listenin üstünde açılır bölümdedir.

*Kaynak: `02 §3.17.8`, §5.4, §5.5, §6.7, §9.1.6, §10.1.2, §10.4.1, §10.6.1, §10.7.1, §10.7.2 · `03 §1.7.3`, §2.5.1.3, §2.5.1.4, §2.6.5, §3.1.1, §3.2.1.1, §3.2.1.19, §3.2.2.4, §3.5.2.3, §3.5.2.13, §4.1.7, §4.1.29, §6.1.4.3, §6.2.1.2, §6.3.1.1, §7.1.37, §7.1.38, §8.2.1, §8.2.11, §8.6.4.3, §8.9.1, §9.4.5, §10.1.1.3, §10.1.2.6 · `10 §2` KP-46, KP-50 · K-741, K-761, K-766, K-777, K-802, K-940 · devir: K-522, K-535, K-585 ("e-posta düzeltildi" işareti), K-611, K-612 (işaret), K-613 (açık ödenmemiş siparişlerin görünümü), K-675 (işaretlerin kalkışı), K-714 (arama ve süzgeç); `03 §8.2.11`'in "ekranın biçimi" devri — K-802.*

### 9.9 E-37 — Sipariş ayrıntısı

- **9.9.1 Aktör · giriş · çıkış.** Yönetici. Giriş: sipariş listesinin satırı (3.4.6) · ana sayfanın "IBAN bekleniyor" satırı (3.4.5) · Talepler'in ayıp talebi satırı — siparişin ayıp talepleri bölümüne (3.4.8) · üye kaydı görünümünün bağlı siparişi (3.4.14) · ürün formunda ayrılmış adedi tutan sipariş (3.4.19) · oturumsuz gelişte girişten sonra (3.5.14, §3.6.1). Çıkış: listeye dönüş — bırakılan sayfa ve süzgeçle (3.4.9, 3.4.20) · işlemler ekranda kalır (3.4.7) · kargo şirketinin takip sayfası (§4.4.4).
- **9.9.2 İlk görülen:** sipariş numarası, iki rozet ve — varsa — panel işaretleri; altında hattın sıradaki zorunlu adımı birincil düğme olarak, işleyen süresiyle (K-803). Zorunlu adım kalmamışsa birincil düğme yoktur.
- **Bilgi hiyerarşisi** — geniş sınıfta iki sütun: solda işin, sağda kaydın bölümleri (K-803):
  - **9.9.3 (1) Başlık:** sipariş numarası ve tarihi · Sipariş durumu ve Ödeme durumu rozetleri, yan yana ve adlarıyla (2.5.1.1, 2.5.1.2; K-777) · ödeme yöntemi · siparişin üye hesabıyla mı girişsiz mi verildiği — e-posta düzeltmesi yalnız girişsiz siparişte sunulur (`02 §10.4.11`) · "Listeye dön".
  - **9.9.4 (2) İşaretler** — siparişin beş işareti, koşul sürdükçe ve metinleriyle (2.5.3; `03 §1.7.3`): **"e-posta ulaşmadı"** — altında ulaşmayan e-postalar tek tek: bildirimin adı, ilk gönderim tarihi ve gittiği adres; her satırda "Yeniden gönder", birden çok satır varsa "Hepsini yeniden gönder"; altında adres hatırlatması (2.5.4; K-761, K-799) · **"ödeme sonucu alınamadı"** — sağlayıcının son sorgusunun sonucunun beklendiği; işlem yoktur, sonuç gelince ya da kurulumun komutuyla (sorgulanamayan sipariş — panelden çağrılmaz) olağan geçiş işler ve işaret kalkar (`03 §1.7.3.2`, §10.1.1.3; K-1283) · **"geri ödeme gerçekleşmedi"** — K-798'in uyarısı ve yanında kart iadesini yeniden deneme ile havale yolunu açma (9.9.24) · **"geri ödeme sonucu bekleniyor"** — kart iadesinin sonucunun sağlayıcıdan beklendiği; uyarısı iadenin sağlayıcıda gerçekleşmiş olabileceğini ve önce sağlayıcının panelinde bakılacağını söyler; yanında "Gerçekleşmedi olarak işaretle" (9.9.24) — yeniden deneme ve havale yolu sunulmaz; sonuç gelince işaret kalkar ya da "geri ödeme gerçekleşmedi"ye döner (`03 §1.7.3.7`, §8.3.3.4; K-940) · **"e-posta düzeltildi"** — e-posta geçmişine (9.9.12) götüren bağlantıyla; işaret kalkmaz (`03 §1.7.3.6`). İşaret "e-posta ulaşmadı" ile birlikte durduğunda ikisi ayrı ayrı okunur (2.5.4). Kalemin işaretleri — "IBAN bekleniyor" ve "iade malı bekleniyor" — kalemin satırındadır (9.9.6); geç gelen ödemenin geri ödemesindeki "IBAN bekleniyor" siparişte durur (2.5.3.4; K-1075, K-1108).
  - **9.9.5 (3) Sıradaki adım ve işlem grupları** — birincil düğme hattın sıradaki zorunlu adımıdır (`02 §10.5.1`; K-803): Alındı + Bekliyor'daki havale siparişinde "Ödendi olarak işaretle" — yanında siparişe donmuş IBAN, ödenecek toplam ve son ödeme günü (`03 §8.2.2`; K-663) · Hazırlanıyor'da açık fiziksel kalem varken "Kargoya ver" — yanında kargoya verme sözü ve kalanı (2.6.3; Z-10) · Kargoya verildi'de açık fiziksel kalem varken "Teslim edildi olarak işaretle" — fiziksel kalemlerin hepsi kargodayken cayma beyanıyla ya da gecikme feshiyle kapanmışsa sipariş düzeyinde zorunlu adım kalmamıştır ve yol "Sipariş işlemleri"nin teslim edilemedi işareti ile siparişi kapatmadır (`03 §1.4.3`, §1.11.40) · sipariş düzeyinde zorunlu adım kalmamış ve açık hizmet kalemi varken ilk açık hizmet kaleminin "Tamamlandı olarak işaretle"si — ifa süresinin kalanıyla (Z-39). Süre aşıldıysa gösterge aşımı ve K-798'in kanuni faiz uyarısını yerinde kalıcı mesajla söyler (2.6.3; `03 §8.2.4`). Açık olan öteki sipariş işlemleri iki grupta durur (K-803) — **"Sipariş işlemleri"** sıradaki adımın altında: teslim edilemedi işareti, kargoya yeniden verme, siparişi kapatma, firma iptali, başka kanaldan gelen cayma ya da gecikme feshi bildiriminin kaydı, tutar bazlı geri ödeme, IBAN isteği · **"Düzeltmeler":** adres, kargo şirketi ve takip numarası, teslim tarihi, durum geçişi, misafir siparişinin e-postası — kalemlerden ve ayıp taleplerinden sonra, sol sütunun sonunda; adres düzeltme formları kalemlerden önce gelmez (K-1665). Açık olmayan işlem gösterilmez (`03 §1.11.15`–§1.11.41). Kalemin işlemleri kalemin satırındadır.
  - **9.9.6 (4) Kalemler** — her kalem siparişe donmuş hâliyle (`02 §3.23.1`): görsel, ürün adı ve seçenek değerleri · tip · adet ve açık adet — bir kısmı kapanmış kalemde ikisi birlikte (K-790, K-795) · birim fiyat, indirim ve kupon payı, satır tutarı · cayma istisnası ve sebebi — koşullu sebepte koşulu (`02 §7.3.4`) · **kalemin kayıtları** — kaydın adı, tarihi ve kapsadığı adet; aynı türden ardışık kayıtlar ayrı ayrı (2.5.2; `02 §5.8`): teslim işareti ve teslim tarihi · iptal kaydı — firma iptalinde sebebiyle; Z-10 ya da Z-39 aşıldıktan sonra yapılmış iptalde K-798'in kanuni faiz uyarısıyla (`03 §2.7.2`, §2.7.3) · çıkarma kaydı · gecikme feshi — K-798'in kanuni faiz uyarısıyla · cayma beyanı — tarih damgası, fiziksel kalemde iade adresi ve, teslimden sonra, gönderme süresinin kalanı ya da geçtiği (Z-42; K-494) · iade teslim alma — ulaşma tarihi ve ulaşan adet · iade reddi · "mal dönmedi" kapanışı · IBAN isteği — tarihi ve sebebi · dijital kalemde indirme sayacı — yapılan indirme ve hak (`03 §1.7.1.11`) · **kalemin işaretleri** — "IBAN bekleniyor" ve "iade malı bekleniyor", bekleyen adetle (2.5.3.4, 2.5.3.5) · **bekleyen geri ödeme** — işleme giren adetler, sistemin hesapladığı tutar (`02 §7.1.7`; K-788), hat ve — havalede — müşterinin girdiği IBAN, salt okunur (OB-14, panelde salt okunur), kalan süresiyle (2.6.3; K-491) · **kalemin işlemleri** (9.9.25–9.9.29).
  - **9.9.7 (5) Ayıp talepleri** — siparişin ayıp talebi bölümü (K-751, K-764): her talep kalemin adı ve ayıplı adediyle, açıklaması, açılış ve yeniden açılış tarihleri, durum rozeti (2.5.1.5) ve fiziksel kalemde talebe yazılmış iade adresiyle (`03 §8.4.10`; K-793). Talebin B-9'u ulaşmamışsa "e-posta ulaşmadı" işareti talebin satırında da görünür (2.5.3.1; K-760). İşlemleri 9.9.30'dadır. Talep yoksa bölüm görünmez.
  - **9.9.8 (6) Tutar ve ödeme kaydı** — donmuş döküm: kalemlerin toplamı, indirim ve kuponun payı — kupon koduyla —, KDV, kargo ücreti ya da "Kargo ücretsiz", toplam — ödeme kaydı varken "Ödenen toplam", yokken (ödeme bekleniyor ya da gerçekleşmedi) "Sipariş toplamı"; tutar aynı donmuş toplamdır (`02 §3.23.2`; K-1659). Döküm kısmi iptal ve iadeden sonra yeniden hesaplanmaz (`03 §3.3.10`). Ödeme kaydı tarih sırasıyla: ödeme — yöntem, tarih, tutar · her geri ödeme — tarih, tutar, yol, bağlı olduğu kalem ve adet ya da tutar bazlı olduğu, kart iadesinde sonucu (başlatıldı, sonucu bekleniyor, gerçekleşti, gerçekleşmedi) — yönetici "gerçekleşmedi" diye işaretledikten sonra sağlayıcıdan iadenin gerçekleştiği bilgisi gelirse sonuç siparişe işlenmez ve geri ödemenin satırında yerinde kalıcı uyarı durur: iade sağlayıcıda gerçekleşmiştir, aynı para ikinci kez gönderilmiş olabilir (`02 §7.2.8`; `03 §8.3.3.4`; K-940) · iptal edilmiş siparişe geç gelen kart ödemesi ve sistemin onu geri ödemesi — sipariş İptal edildi + Başarısız kalır (`03 §3.2.1.16`; K-589).
  - **9.9.9 (7) Teslimat** — fiziksel kalem varsa: kargoya verme sözü — siparişe donmuş (`02 §3.23.1`) · kargo şirketi ve takip numarası ya da "kendi aracımızla teslim" beyanı, listedeki şirkette "Takip et" · teslim tarihi (`02 §3.20.7`, §3.20.8). Fiziksel kalemsiz siparişte bölge yoktur; söz kalkmış ve kargo bilgisi yoksa (fesih, kapanış) bölge başlığıyla birlikte çizilmez (K-1659).
  - **9.9.10 (8) Müşteri ve adresler** — alıcı adı, siparişin iletişim e-postası, teslimat telefonu, teslimat ve fatura adresi, siparişe donmuş hâliyle — firma düzelttiyse düzeltilmiş hâliyle (`02 §3.23.3`); yönetici müşteriye bu bilgilerle sistemin dışında ulaşır (`03 §8.3.3.9`). Altında **adres geçmişi:** her adres düzeltmesinin eski ve yeni değeri — teslimat telefonu dahil —, düzeltmeyi yapan yönetici ve tarih; geçmiş müşteriye görünmez (5.16.10) ve kandırılmış düzeltmede ilk adresi gösterir (`02 §10.4.2`, §6.3.6; `03 §8.4.1`).
  - **9.9.11 (9) İç not** — tek serbest metin alanı; alanın üstünde notun müşteriye hiçbir yerde görünmediği yazar (`02 §10.4.7`). Siparişin kişisel verisi imha edilmişse alan kapalıdır: not yazılamaz ve alanda not yoktur (`02 §10.4.7`; K-1095).
  - **9.9.12 (10) E-posta geçmişi** (K-804): siparişin müşteriye giden bildirimleri tarih sırasıyla — bildirimin adı (B-1…B-16), gönderim tarihi, gittiği adres ve sonucu: gönderildi ya da "e-posta ulaşmadı"; panelden yeniden gönderim ayrı satırdır; satırlar gönderim kaydının süresince durur — ödemesi hiç alınmamış siparişte üç yıldan sonra adres boştur (Z-43; `03 §5.1.7`; K-951) · misafir siparişinin e-posta düzeltmeleri — eski ve yeni adres, düzeltmeyi yapan yönetici ve tarih (`02 §10.4.11`; K-586). Geçmiş müşteriye görünmez (5.16.10). Firmaya ve yöneticilere giden bildirimler (F-1…F-6) burada değildir.
  - **9.9.13 (11) Belgeler** — açılıp kapanan bölümler: siparişin onaylandığı sürümleriyle Ön Bilgilendirme Formu ve Mesafeli Satış Sözleşmesi · siparişin onaylandığı gün yürürlükteki aydınlatma metni · işaretlenen onay kutularının kaydı (`02 §3.23.3`, §3.24.6; `03 §5.1.7`). İki belge müşterinin onay anındaki adını, adresini ve e-postasını gösterir; adres ya da e-posta düzeltmesi belgeyi değiştirmez — güncel değer siparişin bilgilerinde, önceki değerler geçmişlerde durur (9.9.10, 9.9.12; K-1027).
  - **9.9.14 Yoktur:** elle sipariş oluşturma, kalem ekleme ve fiyat değiştirme (`02 §10.4.1`, §10.4.3) · panelden müşteriye yanıt yazma (`02 §10.1.2`) · "geri al" düğmesi — yanlış geçiş düzeltmeyle düzeltilir (`02 §7.6.1`) · fatura (`02 §3.25.2`) · havalede gelen tutar alanı (`02 §3.21.7`) · müşterinin IBAN'ını panelden girme — tek istisna başka kanaldan gelen bildirimdeki IBAN'ın aktarılmasıdır (`02 §10.1.2`) · siparişe süzülmüş işlem izi — iz E-52'de düz bir listedir (`02 §10.3.4`) · ters ibraz kaydı (`02 §3.21.11`) · kanuni faizin hesabı (`02 §7.2.3`).
- **Aksiyonlar** — her işlemin açık olduğu aralık `03 §1.11.15`–§1.11.41'dedir ve burada yinelenmez. İşlemin formu sayfanın içinde açılır; onay isteyen işlem formun son adımında pencereyi açar (2.4.4; 3.4.7); sonuç siparişin güncel hâlinde kalıcı durur — kısa süreli bildirimle verilmez (2.3.4). Düğme metinleri ve onay cümleleri K-797'dedir.
  - **9.9.15 "Ödendi" işareti** (`03 §8.2.2`, §1.11.15): onay penceresi siparişin IBAN'ını ve tutarını yineler; dijital kalemli siparişte K-798'in uyarısı cümleden önce gelir (`03 §1.6.1.1`). Gelen tutar sorulmaz (`02 §3.21.7`). İptal edilmiş siparişte sunulmaz; sitenin kesintisinde ertelenen iptalde ertelenen ana kadar sunulur (`03 §4.2.12`). Onay ister. Sonuç: Ö1 ve eşzamanlı geçişler, müşteriye B-4.
  - **9.9.16 Kargoya vermek ve yeniden vermek** (`03 §8.2.5`, §8.2.8, §1.11.16, §1.11.19): form — kargo şirketi ürünle gelen listeden, listede yoksa "Diğer" ve şirketin adı, takip numarası; ya da "kendi aracımızla teslim" (`02 §3.20.7`, §3.20.8). Form gidecek kalemleri salt okunur listeler: açık fiziksel kalemler — iptal edilmiş, çıkarılmış, feshedilmiş ve cayma beyanıyla kapanmış kalem gitmez; seçim yoktur, sipariş tek parça ve tek takip numarasıyla gider (`02 §3.20.3`; K-590). İkisi de onay ister. Sonuç: S5 ya da S8, B-5.
  - **9.9.17 Teslim işareti ve tarihi** (`03 §8.2.6`, §1.11.17): tarih alanı (OB-16, olay tarihi). Tarih bir cayma beyanının günüyle çakışırsa form teslimin beyandan önce mi sonra mı olduğunu sorar ve beyanın saatini gösterir; cevap zorunludur (2.12.5.2; `03 §3.3.34`; K-608). Onay istemez; sonuç S6, bildirim gitmez (`02 §9.2`).
  - **9.9.18 "Teslim edilemedi" ve siparişin kapatılması** (`03 §8.2.7`, §8.3.2.5, §1.11.18, §1.11.40): "Teslim edilemedi olarak işaretle" onay istemez; sonuç S7 — teslim edilmiş bir kalem varken açık kalem bırakmıyorsa sipariş aynı anda Teslim edildi'ye geçer (S11; `03 §8.2.7`, §8.3.2.5) —, B-6; sipariş "kargoya verilecek" sayacına girer (K-535). Açık kalemi kalmamış ve hiçbir kalemi teslim edilmemiş Teslim edilemedi siparişinde "Siparişi kapat" sunulur: sebep seçilmez, iptal kaydı ve geri ödeme açılmaz, B-7 gitmez (K-592, K-717); onay istemez — kaynak onu onay isteyen işlemler arasında saymaz (2.4.2).
  - **9.9.19 Firma iptali** (`03 §8.3.1`, §1.11.21): form — **kapsam:** ödeme beklenirken siparişin tamamı, salt okunur liste; ödemeden sonra açık kalemler seçilebilir listedir ve seçilen kalemin satırında adet alanı açılır (OB-12, 2.12.1.8 — üst sınır kalemin iptale açık adedi, varsayılan tamamı; K-794, K-795); Teslim edilemedi'de geri dönen açık fiziksel kalemler; dijital kalem, cayma beyanlı ve feshedilmiş adetler listede yer almaz · **sebep** (OB-15, firma iptali; "diğer"de açıklama zorunlu) · **uyarılar:** "stokta bulunamadı"da K-798'in yasal uyarısı (K-609); "müşteriyle anlaşıldı (müşteri talebi)"nde teyit hatırlatması (K-607); Z-10 ya da Z-39 aşılmışsa kanuni faiz uyarısı (`03 §8.3.1.1`). Onay ister; pencerenin cümlesi kapsama, hatta ve sebebe göre söyler (K-797). Sonuç: ödenmemiş siparişte S3 + Ö2; ödenmişte iptal kaydı ve kapanış kuralı; B-7 iptal anında, sebebiyle ve adetle; kart hattında kart iadesi kendiliğinden başlar ve onay istemez (2.4.6); havale hattında kalemde IBAN isteği ve B-14 (K-690).
  - **9.9.20 Başka kanaldan gelen bildirimin kaydı** (`03 §8.4.8`, §1.11.34, §1.11.41): form — **cayma:** kalem — kargoya verilmiş fiziksel kalemler ve ödemesi onaylanmış hizmet kalemleri; kargoya verilmemiş fiziksel kalem seçilemez ve form yolun "müşteriyle anlaşıldı" iptali olduğunu söyler (K-604) — ve seçilen kalemin satırında adet alanı (2.12.1.8 — varsayılan açık adedin tamamı; K-787) · **gecikme feshi:** kalem ve adet seçilmez; form feshin kapsadığı kalemleri işleme açık adetleriyle salt okunur listeler ve K-798'in kanuni faiz uyarısını gösterir (K-706, K-796) · ikisinde de bildirimin firmaya ulaştığı tarih (OB-16; ileri tarih K-799'un mesajıyla reddedilir; pencerenin bitiminden bir yıldan sonraya tarihli kayıt reddedilmez, pencere dışı uyarısı ve onayıyla alınır — K-1563) · bildirimin siparişin iletişim e-postasından geldiğini söyleyen seçenek ve onunla açılan IBAN alanı — biçim ve sağlama basamağıyla denetlenir; seçenek işaretsizse kayıt IBAN'sız yapılır (OB-14; `02 §10.4.10`; K-581, K-607) · formun başında K-798'in teyit hatırlatması (K-607) · tarih pencerenin dışındaysa K-798'in pencere dışı uyarısı — pencerenin bitiminden bir yıldan sonraya tarihli kayıtta uyarı ayrıca bildirimin bir yıllık süre dolmadan gönderilmiş olması gerektiğini ve gönderimin ispatının tüketicide olduğunu söyler (Mesafeli Sözleşmeler Yönetmeliği m.10/1, m.11/1, m.11/4) (K-1563) —, kalem mutlak istisnalıysa istisna uyarısı — ikisi birden doğruysa iki uyarı da, bu sırayla (K-1547) — ve tek onay kutusu; kutu işaretlenmeden onay penceresi açılmaz (K-606, K-709) · tarih kalemin teslim günüyse sıra sorusu (K-608). Onay ister (K-715). Sonuç: kalemde cayma beyanı ya da gecikme feshi, B-9; IBAN'sızsa IBAN isteği ve B-14.
  - **9.9.21 Geri ödemeyi işlemek** (`03 §8.3.3.2`, §8.3.3.3, §1.11.31): kalemin bekleyen geri ödemesinin yanında — geç gelen ödemenin geri ödemesinde siparişte (`02 §6.2.16`; K-1075) — durur; havale hattında IBAN yoksa düğmenin yerinde IBAN isteğinin beklendiği yazar (K-686). Onay penceresi tutarı ve — havalede — IBAN'ı yineler (K-797). Pencere açıkken müşteri IBAN'ı düzelttiyse işlem uygulanmaz ve güncel IBAN gösterilir (`03 §3.5.2.15`; 9.9.34). Havale hattında aynı yerde "Havale gerçekleşmedi" durur: onay istemez; IBAN silinir, sipariş sayfasında alan yeniden açılır ve kalem — geç gelen ödemenin geri ödemesinde sipariş — "IBAN bekleniyor"a döner (`03 §8.3.3.8`, §1.11.33; K-1131). Sonuç: Ö3–Ö5 — geç gelen ödemenin geri ödemesinde eksen değişmez —, B-8; kalem "iade ve geri ödeme bekleyen" sayacından düşer. Kart hattında geri ödemenin başlatıldığı an ile geri ödeme kaydının doğduğu an arasında satır, sipariş sayfası yenilenene kadar bekleyen geri ödemenin yerinde "başlatıldı" görünmez; kayıt doğunca `RefundOutcomePendingMark` ile hâl dört hâlden birini alır (`05 §4.6.1`).
  - **9.9.22 Tutar bazlı kısmi geri ödeme** (`03 §8.3.3.7`): form — tutar ve isteğe bağlı olarak bağlı olduğu kalem — kalemde açık "mal dönmedi" kapanışı (9.9.28) varsa kapanış da seçilir ve geri ödeme ona bağlanır (`02 §10.4.9`; K-1105); tutar siparişte ödenmiş ve henüz geri ödenmemiş tutarı aşamaz ve aşan değer alan mesajıyla reddedilir. Havale hattında önce IBAN istenir (9.9.23). Onay ister. Sonuç: Ö3–Ö5, B-8; kapatılmış kalem kapalı kalır (K-596).
  - **9.9.23 IBAN istemek** (`03 §8.3.3.6`, §1.11.39): havale hattında IBAN'ı olmayan bir geri ödeme için — ayıp talebinin para gerektiren çözümü, tutar bazlı geri ödeme, iade reddinden ya da "mal dönmedi" kapanışından sonraki ödeme kararı —; kalem seçilir — isteğin sebebi yöneticinin isteğidir (`06 §5.6.4` `AdminRequest`; K-1201). Onay istemez. Sonuç: kalemde IBAN isteği, B-14 ve ana sayfanın "Müşteriden beklenenler" listesinde satır (9.3.6). Yönetici IBAN girmez (`02 §10.1.2`).
  - **9.9.24 Kart iadesini yeniden denemek ya da havale yolunu açmak** (`03 §8.3.3.5`, §1.11.32): "geri ödeme gerçekleşmedi" işaretinin yanında, K-798'in uyarısıyla. Yeniden deneme bir geri ödemenin işlenmesidir ve onay ister (`03 §1.6.1.4`); müşteri IBAN girdikten sonra sunulmaz. Havale yolunu açmak onay istemez; sonuç kalemde — geç gelen ödemenin geri ödemesinde siparişte (`02 §6.2.16`; K-1075) — IBAN isteği ve B-14; IBAN girilene kadar yeniden deneme açık kalır. **Sonucu beklenen iadede** ("geri ödeme sonucu bekleniyor"; `03 §8.3.3.4`, §1.11.32) yeniden deneme ve havale yolu sunulmaz; işaretin yanında "Gerçekleşmedi olarak işaretle" durur — yönetici sağlayıcının panelinde iadenin gerçekleşmediğini gördüğünde kullanır. Onay istemez — kaynak onu onay isteyen işlemler arasında saymaz (2.4.2) —; düğme işaretin uyarısının altında durur. Sonuç: işaret "geri ödeme gerçekleşmedi"ye döner, sağlayıcıya sorgu durur, yeniden deneme ve havale yolu açılır; işlem izine yazılır, müşteriye bildirim gitmez (`02 §7.2.8`, §10.3.1; K-940).
  - **9.9.25 Kalem çıkarmak ya da adedini azaltmak** (`03 §8.4.2`, §1.11.22): kalemin satırında; adet alanı (2.12.1.8 — üst sınır kalemin açık adedi, varsayılan tamamı); sebep listesi yoktur. Kart hattında karta para gönderen çıkarma onay ister (`03 §1.6.1.5`); havale hattında IBAN isteği düşer (K-690). Sonuç: çıkarma kaydı, B-11; son açık kalemse kapanış kuralı.
  - **9.9.26 Hizmet kalemini tamamlamak** (`03 §8.2.9`, §1.11.20): kalemin satırında, ödeme onaylanmışken; adet seçilmez — işaret açık adetlerin tamamına düşer (K-792). Onay istemez; ödenmemiş siparişte sunulmaz (K-536).
  - **9.9.27 İade malını teslim almak, reddetmek ve stoğa eklemek** (`03 §8.3.2`, §1.11.28, §1.11.29): kalemin satırında — cayma beyanlı ya da feshedilmiş fiziksel kalemde, "mal dönmedi" ile kapatılmış kalemde ve ayıp talebinde sözleşmeden dönmenin geri alınan malında (K-808). Form: ulaşma tarihi (OB-16 — ileri tarih ve kalemin teslim tarihinden önceki tarih reddedilir; K-554) ve ulaşan adet (2.12.1.8 — varsayılan beyanın henüz ulaşmamış adedinin tamamı; K-794). Koşullu istisna sebebi kaleme donmuş kalemde form ikinci bir seçim taşır: teslim al ya da "iade reddedildi — koruyucu ambalaj açılmış"; ret onay ister (`03 §1.6.1.6`; K-656), teslim alma istemez. Ardından "Stoğa ekle" — teslim alınan adet kadar; varyant silinmişse ve retta sunulmaz (`03 §8.3.2.2`; K-791). Teslim alma geri ödemeyi başlatmaz; teslimden sonraki caymada geri ödemenin süresi ulaşma tarihinden işler ve kalemin bekleyen geri ödemesinde görünür (K-491). Havale hattında IBAN silinmişse teslim almayla kalemde IBAN isteği düşer (`03 §8.3.2.1`, §1.11.28). Kullanılmış, hasarlı ya da eksik dönen malda ret seçeneği yoktur (`03 §5.3.2.1`).
  - **9.9.28 "Mal dönmedi" kapanışı** (`03 §8.4.7`, §1.11.30): kalemin satırında, Z-42 geçmiş ve beyanın ulaşmamış adedi varken; adet alanı — üst sınır ve varsayılan ulaşmamış adet (2.12.1.8; K-794). Onay istemez; geri ödeme yapılmaz ve kapanış geri ödeme borcuna karar vermez — ödeme kararı 9.9.22 ile, havalede 9.9.23'ten sonra işler (K-596). Mal sonradan ulaşırsa 9.9.27 kalemi yeniden açar.
  - **9.9.29 İndirme hakkını yenilemek** (`03 §8.2.10`, §1.11.38): dijital kalemin satırında; onay istemez; sayaç sıfırlanır ve bildirim gitmez (K-683).
  - **9.9.30 Ayıp talebini yürütmek** (`03 §8.4.10`, §8.4.11, §1.11.37): talebin satırında "Çözüldü olarak işaretle" ve — Z-18 içinde — "Yeniden aç"; ikisi de onay istemez ve müşteriye bildirilmez (`02 §9.2`). Müşteri yeniden açarken ayıplı adedi artırdıysa talebin satırı yeni adedi gösterir, artış durum geçmişindedir ve sözleşmeden dönmenin iade hattı yeni adedi kapsar (`02 §5.10`; K-1566). Para gerektiren çözüm talebin bölümünden başlar: sözleşmeden dönmede talebin ayıplı adetleri için iade hattı — fiziksel kalemde teslim alma (9.9.27), ardından geri ödeme (9.9.21); dijital ve hizmet kaleminde doğrudan geri ödeme —, tutarı `02 §7.1.7` ile (K-808); bedel indiriminde tutar bazlı geri ödeme (9.9.22); havale hattında önce IBAN isteği (9.9.23). Ayıplı dijital kalemde çözüm dosya güncellemesidir — ürün formunda (E-33, 9.5.19; `03 §8.4.10`). Ayıpta geri ödemenin süre sayacı yoktur (`02 §12.5`; K-716).
  - **9.9.31 Düzeltmeler** — sipariş düzeyindeki müdahaleler (`02 §10.4`; `03 §8.4`); hiçbiri onay istemez: **adres** — teslimat ve fatura adresi ve teslimat telefonu, OB-13'ün panelde düzeltme varyantıyla; formun başında K-798'in teyit hatırlatması (K-601, K-735); sonuç B-10 ve (8)'in adres geçmişinde eski ve yeni değer (`02 §10.4.2`) · **kargo şirketi ve takip numarası** — sonuç B-12 · **teslim tarihi** — OB-16 ve sıra sorusu (K-608); bildirim gitmez; ulaşma tarihi teslim alma kaydının satırında aynı kalıpla düzeltilir (K-712) · **durum geçişi** — form düzeltilecek geçişi ve dönülecek durumu gösterir, sebep kapalı listeden seçilir (OB-15, durum düzeltmesi; "diğer"de açıklama); yapılamayan düzeltme engel mesajıyla söylenir (K-566, K-703; K-799) — kart iadesinin sonucu beklenirken yanlış iptal düzeltilmez (`03 §1.6.2.2`; K-940); sonuç B-13 — havale işaretinin düzeltilmesinde B-3 de (`03 §8.4.5`; K-570) · **misafir siparişinin e-postası** — yalnız girişsiz verilmiş siparişte ve kişisel veriler imha edilene kadar; formun başında K-798'in kimlik teyidi hatırlatması; sonuç yeni erişim anahtarı, yeni adrese B-1, eski adrese B-15, "e-posta düzeltildi" işareti ve e-posta geçmişinde iki adres (`03 §8.4.9`; K-585, K-586).
  - **9.9.32 İç not** (`03 §8.4.6`, §1.11.27): kaydetme onay istemez; notun yazılması ve değiştirilmesi işlem izine yazılır, metni yazılmaz.
  - **9.9.33 E-postayı yeniden göndermek** (`03 §8.9.2`, §1.11.36): işaretin altındaki satırdan; onay istemez (2.4.6; K-759). Gönderim sürerken düğme ikinci kez basılamaz; başarılı gönderimde satır düşer ve son satırla işaret kalkar; gönderim yine başarısızsa satır kalır ve K-799'un mesajı çıkar (2.5.4). Gönderim iş kuyruğundadır: sonuç isteğin yanıtında değil, sayfanın sonraki gösteriminde okunur (`05 §4.4.3`, §5.1.4). Sipariş e-postası (B-1) donmuş sürümüyle gider. Siparişler arası toplu yeniden gönderim yoktur (K-761).
  - **9.9.34 Eşzamanlı değişiklik** (OB-10, sipariş varyantı; `02 §3.31.2`; K-587): yöneticinin gördüğü hâlden sonra sipariş değiştiyse — başka bir yöneticinin işlemi, müşterinin iptali, caymayı ya da IBAN girişi veya düzeltmesi, sistemin kendiliğinden geçişi — işlem uygulanmaz; K-799'un mesajı çıkar ve güncel hâl gösterilir. Onay penceresi açıkken değişen siparişte pencere kapanır (2.4.4). Üzerine yazma yoktur.
  - **9.9.35 Manuel adım bütçesi** (`02 §10.5`; K-404): ekran sipariş başına yeni bir zorunlu elle adım eklemez. Birincil düğme `02 §10.5.1`'in zorunlu adımlarıdır; onay penceresi, tarih ve adet alanları ve takip bilgisi var olan adımların parçasıdır; teslim alma ile stoğa ekleme `02 §10.5.2`'de tek bir koşullu adım sayılır ve ekranın öteki koşullu adımları `03 §8.5.6`'dadır; müdahaleler, iade reddi, kart iadesinin yeniden denenmesi, havale yolunun açılması, sonucu beklenen kart iadesinin "gerçekleşmedi" işareti, IBAN isteği ve e-postanın yeniden gönderilmesi bütçeye girmez (`03 §8.5`; K-794, K-940). Hat başına sayılar değişmez.
- **9.9.36 Validasyonlar.** Kargo şirketi ve takip numarası ya da araç beyanı olmadan kargoya verme formu gönderilmez (K-799) · tarihler OB-16'nın sınırlarındadır — teslim tarihi ileri ya da kargoya verildiği günden önce olamaz, ulaşma tarihi ileri ya da teslim tarihinden önce olamaz, bildirimin tarihi ileri olamaz (bir yıldan sonraya tarihli kayıt uyarıyla onaylatılır; K-554, K-1563; `03 §8.4.8`) · adet 2.12.1.8'in sınırlarındadır · sebep seçilmeden firma iptalinin onayı açılmaz ve durum düzeltmesinin formu gönderilmez; "diğer"de açıklama zorunludur (2.12.4.1) · aktarılan IBAN biçim ve sağlama basamağıyla denetlenir (OB-14); denetimden geçmeyen IBAN ret değildir — kayıt IBAN'sız açılır, kalemde IBAN isteği ve B-14 (`02 §10.4.10`, `03 §8.4.8`; K-1631 (5)) · tutar bazlı geri ödemenin tutarı ödenmiş ve geri ödenmemiş tutarı aşamaz · adres `02 §3.14.6`'nın alanlarıyla denetlenir (OB-13). Ret alan mesajıdır. Alan envanteri §7.2'dedir — 7.2.7–7.2.15.
- **Durum × rol varyantları** (tam matris §6.3'te — 6.3.9)
  - **9.9.37** Bütün işlemler iki eksenin hâline ve kalemin kayıtlarına göre açılır (`03 §1.11.15`–§1.11.41); ekran kendi başına durum türetmez. Tipe göre: fiziksel kalemsiz siparişte teslimat bölgesi, kargoya verme ve teslim işareti yoktur (`03 §1.5`); dijital kalemde indirme sayacı ve hak yenileme vardır, iptal ve çıkarma sunulmaz — kalem ödeme onayında teslim edilir (`03 §1.11.4`, §1.11.22); hizmet kaleminde tamamlama işareti ve ifa süresi vardır. Hatta göre: havale hattında "ödendi" işareti, IBAN satırları ve "Havale gerçekleşmedi"; kart hattında kart iadesinin sonucu ve yeniden deneme.
  - **9.9.38** Ödenmemiş siparişte kalem düzeyinde iptal ve çıkarma yoktur (`02 §10.1.2`; K-505). Kendiliğinden iptal edilmiş ödenmemiş sipariş salt okunurdur; iç not — siparişin kişisel verisi imha edilene kadar (9.9.11) —, işaret varsa e-postanın yeniden gönderilmesi ve girişsiz verilmiş siparişte e-postanın düzeltilmesi açık kalır (`03 §1.11.27`, §1.11.35, §1.11.36); durum düzeltmesi firmanın yanlış iptali içindir (`03 §1.6.2.2`). İptal edildi ya da Teslim edildi siparişte açık kalan işlemler `03 §1.11`'in aralıklarıyla açılır; tam listeleri 6.3.9.8 ve 6.3.9.10'dadır. Satış kapısının kapanması açık siparişi etkilemez; bütün işlemler sürer (`03 §1.10.8`, §8.7.5.1).
  - **9.9.39** Panel tek roldür; her yönetici her işlemi yapar ve siparişin bütün verisini görür (`02 §10.2.3`).
- **Boş / yükleniyor / hata durumları** (OB-07)
  - **9.9.40** Ekranın boş hâli yoktur; boş bölüm — işaretler, ayıp talepleri, e-posta geçmişinde düzeltme satırları, adres geçmişi — görünmez (§2.7.1.1). Bölümler kendi yerlerinde yüklenir (§2.7.2); işlem sürerken düğmesi ikinci kez basılamaz ve sürdüğünü metinle söyler.
  - **9.9.41** Onay isteyen bir işlem beklenmeyen bir sebeple sonuçsuz kalırsa ekran "işlem yapılmadı" demez; siparişin güncel hâlini yeniden yükler ve sonucu orada gösterir (§2.7.3.3). Onay istemeyen işlemde mesaj işlemin yerindedir ve form korunur (§2.7.3.1). Sayfa açılamazsa §2.7.3.2. E-postanın ulaşmaması hiçbir işlemi durdurmaz (`03 §3.1.1`).
- **9.9.42 Responsive notları.** Geniş sınıfta iki sütundur: solda başlık, işaretler, sıradaki adım ve sipariş işlemleri, kalemler, ayıp talepleri ve düzeltmeler (9.9.5; K-1665); sağda tutar ve ödeme kaydı, teslimat, müşteri ve adresler, iç not, e-posta geçmişi ve belgeler (K-803). Orta sınıfta tek sütundur ve aynı sırayı izler. Dar sınıfta tek sütun 9.9.3–9.9.13'ün sırasıyladır; işlem grupları açılır bölümlerdir — işlem gizlenmez, katlanır (§2.1.2); kalem satırı görsel ile adı bir satıra, kayıtları, işaretleri ve işlemleri altına alır; onay penceresi tam ekran açılır. Sayaçtan siparişin birincil düğmesine en çok üç adımdır (2.1.2; K-741). İki rozet hiçbir sınıfta birleşmez.

*Kaynak: K-1563, K-1566 · `02 §3.12`, §3.20.3, §3.20.7, §3.20.8, §3.21.5, §3.21.7, §3.21.11, §3.23.1–§3.23.3, §3.24.6, §3.25.2, §3.31.2, §5.3–§5.9, §6.7, §7.1.7, §7.2, §7.3.4, §7.4, §7.5.3, §7.6, §8.3, §8.4, §9.1, §9.2, §10.1.2, §10.2.3, §10.3.4, §10.4, §10.5, §12.5 · `03 §1.4`, §1.5, §1.6, §1.7, §1.11.15–§1.11.41, §2.5–§2.10, §3.1, §3.2.1.13, §3.2.1.16, §3.2.2, §3.3, §3.5.1.14, §3.5.2, §3.5.4.14, §4.1, §4.2, §5.1–§5.3, §6.2, §6.3.1.2, §7.1, §7.2.8, §7.2.16, §7.3, §8.2–§8.5, §8.6.4.2, §8.9.2, §10.1.1, §10.1.2.6, §10.3.4, §10.3.5 · `10 §2` KP-8, KP-24, KP-28, KP-44, KP-46–KP-48, KP-51, KP-68, KP-76 · K-404, K-505, K-683, K-716, K-741, K-744, K-751, K-759, K-760, K-761, K-764, K-777, K-787, K-788, K-790–K-797, K-798, K-799, K-803, K-804, K-808, K-940 · devir: K-491 (iki modlu sayaç, teslim almada tarih), K-494 ("iade malı bekleniyor" görünümü), K-496 ("mal dönmedi" kapanışı), K-497, K-499 (kanuni faiz), K-510 (başka kanaldan kayıt), K-525, K-535, K-536, K-537 (kalem çıkarmanın sınırı ve onayı), K-554 (tarihlerin alt sınırı), K-566 (yetmeyen kalem), K-570 (durum düzeltmesi), K-575, K-577, K-581, K-585, K-586 (e-posta geçmişi), K-587 ("sipariş değişti"), K-589 (geç gelen ödeme), K-590 (yeniden gönderimin kalemleri), K-592 (kapanış), K-596, K-601 (teyit hatırlatması), K-604, K-606, K-607, K-608 (sıra sorusu), K-609 ("stokta bulunamadı" uyarısı), K-611, K-612 ("geri ödeme gerçekleşmedi" uyarısı), K-656 (ret), K-663, K-675, K-677 (yeniden gönderimin onayı), K-686, K-690, K-703 (düzeltmenin engeli), K-706, K-709 (pencere dışı uyarı), K-712, K-715 (kaydın onayı), K-717 (kapatma düğmesi); K-735 (adres düzeltmede teyit hatırlatması — ekrandaki iz); K-951 (e-posta geçmişinin süresi — Aşama 4) · K-1027 (Aşama 5 — Veri modeli aşamasının workshop'unun 2. oturumu — belgenin onay anındaki değerleri) · K-1075 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün audit'i — geç gelen ödemenin havale yolu) · K-1095 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün audit'i — imha edilmiş siparişe iç not; `06 §1.3`) · K-1105 (Aşama 5 — Veri modeli aşamasının kalite döngüsünün deep review'ı — tutar bazlı geri ödemede kapanışın seçimi; `06 §1.3`) · K-1108, K-1131 (Aşama 5 — Veri modeli aşamasının etki yansıtması — geç gelen ödemenin geri ödemesi siparişte; `06 §1.3`) · K-1201, K-1283 (Aşama 6 — API tasarımı aşamasının audit'i — IBAN isteğinin sebebi sunucuda yazılır; karar kaydı §2).*

### 9.10 E-38 — Talepler

- **9.10.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Talepler'i (3.2.3) · ana sayfanın "açık talep" sayacı — açık taleplere süzülmüş hâliyle (3.4.2) · iletişim talebi ayrıntısından ve siparişin ayıp talebi bölümünden listeye dönüş — bırakılan sayfa ve süzgeçle (3.4.9). Çıkış: iletişim talebinin satırı → E-39 · ayıp talebinin satırı → E-37, siparişin ayıp talepleri bölümü (3.4.8).
- **9.10.2 İlk görülen:** talepler en yeni açılan önce, tür ve durum süzgeçleriyle; sayaçtan gelindiyse "Açık" süzgeci seçili ve adı listenin başında durur. Ekranın birincil düğmesi yoktur; satır talebi açar — talep panelden açılmaz, vitrinden gelir (K-809).
- **Bilgi hiyerarşisi**
  - **9.10.3 (1) Süzgeçler** (K-751, K-809): **tür** — İletişim talebi · Ayıp talebi · **durum** — Açık · Kapatıldı · Çözüldü, birden çok seçilebilir; "Kapatıldı" yalnız iletişim talebine, "Çözüldü" yalnız ayıp talebine uyar (`02 §5.13`, §5.10). İki süzgeç birlikte uygulanır.
  - **9.10.4 (2) Tablo** (OB-20; K-809) — iki türün satırı aynı sütunlardadır: tür · talebin özü — iletişim talebinde konu tipi (`02 §3.32.3`) ile gönderenin adı ve e-postası; ayıp talebinde kalemin adı — ürünün adı, varsa kalemin seçenek değerleri parantez içinde virgülle: "Ürün (Mavi, M)" (K-1621) —, ayıplı adet ve sipariş numarası (K-751, K-793) · açılış tarihi — yeniden açılmış ayıp talebinde son açılış tarihi de · durum rozeti — iletişim talebinde Açık ya da Kapatıldı, ayıp talebinde Açık ya da Çözüldü (2.5.1.5, 2.5.1.6) · ayıp talebinde, müşteriye giden bildirim (B-9) ulaşmamışsa "e-posta ulaşmadı" işareti (2.5.3.1; `03 §1.7.3.1`). İletişim talebinin satırı işaret taşımaz (2.5.4).
  - **9.10.5 (3) Sayfa gezinmesi** — sayfa başına 25 talep (§2.13.3).
  - **9.10.6 Sıra** (K-809): açılış tarihine göre en yeni önce; yeniden açılan ayıp talebi son açılış tarihiyle sıralanır. Sıralama seçeneği sunulmaz.
  - **9.10.7 Yoktur:** arama ve konu tipi süzgeci (K-737; 2.13.2) · panelden yanıt yazma, yazışma dizisi ve hazır şablon (`02 §3.32.5`) · ayrı bir şikâyet listesi (`02 §3.32.9`) · ayıp talebinin ayrı ayrıntı ekranı — ayrıntısı ve işlemleri siparişindedir (§4.3; 9.9.7, 9.9.30) · talebin listeden kapatılması ve toplu kapatma (2.13.6) · listeden dışa aktarma — iletişim taleplerinin dışa aktarması Raporlar'dadır (E-53; `02 §10.7.4`; K-836).
- **Aksiyonlar**
  - **9.10.8 Süzmek** — liste ilk sayfasına döner; seçili süzgeçlerin adı listenin başında durur ve tek dokunuşla kaldırılır (§2.13.3). Onay ve mesaj yoktur.
  - **9.10.9 Talebi açmak** — iletişim talebi → E-39; ayıp talebi → E-37'nin ayıp talepleri bölümü, talebin satırına odaklanmış (3.4.8; 9.9.7). Kapatma, çözüldü işareti ve yeniden açma açılan ekrandadır (9.11.8, 9.9.30); bu ekranın kendi işlemi yoktur.
- **9.10.10 Validasyonlar:** süzgeçler kapalı değerlerdir; serbest metin ve biçim denetimi yoktur. Alan envanteri §7.2'dedir — 7.2.3.
- **9.10.11 Durum × rol varyantları.** "Açık" süzgeciyle liste ana sayfanın "açık talep" sayacının kapsamıdır ve satır sayısı sayaçtaki sayıya eşittir (`02 §10.6.1`; K-751). Talep saklama süresinin sonunda listeden düşer — kapatılmamış açık talep de (`03 §4.1.37`; Z-33). Satış kapısı listeyi etkilemez; veri toplayan girişlerin kapısı kapalıyken — aydınlatma metni tamamlanmamışken ya da çerez politikası yayında değilken — iletişim formu kapalı olduğu için yeni iletişim talebi gelmez (§2.8.3; K-850). Tam matris §6.3'tedir — 6.3.10.
- **9.10.12 Boş / yükleniyor / hata durumları.** Hiç talep yoksa boş hâl satırı neyin olmadığını söyler; ilk kaydı açan düğme yoktur — talepler vitrinden gelir (§2.7.1.2); satırın çıkış yolu "Ana sayfaya dön" bağlantısıdır ve panelin ana sayfasına (E-31) götürür (3.4.26). Süzgecin sonucu boşsa satır süzgeci kaldırma yolunu taşır; sıfır sayaçtan gelinen liste boş hâl satırıyla açılır (3.4.2). Tablo kendi yerinde yüklenir (§2.7.2); sayfa açılamazsa §2.7.3.2.
- **9.10.13 Responsive notları.** Orta sınıfta talebin özünün ikinci satırı — gönderenin e-postası ya da sipariş numarası — satırın altına iner. Dar sınıfta kart listesidir; kart türü, talebin özünü, durum rozetini ve işareti taşır, birincil işlemi talebi açmaktır (§2.13.4; K-741). Süzgeçler dar sınıfta listenin üstünde açılır bölümdedir.

*Kaynak: `02 §3.32.3`–§3.32.6, §3.32.9, §5.10, §5.13, §9.1.6, §10.1.2, §10.6.1, §10.7.4 · `03 §1.7.1.10`, §1.7.3.1, §1.11.37, §2.9.2, §2.9.5, §3.3.15, §4.1.37, §7.1.39, §7.1.42, §7.1.43, §7.3.29, §7.3.37, §8.4.10, §8.4.11, §8.5.6, §8.6.4.1, §8.9.1, §8.9.6, §10.1.2.2 · `10 §2` KP-34, KP-49 · K-737, K-741, K-751, K-766, K-793, K-809, K-836, K-850 · devir: K-540 (ayıp talebinin yeniden açılması ve bildirimi).*

### 9.11 E-39 — İletişim talebi ayrıntısı

- **9.11.1 Aktör · giriş · çıkış.** Yönetici. Giriş: Talepler'in iletişim talebi satırı (3.4.8) · oturumsuz gelişte girişten sonra (3.5.14, §3.6.1). Çıkış: listeye dönüş — bırakılan sayfa ve süzgeçle (3.4.9) · "Siparişlerde ara" → E-36 ve "Üye kaydında ara" → E-40, ikisi de talebin e-postasıyla aranmış hâlde (3.4.21; K-810).
- **9.11.2 İlk görülen:** konu tipi, durum rozeti ve mesaj; birincil düğme Açık talepte "Talebi kapat", Kapatıldı talepte "Yeniden aç" (K-810).
- **Bilgi hiyerarşisi**
  - **9.11.3 (1) Başlık:** konu tipi — Genel soru · Sipariş hakkında · Ürün hakkında · KVKK talebi · Diğer (`02 §3.32.3`) · durum rozeti (2.5.1.6) · talebin ulaştığı tarih ve saat — KVKK talebinde başvurunun firmaya ulaştığı an budur (`03 §8.6.4.3`; Z-25) · talep Kapatıldı'daysa son kapatılış tarihi — saklama süresi ondan işler (`02 §3.32.4`; Z-33); yeniden açılmış Açık talepte de son kapatılış tarihi görünür ve yanında sürenin ondan işlemeye devam ettiği yazar — yeniden açma süreyi durdurmaz, talep açık dururken de sürenin sonunda imha edilir (K-1099, K-1130; `06 §4.57`) · "Listeye dön".
  - **9.11.4 (2) Gönderen:** ad, e-posta ve — girildiyse — telefon (`02 §3.32.2`); e-posta seçilip kopyalanabilen metindir — cevabı firma kendi e-postasıyla verir (`02 §3.32.5`). Altında iki bağlantı: "Siparişlerde ara" · "Üye kaydında ara" (K-810).
  - **9.11.5 (3) Mesaj** — formdan gelen metnin tamamı, satır sonlarıyla; kısaltılmaz. Sipariş numarası ayrı bir alan değildir, mesajın içindedir (`02 §3.32.2`).
  - **9.11.6 (4) İşlem:** "Talebi kapat" ya da "Yeniden aç" (K-810).
  - **9.11.7 Yoktur:** yanıt yazma ekranı, yazışma dizisi ve hazır şablon — müşterinin yanıtı firmanın iletişim e-postasına düşer ve yeni talep açmaz (`02 §3.32.5`; `03 §8.6.4.2`) · dosya eki (`02 §3.32.2`) · KVKK talebi için ayrı modül, ayrı durum ve süre sayacı — talep iletişim talebinin iki durumunu kullanır (`02 §3.15.4`, §5.13) · "e-posta ulaşmadı" işareti — firmaya giden F-2 satıra işaret düşürmez (2.5.4) · talebin elle silinmesi — talep saklama süresinin sonunda kendiliğinden imha edilir (`03 §4.1.37`) · gönderene verilen numara ve durum sorgusu (`02 §3.32.6`).
- **Aksiyonlar**
  - **9.11.8 Talebi kapatmak ve yeniden açmak** (`03 §8.6.4.4`, §5.1.3): onay istemez; rozet değişir ve sonuç kısa süreli bildirimle söylenir (2.3.1.4). Müşteriye bildirim gitmez (`02 §3.32.6`). Kapatma saklama süresini son kapatılıştan başlatır; yeniden açılan talep yeniden kapatılana kadar Açık'tır ve "açık talep" sayacına döner (`02 §3.32.4`, §10.6.1); yeniden açma süreyi durdurmaz — süre son kapatılıştan işlemeye devam eder (9.11.3; K-1099). Başka bir yönetici durumu o arada değiştirmişse işlem tekrarlanmaz ve ekran güncel durumu gösterir (K-810).
  - **9.11.9 Siparişlerde ve üye kaydında aramak** (K-810): sipariş listesini (E-36) ve üye kaydı görünümünü (E-40) talebin e-postasıyla aranmış hâlde açar. Talep bir sipariş işlemi gerektiriyorsa — indirme hakkının yenilenmesi, adres düzeltmesi, başka kanaldan cayma kaydı, misafir siparişinin e-posta düzeltmesi, "müşteriyle anlaşıldı" iptali — yönetici işlemi siparişin ayrıntısında yapar ve işlemin kendi bildirimi gider (`03 §8.6.4.2`; §9.9); KVKK talebinde cevabın dayanağı bu iki görünümdür ve hesabın talep üzerine silinmesi E-40'tadır (`03 §8.6.4.3`, §9.4.5, §9.4.6). Siparişin iletişim e-postası talebin e-postasından farklıysa arama sonuç vermez; yönetici numarayı mesajdan okuyup sipariş listesinde arar (9.8.3). Kimliğin ve talebin siparişin sahibinden geldiğinin teyidi firmanın yükümlülüğüdür; ekran onu denetlemez (`02 §12.2.6`, §10.4.2).
- **9.11.10 Validasyonlar:** form yoktur.
- **9.11.11 Durum × rol varyantları.** Açık talepte "Talebi kapat", Kapatıldı talepte "Yeniden aç" görünür (`02 §5.13`). Konu tipi ekranın düzenini değiştirmez; "Sipariş hakkında" tipinin daha uzun saklanması ekranda ayrıca gösterilmez (`02 §3.32.4`; P-40). Satış kapısı ekranı etkilemez. Tam matris §6.3'tedir — 6.3.11.
- **9.11.12 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Talep saklama süresinin sonunda imha edildiyse adresi panelde var olmayan kaydın yanıtını alır — "sayfa bulunamadı" (E-06), yöneticinin tarayıcısında şeritle; yönetici şeridin "Panele dön"üyle döner (2.9.1, 3.5.13; K-1164 (3), K-1192). Durum değişikliği sürerken düğme ikinci kez basılamaz (§2.7.2); beklenmeyen hata §2.7.3.1'dir; sayfa açılamazsa §2.7.3.2.
- **9.11.13 Responsive notları.** Geniş sınıfta başlık ile gönderen yan yana, mesaj altlarında tam genişliktedir; orta ve dar sınıfta bölgeler 9.11.3–9.11.6'nın sırasıyla alt alta gelir. Uzun mesaj satır kırar; yatay kaydırma yoktur.

*Kaynak: `02 §3.15.4`, §3.32.2–§3.32.6, §5.13, §10.1.2, §10.4.2, §10.6.1, §12.2.6 · K-1164, K-1192 · `03 §1.9.2`, §2.2.9, §4.1.37, §5.1.3, §7.1.39, §7.3.37, §8.2.10, §8.6.4.1–§8.6.4.4, §9.4.5, §9.4.6 · `10 §2` KP-34, KP-49 · K-751, K-810 · K-1099, K-1130 (Aşama 5 — Veri modeli aşamasının kalite döngüsü ve etki yansıtması — yeniden açılmış talepte saklama süresi; `06 §1.3`).*

### 9.12 E-40 — Üye kaydı görünümü

- **9.12.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Üyeler'i (3.2.10) · iletişim talebi ayrıntısının "Üye kaydında ara"sı — arama talebin e-postasıyla yapılmış (3.4.21). Çıkış: bağlı siparişin satırı → E-37 (3.4.14) · çerçevenin geçişleri (§3.2).
- **9.12.2 İlk görülen:** e-posta arama alanı; birincil düğme "Ara". Arama bir hesap bulduysa hesabın e-postası, adı ve giriş yolları.
- **Bilgi hiyerarşisi** — arama ve tek hesabın salt okunur kaydı (`02 §3.15.5`; K-811):
  - **9.12.3 (1) Arama** — tek alan: e-posta adresi. Değer müşteri hesaplarında tam eşleşmeyle aranır, büyük-küçük harf ayrımı yoktur; yönetici hesapları aranmaz — iki hesap türü ayrıdır ve e-posta kendi türü içinde tekildir (`02 §10.2.5`; K-811). Arama tek hesap bulur ya da hiçbirini bulmaz.
  - **9.12.4 (2) Hesap** — e-posta · ad (`02 §3.13.21`) · e-posta adresi doğrulanmamış kayıtta bunu söyleyen satır metni — rozet değildir (2.5.1; K-811) · giriş yolları: e-posta ve şifre — şifre var ya da yok · Google — bağlı ya da bağlı değil (`02 §3.15.5`; 5.25.6'nın kalıbı).
  - **9.12.5 (3) Adres defteri** — kayıtlı adresler; her biri adresin adı, alıcının adı ve soyadı, il, ilçe, açık adres ve — girildiyse — telefonla (OB-13'ün defter kaydı alanları, salt okunur; `02 §3.14`). Adres yoksa bölüm bunu tek satırla söyler.
  - **9.12.6 (4) Bağlı siparişler** (OB-20; `03 §9.4.5`) — hesaba bağlı siparişler en yeni önce: sipariş numarası · sipariş tarihi · toplam · Sipariş durumu ve Ödeme durumu rozetleri (2.5.1.1, 2.5.1.2; K-777); sayfa başına 25 sipariş (§2.13.3). Satır E-37'yi açar (3.4.14). Sipariş yoksa bölüm bunu tek satırla söyler.
  - **9.12.7 (5) Hesabı sil** — en altta: silmenin sonucu — hesabın adı, giriş bilgileri, oturumları, adres defteri ve sepeti hemen silinir; siparişler sürer (`02 §3.15.1`, §3.15.2) — ve "Hesabı sil" (K-797). **Geri alma bağlantısı açıkken** düğme kapalıdır ve yerinde sebebi ile bağlantının bitiş tarihi durur (`02 §3.15.6`; `03 §3.4.15`; K-698; metni K-811).
  - **9.12.8 Yoktur:** kaydın düzenlenmesi — ad, e-posta ve şifre dahil; görünüm salt okunurdur (`02 §3.15.5`, §10.1.2) · üyelerin listesi ve adla arama — görünüm e-postayla aranan tek hesabı gösterir (`02 §3.15.5`) · uygulama içi veri indirme — cevabı firma hazırlar (`02 §3.15.5`) · görünümden dışa aktarma — üye listesinin dışa aktarması Raporlar'dadır (E-53; `02 §10.7.4`; K-836) · yönetici hesabının bu görünümde aranması (`02 §10.2.5`).
- **Aksiyonlar**
  - **9.12.9 Aramak** — onay istemez; hesap bulunamazsa sonucun yerinde K-811'in satırı durur: "Bu e-posta adresiyle kayıtlı üye hesabı yok." Arama işlem izine yazılmaz (`02 §10.3.1`).
  - **9.12.10 Hesabı silmek** (`03 §9.4.6`): onay penceresi (OB-04, geri alınamaz — 2.4.2.1) K-797'nin cümlesini — "Hesap ve hesaptaki ad, giriş bilgileri, adres defteri ve sepet hemen silinecek; siparişler sürer." — ve ardından "Bu işlem geri alınamaz."ı söyler; onay düğmesi "Hesabı sil"dir. Onayla hesap `02 §3.15.1`'in rejimiyle silinir (`03 §9.4.2`), hesabın adresine "hesabınız silindi" e-postası gider ve silme işlem izine yazılır — satır hesabı değil, işlemi ve tarihini adlandırır (`02 §10.3.1`). Ekran arama alanına döner ve yerinde kalıcı mesaj silmenin yapıldığını söyler (K-811); sonuç kısa süreli bildirimle verilmez (2.3.4). Sipariş başına elle adım değildir ve bütçeye girmez (`03 §8.5.7`).
  - **9.12.11 Bağlı siparişi açmak** → E-37 (3.4.14); satır onay ve mesaj taşımaz.
- **9.12.12 Validasyonlar.** E-posta biçimi denetlenir; ret alan mesajıdır (OB-12). Alan envanteri §7.2'dedir — 7.2.3.
- **9.12.13 Durum × rol varyantları.** Arama sonucu üç hâllidir: hesap yok · doğrulanmamış kayıt · doğrulanmış hesap; giriş yollarına göre şifreli, şifresiz Google ya da ikisi birden. Geri alma bağlantısı açıkken (Z-45) silme kapalıdır — hesabın kendi silmesindeki engelin aynısıdır (5.25.7; K-698). Yürüyen sipariş silmeyi engellemez (`02 §3.15.2`). Satış kapısı ekranı etkilemez. Tam matris §6.3'tedir — 6.3.12.
- **9.12.14 Boş / yükleniyor / hata durumları.** Arama yapılmadan ekran yalnız arama alanını gösterir; hesap bulunamazsa 9.12.9'un satırı durur — bir hata değildir (§2.7.1.2). Sonuç kendi yerinde yüklenir (§2.7.2). Silmenin onayı sonuçsuz kalırsa ekran "işlem yapılmadı" demez; aramayı yeniler ve sonucu gösterir — hesap duruyorsa kaydı, silindiyse bulunamadığını (§2.7.3.3). Sayfa açılamazsa §2.7.3.2.
- **9.12.15 Responsive notları.** Geniş sınıfta hesap ve giriş yolları solda, adres defteri sağda, bağlı siparişler altlarında tam genişliktedir. Orta ve dar sınıfta bölümler 9.12.3–9.12.7'nin sırasıyla alt alta gelir; bağlı siparişler dar sınıfta kart listesidir — kart numarayı, tarihi, toplamı (9.12.6; K-811) ve iki rozeti taşır (§2.13.4; K-1621). Hesabı sil her sınıfta en alttadır.

*Kaynak: `02 §3.13.21`, §3.14, §3.15.1, §3.15.2, §3.15.5, §3.15.6, §5.9, §10.1.2, §10.2.5, §10.3.1, §10.7.4 · `03 §1.6.1.8`, §3.4.15, §8.5.7, §8.6.4.3, §8.9.6, §9.3.1, §9.4.2, §9.4.5, §9.4.6 · `10 §2` KP-29, KP-77 · K-777, K-797, K-811, K-836, K-846 · devir: K-512 (üye kaydı görünümü ve talep üzerine silme), K-698 (silme engelinin mesajı), K-715 (silmenin onayı).*

### 9.13 E-41 — Kurumsal içerik

- **9.13.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün İçerik ve site › Kurumsal içerik'i (3.2.7) · önizlenen taslak kaydın "Taslak" bandındaki "Düzenlemeye dön" (3.7.4). Çıkış: kayıt satırı ya da yeni kayıt → kaydın formu (3.4.12) · formun "Önizle" ya da "Sitede gör"ü → E-08 ya da kaydın göründüğü yer — E-09, E-10, duyuru şeridi (3.4.13, 3.7.2).
- **9.13.2 İlk görülen:** kayıtların tipe göre gruplanmış listesi, yayın durumu rozetleriyle; birincil düğme yoktur — her grup kendi "Yeni" düğmesini taşır, tekil iki kayıt kendi satırından açılır (K-812). Formda birincil düğme "Kaydet"tir.
- **Bilgi hiyerarşisi** — iki görünüm: liste ve kaydın formu (`03 §8.6.1`).
  - **9.13.3 (1) Liste** (OB-20; K-812) — yedi grup, bu sırayla: **Hakkımızda** — tek satır · **Hizmetlerimiz** — hizmet tanıtımları · **Referanslarımız** — referans işler · **SSS** — sorular · **Şubeler** · **Genel sayfalar** · **Duyuru** — tek satır (`02 §3.27.2`, §3.27.3, §3.27.21). Grup adı ürünün tip adıdır; menü adı firmanın değiştirdiği addır ve satırın yanında okunur (`02 §3.28.4`; E-42). Satır: kaydın adı, başlığı ya da sorusu — Hakkımızda'da ve duyuruda tipin adı ve duyurunun metni (`02 §3.27.24`) · yayın durumu rozeti — Taslak ya da Yayında (2.5.1.4) · hizmet tanıtımında ve referans işte "ana sayfada göster" işareti, genel sayfada "menüde göster" işareti · elle sıranın "yukarı" ve "aşağı" düğmeleri — Hakkımızda ve duyuru dışındaki gruplarda. Duyuru satırı yayın durumunun yanında görünürlüğünü de söyler: tarih aralığı girilmişse aralık; Yayında olduğu hâlde aralığın dışındaysa sitede şu an görünmediği (`03 §1.10.4`; Z-23; K-812). Hizmetlerimiz ve Referanslarımız gruplarının başında işaretli kayıtların sayısı ve ana sayfada sıradaki ilk üçünün göründüğü yazar (K-755; metni K-812); sayı işareti taşıyan bütün kayıtları — taslakları da — sayar, ana sayfada yalnız yayındakiler görünür (`02 §3.27.14`; K-1621). Gruplar sayfalanmaz: her grup bütün kayıtlarını gösterir ve elle sıra grubun içinde tek sayfada çalışır (K-843).
  - **9.13.4 (2) Kaydın formu** — bölümlü form (OB-12); geniş sınıfta alanlar solda, yayın durumu yan sütunda (9.5'in düzeni). Alanlar tipe göredir (`02 §3.27.3`–§3.27.9, §3.27.21); zorunlu olan alan yayın kapısıdır ve "yayın için zorunlu" diye etiketlenir (K-584):
    - **Hakkımızda:** kısa tanıtım — düz metin, P-29; yayın için zorunlu · uzun metin · görseller.
    - **Hizmet tanıtımı:** ad — P-27; yayın için zorunlu · kısa açıklama — listedeki kartta görünür, P-28 · metin · görseller · ilgili ürünler · "ana sayfada göster".
    - **Referans iş:** başlık — P-27; yayın için zorunlu · kısa açıklama — P-28 · metin · görseller · ilgili ürünler · "ana sayfada göster". Müşteri adı, yıl ve kategori alanı yoktur; müşteri adı başlıkta yazılır (`02 §3.27.5`).
    - **Sık sorulan soru:** soru — düz metin, P-28 · cevap; ikisi de yayın için zorunlu.
    - **Şube:** ad ve adres — il kapalı listeden; ikisi de yayın için zorunlu · telefon · çalışma saatleri — P-28 · görsel · harita bağlantısı (`02 §3.27.7`).
    - **Genel sayfa:** başlık — P-27; yayın için zorunlu · metin · görseller · "menüde göster".
    - **Duyuru:** metin — düz metin, P-30; yayın için zorunlu · isteğe bağlı bağlantı · isteğe bağlı başlangıç ve bitiş (OB-16, tarih aralığı; `02 §3.27.21`).
    Uzun metinler — Hakkımızda'nın uzun metni, hizmetin ve referansın metni, SSS cevabı, genel sayfanın metni — kapalı metin biçimi setini kullanır; video bağlantısı metnin bir bağlantısıdır (`02 §3.11.6`, §3.27.16, §3.27.17). Görseller OB-19'un galerisidir — elle sıra, ana görsel işareti, görsel başına isteğe bağlı alternatif metin; alan boşken sistemin üreteceği metni gösterir (`02 §3.27.15`; K-564). **İlgili ürünler:** katalogdan ürün adıyla aranarak seçilir; seçilen ürünler yayın durumu rozetleriyle ve seçim sırasıyla listelenir — vitrin bu sırayı izler (5.8.5; `06 §4.53`; K-1103) — ve Yayında olmayan ürünün yanında vitrinde görünmediği yazar (`02 §3.27.10`; `03 §3.5.3.4`). "Ana sayfada göster" işaretinin yanında 9.13.3'ün sayısı yinelenir (K-755).
  - **9.13.5 (3) Yayın durumu yan sütunu:** kaydın yayın durumu rozeti · yayın kapısının alanları — karşılanmayan adıyla (`02 §3.27.13`; K-584) · "Önizle" (taslak kayıt) ya da "Sitede gör" (yayındaki kayıt) · "Yayına al" ya da "Taslağa al" · "Kalıcı olarak sil" — Hakkımızda'da yoktur (`02 §3.27.3`) · kendi sayfası olan kayıtta — Hakkımızda, hizmet tanıtımı, referans iş, genel sayfa — sayfanın adresi; ilk yayında sabitlenir (`02 §3.30.2`).
  - **9.13.6 Yoktur:** sayfa kurucu ve düzen seçimi (`02 §3.27.1`) · galeri, blog ve müşteri görüşü tipi (`02 §3.27.2`, §3.27.19, §3.27.20) · ikinci Hakkımızda ve ikinci duyuru (`02 §3.27.3`, §3.27.21) · gömülü video ve dosya eki (`02 §3.27.17`, §3.27.18) · ileri tarihli yayın — tek istisna duyurunun tarih aralığıdır (`02 §3.27.28`) · sürüm geçmişi ve eski hâle dönme (`02 §3.27.26`) · arşiv durumu (`02 §5.2`) · listede arama ve süzgeç (K-737) · şubenin ve SSS sorusunun ayrı sayfası (`02 §3.27.6`, §3.27.7) · ayarlarla çelişen metnin denetimi — hatırlatma ilgili ayarın yanındadır (`02 §3.33.8`; 9.17, 9.18).
- **Aksiyonlar**
  - **9.13.7 Kaydı açmak ve kaydetmek** (`03 §8.6.1.1`, §8.6.1.2, §8.6.1.6): yeni kayıt ilk kayıtta Taslak doğar ve adla, başlıkla ya da — SSS'de — soruyla kaydedilir; Hakkımızda ve duyuru boş da kaydedilir (`02 §3.27.24`). Yayındaki kaydın düzenlemesi kaydedildiği anda yayındadır. Başarı kısa süreli bildirimle söylenir (2.3.1.4). Yayın kapısını bozan düzenleme kaydedilmez: K-812'nin mesajı boşaltılan alanı adıyla söyler ve önce kaydı taslağa almayı önerir (`03 §3.5.3.11`; 2.3.3). Metin düzenlemesi işlem izine yazılmaz (`02 §3.27.26`). Onay istemez.
  - **9.13.8 Yayına almak ve taslağa almak** (`03 §8.6.1.4`, §8.6.1.7): kapı eksikse kayıt yayına alınmaz ve eksik alanlar yan sütunda adıyla, K-812'nin mesajıyla gösterilir (`03 §3.5.3.1`; K-584). İkinci bir onay yoktur; her yönetici yayımlar (`02 §3.27.23`). Taslağa alınan kayıt menüden, ana sayfadan ve listelerden kalkar. Yayın durumu değişikliği işlem izine yazılır. Onay istemez.
  - **9.13.9 Önizlemek** (`03 §8.6.1.3`): kendi sayfası olan kayıt E-08'de "Taslak" bandıyla açılır (§2.9.2); SSS sorusu, şube ve duyuru göründükleri yerde "Taslak" etiketiyle önizlenir — E-09, E-10, duyuru şeridi (§2.9.3). Önizleme kaydedilmiş hâli gösterir.
  - **9.13.10 Kalıcı olarak silmek** (`03 §8.6.1.7`): onay penceresi (OB-04, geri alınamaz — 2.4.2.2) K-812'nin cümlesini ve "Bu işlem geri alınamaz."ı söyler; onay düğmesi "Kalıcı olarak sil"dir (K-797). Silinen kaydın sayfası "sayfa bulunamadı" döner; ana sayfa işareti, menüdeki yeri ve ürün bağları kalkar, adresi serbest kalır (`02 §3.27.27`, §3.30.2). Hakkımızda'da düğme yoktur; silme isteği yerine taslağa alma sunulur (`03 §3.5.3.2`).
  - **9.13.11 Elle sıralamak ve işaretlemek** (`03 §8.6.1.5`): listenin "yukarı" ve "aşağı" düğmeleri kaydı grubunda bir sıra kaydırır; sıra anında kaydedilir ve vitrinin liste sayfaları, ana sayfa blokları ve menü bu sırayı izler (`02 §3.27.11`). Yeni kayıt grubunun sonuna eklenir; eşit sırada oluşturulma anı sıralar (`06 §4.47`; K-1215). İşlem klavyeyle yapılır, sürükle-bırak gerekmez (§2.1.4; K-812). Sıra ekran açıkken değiştiyse kaydırma uygulanmaz ve liste yerinde kalıcı mesajla "Sıra siz bakarken değişti; kaydırma uygulanmadı. Listenin güncel sırası aşağıda." der; grubunun ucundaki ya da elle sırası olmayan kayıt o yönde kaydırılmaz: "Bu kayıt bu yönde kaydırılamaz." (`07` UC-161; K-1621). "Ana sayfada göster" ve "menüde göster" işaretleri kaydın formunda değişir ve sıradan bağımsızdır (`02 §3.28.3`, §3.28.5). Onay istemez.
  - **9.13.12 Eşzamanlı düzenleme** (OB-10, kayıt varyantı; `02 §3.31.1`; `03 §3.5.3.6`): ikinci kaydeden kaydın o arada değiştiğini görür; iki yol — "Güncel hâli aç" · "Yine de kaydet" — K-800'ün metniyle.
- **9.13.13 Validasyonlar.** Ad, başlık, soru, kısa açıklama, kısa tanıtım, çalışma saatleri ve duyuru metni karakter tavanlarındadır (P-27…P-30) · görseller P-22, P-23 ve P-25'in sınırlarındadır (2.12.8.3) · şubenin ili kapalı listedendir · duyurunun bitişi başlangıcından önce olamaz (OB-16) · bağlantı ve harita bağlantısı adres biçimiyle denetlenir. Taslak kaydı adsız bırakmak — Hakkımızda ve duyuru dışında — kaydı engeller ve alan mesajıyla söylenir (`02 §3.27.24`). Ret alan mesajıdır; yayın kapısının mesajı yerinde kalıcıdır (K-812). Alan envanteri §7.2'dedir — 7.2.16.
- **Durum × rol varyantları** (tam matris §6.3'te — 6.3.13)
  - **9.13.14** Her kayıt kendi yayın durumunu taşır: Taslak'ta "Önizle" ve "Yayına al", Yayında'da "Sitede gör" ve "Taslağa al" (`02 §5.2`). Duyuru Yayında olduğu hâlde tarih aralığının dışındaysa sitede görünmez ve satırı bunu söyler (`03 §1.10.4`). Hakkımızda boşken ya da yayında değilken ana sayfanın kurumsal bloğu marka adını ve logoyu gösterir (`03 §3.5.3.3`); liste satırı bunu söylemez — vitrinin kuralıdır.
  - **9.13.15 İlk kurulumda** site boştur (`02 §3.27.22`, §10.8.1): Hakkımızda ve duyuru satırları kaydın henüz olmadığını söyler ve boş formu açar; öteki gruplar boş hâl satırıyla ilk kaydı açtırır. Kurumsal taraf satış kapısına bağlı değildir: satış kapalıyken de kayıtlar yayına alınır ve sitede görünür (`03 §8.6`).
- **9.13.16 Boş / yükleniyor / hata durumları.** Boş grup boş hâl satırıyla grubun "Yeni" düğmesini taşır (§2.7.1.2); kaydı olmayan tipin vitrinde görünmemesi vitrinin kuralıdır (§2.7.1.1). Görsel yüklemesi kendi yerinde ilerler ve sürerken form kaydedilemez (2.12.8.4); kayıt beklenmeyen bir sebeple tamamlanamazsa form korunur (§2.7.3.1); silme onayı sonuçsuz kalırsa liste yenilenir ve sonucu gösterir (§2.7.3.3); sayfa açılamazsa §2.7.3.2.
- **9.13.17 Responsive notları.** Dar ve orta sınıfta form tek sütundur; yan sütunun yayın durumu ve kapı alanları formun başına gelir. Liste dar sınıfta kart listesidir — kart kaydın adını, yayın durumu rozetini ve işaretini taşır; "yukarı" ve "aşağı" kartın kendi menüsündedir (§2.13.4). Hiçbir alan bir sınıfta gizlenmez.

*Kaynak: `02 §3.11.4`, §3.11.6, §3.27.1–§3.27.28, §3.28.3–§3.28.5, §3.30.2, §3.31.1, §5.2, §6.8, §7.6.4, §10.1.2, §10.3.1 · K-1215 · `03 §1.8.4`, §1.10.4, §3.5.3.1–§3.5.3.4, §3.5.3.6, §3.5.3.11, §4.1.26, §4.1.27, §6.3.3.2, §7.2.28, §8.6.1, §8.6.3, §10.1.1.6, §10.2.2, §10.3.6 · `10 §2` KP-54, KP-57, KP-76 · K-737, K-748, K-755, K-797, K-800, K-812, K-846, K-843 · devir: K-538 (yayın kapısını bozan düzenlemenin engeli), K-564 (üretilen alternatif metin), K-584 (Hakkımızda ve duyuru formunun eksik alan gösterimi) · K-1103.*

### 9.14 E-42 — Ana sayfa ve menü

- **9.14.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün İçerik ve site › Ana sayfa ve menü'sü (3.2.8). Çıkış: çerçevenin geçişleri (§3.2); sonucu görmek için "Siteyi görüntüle" (3.2.20).
- **9.14.2 İlk görülen:** seçili ana sayfa düzeni; birincil düğme "Kaydet".
- **Bilgi hiyerarşisi** — tek form, üç bölüm, tek "Kaydet" (OB-12; K-813):
  - **9.14.3 (1) Ana sayfa düzeni** — iki seçenek: **tanıtım öncelikli** · **mağaza öncelikli** (`02 §3.28.1`). Her seçeneğin altında bloklarının sırası yazılıdır — tanıtım öncelikli: kurumsal blok geniş hâliyle, Hizmetlerimiz, Referanslarımız, ürün vitrini tek satır; mağaza öncelikli: ürün vitrini iki satır, kurumsal blok dar hâliyle, Hizmetlerimiz, Referanslarımız (K-753; §5.1) — ve iki düzende de kurumsal tanıtımın ve ürün vitrininin birlikte durduğu söylenir. Kurulumda tanıtım öncelikli seçili gelir (K-813; `02 §3.28.1`).
  - **9.14.4 (2) Menü adları** — sabit iskeletin öğeleri, seçili düzenin menü sırasıyla (2.2.3): Ürünler · Hizmetlerimiz · Referanslarımız · Hakkımızda · SSS · İletişim. Her öğede ad alanı — varsayılan ad ürünle gelir ve alanın altında yazar — ve öğe şu an menüde görünmüyorsa sebebi: yayında kaydı yok · yayında ürünü olan kategori yok (`02 §3.28.4`, §3.28.6; K-813). Ad ana sayfa bloğunun başlığında da kullanılır (K-753). "Menüde göster" işaretli genel sayfalar İletişim'den önce, salt okunur listelenir; işaret genel sayfanın formundadır (`02 §3.28.5`; 9.13.4).
  - **9.14.5 (3) Sosyal bağlantılar** — kapalı platform listesinin her biri için isteğe bağlı bağlantı alanı: Instagram · Facebook · X · LinkedIn · YouTube · TikTok · ve isteğe bağlı WhatsApp numarası (`02 §3.27.12`). Bölüm, bağlantıların sitenin üst bölümünün ince satırında ve altbilgide göründüğünü söyler (§2.2.3).
  - **9.14.6 Yoktur:** serbest sayfa kurgusu ve blok ekleme (`02 §3.28.1`) · menü düzenleyici — öğe ekleme, çıkarma ve sırayı değiştirme (`02 §3.28.4`) · ana sayfa için ürün seçme ve ürüne "ana sayfada göster" işareti (`02 §3.28.1`) · kayan afiş ve kampanya görseli (`02 §3.27.21`) · gömülü gönderi akışı ve sohbet penceresi (`02 §3.27.12`) · listenin dışında bir platform (`02 §3.27.12`).
- **Aksiyonlar**
  - **9.14.7 Kaydetmek** (`03 §8.6.2.1`–§8.6.2.3): onay istemez; başarı kısa süreli bildirimle söylenir (2.3.1.4) ve değişiklik vitrinde hemen geçerlidir. Değişen her ayar eski ve yeni değerle işlem izine yazılır (`02 §10.3.1`). Sosyal bağlantılar siparişe donmaz (`02 §3.27.12`).
  - **9.14.8 Eşzamanlı düzenleme** (OB-10, kayıt varyantı; `02 §3.31.1`; K-800).
- **9.14.9 Validasyonlar.** Menü adı boş kaydedilmez; alan mesajı varsayılan adı hatırlatır (K-813) · bağlantılar adres biçimiyle, WhatsApp numarası telefon numarası biçimiyle denetlenir. Ret alan mesajıdır (OB-12). Alan envanteri §7.2'dedir — 7.2.17.
- **9.14.10 Durum × rol varyantları.** Menü öğesinin görünürlüğü içerikten ve katalogdan okunur ve öğenin satırında yazar (9.14.4); düzen seçimi ana sayfanın ve menünün sırasını değiştirir (K-746, K-753). Satış kapısı ekranı etkilemez — ana sayfanın ürün vitrini satış kapalıyken de görünür (K-754). Tam matris §6.3'tedir — 6.3.14.
- **9.14.11 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur; ilk kurulumda düzen seçili, menü adları varsayılan, sosyal bağlantılar boş gelir ve menünün bütün öğeleri görünmüyor satırını taşır — İletişim dışında. Kayıt beklenmeyen bir sebeple tamamlanamazsa form korunur (§2.7.3.1); sayfa açılamazsa §2.7.3.2.
- **9.14.12 Responsive notları.** Dar ve orta sınıfta bölümler alt alta, alanlar tek sütundur; düzen seçenekleri dar sınıfta alt alta durur ve blok sıraları metin olarak okunur. Hiçbir alan bir sınıfta gizlenmez.

*Kaynak: `02 §3.27.12`, §3.27.21, §3.28.1, §3.28.4–§3.28.6, §3.31.1, §10.1.2, §10.3.1 · `03 §8.6.1.5`, §8.6.2.1–§8.6.2.3 · `10 §2` KP-55 · park satırı K-27 · K-746, K-753, K-754, K-800, K-813.*

### 9.15 E-43 — Marka

- **9.15.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün İçerik ve site › Marka'sı (3.2.9). Çıkış: çerçevenin geçişleri (§3.2); sonucu görmek için "Siteyi görüntüle" (3.2.20).
- **9.15.2 İlk görülen:** marka adı ve logo; birincil düğme "Kaydet".
- **Bilgi hiyerarşisi** — tek form, beş bölüm, tek "Kaydet" (OB-12; K-813); başında marka ayarlarının vitrine ve e-postalara uygulandığı ve siparişe donmadığı yazar (`02 §3.29.1`; `03 §8.6.2.4`):
  - **9.15.3 (1) Marka adı** — zorunlu; bir kez girildikten sonra boşaltılamaz. Girilene kadar alanın altında vitrinin onun yerine gösterdiği ad yazar: firma kimliğindeki "İşletme adı", o da girilmemişse sitenin alan adı (`02 §3.29.3`; `03 §3.5.4.6`; K-1649; T611 P4-8). Ad sitenin üst bölümünde — logo yoksa —, tarayıcı sekmesinde ve e-postalarda görünür; unvan değildir — unvan firma kimliğindedir (E-44).
  - **9.15.4 (2) Logo** — isteğe bağlı tek görsel (OB-19, tek görsel); yüklenmemişse marka adının yazıyla gösterildiği söylenir (`02 §3.29.2`; `03 §3.5.4.7`).
  - **9.15.5 (3) Site simgesi** — isteğe bağlı tek görsel (OB-19); yüklenmemişse sistemin göstereceği simge — marka adının baş harfi, marka rengi zemin üzerinde — örnek olarak görünür (`02 §3.29.4`; `03 §3.5.4.8`).
  - **9.15.6 (4) Marka rengi** — tek renk seçimi; boş bırakılabilir — boşken ürünün varsayılan rengi uygulanır (`02 §3.29.5`; `03 §3.5.4.9`; K-813). Seçimin hemen yanında **renk örneği**: bir birincil düğme ve bir duyuru şeridi, sistemin seçtiği siyah ya da beyaz yazıyla (K-742). Bölüm rengin vitrinde yalnız dolu zemin olarak kullanıldığını ve yerlerini bir cümleyle söyler (2.1.3).
  - **9.15.7 (5) Platform imzası** — "Shopfolio ile kuruldu" açık ya da kapalı; varsayılan açıktır ve imza yalnız sitenin altbilgisindedir (`02 §3.29.6`).
  - **9.15.8 Yoktur:** yazı tipi, sayfa düzeni ve marka rengi dışındaki renklerin seçimi; koyu tema (`02 §3.29.1`) · ikinci renk ve ayrı e-posta logosu (`02 §3.29.2`) · siteye kod ekleme — analitik, reklam etiketi, piksel (`02 §8.3.2`, §10.1.2) · panelin marka rengiyle boyanması — panel ürünün kendi görünümündedir (`02 §3.29.1`).
- **Aksiyonlar**
  - **9.15.9 Kaydetmek** (`03 §8.6.2.4`): onay istemez; başarı kısa süreli bildirimle söylenir (2.3.1.4) ve marka vitrinde hemen geçerlidir. Marka ayarları ve platform imzası eski ve yeni değerle işlem izine yazılır (`02 §10.3.1`).
  - **9.15.10 Görsel yüklemek ve kaldırmak** — OB-19'un tek görsel varyantı; yükleme ilerlemeyi gösterir ve sürerken form kaydedilemez (2.12.8.4). Kaldırılan logo ve simgenin yerine 9.15.4 ve 9.15.5'in geri düşüşü geçer.
  - **9.15.11 Eşzamanlı düzenleme** (OB-10, kayıt varyantı; `02 §3.31.1`; K-800).
- **9.15.12 Validasyonlar.** Marka adı girildikten sonra boşaltılamaz — alan mesajı (`02 §3.29.3`) · logo ve site simgesi P-22 ve P-23'ün sınırlarındadır (2.12.8.3). Ret alan mesajıdır (OB-12). Alan envanteri §7.2'dedir — 7.2.18.
- **9.15.13 Durum × rol varyantları.** Logo, simge ve renk girilmemişken her bölüm geri düşüşünü gösterir (9.15.3–9.15.6). Satış kapısı ekranı etkilemez; marka ayarları kurulum kontrol listesinde değildir (`02 §10.8.2`). Tam matris §6.3'tedir — 6.3.15.
- **9.15.14 Boş / yükleniyor / hata durumları.** İlk kurulumda alanlar boş, imza açık gelir; ekran her bölümün geri düşüşünü gösterir. Kayıt beklenmeyen bir sebeple tamamlanamazsa form korunur (§2.7.3.1); sayfa açılamazsa §2.7.3.2.
- **9.15.15 Responsive notları.** Geniş sınıfta alanlar solda, renk örneği ve simge örneği sağda; dar ve orta sınıfta örnek ilgili alanın hemen altına iner. Hiçbir alan bir sınıfta gizlenmez.

*Kaynak: `02 §3.23.5`, §3.29.1–§3.29.6, §3.31.1, §6.9.6–§6.9.9, §8.3.2, §10.1.2, §10.3.1, §10.8.2 · `03 §3.5.4.6`–§3.5.4.9, §8.6.2.4 · `10 §2` KP-56 · K-742, K-800, K-813 · devir: K-541 (platform imzası), K-742 (marka renginin örneği).*

### 9.16 E-44 — Firma kimliği ve satış

- **9.16.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Ayarlar › Firma kimliği ve satış girişi (3.2.14) · üst satırın satış durumu göstergesi — "Satış durumu" bölümüne (3.2.19) · ana sayfanın uyarıları — satış kapalıyken ve "firma bildirimleri ulaşmıyor"da (3.4.3) · kurulum kontrol listesinin kimlik maddesi (3.4.4) · yasal metinlerin eksik kimlik alanı bağlantısı (3.4.22). Çıkış: "Satış durumu" bölümünde karşılanmayan koşulun bağlantısı → bu ekranın kimlik formu, E-45, E-46 ya da E-47 (3.4.15) · çerçevenin geçişleri (§3.2).
- **9.16.2 İlk görülen:** "Satış durumu" bölümü — satışın açık mı kapalı mı olduğu ve sebebi; birincil düğme kimlik formunun "Kaydet"idir. Geçici kapatma anahtarı kendi onayıyla işler ve formun kaydından bağımsızdır (K-752).
- **Bilgi hiyerarşisi** — iki bölüm (K-752):
  - **9.16.3 (1) Satış durumu** — en üstte (OB-08, 2.8.2; K-815): durum — "Satış açık" ya da "Satış kapalı" · kapının koşulları tek tek, her biri karşılanıyor ya da karşılanmıyor diye ve karşılanmayanı adıyla — firma kimliğinin zorunlu alanları, KEP adresi, meslek odası ve davranış kuralları dahil · en az bir açık ödeme yöntemi — havale açıksa IBAN · aydınlatma metninin tamamlanıp yayına alınması ve çerez politikasının yayına alınması · iade adresi · geçici kapatma anahtarının kapalı olması (`02 §3.1.5`). Karşılanmayan koşul düzeltileceği ekranın bağlantısını taşır (3.4.15). Yasal metin koşulunun satırı, iki metin de yayına alınana — aydınlatma metni tamamlanıp — kadar iletişim formunun, hesap kaydının ve yeni hesap açacak Google ile girişin de kapalı olduğunu söyler (§2.8.3; K-850). Altında **geçici kapatma anahtarı:** "Satışı geçici olarak kapat" — açıkken "Satışı yeniden aç" (`02 §3.1.6`; `03 §8.7.5`).
  - **9.16.4 (2) Firma kimliği** — bölümlü form (OB-12; K-815); başında kimliğin her siparişe o günkü hâliyle yazıldığını ve değişikliğin Ön Bilgilendirme Formu ile sözleşmenin yeni sürümünü ürettiğini söyleyen satır (`02 §3.23.3`; `03 §8.7.2.1`, §8.7.2.3):
    - **Firma tipi** — kapalı liste: Esnaf · Gerçek kişi tacir · Tüzel kişi (`02 §3.1.3`). Tip seçilmeden tipin alanları açılmaz; tipi değiştirirken alanın altında yeni tipin zorunlu alanları dolana kadar satışın kapalı kalacağı yazar (`03 §3.5.4.1`; K-815).
    - **Tipin zorunlu alanları** — esnafta ad-soyad ve vergi kimlik numarası; gerçek kişi tacirde adını ve soyadını taşıyan ticaret unvanı, MERSİS numarası ve ticaret sicil numarası; tüzel kişide ticaret unvanı, MERSİS numarası ve ticaret sicil numarası (`02 §3.1.3`).
    - **Üç tipte zorunlu alanlar** — adres: il kapalı listeden, ilçe, açık adres · telefon · e-posta — firmaya giden bildirimlerin adresidir ve alanın altında bunu söyler (`02 §9.3`) · KEP adresi — ürün adresin geçerliliğini doğrulamaz (`02 §3.1.3`; K-627).
    - **Üç tipte zorunlu alanlar (devam)** — meslek odası (esnaf odası ya da ticaret odası) · meslekle ilgili davranış kuralları — bağlantı ya da kısa metin; ikisi de boşken satış kapalı kalır (`02 §3.1.3`; K-547, K-627, K-1568).
    - **İsteğe bağlı alan** — işletme adı ya da tescilli marka. Doluysa yasal bilgilerle birlikte görünür; satış kapısını tutmaz (`02 §3.1.3`; K-627).
    - **ETBİS doğrulama bilgisi** — isteğe bağlı; ETBİS'in verdiği doğrulama bağlantısı. Alanın yanında yükümlülüğün hatırlatması durur — metni K-815'tedir: ETBİS'e kaydın satış yapan her firmanın yükümlülüğü olduğu, ürünün kaydı denetlemediği ve alan boşken sitede doğrulama bandının görünmediği (`02 §3.1.4`, §12.5; `03 §8.7.2.1`; K-574, K-628).
    "Firma bildirimleri ulaşmıyor" uyarısı sürerken e-posta alanının yanında K-799'un metni yerinde kalıcı mesaj olarak durur; adres değiştirilince uyarı kalkar (K-760; 9.3.12).
  - **9.16.5 Yoktur:** kimlik kaydının silinmesi ve zorunlu alanın boşaltılması (`02 §3.1.1`, §10.1.2) · bakım modu ve siteyi kapatan bir yol (`02 §3.1.6`; `03 §10.2.1`) · ürünün içinden ETBİS kaydı — ürün kaydı yapmaz, yalnız bilgisini taşır (`02 §3.1.4`) · alan adı, e-posta gönderim kimliği, ödeme sağlayıcı anahtarları ve Google uygulamasının kimlik bilgileri — kurulum ayarlarıdır, panelden değişmez (`02 §3.1.2`, §10.1.3) · kimliğin doğruluğunun denetimi — firmanın sorumluluğudur (`02 §3.1.2`).
- **Aksiyonlar**
  - **9.16.6 Kimliği kaydetmek** (`03 §8.7.2.1`): onay istemez; başarı kısa süreli bildirimle söylenir (2.3.1.4). Dolu zorunlu alanı boşaltan kayıt kaydedilmez ve alan mesajıyla söylenir; tip değişikliği kaydedilir ve satış kapısı yeni tipin setini denetler (`02 §3.1.3`). Değişiklik eski ve yeni değerle işlem izine yazılır (`02 §10.3.1`). Kayıt satış durumunu değiştirdiyse "Satış durumu" bölümü ve üst satırın göstergesi güncel hâli hemen gösterir.
  - **9.16.7 Satışı geçici olarak kapatmak** (`03 §8.7.5.1`): onay penceresi (OB-04 — "geri alınamaz" cümlesi olmadan, 2.4.2.3) açık siparişlerin etkilenmeyeceğini söyler; cümlesi ve onay düğmesi "Satışı kapat" K-814'tedir (K-752). Sonuç: sepete ekleme ve ödeme kapanır, vitrin ve kurumsal içerik yayında kalır, müşterinin sepeti korunur; açık siparişler — havale onayı dahil — yürür (`02 §3.1.6`). Anahtar işlem izine yazılır (`02 §10.3.1`).
  - **9.16.8 Satışı yeniden açmak** (`03 §8.7.5.2`): onay istemez. Kapının öteki koşulları karşılanıyorsa satış açılır; karşılanmıyorsa anahtar kapanır ama satış kapalı kalır ve bölüm karşılanmayan koşulu adıyla söyler — anahtar tek başına satışı açmaz (§2.8.2).
  - **9.16.9 Eşzamanlı düzenleme** (OB-10, kayıt varyantı; `02 §3.31.1`; K-800): kimlik formunda. Anahtar o arada başka bir yöneticice değiştirildiyse işlem tekrarlanmaz ve bölüm güncel hâli gösterir.
- **9.16.10 Validasyonlar.** Seçili tipin zorunlu alanları ve üç tipin ortak zorunlu alanları girildikten sonra boşaltılamaz · e-posta ve KEP adresi e-posta biçimiyle, ETBİS doğrulama bilgisi ve davranış kurallarının bağlantısı adres biçimiyle denetlenir · il kapalı listedendir. Ret alan mesajıdır (OB-12). Ürün numaraların ve adreslerin doğruluğunu denetlemez (`02 §3.1.2`). Alan envanteri §7.2'dedir — 7.2.19.
- **Durum × rol varyantları** (tam matris §6.3'te — 6.3.16)
  - **9.16.11 İlk kurulumda** kimlik boştur ve tip seçili değildir; "Satış durumu" bölümü satışın kapalı olduğunu ve karşılanmayan koşulları — kurulum kontrol listesinin maddeleriyle aynı adlarla — gösterir (`02 §10.8.2`; `03 §8.7.1.1`; 9.3.4). Kurumsal taraf kapıya bağlı değildir: kimlik eksikken de içerik yayına alınır (`02 §3.1.5`).
  - **9.16.12 Satış kapalıyken** bölüm sebebi adıyla söyler — geçici kapatma ya da karşılanmayan koşul; ikisi birlikte olduğunda ikisi de yazar. Bir koşulun düşmesi açık siparişleri etkilemez (`03 §1.10.8`, §3.5.4.1; K-664). Açık siparişlerin yürümesi için ekranda bir işlem gerekmez.
- **9.16.13 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Form ve bölüm kendi yerlerinde yüklenir (§2.7.2); kayıt beklenmeyen bir sebeple tamamlanamazsa form korunur (§2.7.3.1); anahtarın onayı sonuçsuz kalırsa ekran "işlem yapılmadı" demez, bölümü yeniler ve güncel durumu gösterir (§2.7.3.3); sayfa açılamazsa §2.7.3.2.
- **9.16.14 Responsive notları.** "Satış durumu" her sınıfta en üsttedir; dar sınıfta koşul satırları alt alta, anahtar bölümün sonundadır. Form dar ve orta sınıfta tek sütundur. Hiçbir alan bir sınıfta gizlenmez.

*Kaynak: K-1566, K-1568 · `02 §3.1.1`–§3.1.6, §3.23.3, §3.31.1, §6.9.1, §9.3, §10.1.2, §10.1.3, §10.3.1, §10.8.2, §12.5 · `03 §1.10.8`, §3.5.4.1, §8.7.1.1, §8.7.1.2, §8.7.2.1, §8.7.2.3, §8.7.5.1, §8.7.5.2, §10.1.1.6, §10.2.1 · `10 §2` KP-38, KP-58, KP-60 · `10 §4.1` ÖK-8 · park satırı K-14 · K-574 · K-628, K-664, K-744, K-752, K-760, K-799, K-800, K-814, K-815, K-846, K-850 · devir: K-480 (üç firma tipi), K-547 (meslek odası), K-574 (ETBİS alanı ve hatırlatması), K-627 (KEP adresi ve isteğe bağlı iki alan).*

### 9.17 E-45 — Ödeme yöntemleri

- **9.17.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Ayarlar › Ödeme yöntemleri girişi (3.2.15) · kurulum kontrol listesinin ödeme yöntemi maddesi (3.4.4) · "Satış durumu"nun ödeme yöntemi koşulu (3.4.15) · ana sayfanın satış kapalı uyarısı (3.4.3). Çıkış: çerçevenin geçişleri (§3.2) · havale bölümünün ödeme süresi notu → E-46 (3.4.24; K-1621).
- **9.17.2 İlk görülen:** iki yöntemin açık ya da kapalı olduğu; birincil düğme "Kaydet".
- **Bilgi hiyerarşisi** — tek form (OB-12):
  - **9.17.3 (1) Kart** — salt okunur satır: sağlayıcı anahtarları kurulumda tanımlıysa kartın açık olduğu ve panelden açılıp kapatılmadığı; tanımlı değilse kartın kurulumda tanımlı olmadığı ve ödeme adımında görünmediği (`02 §3.21.4`; `03 §3.5.4.3`).
  - **9.17.4 (2) Havale/EFT** — açık ya da kapalı anahtarı ve IBAN alanı; havale açıkken IBAN zorunludur (`02 §3.21.5`). Bölüm IBAN'ın her siparişe onay anındaki hâliyle yazıldığını, IBAN'ın girilmesinin ve değişmesinin bütün yöneticilere e-postayla bildirildiğini söyler (`02 §3.21.5`, §9.3.3; K-616) ve havale ödeme süresinin E-46'da olduğunu gösterir. Altında serbest metin hatırlatması (K-816).
  - **9.17.5 Yoktur:** kapıda ödeme (`02 §3.21.2`) · kartın panelden açılıp kapatılması ve sağlayıcı anahtarlarının girilmesi (`02 §3.21.4`, §10.1.3) · birden çok IBAN · ödemesi beklenen siparişlerin IBAN'ını panelden değiştirmek — IBAN siparişe donmuştur (`02 §3.21.5`).
- **Aksiyonlar**
  - **9.17.6 Havaleyi açmak ve ilk IBAN'ı girmek** (`03 §8.7.3.1`): onay istemez. IBAN boşken havale açılmaz ve alan mesajı K-817'nin metniyle bunu söyler (`03 §3.5.4.2`). IBAN'ın ilk girişi de bütün yöneticilere bildirilir; değişiklik eski ve yeni değerle işlem izine yazılır (`02 §10.3.1`). Başarı kısa süreli bildirimle söylenir.
  - **9.17.7 IBAN'ı değiştirmek** (`03 §8.7.3.2`): onay penceresi (OB-04, 2.4.2.3) ödemesi beklenen havale siparişlerinin sayısını ve onların eski IBAN'ı göstermeye devam edeceğini söyler; cümlesi ve "IBAN'ı değiştir" K-814'tedir (K-663). Havale kapalıyken dolu IBAN'ın boşaltılması da aynı onayla yapılır: cümlesi "IBAN silinecek; ödemesi beklenen {n} havale siparişi eski IBAN'ı göstermeye devam edecek." — bekleyen sipariş yoksa yalnız "IBAN silinecek." —, düğmesi "IBAN'ı değiştir"dir (K-1621). Yeni IBAN yalnız yeni siparişlere işler. Eski hesap kullanılamıyorsa ya da değişiklik yetkisiz yapılmışsa o siparişler E-37'de firma iptaliyle ("diğer", açıklamayla) kapatılır (`03 §8.7.3.2`; 9.9.19).
  - **9.17.8 Havaleyi kapatmak** (`03 §8.7.3.3`): onay penceresi (2.4.2.3) ödemesi beklenen havale siparişlerinin sayısını ve etkilenmeyeceklerini, açık başka yöntem yoksa satışın da kapanacağını söyler; cümlesi ve "Havaleyi kapat" K-814'tedir (K-664). Bekleyen havale siparişi donmuş IBAN'ıyla sürer; onları kapatmak isteyen yönetici firma iptalini kullanır (`03 §3.5.4.15`).
  - **9.17.9 Eşzamanlı düzenleme** (OB-10, kayıt varyantı; `02 §3.31.1`; K-800).
- **9.17.10 Validasyonlar.** IBAN biçim ve sağlama basamağıyla denetlenir (K-817) · havale açıkken IBAN boşaltılamaz. Ret alan mesajıdır (OB-12). Alan envanteri §7.2'dedir — 7.2.20.
- **Durum × rol varyantları** (tam matris §6.3'te — 6.3.17)
  - **9.17.11** Kart tanımlı ve havale kapalı · kart tanımlı ve havale açık · kart tanımsız ve havale açık — satış yalnız havaleyle açıktır · ikisi de kapalı — satış kapısının ikinci koşulu karşılanmaz ve "Satış durumu" bunu söyler (`03 §3.5.4.3`, §3.5.4.4).
  - **9.17.12 İlk kurulumda** havale kapalı ve IBAN boştur; kartın hâli kurulumdan gelir. Kart tanımlı değilse kurulum kontrol listesinin ödeme maddesi bu ekrana götürür (9.3.4).
  - **9.17.13** Yetkisiz bir değişiklikten şüphelenen yönetici IBAN'ı bu ekranda düzeltir; değişikliği yapanı işlem izinden okur (E-52) ve eski IBAN'lı siparişleri firma iptaliyle kapatır — ürün değişikliği kendiliğinden geri almaz (`03 §6.2.6.1`, §6.2.6.2, §10.4.6). Şifresini E-50'den değiştirir.
- **9.17.14 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Kayıt beklenmeyen bir sebeple tamamlanamazsa form korunur (§2.7.3.1); onay sonuçsuz kalırsa ekran "işlem yapılmadı" demez, güncel hâli yeniden yükler (§2.7.3.3); sayfa açılamazsa §2.7.3.2.
- **9.17.15 Responsive notları.** Tek sütundur; sınıflar arasında yalnız satır uzunluğu değişir. IBAN dar sınıfta satır kırmadan okunacak biçimde dörderli gruplarla gösterilir.

*Kaynak: `02 §3.1.5`, §3.1.6, §3.21.2, §3.21.4, §3.21.5, §3.23.3, §3.31.1, §6.9.2–§6.9.4, §6.9.13–§6.9.15, §9.3.3, §10.1.2, §10.1.3, §10.3.1 · `03 §3.5.4.2`–§3.5.4.4, §3.5.4.13–§3.5.4.15, §6.2.6.1, §6.2.6.2, §6.3.1.3, §8.7.3, §10.1.1.6, §10.4.6 · `10 §2` KP-59, KP-60 · `10 §4.1` ÖK-9 · K-744, K-800, K-814, K-816, K-817 · devir: K-616 (IBAN bildiriminin kapsamı), K-663 (IBAN değişikliğinin onayı), K-664 (havalenin kapatılmasının onayı).*

### 9.18 E-46 — Kargo, süreler ve varsayılanlar

- **9.18.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Ayarlar › Kargo, süreler ve varsayılanlar girişi (3.2.16) · kurulum kontrol listesinin iade adresi maddesi (3.4.4) · "Satış durumu"nun iade adresi koşulu (3.4.15) · ana sayfanın satış kapalı uyarısı (3.4.3) · E-45 havale bölümünün ödeme süresi notu (3.4.24; K-1621). Çıkış: çerçevenin geçişleri (§3.2).
- **9.18.2 İlk görülen:** beş bölüm, kurulumda dolu gelen değerleriyle; birincil düğme yoktur — her bölüm kendi "Kaydet"ini taşır (K-752; 2.12.1.5).
- **Bilgi hiyerarşisi** — beş bölüm, bu sırayla (K-752); her bölümün başında değerlerin siparişe donduğu ve değişikliğin yalnız yeni siparişlere işlediği yazar (`02 §3.23`; `03 §8.7`):
  - **9.18.3 (1) Kargo ücreti ve eşikler** — kargo ücreti, sipariş başına ve KDV dahil (P-1) · ücretsiz kargo eşiği (P-3) · asgari sipariş tutarı (P-4); eşik ve asgari tutar boşken özellik kapalıdır ve alan bunu söyler (`02 §3.18.1`, §3.19.1, §3.19.3). Bölüm kargonun KDV'sinin bir ayar olmadığını, fiziksel kalemlerin oranını izlediğini söyler (`02 §3.19.2`). Altında serbest metin hatırlatması (K-816).
  - **9.18.4 (2) Teslimat illeri** — il listesinden çoklu seçim; varsayılan tüm Türkiye'dir ve listede "Tümünü seç" ile "Seçimi kaldır" vardır (`02 §3.20.1`; K-817). Kısıt varsa vitrinde adres adımından önce görünür (K-773). Hiçbir il seçili değilse bölüm fiziksel ürün içeren siparişin verilemeyeceğini söyler (K-817). Değişiklik üretilen metinlerin sürümünü artırır — il kısıtı Ön Bilgilendirme Formu'nun içeriğidir (`02 §3.24.3`, §3.33.3).
  - **9.18.5 (3) Süreler** — kargoya verme süresinin firma varsayılanı (P-5) · havale ödeme süresi (P-7); ikisi de iş günüyle (`02 §3.17.4`, §3.20.4, §3.20.5). Bölüm ürünün kendi kargoya verme süresini ürün formunda taşıyabileceğini söyler (9.5.7). Altında serbest metin hatırlatması (K-816).
  - **9.18.6 (4) Ürün varsayılanları** — dijital kalemin indirme hakkı (P-8) · KDV oranının varsayılanı (P-10) (K-752). Bölüm indirme hakkının sipariş anında kaleme donduğunu ve KDV varsayılanının yalnız yeni ürünün formuna geldiğini, var olan ürünün oranını değiştirmediğini söyler (`02 §3.8.2`, §3.12.5; `03 §8.7.4.4`). Ürün formundaki firma ayarları — P-6, P-9, P-44 — ürün formundadır (9.5.7).
  - **9.18.7 (5) İade adresi** — alıcının adı, il — kapalı listeden —, ilçe ve açık adres; telefon isteğe bağlıdır (K-817). Zorunlu bir ayardır ve satış kapısının koşuludur; firma kimliğindeki adresten ayrıdır (`02 §3.1.7`). Altında serbest metin hatırlatması (K-816).
  - **9.18.8 Yoktur:** ağırlık, adet ya da ile göre kargo ücreti ve kargo şirketi entegrasyonu (`02 §3.19.1`) · ilçe düzeyinde teslimat kısıtı (`02 §3.20.1`) · teslimat seçenekleri ve mağazadan teslim (`02 §3.20.2`) · çitin dışında süre (`02 §10.1.2`) · kargonun KDV oranı ayarı (`02 §3.19.2`) · ürün sabitlerinin değiştirilmesi (`02 §10.1.3`).
- **Aksiyonlar**
  - **9.18.9 Bölümü kaydetmek** (`03 §8.7.4.1`–§8.7.4.4): onay istemez; başarı kısa süreli bildirimle söylenir (2.3.1.4). Kargoya verme süresinin, kargo ücretinin ve teslimat illerinin değişikliği üretilen metinlerin sürümünü artırır (`03 §8.7.2.3`, §8.7.4.3); beslenen ayarlar bu üçü ile iade adresidir, öteki ayarlar (ücretsiz kargo eşiği, asgari sipariş tutarı, havale ödeme süresi, ürün varsayılanları) beslemez, değişmeyen kayıt sürüm artırmaz (K-1215). Değişen her ayar eski ve yeni değerle işlem izine yazılır (`02 §10.3.1`). Sepeti açık müşteri değişikliği sepette görür; onay anına denk gelirse özet farkı olarak söylenir (`03 §8.7.4.1`).
  - **9.18.10 İade adresini girmek ve değiştirmek** (`03 §8.7.4.5`): ilk giriş onay istemez. Değişiklikte onay penceresi (OB-04, 2.4.2.3) "iade malı bekleniyor" kalemlerin sayısını, onların beyanındaki adresin değişmediğini ve eski adrese gelen malı teslim almanın firmanın yükümlülüğü olduğunu söyler; cümlesi ve "İade adresini değiştir" K-814'tedir (K-665). Yeni beyanlar güncel adresi alır (`03 §3.5.4.16`); üretilen metinlerin sürümü artar.
  - **9.18.11 Eşzamanlı düzenleme** (OB-10, kayıt varyantı; `02 §3.31.1`; K-800): uyarı yalnız kaydedilen bölüm için çıkar (K-752).
- **9.18.12 Validasyonlar.** Tutarlar sıfır ya da sıfırdan büyük, en çok iki ondalıklı · kargoya verme süresi P-5'in üst çitini, havale ödeme süresi P-7'nin alt ve üst çitini aşamaz ve çit dışı değer sebebiyle reddedilir — metinleri K-817'dedir (`03 §3.5.4.5`; 2.12.1.4) · indirme hakkı birden küçük olamaz · iade adresinin zorunlu alanları boşaltılamaz. Ret alan mesajıdır (OB-12). Alan envanteri §7.2'dedir — 7.2.21.
- **Durum × rol varyantları** (tam matris §6.3'te — 6.3.18)
  - **9.18.13 İlk kurulumda** firma ayarları dolu gelir — kargo ücreti P-1'in varsayılanıyla, eşik ve asgari tutar boş, süreler ve varsayılanlar `02 §11`'in değerleriyle, teslimat illeri tüm Türkiye — ve iade adresi boştur; satış kapısının bu ekrandaki tek koşulu iade adresidir ve kurulum kontrol listesinin maddesi buraya götürür (`02 §10.1.3`, §10.8.2, §11.1; 9.3.4).
  - **9.18.14** İade adresi boşaltılamadığı için girildikten sonra satış kapısının bu koşulu düşmez. Satış kapalıyken ekran aynı işler; ayarlar yeni siparişler içindir.
- **9.18.15 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Her bölüm kendi yerinde kaydedilir ve düğmesi ikinci kez basılamaz (§2.7.2); beklenmeyen hatada mesaj bölümün içinde çıkar ve bölüm korunur (§2.7.3.1); iade adresinin onayı sonuçsuz kalırsa ekran güncel adresi yeniden yükler (§2.7.3.3); sayfa açılamazsa §2.7.3.2.
- **9.18.16 Responsive notları.** Bölümler her sınıfta alt alta, 9.18.3–9.18.7'nin sırasıyladır; il listesi dar sınıfta açılır bölümdür ve seçili il sayısını başlığında taşır. Hiçbir alan bir sınıfta gizlenmez.

*Kaynak: `02 §3.1.7`, §3.8.2, §3.12.5, §3.17.4, §3.18.1, §3.19.1–§3.19.3, §3.20.1, §3.20.2, §3.20.4, §3.20.5, §3.23, §3.31.1, §3.33.3, §3.33.8, §6.9.5, §6.9.13, §6.9.16, §10.1.2, §10.1.3, §10.3.1, §10.8.2, §11.1 · K-1215 · `03 §3.5.4.5`, §3.5.4.10, §3.5.4.13, §3.5.4.16, §8.7.2.3, §8.7.4 · `10 §2` KP-59, KP-64 · `10 §4.1` ÖK-11 · K-752, K-773, K-800, K-814, K-816, K-817 · §1.3 GAP-11 · devir: K-665 (iade adresi değişikliğinin onayı).*

### 9.19 E-47 — Yasal metinler

- **9.19.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Ayarlar › Yasal metinler girişi (3.2.17) · kurulum kontrol listesinin yasal metin maddesi (3.4.4) · "Satış durumu"nun yasal metin koşulu (3.4.15) · ana sayfanın satış kapalı uyarısı (3.4.3). Çıkış: aydınlatma metninin eksik firma kimliği alanının bağlantısı → E-44 (3.4.22) · çerçevenin geçişleri (§3.2).
- **9.19.2 İlk görülen:** dört yasal metnin satırları — her birinin yayındaki sürümü ve tarihi ya da henüz yayına alınmadığı; birincil düğme düzenlenen metnin "Yayına al"ıdır (K-818).
- **Bilgi hiyerarşisi** — dört metin, iki grup (`02 §3.33.1`; K-818):
  - **9.19.3 (1) Firmanın düzenlediği iki metin** — aydınlatma metni ve çerez politikası. Her biri bir bölümdür: yayındaki sürümün numarası ve yayın tarihi ya da metnin henüz yayına alınmadığı · tamamlanma satırı — eksik olan adıyla · düzenlenen metin · "Taslağı kaydet" ve "Yayına al". Düzenlenen metin yayındaki sürümden farklıysa bölüm bunu söyler (K-818). Düzenleme ürünün taslağıyla başlar ve kapalı metin biçimi setini kullanır (`02 §3.11.6`, §3.33.2; K-818).
    - **Aydınlatma metni:** taslak firma kimliği alanlarından beslenen yer tutucuları kimlikteki değerlerle gösterir; kimliğin eksik alanı tamamlanma satırında adıyla ve E-44'e götüren bağlantıyla durur. **Barındırma ve e-posta altyapısının konumu** bölümü firmanın doldurduğu ayrı, zorunlu bir alandır; **alıcı grupları** bölümü grupları taslakta kategori olarak zaten anar, firma onları adıyla doldurur — adlar kapıya girmez (`02 §3.1.5`, §3.33.2). Tamamlanma satırı, metin tamamlanıp yayına alınana ve çerez politikası yayına alınana kadar iletişim formunun, hesap kaydının ve yeni hesap açacak Google ile girişin de kapalı olduğunu söyler (§2.8.3; K-850).
    - **Çerez politikası:** taslak sitenin zorunlu çerezlerini ve ödeme sağlayıcısının çerçevesi için firmanın dolduracağı yer tutucuyu taşır; içeriğin kuralı `02 §12.2.5`'tedir (K-518, K-603). İlk yayınına kadar bölüm iletişim formunun, hesap kaydının ve yeni hesap açacak Google ile girişin kapalı olduğunu ve vitrinin çerez yazmadığını söyler (§2.8.3; K-834, K-850).
  - **9.19.4 (2) Ayarlardan üretilen iki metin** — Ön Bilgilendirme Formu ve Mesafeli Satış Sözleşmesi; salt okunur. Her biri güncel sürümün numarasını ve tarihini ve metnin güncel hâlini gösterir; siparişe göre değişen yerler — kalemler, tutar, alıcı — yer tutucu olarak görünür (`02 §3.33.1`, §3.33.3; `03 §8.7.2.3`; K-818). Bölüm metni hangi ayarların beslediğini sayar: firma kimliği, kargo ücreti, kargoya verme süresi, teslimat illeri, iade adresi (`02 §3.24.3`, §3.33.3); ürünle gelen şablon bir bakım sürümüyle değiştiğinde de sürüm artar (`02 §3.33.3`; K-1027).
  - **9.19.5 Yoktur:** yayındaki metni yayından çekmek — iki metin zorunludur ve boşaltılamaz; değişiklik yeni sürümle yapılır (`02 §3.33.2`; K-818) · ileri tarihli yayın ve metin değiştiğinde yeniden onay ya da bildirim (`02 §3.33.4`) · Ön Bilgilendirme Formu'nun ve sözleşmenin elle düzenlenmesi (`02 §10.1.2`) · "İşlem rehberi"nin düzenlenmesi — ürünün sabit metnidir (`02 §3.24.8`) · ayrı üyelik sözleşmesi ve envanterin dışında yasal metin (`02 §3.33.1`) · eski sürümlerin bu ekrandaki listesi — siparişe donmuş sürüm siparişin belgelerinden okunur (9.9.13; K-818) · çerez onay bandı (`02 §3.33.5`).
- **Aksiyonlar**
  - **9.19.6 Taslağı kaydetmek** — yayındaki sürümü değiştirmez; onay istemez, başarı kısa süreli bildirimle söylenir (2.3.1.4). Metin boşaltılamaz (`02 §3.33.2`).
  - **9.19.7 Yayına almak** (`03 §8.7.2.2`): aydınlatma metni tamamlanmadan yayına alınmaz ve tamamlanma satırı eksik olanı söyler (`02 §3.33.2`). Yayına alınınca sürüm kendiliğinden artar ve vitrinde güncel sürüm görünür (E-11); yeniden onay alınmaz ve bildirim gitmez (`02 §3.33.3`, §3.33.4). Onay penceresi yoktur — kaynak yayına almayı onay isteyen işlemler arasında saymaz (2.4.2); bölüm yeni sürümün numarasını ve tarihini kalıcı olarak gösterir. Sürüm değişikliği işlem izine yazılır (`02 §10.3.1`). İki metnin ilk yayını satış kapısının ve veri toplayan girişlerin kapısının koşuludur (`02 §3.1.5`, §3.33.9; K-850).
  - **9.19.8 Eşzamanlı düzenleme** (OB-10, kayıt varyantı; `02 §3.31.1`; K-800): her metin kendi bölümünde.
- **9.19.9 Validasyonlar.** Firmanın düzenlediği iki metin ve aydınlatmanın barındırma konumu bölümü boşaltılamaz; ret alan mesajıdır, tamamlanma eksiği yerinde kalıcıdır (OB-12; `02 §3.33.2`). Alan envanteri §7.2'dedir — 7.2.22.
- **Durum × rol varyantları** (tam matris §6.3'te — 6.3.19)
  - **9.19.10 İlk kurulumda** iki metin ürünün taslağıyla gelir ve hiç yayına alınmamıştır; vitrinde bağlantıları yoktur (K-770). Aydınlatma metni barındırma konumu bölümü ve firma kimliği dolana kadar tamamlanmamıştır; iki metin de yayına alınana kadar satış ve veri toplayan girişler kapalıdır ve kurulum kontrol listesinin maddesi buraya götürür (`02 §3.1.5`, §10.8.2; 9.3.4; K-850).
  - **9.19.11** Firma kimliğinin bir alanı sonradan değişirse aydınlatmanın yer tutucusu yeni değeri gösterir; üretilen iki metnin sürümü kendiliğinden artar (`03 §8.7.2.1`, §8.7.2.3). Bir sürüm artışı onay adımı açık bir müşteride siparişin oluşmasını durdurur — ekranın değil sipariş onayının kuralıdır (`03 §2.4.8`).
- **9.19.12 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur — iki metin taslakla gelir. Yayına alma sürerken düğme ikinci kez basılamaz (§2.7.2); beklenmeyen hatada düzenlenen metin korunur (§2.7.3.1); sayfa açılamazsa §2.7.3.2.
- **9.19.13 Responsive notları.** Dört metnin satırları her sınıfta alt alta durur; düzenleme alanı dar sınıfta tam genişliktedir ve "Taslağı kaydet" ile "Yayına al" alanın altında kalır. Uzun metin satır kırar; yatay kaydırma yoktur.

*Kaynak: `02 §3.1.5`, §3.11.6, §3.24.8, §3.31.1, §3.33.1–§3.33.5, §3.33.9, §10.1.2, §10.3.1, §12.2, §12.2.5, §12.5 · `03 §2.4.8`, §3.5.4.10, §8.7.2.2, §8.7.2.3 · `10 §2` KP-61 · `10 §4.1` ÖK-10 · K-518, K-770, K-800, K-818, K-834, K-850 · devir: K-603 (çerez politikası taslağının çerezleri — içerik `02 §12.2.5`) · K-1027 (Aşama 5 — Veri modeli aşamasının workshop'unun 2. oturumu — şablonun değişmesiyle artan sürüm).*

### 9.20 E-49 — Yönetici hesapları

- **9.20.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Ayarlar › Yönetici hesapları girişi (3.2.18). Çıkış: davet, geri çekme ve kaldırma ekranda kalır (3.4.17) · çerçevenin geçişleri (§3.2).
- **9.20.2 İlk görülen:** yöneticilerin listesi ve altında geçerli davetler; birincil düğme "Yönetici davet et".
- **Bilgi hiyerarşisi** — iki liste (OB-20; K-820):
  - **9.20.3 (1) Yöneticiler** — satır: ad · e-posta · ekranı açan yöneticinin satırında "siz" (`02 §10.2.4`). Ad ve e-posta yöneticilerin iletişim bilgisidir; ihlalde ulaşmanın kaynağı bu listedir (`02 §10.7.4`, §12.2.9; K-514). Sıra adın alfabetik sırasıdır (K-820). Satırın işlemi "Yöneticiyi kaldır"dır; ekranı açan yöneticinin kendi satırında yoktur (`02 §10.2.2`).
  - **9.20.4 (2) Davetler** — yalnız geçerli davetler: davet edilen adres · daveti gönderen yönetici · gönderim tarihi · bağlantının geçerli olduğu son gün (§2.6.6; Z-3) · davet e-postası ulaşmamışsa "e-posta ulaşmadı" işareti — yeniden gönder düğmesi taşımaz (2.5.3.1; K-540). Satırın işlemleri "Daveti geri çek" ve "Yeni davet gönder"dir (K-820). Geçersizleşen davet — kullanılan, geri çekilen, süresi dolan, aynı adrese giden yeni davetle, gönderenin kaldırılmasıyla ya da kabuldeki adres çakışmasıyla düşen — listeden çıkar; kullanılan davetin yerinde açılan hesap yöneticiler listesinde görünür (`03 §1.10.7`; K-820). Sıra gönderim tarihine göre en yeni önce. Davet yoksa liste görünmez (§2.7.1.1).
  - **9.20.5 Davet formu** — "Yönetici davet et" ekranın içinde açılır: e-posta alanı ve "Daveti gönder". Adrese gönderilmiş geçerli bir davet varsa formda yeni davetin onu geçersiz kılacağı yazar (`02 §10.2.6`; K-820).
  - **9.20.6 Yoktur:** rol, yetki matrisi ve rol bazlı veri kısıtı — bütün yöneticiler aynı yetkidedir (`02 §10.2.3`) · pasifleştirme (`02 §10.2.2`) · kendi hesabını kaldırma (`02 §10.2.2`) · başka bir yöneticinin adını, e-postasını ya da şifresini değiştirme — her yönetici kendi hesabını E-50'den yönetir (`02 §10.2.4`) · davet e-postasının yeniden gönderilmesi — yol yeni davettir (`03 §3.1.1`, §7.1.53) · ürünün içinden erişim kurtarma (`02 §10.2.7`).
- **Aksiyonlar**
  - **9.20.7 Davet göndermek** (`03 §8.8.1`): onay istemez. Adres bir yönetici hesabına aitse davet gönderilmez ve K-820'nin alan mesajı bunu söyler; müşteri hesabına ait adres engel değildir — ayrı bir yönetici hesabı açılır (`02 §10.2.5`). Aynı adrese giden yeni davet öncekini geçersiz kılar ve ömrü kendi gönderiminden işler (Z-3). Davet listede satır olarak görünür; sonuç kısa süreli bildirimle söylenir (2.3.1.4). Gönderim işlem izine yazılır ve bütün yöneticilere bildirilir (`02 §10.2.6`; F-6).
  - **9.20.8 Daveti geri çekmek** (`03 §8.8.3`): onay istemez; bağlantı o anda geçersizleşir ve satır listeden çıkar. Davetliye bildirim gitmez; geri çekme işlem izine yazılır (`02 §10.2.6`).
  - **9.20.9 Yeni davet göndermek** — "e-posta ulaşmadı" işaretinin yolu: satırın adresiyle 9.20.7'yi başlatır; önceki davet geçersizleşir (`03 §8.8.1`; K-820). Yanlış yazılmış adresin yolu daveti geri çekmek (9.20.8) ve doğru adrese yeni davet göndermektir (9.20.7); davet kullanılmışsa açılan hesap kaldırılır (9.20.10) (`03 §8.8.6`).
  - **9.20.10 Yöneticiyi kaldırmak** (`03 §8.8.5`): onay penceresi (OB-04, geri alınamaz — 2.4.2.2) kaldırılanın adını ve e-postasını, açık oturumlarının hemen kapanacağını, gönderdiği kullanılmamış davetlerin sayısını ve kaldırmanın bütün yöneticilere bildirileceğini söyler; ardından "Bu işlem geri alınamaz."; cümlesi ve "Yöneticiyi kaldır" K-814'tedir (K-662). Sonuç: hesap kalkar, açık oturumları anında sonlanır, davetleri geçersizleşir ve davetler listesinden çıkar; işlem izindeki satırları adıyla ve e-postasıyla okunur kalır (`02 §10.2.2`). Kaldırma işlem izine yazılır ve kaldırılan dahil bütün yöneticilere bildirilir (F-6). Kaldırılan yönetici o anda paneldeyse oturumu kapanır ve bir sonraki işleminde panel girişine iner (§3.6.5).
  - **9.20.11 Engeller** (`03 §3.5.4.11`): kendi satırında kaldırma yoktur; iki yöneticinin birbirini aynı anda kaldırdığı hâlde ikinci kaldırma uygulanmaz ve K-820'nin mesajı son yöneticinin kaldırılamayacağını söyler — engel yerinde kalıcıdır (2.3.3).
- **9.20.12 Validasyonlar.** Davetin adresi e-posta biçimiyle denetlenir ve yönetici hesapları içinde kullanılmamış olmalıdır. Ret alan mesajıdır (OB-12). Alan envanteri §7.2'dedir — 7.2.23.
- **Durum × rol varyantları** (tam matris §6.3'te — 6.3.20)
  - **9.20.13** Panel tek roldür; her yönetici her yöneticiyi — kendisi dışında — kaldırır ve her daveti geri çeker (`02 §10.2.3`). Tek yönetici varken kaldırma işlemi görünmez — tek satır ekranı açanın satırıdır.
  - **9.20.14 İlk kurulumda** listede kurulumda açılan ilk yönetici durur — adı kurulumda verilmiştir (`02 §10.2.1`; K-736) — ve davet yoktur. Satış kapısı ekranı etkilemez.
  - **9.20.15** Ele geçirilmiş bir hesabın kaldırılması bu ekranın olağan kaldırmasıdır; ardından yönetici havale IBAN'ını denetler (E-45) ve işlem izini okur (E-52) (`03 §6.3.2.4`, §10.4.6). Erişimini kaybeden yöneticinin yolu: kalan yönetici yeni adrese davet gönderir ve eski hesabı kaldırır (`03 §10.4.3`).
- **9.20.16 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur — en az bir yönetici vardır; davetler listesi boşken görünmez. Kaldırmanın onayı sonuçsuz kalırsa ekran "işlem yapılmadı" demez, listeyi yeniler ve sonucu gösterir (§2.7.3.3); davet gönderimi beklenmeyen bir sebeple tamamlanamazsa form korunur (§2.7.3.1); sayfa açılamazsa §2.7.3.2. E-posta altyapısının kesintisinde davet ulaşmaz; yol altyapı dönünce yeni davettir (`03 §10.1.2.5`).
- **9.20.17 Responsive notları.** Geniş sınıfta iki tablo alt alta; orta sınıfta e-posta ve gönderen satırın altına iner; dar sınıfta kart listesidir — yönetici kartı adı ve e-postayı, davet kartı adresi, son günü ve işareti taşır; işlemler kartın menüsündedir (§2.13.4). Davet formu dar sınıfta listenin üstünde açılır.

*Kaynak: `02 §6.9.11`, §6.9.12, §10.1.2, §10.2.1–§10.2.7, §10.3.1, §10.7.4, §12.2.9 · `03 §1.7.3.1`, §1.10.5, §1.10.7, §3.1.1, §3.5.4.11, §4.1.3, §4.1.29, §6.2.6.4, §6.3.2.4, §7.1.53, §7.3.40, §8.8, §10.1.2.2, §10.1.2.5, §10.4.3, §10.4.6 · `10 §2` KP-62 · K-736, K-744, K-814, K-820, K-846 · devir: K-514 (yöneticilerin iletişim bilgisi), K-540 (davet satırının işareti), K-660 (geri çekme), K-662 (kaldırmanın onayı ve davet sayısı).*

### 9.21 E-50 — Yöneticinin kendi hesabı

- **9.21.1 Aktör · giriş · çıkış.** Yönetici. Giriş: üst satırın "Hesabım"ı (3.2.21) · yeniden doğrulamadan dönüş (3.4.16) · yeni adresin doğrulamasından sonra, oturum açıksa (E-54; 3.4.23). Çıkış: şifre ya da e-posta değiştirme → E-54'ün yeniden doğrulama adımı → E-50 (3.4.16).
- **9.21.2 İlk görülen:** yöneticinin adı ve e-postası; birincil düğme yoktur — her bölüm kendi düğmesini taşır (E-25'in kalıbı).
- **Bilgi hiyerarşisi** — üç bölüm (`02 §10.2.4`; 5.25'in kalıbı):
  - **9.21.3 (1) Ad** — hesabın adı ve düzenleme; yeniden doğrulama istemez. Bölüm adın yönetici listesinde, işlem izinde ve yöneticilere giden bildirimlerde okunduğunu, müşteriye görünmediğini söyler (`02 §10.2.4`; K-736).
  - **9.21.4 (2) E-posta** — hesabın e-postası ve "E-postayı değiştir". Bölüm bu adresin firma kimliğindeki iletişim e-postası olmadığını ve firmaya giden bildirimlerin adresini değiştirmediğini söyler (`02 §10.2.4`; `03 §9.3.7`). **Bekleyen değişiklik** varsa yeni adresiyle, bağlantının geçerli olduğu son günle ve bağlantıyı yeniden isteyen düğmeyle görünür; yeni bir adres yazmak bekleyenin yerine geçer (5.25.4'ün kalıbı; K-734). **Geri alma bağlantısı açıkken** (Z-45) "E-postayı değiştir" kapalıdır ve yerinde sebebi ile bağlantının bitiş tarihi durur (K-819).
  - **9.21.5 (3) Şifre** — "Şifreyi değiştir".
  - **9.21.6 Yoktur:** kendi hesabını silme ya da kaldırma (`02 §10.2.2`) · Google ile giriş, Google bağlama ve Google ile yeniden doğrulama (`02 §10.2.5`) · iki adımlı doğrulama (`02 §10.2.4`) · sepet, sipariş ve adres defteri — yönetici hesabının sepeti ve siparişi olmaz (`02 §10.2.5`) · bildirim tercihi.
- **Aksiyonlar**
  - **9.21.7 Adı değiştirmek** (`03 §9.3.7`): onay istemez; başarı kısa süreli bildirimle söylenir (2.3.1.4). Yeni ad üst satırda, yönetici listesinde ve işlem izinin sonraki satırlarında görünür.
  - **9.21.8 E-postayı değiştirmek** (`03 §9.3.7`, §9.3.4): E-54'ün yeniden doğrulamasından sonra bölümün içinde yeni adres alanı açılır; gönderilince yeni adrese doğrulama bağlantısı gider ve değişiklik bekleyen değişiklik olarak görünür. Hesap yeni adres doğrulanana kadar eski adresle çalışır. Yeni adres başka bir yönetici hesabınınsa değişiklik başlamaz ve alan mesajı bunu söyler — metni K-819'dadır, K-786'nın kalıbıdır; bir müşteri hesabının adresi engel değildir (`02 §10.2.5`, §3.13.16). Değişiklik ve geri alınması işlem izine yazılır (`02 §10.3.1`).
  - **9.21.9 Bağlantıyı yeniden istemek** — bekleyen değişikliğin bağlantısı; L-9 ile limitlidir ve yeniden istek ilk bağlantının ömrünü uzatmaz; mesajı K-779'un ikinci metnidir (`03 §9.3.4`; 5.25.12).
  - **9.21.10 Şifreyi değiştirmek** (`02 §10.2.4`): E-54'ün yeniden doğrulamasından sonra bölümün içinde yeni şifre alanı açılır; kaydedilince bölüm şifrenin değiştiğini ve öteki oturumların kapandığını yerinde kalıcı mesajla söyler — değişikliği yapan oturum açık kalır (5.25.10'un kalıbı; K-695).
- **9.21.11 Validasyonlar.** Ad boş olamaz (K-736) · yeni e-posta biçimi geçerli ve yönetici hesapları içinde tekil olmalıdır · yeni şifre politikası P-17 ve yaygın şifreler listesidir (`02 §3.13.15`). L-9 aşılınca nötr limit mesajı (§2.3.5). Alan envanteri §7.2'dedir — 7.2.24.
- **9.21.12 Durum × rol varyantları.** Bekleyen değişiklik satırı ile geri alma engeli birlikte durmaz (5.25.15'in kuralı). Satış kapısı ekranı etkilemez. Tam matris §6.3'tedir — 6.3.21.
- **9.21.13 Boş / yükleniyor / hata durumları.** Ekranın boş hâli yoktur. Her bölümün kaydı kendi yerinde bekler (§2.7.2); beklenmeyen hatada mesaj bölümün içinde çıkar (§2.7.3.1). Oturum ekrandayken kapanırsa §3.6.5.
- **9.21.14 Responsive notları.** Bölümler her sınıfta alt alta; dar sınıfta tek sütundur.

*Kaynak: `02 §3.13.14`–§3.13.16, §10.2.2, §10.2.4, §10.2.5, §10.3.1 · `03 §1.10.5`, §6.2.6.2, §9.3.4, §9.3.7 · K-695, K-734, K-736, K-779, K-786, K-819, K-846 · §1.3 GAP-8.*

### 9.22 E-51 — Satış özeti

- **9.22.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Raporlar › Satış özeti girişi (3.2.11). Çıkış: çerçevenin geçişleri (§3.2). Özetin satırları başka bir ekrana götürmez (K-821).
- **9.22.2 İlk görülen:** seçili dönem ve dönemin sipariş sayısı ile cirosu; ekranın birincil düğmesi yoktur — dönem seçimi özeti hemen yeniler (K-821).
- **Bilgi hiyerarşisi** — dört bölge: dönem seçimi ve üç bölge (`02 §10.6.2`; K-821):
  - **9.22.3 (1) Dönem seçimi** — hazır dönemler: Bugün · Dün · Son 7 gün · Son 30 gün · Bu ay · Geçen ay · Ölçüm penceresi · Özel aralık (OB-16, tarih aralığı; ileri tarih reddedilir). Ekran Son 30 gün seçili açılır. Tek gün seçmek — Bugün, Dün ya da başı ve sonu aynı gün olan özel aralık — tepe gün tetikleyicisinin okuduğu günlük sayıyı verir (`02 §10.6.2`; K-474, K-643). **Ölçüm penceresi** satışın kurulumda ilk açıldığı günden üç aydır; satış hiç açılmadıysa seçenek görünmez (`02 §10.6.3`; K-486). Seçili dönemin başı ve sonu tarihleriyle seçimin yanında yazar. Hazır dönemlerin sınırları Türkiye günüyledir: Son 7 / Son 30 gün bugünü içerir (bugün−6 / bugün−29 … bugün); Bu ay ayın 1'inden bugüne; Geçen ay önceki ayın ilk ve son günü; Ölçüm penceresi satışın açıldığı günden üç takvim ay sonraki günün bir gün öncesine kadardır ve bugünü aşıyorsa bugüne kırpılır (K-1215).
  - **9.22.4 (2) Sayılar** — **sipariş sayısı** · **ciro** · **iptal ve iade sayısı**. Sipariş sayısı ve ciro ödemesi tamamlanmış siparişleri sayar; Başarısız ve ödemesi bekleyen sipariş girmez; sipariş oluştuğu günün dönemine yazılır (`02 §10.6.2`; K-643). Ciro bu siparişlerin onaylanan toplamlarıdır; sonraki geri ödemeler düşülmez ve kart başlığının altında bunu söyleyen satır durur (K-821). İptal ve iade sayısı gecikme feshini de sayar ve caymayı beyan anında sayar (`02 §10.6.3`).
  - **9.22.5 (3) Ölçüler** — `02 §10.6.3`'ün dört ölçüsü, her biri ayrı bir kartta: **ödeme tamamlama oranı** · **iletişim talebi sayısı** — "KVKK talebi" ve "Sipariş hakkında" tipi dışındakiler · **kargoya verme sözüne uyum oranı** · **iptal ve iade oranı**. Oran kartı yüzdeyi ve altında payını ve paydasını sayıyla gösterir; tanımın tek cümlelik özeti kartın altındadır ve tanımın evi `02 §10.6.3`'tür (K-821). **Sıfır payda:** paydası seçili dönemde sıfır olan oran yüzde göstermez; kart "Değerlendirilemez" yazar ve altında paydanın neden boş olduğunu söyler — metni K-821'dedir (`02 §10.6.3`; K-490; §2.7.1.3).
  - **9.22.6 (4) Dağılımlar** — **en çok satan ürünler:** dönemin ödemesi tamamlanmış siparişlerinde en çok satılan on ürün, satılan adetle — ürün düzeyindedir, varyantlar birlikte sayılır; adet eşitse ciroya göre (K-821) · **ödeme yöntemi dağılımı:** kart ve havale/EFT, sipariş sayısı ve payıyla (`02 §10.6.2`).
  - **9.22.7 Yoktur:** ziyaretçi verisi, dönüşüm hunisi ve ürün görüntülenme sayısı — özet analitik değildir (`02 §10.6.2`) · önceki dönemle karşılaştırma ve grafik (K-821) · özetin dışa aktarılması ve saklanması (`02 §10.6.2`, §10.7.3) · satırlardan siparişe ya da ürüne geçiş (K-821).
- **Aksiyonlar**
  - **9.22.8 Dönem seçmek** — özet hemen yeniden hesaplanır; onay ve mesaj yoktur. Özel aralığın bitişi başlangıcından önce olamaz (OB-16).
- **9.22.9 Validasyonlar.** Özel aralıkta iki tarih zorunludur; ileri tarih ve ters aralık alan mesajıyla reddedilir (OB-16). Alan envanteri §7.2'dedir — 7.2.25.
- **9.22.10 Durum × rol varyantları.** Özet her açılışta mevcut kayıttan hesaplanır, saklanmaz (`02 §10.6.2`); ödeme süresi dolmamış denemesi olan sepet ödeme tamamlama oranının paydasına süre dolunca girer (`02 §10.6.3`; K-534). Satış kapalıyken de özet okunur; kapalı geçen günler dönemin içindedir. Tam matris §6.3'tedir — 6.3.22.
- **9.22.11 Boş / yükleniyor / hata durumları.** İlk kurulumda ve siparişsiz dönemde sayılar sıfır yazar, oranlar "Değerlendirilemez"dir ve dağılım tabloları boş hâl satırını taşır — ekran boş kalmaz (§2.7.1.3). Hesap sürerken kartlar kendi yerlerinde bekler (§2.7.2); sayfa açılamazsa §2.7.3.2.
- **9.22.12 Responsive notları.** Geniş sınıfta sayılar ve ölçüler kart sıralarıdır; orta sınıfta ikişerli, dar sınıfta tek tek alt alta dizilir. Dağılım tabloları dar sınıfta kart listesine döner (§2.13.4). Dönem seçimi dar sınıfta açılır listedir.

*Kaynak: `02 §10.6.2`, §10.6.3, §10.7.3 · K-1215 · `03 §8.7.1.2`, §8.9.3 · `10 §2` KP-53 · K-474, K-486, K-643, K-821 · devir: K-484 (uyum oranının paydası), K-485, K-490 (sıfır paydanın gösterimi), K-495, K-534 (ödeme tamamlama oranının dönemi), K-580 (gecikme feshinin sayılması); `02 §10.6.2`'nin "dönem seçimi ve ekranın düzeni" ve §10.6.3'ün "sıfır payda" devri.*

### 9.23 E-52 — İşlem izi

- **9.23.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Raporlar › İşlem izi girişi (3.2.12). Çıkış: çerçevenin geçişleri (§3.2); satırlar başka bir ekrana götürmez (K-822).
- **9.23.2 İlk görülen:** izin satırları en yeni önce, tarih aralığı ve yönetici süzgeçleriyle; ekranın birincil düğmesi yoktur.
- **Bilgi hiyerarşisi** — düz bir liste (`02 §10.3.4`; K-822):
  - **9.23.3 (1) Süzgeçler** — tarih aralığı (OB-16; ileri tarih reddedilir) · yönetici — kapalı liste; kaldırılmış yöneticiler de adlarıyla ve "kaldırıldı" ekiyle listededir (`02 §10.2.2`, §10.3.5). Ekran süzgeçsiz açılır; iki süzgeç birlikte uygulanır.
  - **9.23.4 (2) Liste** (OB-20) — satır **kim, ne zaman, ne değişti** üçlüsünü taşır (`02 §10.3.1`): tarih ve saat · yöneticinin adı ve e-postası — kaldırılmış yöneticide de (`02 §10.2.2`) · izin alanı — sekiz alandan biri (`02 §10.3.1`) · işlem ve dokunduğu kayıt — sipariş numarası, ürünün ya da içerik kaydının adı, ayarın adı, davet edilen adres · ayar değişikliğinde eski ve yeni değer. Sipariş satırı müşterinin kişisel verisini değer olarak taşımaz — adres düzeltmesinde alan ve işlem, iç notta yalnız notun yazıldığı (`02 §10.3.1`, §10.4.7).
  - **9.23.5 (3) Sayfa gezinmesi** — sayfa başına 25 satır (§2.13.3).
  - **9.23.6 Sıra:** en yeni önce; sıralama seçeneği yoktur.
  - **9.23.7 Yoktur:** arama, gruplama ve dışa aktarma (`02 §10.3.4`) · satırın düzeltilmesi ve silinmesi — iz saklama süresi boyunca değişmez (`02 §10.3.2`, §8.5.2) · sistem olayları, giriş kaydı ve sistem kayıtları — barındırma tarafında okunur (`02 §10.3.3`, §8.5.1; K-687) · ihlal bildirimi ekranı ve formu (`02 §8.5.1`) · fiyat düzenlemesi, stok girişi ve içeriğin metin düzenlemesi satırları — ize yazılmazlar (`02 §10.3.1`) · siparişe süzülmüş iz — iz bu ekranda düz listedir (`02 §10.3.4`) · satırdan kayda geçiş (K-822).
- **Aksiyonlar**
  - **9.23.8 Süzmek** — liste ilk sayfasına döner; seçili süzgeçlerin adı listenin başında durur ve tek dokunuşla kaldırılır (§2.13.3). Onay ve mesaj yoktur.
- **9.23.9 Validasyonlar.** Tarih aralığının bitişi başlangıcından önce olamaz ve ileri tarih reddedilir — alan mesajı (OB-16). Alan envanteri §7.2'dedir — 7.2.3.
- **9.23.10 Durum × rol varyantları.** İz bütün yöneticilere aynıdır (`02 §10.2.3`). Satırlar saklama süresinin sonunda kendiliğinden imha edilir ve listeden düşer (`03 §4.1.34`; Z-30). Bir ihlal şüphesinde yönetici izi tarih ve yönetici süzgeciyle okur — dışa aktarmalar dahil (`03 §6.3.2.2`, §8.8.6, §10.4.6); itirazda iz firmanın kanıtlarından biridir (`03 §5.1.7`). Tam matris §6.3'tedir — 6.3.23.
- **9.23.11 Boş / yükleniyor / hata durumları.** Süzgecin sonucu boşsa boş hâl satırı süzgeci kaldırma yolunu taşır; kurulumdan sonra ilk işlemlere kadar liste boş hâl satırıyla açılır — ilk kaydı açan düğme yoktur (§2.7.1.2); satırın çıkış yolu "Ana sayfaya dön" bağlantısıdır ve panelin ana sayfasına (E-31) götürür (3.4.26). Liste kendi yerinde yüklenir (§2.7.2); sayfa açılamazsa §2.7.3.2.
- **9.23.12 Responsive notları.** Orta sınıfta yöneticinin e-postası ve eski-yeni değer satırın altına iner; dar sınıfta kart listesidir — kart tarihi, yöneticiyi ve işlemi taşır, değerler kartın içinde alt alta durur (§2.13.4). Değerler satır kırar, kesilmez.

*Kaynak: `02 §8.5`, §10.2.2, §10.2.3, §10.3, §10.4.7 · `03 §4.1.34`, §5.1.7, §6.2.2.2, §6.2.6.1, §6.3.2.2, §6.3.2.3, §8.8.6, §8.9.4, §10.4.6 · `10 §2` KP-63 · K-687, K-822.*

### 9.24 E-53 — Dışa aktarma

- **9.24.1 Aktör · giriş · çıkış.** Yönetici. Giriş: menünün Raporlar › Dışa aktarma girişi (3.2.13). Çıkış: dosya tarayıcının indirmesiyle iner; ekran değişmez (§4.4.8).
- **9.24.2 İlk görülen:** üç dışa aktarma bölümü ve üstlerinde dosyanın sorumluluğunu söyleyen satır; birincil düğme siparişlerin "CSV olarak indir"idir (K-823).
- **Bilgi hiyerarşisi** — başta tek satır: her dışa aktarmanın işlem izine yazıldığı ve indirilen dosyadaki kişisel verinin sorumluluğunun firmaya geçtiği — metni K-823'tedir (`02 §10.7.1`, §12.5; K-823). Altında üç bölüm:
  - **9.24.3 (1) Siparişler** — tarih aralığı (OB-16; ileri tarih reddedilir) — aralık siparişin oluştuğu güne göredir (K-823) — ve "CSV olarak indir". Bölüm dosyanın taşıdığı alanları bir cümleyle sayar; listenin evi `02 §10.7.1`'dir. Dosya aralıkta oluşmuş, ödemesi tamamlanmış siparişleri taşır (`02 §10.6.2` ile aynı küme); bir sipariş kalemi bir satırdır ve sipariş alanları kalemlerde yinelenir; kişisel verisi imha edilmiş siparişin satırı kalır, kişisel sütunları boş gelir (K-1213).
  - **9.24.4 (2) Üye listesi** — üyelerin adı ve e-postası; tarih aralığı yoktur, dosya bütün üye hesaplarını taşır (`02 §10.7.4`; K-823). "CSV olarak indir".
  - **9.24.5 (3) İletişim talepleri** — talep sahiplerinin formdaki adı ve e-postası; tarih aralığı yoktur, dosya saklanan bütün talepleri taşır (`02 §10.7.4`; K-823). "CSV olarak indir".
  - **9.24.6 Yoktur:** katalog, kurumsal içerik, işlem izi ve satış özeti dışa aktarması — firmanın çıkış hakkı barındırma düzlemindedir (`02 §10.7.3`; `03 §8.9.7`) · ürün içe aktarma ve toplu güncelleme (`02 §10.7.2`) · zamanlanmış dışa aktarma ve dosyanın e-postayla gönderilmesi · fatura üretimi — fatura sistemin dışında kesilir, dosya fatura verisini taşır (`02 §3.25`) · ürünün toplu e-posta hattı — firma kişilere kendi aracıyla ulaşır (`02 §12.2.9`; `03 §6.3.3.2`).
- **Aksiyonlar**
  - **9.24.7 Dışa aktarmak** (`03 §8.9.5`, §8.9.6): onay istemez — kaynak dışa aktarmayı onay isteyen işlemler arasında saymaz (2.4.2); düğme olağandır (`02 §10.7.4`). Dosya hazırlanırken düğme ikinci kez basılamaz ve sürdüğünü söyler (§2.7.2). Her dışa aktarma işlem izine yazılır (`02 §10.3.1`). Seçilen aralıkta dosyaya girecek sipariş yoksa (9.24.3 (1)'in kümesi) dosya üretilmez ve bölüm bunu yerinde kalıcı mesajla söyler (K-823).
- **9.24.8 Validasyonlar.** Sipariş aralığında iki tarih zorunludur; ileri tarih ve ters aralık alan mesajıyla reddedilir (OB-16). Alan envanteri §7.2'dedir — 7.2.25.
- **9.24.9 Durum × rol varyantları.** Her yönetici dışa aktarır (`02 §10.2.3`). Bir ihlalde etkilenen kişilerin listesi bu üç dosyadan çıkarılır (`03 §6.3.3.1`; `02 §12.2.9`). Satış kapısı ekranı etkilemez. Tam matris §6.3'tedir — 6.3.24.
- **9.24.10 Boş / yükleniyor / hata durumları.** İlk kurulumda üç bölüm de görünür; boş üye ve talep listesinde dosya üretilmez ve bölüm bunu söyler (K-823). Dosya beklenmeyen bir sebeple hazırlanamazsa mesaj bölümün içinde çıkar ve seçim korunur (§2.7.3.1); sayfa açılamazsa §2.7.3.2.
- **9.24.11 Responsive notları.** Bölümler her sınıfta alt alta; dar sınıfta tarih aralığının iki alanı alt alta durur. İndirme her sınıfta aynıdır.

*Kaynak: `02 §3.25`, §10.2.3, §10.3.1, §10.7, §12.2.9, §12.5 · K-1213 · `03 §6.3.3.1`, §6.3.3.2, §8.9.5–§8.9.7 · `10 §2` KP-52 · K-823, K-846 · devir: K-514 (ihlalde ulaşma listeleri).*

### 9.25 E-54 — Yönetici hesabının doğrulama ekranları

- **9.25.1 Aktör · giriş · çıkış.** Yönetici — yeniden doğrulamada · Kullanıcı — bağlantıyı açan, adresin sahibi. Kimlik üç adımı kapsar (konvansiyon 2; §4.3): yeniden doğrulama, yeni adresin doğrulama bağlantısının iniş ekranı, "bu değişikliği ben yapmadım" bağlantısının iniş ekranı. Giriş: E-50'nin şifre ve e-posta değiştirme işlemleri (3.4.16) · yeni adresin doğrulama bağlantısı (3.5.6) · geri alma bağlantısı (3.5.7). Çıkış: yeniden doğrulamadan sonra E-50, başlatılan işlemin formu (3.4.16) · iniş ekranlarından oturum açıksa E-50, değilse E-29 (3.4.23; §3.6.1) · geri almadan sonra şifre, eski adrese giden sıfırlama bağlantısıyla E-29'un yeni şifre adımında kurulur (3.5.5).
- **9.25.2 İlk görülen:** yeniden doğrulamada hangi işlem için doğrulandığı ve şifre alanı — birincil düğme doğrulamadır; geri alma bağlantısının geçerli hâlinde geri almanın sonucunu söyleyen tek cümle ve işlemin adını taşıyan tek düğme (5.28.2; K-839); yeni adresin doğrulama bağlantısının geçerli hâlinde doğrulanacak işlemi söyleyen tek cümle ve işlemin adını taşıyan tek düğme (5.21.2; K-904); öteki iniş hâllerinde sonucu söyleyen tek cümle ve sonraki adımın bağlantısı.
- **Bilgi hiyerarşisi** — üç adım; düzen müşteri tarafındaki E-24, E-21 ve E-28'in kalıbıdır (§4.3; K-764) ve burada yalnız farklar yazılır (K-819):
  - **9.25.3 Yeniden doğrulama** — panel çerçevesinin içindedir (§2.2.9). E-24'ün kalıbıyla iki farkı vardır: başlatılan işlem iki tanedir — şifre değiştirme · e-posta değiştirme; hesap silme yoktur (`02 §10.2.2`) — ve doğrulama yalnız şifreyledir — panelde Google ile yeniden doğrulama yoktur (`02 §10.2.5`).
  - **9.25.4 Yeni adresin doğrulama bağlantısının iniş ekranı** — çerçevesizdir ve ürünün panel görünümünde bir başlık taşır (§2.2.9). Geçerli bağlantıda önce E-21'in doğrulama adımı aynen işler — tek düğme, açılış doğrulamaz (5.21.2; K-904). E-21'in altı hâlinden yalnız e-posta değişikliğinin iki hâli vardır — kayıt hâlleri yoktur, yönetici hesabı davetle doğar (`02 §10.2.1`): **yeni adres doğrulandı** — değişikliğin geçerli olduğu, hesabın bundan sonra yeni adresle çalıştığı ve önceki adrese bildirim gittiği; misafir siparişlerinin bağlanması yoktur (5.21.7'nin farkı) · **bağlantı geçersiz** — süresi dolmuş, yerine yeni bir istek geçmiş ya da kullanılmış; değişikliğin bu bağlantıyla geçerli olmadığı ve E-50'den yeniden başlatılacağı (5.21.8'in kalıbı; K-780). Sonraki adım: oturum açıksa "Hesabım" (E-50), değilse panel girişi (E-29).
  - **9.25.5 Geri alma bağlantısının iniş ekranı** — çerçevesizdir. E-28'in geri alma adımı aynen (5.28.3; K-839), iki hâli (K-782) ve uygulanmayan geri almayı (K-1210, K-1218) şu farklarla işler (K-819): **geri alındı** — hesabın e-postasının önceki adrese döndüğü, bütün oturumlarının kapandığı, tanınan tarayıcı işaretlerinin düştüğü, şifrenin geçersizleştiği ve önceki adrese şifre sıfırlama bağlantısı gönderildiği; Google girişinin kaldırılması ve siparişlerin hesapta kalması satırları yoktur — yönetici hesabında ikisi de bulunmaz (`02 §10.2.5`; `03 §9.3.6`, §9.3.7) · **bağlantı geçersiz** — süresi dolmuş ya da daha önce kullanılmış: ürünün içinden geri alma yolu kalmadığı; yolun panele erişimi olan başka bir yönetici, hiçbir yönetici giremiyorsa kurulumu yapan olduğu (`02 §10.2.7`; `03 §10.4.3`, §10.4.4) — müşterinin İletişim sayfası yönlendirmesi yoktur (5.28.4'ün farkı) · **geri alma uygulanmadı** — eski adres o arada doğrulanmış başka bir yönetici hesabının adresi olmuşsa (K-1210, K-1218): geri almanın uygulanmadığı ve adresin başka bir hesaba ait olduğu; bağlantının tüketimi geri döner, hiçbir şey yazılmaz — müşterinin İletişim sayfası yönlendirmesi yoktur, yol "bağlantı geçersiz" hâlindeki gibidir.
  - **9.25.6 Yoktur:** iki adımlı doğrulama (`02 §10.2.4`) · iniş ekranlarında şifre alanı — şifre e-postadaki sıfırlama bağlantısıyla E-29'da kurulur (5.28.5'in kalıbı) · geri alma adımında ek soru ve ayrı onay penceresi (5.28.5'in kalıbı; K-839).
- **Aksiyonlar**
  - **9.25.7 Doğrulamak** (`03 §9.2.6`; `02 §10.2.4`): şifreyle; başarıda E-50'ye, başlatılan işlemin formuna döner. Onay istemez. Yeniden doğrulama yalnız başlatılan işlem içindir (5.24.4).
  - **9.25.8 İniş ekranlarında** yalnız sonraki adımın bağlantısı vardır; formları ve onayları yoktur — geri alma ve yeni adresin doğrulama bağlantısının geçerli hâlindeki tek düğmeler dışında (5.21.9, 5.28.6; K-839, K-904). Bağlantının hâlinin tespiti Teknik Mimari'nin işidir (5.21.9).
- **9.25.9 Validasyonlar.** Şifre zorunludur. Yanlış şifre alan mesajıdır ve L-1'e sayılır; eşik aşılınca nötr limit mesajı çıkar ve işlem yapılmaz — panel girişine muafiyet yoktur (5.24.6'nın kalıbı; `03 §6.1.1.1`; §2.3.5).
- **9.25.10 Durum × rol varyantları.** Yeniden doğrulama oturum ister; iniş ekranları oturumdan bağımsızdır ve yalnız sonraki adımları oturuma göre değişir. Geri alma, açık olan oturumu da kapatır. Satış kapısı ekranları etkilemez. Tam matris §6.3'tedir — 6.3.25.
- **9.25.11 Boş / yükleniyor / hata durumları.** Ekranların boş hâli yoktur; tanınmayan bağlantı "bağlantı geçersiz" hâlini gösterir. Doğrulama sürerken düğme ikinci kez basılamaz (§2.7.2); oturum yeniden doğrulamada kapanırsa ekran bunu söyler ve panel girişine götürür (§3.6.5). Geri almanın ya da yeni adresin doğrulamasının sonucu belirsiz kalırsa ekran "işlem yapılmadı" demez — bağlantı yeniden açılınca sonucu söyler (§2.7.3.3). Sayfa açılamazsa §2.7.3.2.
- **9.25.12 Responsive notları.** Üç adım da tek sütundur; sınıflar arasında fark yoktur.

*Kaynak: `02 §3.13.13`, §3.13.14, §10.2.1, §10.2.2, §10.2.4, §10.2.5, §10.2.7 · `03 §1.10.5`, §6.1.1.1, §7.1.51, §7.1.52, §7.3.43, §9.2.6, §9.3.4–§9.3.7, §10.4.3, §10.4.4 · K-764, K-779, K-780, K-782, K-819, K-839, K-904, K-1210, K-1218.*

---

*Shopfolio — UI Specifications v0.68 — ✓ Tamamlandı (v0.68 T611 (K-1661, K-1665, K-1668): 5.4.10 ve 6.2.4.5 "sepetinizde"; 5.10.15 şubeler formun satırının altından başlar; 5.13.32 geniş sınıfta sipariş özeti solda; 9.5 Bilgi hiyerarşisi yayın durumu yan sütunu solda; 9.9.5, 9.9.42 E-37 düzeltmeler kalemlerden sonra; 9.15.3 marka adı ipucu işletme adı; §1 izlenebilirlik satırı (03 §3.2.1.8); ✓ korunur · v0.67 T610 (K-1659): 5.12.5 sepet satırı mesajı "siz", 8.2.9 hitap satırı (sepet "siz"), 9.9.8 "Sipariş toplamı"/"Ödenen toplam" adı, 9.9.9 ve 5.16.8 boş Teslimat başlığı çizilmez; ✓ korunur · v0.66 T606 (K-1648): 7.3.2.20 takip numarası alan kuralı, 7.2.7.2 ona bağlandı; ✓ korunur · v0.65 T605: 2.5.1 "Ödenmedi" ve "Kargolanmadan kapandı" rozet metinleri, saklı değerler değişmez — K-1647 (3), (4); ✓ korunur · v0.64 uçtan uca demo bulguları (K-1649): §1 izlenebilirlik satırı (03 §3.5.4.6); ✓ korunur · v0.63 uçtan uca demo bulguları: 2.2.3 ve 3.1.2 (E-01 üst bölüm) marka adı girilmemişse işletme adını, o da yoksa alan adını gösterir — K-1649; ✓ korunur · v0.62 uçtan uca demo bulguları: 5.4.8 ürün sayfasında cayma istisnası ve sebebi gösterilir, Ön Bilgilendirme Formu şablonuyla aynı metin — K-1645; ✓ korunur · v0.61 T604 U-H UH5: 7.2.10.4 ve 9.9.36 — denetimden geçmeyen bildirim IBAN'ı ret değildir, kayıt IBAN'sız açılır, kalemde IBAN isteği ve B-14 (D-1599) — K-1631 (5); yeni kural yok, üst belge (`02 §10.4.10`, `03 §8.4.8`) kazanır; ✓ korunur · v0.60 T604 A6: 5.25.19 hesap ekranının cümleleri (D-1452), 7.3.2.8 net miktar kuralı ve mesajı (D-1397), 7.2.4.15 · 7.2.8.3 · 7.2.10.3 · 7.2.11.1 · 7.2.11.2 · 7.2.12.2 hücrelerine 7.3.2 kimliği (D-1677), §3 taramanın kapsamı (D-1780) — K-1632; yeni kural yok; ✓ korunur · v0.59 T604 U dilim UE2b (K-1629): 5.16.13 kayıtla kapanmış kalemin indirme düğmesi ve eski sayfadan gelen gönderimin mesajı (D-1758); ✓ korunur · v0.58 T604 U dilim UE3 (K-1627 (1), (2)): 2.7.3.1 sahtecilik reddinin metni mesaj kataloğundaki kodun metni, yeniden gösterilen sayfa sepet ve ödeme adımı dahil içeriğiyle çizilir (D-141, D-1190); ✓ korunur · v0.57 T604 U dilim UE2 (K-1624 (2)): 2.6.5 ve 5.12.6 kargo ücreti 0 TL iken eşik mesajı yok (D-650); ✓ korunur · v0.56 F5 faz kapısı belge hizalaması (K-1621): 5.4.4 varsayılan varyant tanımı, 7.1.5.4 ve 9.17.7 defter ve IBAN boşaltma cümleleri, 2.2.8, 2.3.1.4, 2.6.x, 2.8.x, 2.12.x ekran cümleleri ve süreleri, 9.3.4, 9.10.4, 9.12.15, 9.13.3, 9.13.11 düzeltmeleri, 3.3.x ve 3.4.24 atıfları; yeni kural yok; ✓ korunur · v0.55 T547 düzeltme 5: belge hücreleri değişmedi — form satırının kural hücresinin tamamı okunur: düz yazı kural cümlesi, `02 §`/`03 §`, K- ve OB- atıfları kural türüdür ve yer başına kendi kod parçasıyla kanıtlanır (F1); ✓ korunur · v0.55 T547 düzeltme 4: belge metni değişmedi — çok yerli form satırlarında nitelik taşımayan her yerin (yer, tür) denetimi `FormFieldPlaceEnforcement`'ta kendi satırıyla kanıtlanır (E1); ✓ korunur · v0.55 T547 düzeltme 3: K-1619 — §7.2.5.1 kural hücresi "Kısa metin — ad P-27 (7.3.2.14)" (kategori adının tavanı P-27; `09` 9.4 madde 3 onu varsayar), §9.6.8 tavanı anar, §7.3.2.14 tanımı kategori adını sayar, "Kullanıldığı" sütununa 7.2.5 eklendi; yeni sayı yok; ✓ korunur · v0.55 T547 düzeltme 2: K-1619 — §7.2.5.1 sözcüğü (düzeltme 3'te P-27 ile yeniden yazıldı), §7.2.6.2 "Kapalı liste (7.3.2.16)"; §7.2.4.13 ondalık ölçeği K-1013, 8.2.3 yalnız ayırıcı biçimi; §7.3.2 "Kullanıldığı" 7.3.2.10 ve 7.3.2.16 için 7.2.6 eklendi; yeni kural yok; ✓ korunur · v0.55 T547 düzeltme 1: K-1619 — §7.2.6.2 kural hücresine alan türünün kimliği (7.3.2.16); yeni kural yok; ✓ korunur · v0.55 T547: K-1618 — §7 kural hücrelerinde sayı sözcüğü yerine kimlik (7.1.3.4, 7.1.5.9, 7.2.4.11, 7.2.4.13, 7.2.4.18, 7.2.5.2, 7.2.6.3, 7.2.6.6, 7.2.17.1, 7.2.21.2); yeni kural yok; ✓ korunur · v0.55 T546 düzeltme 3: K-1617 — §3.4'e 3.4.26 satırı (panelin üç boş liste satırının "Ana sayfaya dön" çıkışı, E-36 · E-38 · E-52 → E-31; §9.8.13, §9.10.12, §9.23.11 ve §2.7.1.2'ye çıkış cümlesi); yeni kural yok; ✓ korunur · v0.55 T546 düzeltme 2: K-1617 — 3.3.44 satırının "Nereden" sütununa E-19 (ayıp talebi ekranı; §5.19.3 (4), `02 §3.33.5`) eklendi · v0.55 T546 düzeltme 1: K-1617 — §3.3'e 3.3.40–3.3.45 ve §3.4'e 3.4.24, 3.4.25 satırları (ekran tanımlarının yazdığı yedi bağlantı grubu), §5.25.13'e sonuç hâlinin iki bağlantısı; yeni kural yok; ✓ korunur · v0.54 Aşama 10 — Doğrulama Protokolü kalite döngüsünün etki yansıtmasının (cross-review Faz 5) geri beslemesi: K-1568 (meslek odası ve meslekle ilgili davranış kuralları üç firma tipinde zorunlu), K-1563 (bir yıldan sonraya tarihli cayma kaydı reddedilmez, uyarılı onayla kaydedilir), K-1566 (yeniden açılan ayıp talebinde ayıplı adet artabilir); ✓ korunur, kalite döngüsü yeniden açılmaz · v0.53 Aşama 10 — Doğrulama Protokolü kalite döngüsünün deep review doğrulamasının (2b) geri beslemesi: K-1559 — 4.4.6 (arama motoruna kapalı ekranların sekme başlığı), 5.22.11 ve 6.2.22.6 (Google ile giriş tamamlanmazsa formun başında kalıcı mesaj); ✓ korunur, kalite döngüsü yeniden açılmaz · v0.52 Aşama 10 — Doğrulama Protokolü kalite döngüsünün deep review doğrulamasının (2a) geri beslemesi: K-1558 — 2.7.3 (beklenmeyen hata ekranı sepetin durduğunu yalnız müşteri tarafında söyler; panelde sepet yoktur) ve 5.14.6 (ödeme çerçevesinin yüksekliği: dar sınıfta ekran yüksekliği, geniş sınıfta sabit yükseklik; sığmayan içerik çerçevenin içinde kaydırılır — `08 §2.1.4`); ✓ korunur, kalite döngüsü yeniden açılmaz · v0.50 Aşama 9 — Implementation Planı kalite döngüsünün etki yansıtmasının (cross-review Faz 5) geri beslemesi — K-1493; 2.7.3.2 ve 2.2.9 (çerçevesi olmayan panel ekranlarında beklenmeyen hata sayfası çerçevesiz, yalnız panel başlığıyla çıkar); ✓ korunur, kalite döngüsü yeniden açılmaz · v0.49 Aşama 9 — Implementation Planı kalite döngüsünün deep review doğrulamasının (2b) geri beslemesi — K-1475; 2.4.4 (betiksiz onay hâlinde de odak "Vazgeç"te); ✓ korunur, kalite döngüsü yeniden açılmaz · v0.48 Aşama 9 — Implementation Planı kalite döngüsünün deep review doğrulamasının (2a) geri beslemesi — K-1473, K-1474; 2.1.3, 7.2.8.1 · v0.47 Aşama 7 — Entegrasyon spesifikasyonları aşamasının checkpoint'inin geri beslemesi — K-1295; §5.21.15 (kullanılmış Google teyit bağlantısı); ✓ korunur, kalite döngüsü yeniden açılmaz · v0.46 Entegrasyon spesifikasyonları aşamasının etki yansıtmasının (cross-review Faz 5) geri beslemesidir — K-1291, K-1292; K-1259 (3.5.8, 5.14.6), K-1283 (6.3.9.24, 9.9.4), K-1256 (5.15.3); v0.43 dipnotunun bölüm listesine §5.25.7 eklendi; ✓ korunur, kalite döngüsü yeniden açılmaz · v0.45 Entegrasyon spesifikasyonları aşamasının Google ile girişte var olan hesaba bağın teyidinin geri beslemesidir — K-1281, K-1282 (§3.5 — 3.5.9, 3.5.15 —, §5.21, §5.22 — 5.22.6, 5.22.15 —, 6.2.21, 6.2.22, matris ve ekran kaynak sayıları); ✓ korunur, kalite döngüsü yeniden açılmaz · v0.44 Entegrasyon spesifikasyonları aşamasının kalite döngüsünün audit'inin geri beslemesidir — `08` audit raporu, K-1263 (§5.25.13); v0.43 dipnotunun bölüm listesine §5.25.7 de girer (K-1256); ✓ korunur, kalite döngüsü yeniden açılmaz · v0.43 Entegrasyon spesifikasyonları aşamasının yazım turunun 5. oturumunun geri beslemesidir — `08 §5.2`, K-1240 (4), K-1249 (1), K-1255 (1), K-1256 (§3.3.18, §3.5.1, §3.5.8, §4.4.2, §5.14.1, §5.14.2, §5.14.3, §5.14.6, §5.25.7, §6.2.14.1); ✓ korunur, kalite döngüsü yeniden açılmaz · v0.42 API tasarımı aşamasının checkpoint'inin geri beslemesidir — K-1229 (5.13.20, 6.2.13.10), K-1200 (6.2.12.7); Kaynak satırı · v0.41 API tasarımı aşamasının çakışma taramasının geri beslemesidir — `07 §1.3`, K-1227 (9.25.5, 6.3.25.4), K-1213 (6.3.24.2); Kaynak satırı · v0.40 API tasarımı aşamasının etki yansıtmasının geri beslemesidir — `07 §1.3`, Kaynak satırları (K-1164, K-1192, K-1209, K-1210, K-1213, K-1215) · v0.39 API tasarımı aşamasının kalite döngüsünün deep review'unun geri beslemesidir — K-1208 (5.27.7, 2.13.3), K-1209 (3.3.39, 5.14.1, 5.14.10, 6.2.14.5), K-1210 (5.28.3, 6.2.28.3), K-1213 (9.24.3), K-1214 (7.3.1, 7.3.2.8), K-1215 (9.22.3, 9.13.11, 9.18.9); Kaynak satırları · v0.38 API tasarımı aşamasının kalite döngüsünün audit'inin geri beslemesidir — K-1200 (5.12.15, 6.2.12.6), K-1201 (9.9.23, 7.2.13.3); Kaynak satırları · v0.37 API tasarımı aşamasının yazım turunun 3a oturumunun geri beslemesidir — K-1192 (9.11.12, 6.3.11.3); v0.36 Veri modeli aşamasının checkpoint'inin geri beslemesidir — `06 §1.3`, K-1077 (5.17.4, 6.2.17.4, 9.9.20), K-1075 ve K-1108 (3.5.3, 6.2.16.18; matrisin iki satırı), K-791 (matrisin bir satırı); v0.35 Veri modeli aşamasının çakışma taramasının geri beslemesidir — `06 §1.3`, K-1134 (5.25.11, 6.2.25.5); v0.34 Veri modeli aşamasının etki yansıtmasının geri beslemesidir — `06 §1.3`, K-1130 (2.12.1.8, 2.12.8.7, 6.3.2.2, 6.3.9, 6.3.11.1, 7.2.13.2, 7.3.2.18, 9.2.9, 9.9.4, 9.9.21, 9.9.38, 9.11.3, 9.11.8, 9.20.4; matrisin dört satırı; Kaynak satırları), K-1131 (9.9.21) · v0.33 Veri modeli aşamasının kalite döngüsünün deep review'ının geri beslemesidir — `06 §1.3`, K-1105 (9.9.22), K-1108 (2.5.3.4, 2.6.2, 9.3.6), K-1117 (5.25.6) · v0.32 Veri modeli aşamasının kalite döngüsünün audit'inin geri beslemesidir — `06 §1.3`, K-1075 (2.12.3.1, 2.12.3.2, 5.16.4, 5.16.12, 9.9.24), K-1080 (5.21.8), K-1085 (9.2.4), K-1095 (6.3.9.9, 9.9.11), K-1103 (9.13.4) · v0.31 Veri modeli aşamasının workshop'unun 2. oturumunun geri beslemesidir — `06 §1.3`, K-1019 ve K-1020 (5.4.4, 7.2.4.13, 9.5.5, 9.5.6, 9.5.21), K-1023 (2.12.5.3, 7.2.4.12, 9.5.6), K-1027 (5.16.9, 6.3.19.3, 9.9.13, 9.19.4) · v0.30 Veri modeli aşamasının workshop'unun geri beslemesidir — `06 §1.3`, K-1013 (7.2.4.13, 7.3.2.9), K-1016 (8.2.10), K-1018 (7.2.4.13) · v0.29 Veri modeli aşamasının izlenebilirlik matrisinin geri beslemesidir — `06 §1.3`, K-1008 (5.16.10, 9.9.10, 9.9.31, 9.9.40) · v0.28 Teknik mimari aşamasının kapanışının checkpoint'idir — K-904'ün (2.7.3.3, 5.21.12, 9.25.11; §2.7'nin ve §4'ün Kaynak satırları), K-839'un (§1.1.2 E-28), K-940'ın (matrisin `03 §2.8.4.3` ve §8.3.3.5 özeti) ve K-968'in (5.24.7) yansıması · v0.27 Teknik mimari aşamasının kapanışının çakışma taramasının geri beslemesidir — matrisin `03 §9.1.5` satırının özeti, K-904'ün yansıması · v0.26 Aşama 4 Teknik Mimari'nin etki yansıtmasıdır — üç Kaynak satırına eksik Aşama 4 atfı (K-904, K-940) · v0.25 Aşama 4 Teknik Mimari'nin kalite döngüsünün geri beslemesidir — `05` başlık notu, K-968 · v0.24 Aşama 4 Teknik Mimari'nin kalite döngüsünün çok kritik sorusunun geri beslemesidir — `05` başlık notu, K-951 · v0.23 Aşama 4 Teknik Mimari'nin kalite döngüsünün geri beslemesidir — `05` başlık notu, K-939, K-940, K-885'in yansıması · v0.22 Aşama 4 Teknik Mimari workshop'unun 3. oturumunun geri beslemesidir — karar kaydı §12.4, K-916 · v0.21 Aşama 4 Teknik Mimari workshop'unun 2. oturumunun geri beslemesidir — karar kaydı §12.4, K-888, K-904 · v0.20 Aşama 3 kapanışı, K-437'nin 6. adımı; §1–§9 yazıldı; kalite döngüsü: audit ✓, deep review ✓, cross-review ✓ 5 turda — K-849'un çıkış kuralı, etki yansıtma ✓ — K-431, K-847, K-848; çakışma taraması ✓ — K-850; checkpoint ✓ — K-437'nin 4. adımı, `Docs/CHECKPOINT_REPORTS/CP03_PHASE3_CHECKPOINT.md`)*
