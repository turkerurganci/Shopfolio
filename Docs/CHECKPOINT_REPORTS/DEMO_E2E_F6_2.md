# Shopfolio — İkinci uçtan uca demo bulguları (F6)

> **Kaynak:** 2026-12-03 tarihli, boş kurulumdan başlayan ikinci tarayıcı demosu (T605–T608 sonrası main `8885528e`); depo dışı iki dosyadan aktarıldı: `demo2-duzeltme-plani.md` (bulgular ve düzeltme planı) ve `demo2-log.md` (56 adımlık gözlem kaydı). Adım numaraları kaynaktaki gibidir; doğrulayıcılar "adım no" ile atıf yapar. Şifre ve sır içermez; sahte test IBAN'ları kalmıştır.
> **Karar:** bulguların T609'a toplanması K-1651'de, kapsam sınırı K-1652'dedir ([`PRODUCT_DISCOVERY_STATUS.md`](../PRODUCT_DISCOVERY_STATUS.md)); task `11 §5` F6 — T609. İlk demonun kaydı: [`DEMO_E2E_F6.md`](DEMO_E2E_F6.md).

## Bölüm A — Demo bulguları ve düzeltme planı (`demo2-duzeltme-plani.md`)

Tarih: 2026-12-03 · Ortam: yerel Docker, main `8885528e` (T605–T608 sonrası), boş kurulumdan · Adım kaydı: `demo2-log.md` (56 adım).
Kart ödemesi ve Google girişi anahtar olmadığı için yine denenmedi.

### 1. Özet

| | Sayı | Ne |
|---|---|---|
| İlk demonun bulguları — düzeldi | 23 | İki P0 (çift geri ödeme, ikinci siparişte çökme) ve P1'lerin hepsi müşteri tarafında düzeldi |
| İlk demonun bulguları — kısmen | 6 | İşlem izinde teknik değerler, karışık siparişte fesih sonrası iade düğmeleri, satış durumu cümlesi, işlem izi olay adı, kupon etiketi, ayıplı adet |
| Yeni — P1 | 3 | Fesih sonrası stok iki kez artıyor · galeri görseli sessizce kayboluyor · ödeme sayfasında yasal metin önizlemesi boş |
| Yeni — P2 | 19 | Ayrıntısı §3'te |
| Gözlem (karar gerekebilir) | 9 | §4 |

P0 yok. Para hesaplarında hata görülmedi: `refunds` her kalem için tek satır, tutar bazlı geri ödeme ödenen tutarı aşamıyor.

### 2. Yeni P1 bulguları

#### Y1 · Karışık siparişte gecikme feshinden sonra stok iki kez artıyor (STOK)
- **Görülen:** Sipariş: tabak ×2 + yastık + dijital + hizmet. Kargolanmadan gecikme feshi (tabak, yastık). Hizmet açık olduğu için sipariş "Hazırlanıyor"da kalıyor; panel hiç gitmemiş mal için "İade malı bekleniyor: 2 adet" + "İade malını teslim al" sunuyor. Teslim alıp "Stoğa ekle" denince tabak stoğu 19 → 21 (fesih stoğu zaten geri vermişti). Müşteri sayfasında "İade teslim alma 2 adet" görünüyor.
- **Kök neden:** `ShipmentClosure.GoodsNeverWentOut` yalnız sipariş Teslim edildi/İptal edildi iken doğru; açık hizmet/dijital kalemi olan siparişte devreye girmiyor.
- **Düzeltme yönü:** Kural kalem düzeyinde: kargo bilgisi yazılmadan feshedilen fiziksel birimlerin teslim alınacak iadesi yoktur (sipariş durumundan bağımsız).
- **Test:** hizmet + fiziksel siparişte gecikme feshi → "İade malını teslim al" yok, stok bir kez artar; hizmet tamamlanınca da öyle kalır.

#### Y2 · Galeriye yüklenen görsel "Kaydet"e basılmazsa kayboluyor
- **Görülen:** Görsel yüklenince küçük resim çıkıyor, uyarı yok. Ardından "Yayına al" denince görsel kaydedilmiyor; vitrinde ürün görselsiz. Yükle → Kaydet yapılırsa kalıyor.
- **Düzeltme yönü:** Yükleme görseli hemen ürüne bağlasın ya da kaydedilmemiş değişiklik varken yayına alma/ayrılma uyarsın.
- **Test:** yükle → (Kaydet yok) → Yayına al → vitrinde görsel var.

#### Y3 · Ödeme sayfası ilk açılışta ÖBF/MSS önizlemesinde alıcı bilgileri boş
- **Görülen:** Kayıtlı adres seçili gelmesine rağmen ilk açılışta önizleme "Teslimat bilgileri: , , , /", "ALICI:" gösteriyor; bir kez form gönderilince (kupon vb.) doluyor. Siparişe kaydedilen ÖBF dolu — müşterinin onayladığı metin ile saklanan metin farklı olabiliyor.
- **Düzeltme yönü:** Önizleme, sayfa ilk çizilirken seçili kayıtlı adresle doldurulsun.
- **Test:** kayıtlı adresli üye ödemeye gelir → hiçbir işlem yapmadan önizlemede alıcı adı ve adres var.

### 3. P2 bulguları

| # | Ekran | Bulgu |
|---|---|---|
| 1 | Sipariş (panel) | "Müşteriden IBAN iste" geri ödemesi bitmiş kalem için de kabul ediliyor; müşteriye "IBAN bilgisi gerekli" e-postası ve "IBAN'ınızı girin" kutusu gidiyor, ödenecek bir şey yok |
| 2 | Sipariş (panel + müşteri) | Bayat kargo sözü: fesih, teslim ve kapanış sonrasında, satış kapalıyken "2 iş günü içinde kargoya verilir"; panelde fesihten sonra "Kargoya verme sözü: 2 iş günü kaldı"; "Hizmetin ifa süresi" iki kez |
| 3 | Müşteri sipariş sayfası | "Teslim işareti / tarih" ile "Teslim tarihi" alt alta tekrar; "açık: 0 adet" teknik ifade |
| 4 | Tutar bazlı geri ödeme | Hata kalan tutarı söylemiyor ("en çok 531 TL" gibi) |
| 5 | Sipariş (panel) | İptalden sonra işlemsiz "Kalem kargoya verilmemiş; … firma iptalidir." ipucu kalıyor |
| 6 | Telefon biçimi | Panel sipariş ve talep ayrıntısında, ÖBF/MSS'de "5325551122" (vitrinde "0532 555 11 22") |
| 7 | E-posta | Marka adı yokken konu ve başlık "localhost:" (vitrin işletme adını kullanıyor) |
| 8 | Sepet notu | "Sepetinin … onayladığında" — sitenin geri kalanı "siz" dili |
| 9 | Başarı metinleri | Koşullu dil: "hesabın şifresi varsa geçersiz oldu … şifresi varsa gönderildi" |
| 10 | Başarı mesajı yok | Ürün kaydı, görsel yükleme, arşive alma, cayma beyanı; müşteri IBAN kaydında adres `notice=Saved` alıyor ama mesaj çizilmiyor |
| 11 | İşlem izi | Teknik değerler sürüyor: "PublishStatus: Draft → Published", "Announcement", "AboutPage", "Geçiş: S10", "BrandName", "Logo: <guid>", "ReturnProvinceId: 34", "162.00" (ilk demo P1-1'in işlem izi kısmı) |
| 12 | İşlem izi | E-posta değişikliği artık iki ayrı olay ama ikisinin adı da "Yönetici e-postasını değiştirdi"; ilki "değişiklik istedi" olmalı (P2-17 kalanı) |
| 13 | Satış durumu | "Satış kapalı değil: Satış geçici olarak kapatıldı" — Tamam/eksik işareti yok, çelişkili okunuyor (P2-15 kalanı) |
| 14 | Ürün formu | "Varyant ekle" ile eklenen satırda seçenek değeri kutusu yok; bir seçenek alanı değişince çıkıyor |
| 15 | Ürün formu | Fiziksel üründe "Üretim yeri (isteğe bağlı)" yazıyor ama zorunlu |
| 16 | Kargo ayarı | Kayıttan sonra kargo ücreti "89,9" görünüyor |
| 17 | Panel sipariş | "E-posta geçmişi" satırları "B-1", "B-2" şablon kodu; hangi e-posta olduğu okunmuyor |
| 18 | Terim | Varyant arşiv hatası "yayında kalan son seçeneği"; öteki yerler "varyant" |
| 19 | Panel küçükleri | Kurumsal içerik düzenleme başlıkları bölüm adı (kaydın adı değil); panel yeniden doğrulamada "Vazgeç" yok |

### 4. Gözlemler (hata değil; istenirse karar)

E-postalar 20–60 sn gecikmeli (outbox) · duyuru bağlantısı sitenin kendi sayfası için de tam adres istiyor · misafir ikinci ödemede alanları yeniden dolduruyor · fesih ekranı geri ödenecek tutarı göstermiyor · dışa aktarmada "Geri ödeme" sütunları yalnız geç ödeme iadesi için (cayma/ayıp/fesih iadeleri dosyada yok; ad yanıltıcı) · ayıp talebinde onay adımı yok · 404 sayfasından girişte dönüş yine 404 · davet kabulü aynı tarayıcıdaki yöneticinin oturumunu kapatıyor · otomatik iptal edilen misafir siparişi üyelikte hesaba düşmüyor.

### 5. Düzeltme planı (F6, sıradaki boş numara T609)

**Sahip kararı (2026-12-03): bütün işler tek task'ta — T609; onay beklenmez.** T609 bütün yeni bulguları (Y1–Y3, P2-1…19) kapsar,
her bulgu için önce kırmızı test yazar ve ana akış tarayıcı testine (T608) "karışık siparişte fesih", "görseli Kaydet'siz yayına alma",
"ödeme sayfası ilk açılış önizlemesi" adımlarını ekler. Stok ve geri ödeme kuralına dokunduğu için para task'ı olarak yürür.

Sahip yerine verilen karar (öneriyle): §4'teki gözlemler kapsam dışı kalır; yalnız dışa aktarmadaki "Geri ödeme tarihi / tutarı"
sütun adları ne taşıdığını söyleyecek biçimde netleşir ("Geç ödeme iadesi …"); cayma/ayıp/fesih iadelerinin dışa aktarılması Post-MVP parkına yazılır.


---

## Bölüm B — Adım kaydı (`demo2-log.md`)

Boş kurulumdan aynı hikâye (`demo-plan.md`). Her satır bir adım; "Önceki" sütunu ilk demodaki bulgunun (P0/P1/P2) şimdi düzelip düzelmediğini söyler.
"Yeni sorun" ilk demoda görülmeyen hata ya da tutarsızlıktır.

| # | Ekran | Eylem | Gözlenen | Önceki bulgu → şimdi | Yeni sorun |
|---|---|---|---|---|---|
| 0 | terminal | Boş kurulum, `admin create-admin` | "Yönetici hesabı açıldı." | P2-20 libgssapi hatası → **düzeldi** (çıktıda yok) | — |
| 1 | E-01 | Boş vitrin | Alan adı "localhost" (marka ve firma yok — beklenen) | — | — |
| 2–3 | E-29, E-31 | Yanlış şifre, doğru şifre, panel ana sayfası | Hata metni; e-posta kalır şifre silinir; uyarı + kurulum listesi + 6 sayaç | — | — |
| 4 | E-44 | Tüzel kişi, önce boş kaydet, sonra tam | Boş kayıt kabul (eksikler listede), tam kayıtta "Firma kimliği: Tamam"; durum satırı "Satış kapalı değil: Tamam" | P2-15 çelişkili cümle → **düzeldi** | ~~Kayıttan sonra "Kaydedildi" görünmüyor~~ — adım 56'da yeniden denendi, mesaj çıkıyor; bulgu düşürüldü |
| 5 | E-45 | Havale IBAN'sız, geçersiz IBAN, geçerli IBAN | "IBAN geçerli bir IBAN olmalıdır."; hata sonrası kutu işaretli; "Satış yalnız havaleyle açık" | P2-1 kutu boşalması → **düzeldi** | — |
| 6 | e-posta | IBAN bildirimi | Konu "Havale IBAN'ı girildi", gövde "girildi" | P2-2 → **düzeldi** | E-posta konusu ve başlığı marka yokken alan adını ("localhost:") yazıyor; vitrin artık işletme adını kullanıyor (tutarsız) |
| 7 | E-46 | Kargo 89,90 / 750 / 150; iade adresi | Kaydedildi; iade adresi eksiği kalktı | — | Kargo ücreti alanı kayıttan sonra "89,9" gösteriyor (kuruş tek hane) |
| 8 | E-47 | Aydınlatma metni: yer tutucuyla yayına al → hata; doldur → yayın | "Metin içinde doldurulmamış köşeli parantezli yer tutucu var…"; konum alanı hata sonrası korunuyor; konum metnin kendi bölümüne yazıldı | P1-4 → **düzeldi** | — |
| 9 | E-47 | Çerez politikası yayına al | Satış açıldı; panel ana sayfasında uyarı/liste kalktı | — | — |
| 10 | E-01 | Marka yokken vitrin | Sol üstte "Demo Atölye" (işletme adı); telefon "0212 555 00 00" | P2-4, P2-3 → **düzeldi** | — |
| 11 | E-43 | Ad, logo, simge, renk #B5452F | Kaydedildi; vitrinde `--brand-color` = #B5452F | P1-2 → **düzeldi** | — |
| 12 | E-34 | Seramik, Ev Tekstili; Seramik > Kupalar, Tabaklar | Kaydedildi; "yayında ürünü olmadığı için menüde görünmüyor" | — | — |
| 13 | E-33 | Boş formdan Renk (Mavi/Yeşil) seçenekli kupa, tek kayıt | Üretim yeri boşken "Üretim yeri boş olamaz." (okunur); Türkiye seçince **tek kayıtta açıldı**; hata sonrası seçenek/varyant girdileri korunuyor | P1-1 ham alan adı, P1-3 seçenekli ürün → **düzeldi** | (a) "Varyant ekle" ile eklenen satırda seçenek değeri kutusu yok; seçenek alanlarından biri yeniden değişince çıkıyor. (b) Fiziksel üründe "Üretim yeri" etiketi hâlâ "(isteğe bağlı)" ama zorunlu |
| 14 | E-33 | Galeriye görsel | Küçük resim (96 px) görünüyor; boş satırlar "Yeni değer"/"Seçenek adı" diye etiketli | P1-3 küçük resim → **düzeldi** | Ürün kaydı ve görsel yüklemeden sonra "Kaydedildi" mesajı yok |
| 15 | E-33 | Yayına alma | Eksik metni "en az bir yayındaki varyant"; önce varyantlar sonra ürün | P1-3 terim → **düzeldi** | — |
| 16 | E-33 | Tabak, indirimli örtü, yastık (stok 1), isimli kupa (istisna, 7 gün), dijital paket, hizmet (21 gün) | Hepsi yayında; tip Dijital seçilince dosya alanı anında çıktı, stok gizlendi; zip "Yüklendi: … 211,7 KB" | P1-3 tip değişimi → **düzeldi** | — |
| 17 | E-35 | %10 HOSGELDIN10; sabit 50 TL asgarisiz → hata; 500 ile kayıt | "Asgari sepet tutarı boş olamaz."; açıklama "Sabit tutarlı kuponda zorunludur; yüzdesel kuponda boş bırakılabilir." | P2-5 → **kısmen** (etiket hâlâ "isteğe bağlı", açıklama ayrı satırda; kabul edilebilir) | — |
| 18 | E-41 | Hakkımızda (3 paragraf), hizmet (ürüne bağlı), SSS, şube, duyuru | Hepsi yayında; arama + işaretle ürün bağlama çalışıyor | — | (a) Duyuru bağlantısı sitenin kendi sayfası için de tam adres istiyor ("/kategori/ev-tekstili" reddedildi) — gözlem. (b) Düzenleme sayfalarının başlığı kaydın adı değil bölüm adı ("Hizmetlerimiz", "Şubeler") |
| 19 | E-42 | Mağaza öncelikli, Instagram şemasız → hata, düzelt; WhatsApp | Hata metni okunur, girdiler korunuyor; Kaydedildi | — | — |
| 20–21 | E-31, E-01 | Kurulum sonrası panel; ziyaretçi ana sayfası | Duyuru bandı, sosyal bağlantılar, menü, ürünler, indirim rozeti, kurumsal bant | — | — |
| 22 | E-02 | Kategori süzgeci | Fiyat/stok süzgeci var | P2-19 sıralama → sahip kararıyla MVP dışı | — |
| 23 | E-04 | İsimli kupa, renkli kupa ürün sayfaları | "Cayma hakkı yoktur: tüketicinin istekleri…"; "Sepete ekle" marka renginde; açıklama paragrafları ayrı | P1-5 istisna, P1-7 → **düzeldi** | **YENİ (P1): Galeriye yüklenen görsel, ardından "Kaydet"e basılmazsa sessizce kayboluyor.** Yükleme sonrası küçük resim görünüyor, uyarı yok; "Yayına al" kaydetmiyor. Kupa ve tabak görselleri böyle kayboldu, vitrinde ürün görselsiz çıktı. Yükle → Kaydet ile kalıcı oluyor |
| 24 | E-07/E-08/E-09 | Hakkımızda, hizmet, SSS | Paragraflar ayrı; hizmette "İlgili ürünler" | P1-7 → **düzeldi** | — |
| 25 | E-10 | İletişim formu | "Mesajınız firmaya iletildi…"; firma ve şube telefonları "0212 555 00 00" biçiminde | P2-3 → **düzeldi** | — |
| 26 | E-06/E-11 | Aydınlatma metni, 404 | Yer tutucu yok; 404 dönüş yolları | — | — |
| 27 | E-20/E-21/E-22 | Kısa şifre → hata; kayıt; doğrulama bağlantısı (düğmeli); ikinci açılış; giriş | "Şifre en az 10 karakter…"; "Hesabınız açıldı…"; ikinci kez "Hesabınız zaten doğrulandı." | — | E-postalar 20–60 sn gecikmeli geliyor (outbox; gözlem) |
| 28 | E-26 | Adres ekle | Kaydedildi; telefon "0532 555 11 22" | — | — |
| 29 | E-12 | Yeşil kupa ×2, örtü, tabak | "Bu formdaki bir değeri değiştirmek…" notu bir kez; küçük resimler 64 px; 750 üstü kargo ücretsiz | P2-8 → **düzeldi** | — |
| 30 | E-13 | Ödeme adımı: kupon, kutusuz onay → hata, onay | Kayıtlı adres "Ev" seçili geliyor; kupon -102 TL; hata "Mesafeli Satış Sözleşmesi onaylanmalıdır." / "Ön Bilgilendirme Formu onaylanmalıdır."; hata sonrası kupon korunuyor | P1-1 (müşteri ekranı), P2-7 → **düzeldi** | (a) **Sayfa ilk açıldığında kayıtlı adres seçili olduğu hâlde ÖBF/MSS önizlemesinde alıcı ve teslimat bilgileri boş** ("Teslimat bilgileri: , , , /", "ALICI:"); formu bir kez gönderince (kupon uygula) doluyor. (b) ÖBF'de alıcı telefonu "5325551122" (baştaki 0 yok, biçimsiz); sipariş sayfasında "0532 555 11 22" |
| 31 | E-14/E-16/E-12 | Teyit, sipariş sayfası, sepet | IBAN, son ödeme günü 7 Ara, kalemler, döküm; sipariş sayfası görselleri 64 px; sepette "Sepetinin ödemesi beklenen 2026-3UKV6Y numaralı siparişe bağlı; yeni bir sipariş onayladığında o sipariş iptal edilir." | P1-6 → **düzeldi**; P2-9 sahip kararıyla açıklama eklendi | Sepet notu "sen" diliyle ("Sepetinin", "onayladığında"); sitenin geri kalanı "siz" diliyle |
| 32 | E-12/E-13 | Misafir (Mehmet): desen + ders + yastık → sipariş 2026-AKEQ5Z (ödenmedi); sepete tabak ×2, ödemeye geç | Ödeme sayfasında "Bu sepet, ödemesi beklenen 2026-AKEQ5Z numaralı siparişinize bağlı; bu onay o siparişi iptal edecek." | — | Misafir alanları (e-posta, adres) ikinci ödemede yeniden boş geliyor (gözlem; misafirde kayıt yok) |
| 33 | E-14 | İkinci siparişi onayla | Yeni sipariş 2026-VQXUST (1.410 TL) açıldı; AKEQ5Z "Cancelled"; "Siparişiniz iptal edildi" e-postası geldi; çökme yok | P0-2 UC-27 kilit sırası → **düzeldi** | — |
| 34 | E-37/E-38 | Panel siparişler; Ayşe 2026-3UKV6Y: ödendi işaretle (onay penceresi) | Liste: süre sütunu "2 iş günü kaldı · son gün 7 Aralık"; iptal edilen AKEQ5Z "Ödenmedi" | P2-10 (otomatik iptalde) → **düzeldi** | (a) Panel sipariş ayrıntısında teslimat telefonu "5325551122" (biçimsiz; vitrinde "0532 555 11 22"). (b) "E-posta geçmişi" satırları "B-1", "B-2" diye şablon kodu gösteriyor; hangi e-posta olduğu okunmuyor. (c) Ödendi işaretlendikten sonra başarı mesajı yok (durum etiketi değişiyor) |
| 35 | E-38 | Kargoya ver: Yurtiçi + "abc" → hata; "YK 123456789" → onay penceresi → kargoda | "Takip numarası en çok 64 karakter olmalı, en az bir rakam taşımalı…"; hata sonrası şirket ve numara korunuyor | P2-6 → **düzeldi** | — |
| 36 | E-38 | Teslim tarihi ileri (10 Ara) → hata; 3 Ara → teslim edildi | "Teslim tarihi ileri bir tarih olamaz." | — | — |
| 37 | E-38, e-posta, E-16 | Misafir siparişi VQXUST ödendi; ödeme e-postası; dijital indirme | E-posta "Dijital ürününüz indirmeye hazır…"; sipariş sayfasında "İndir", "Kalan indirme hakkı: 5" → indirdikten sonra 4 (211,7 KB) | P2-13 (indirme hakkı) → **düzeldi** | Dijital ve hizmet kaleminde "Teslim işareti / 3 Aralık 2026" ile "Teslim tarihi: 3 Aralık 2026" alt alta tekrar ediyor; "açık: 0 adet" ifadesi müşteri için teknik |
| 38 | E-17 | VQXUST 31 gün geriye alındı (`backdate`); misafir "Gecikme nedeniyle feshet" (tabak ×2, yastık), IBAN, onay | Ekran "Geri ödeme 14 gün içinde IBAN'ınıza yapılır."; kargo ücretsizken kargo cümlesi yok; onay penceresi "Teslim edilmeyen 3 ürün için…" | P1-5 (fesihte kargo cümlesi) → **düzeldi** | Fesih ekranı geri ödenecek tutarı göstermiyor (gözlem) |
| 39 | E-38 | Panel: fesih geri ödemeleri; "İade malını teslim al", "Stoğa ekle"; hizmeti tamamla | Hizmet kalemi açıkken sipariş "Hazırlanıyor"; **hiç kargolanmamış tabak ve yastık için "İade malı bekleniyor: 2 adet" ve "İade malını teslim al" çıkıyor**; teslim alıp "Stoğa ekle" denince tabak stoğu 19 → 21 (fesih stoğu zaten geri vermişti); hizmet tamamlanınca "Kargolanmadan kapandı", düğmeler kalkıyor | P2-11 → **kısmen**: yalnız sipariş kapandıktan sonra düzgün | **YENİ (P1, stok): Karışık siparişte (hizmet/dijital kalemi açık) kargolanmamış fiziksel kalemin gecikme feshinden sonra "İade malını teslim al" + "Stoğa ekle" sunuluyor; stok iki kez artıyor.** Müşteri sayfasında da "İade teslim alma 2 adet" görünüyor. Panelde fesihten sonra "Kargoya verme sözü: 2 iş günü kaldı" ve müşteride "2 iş günü içinde kargoya verilir" kalıyor; "Hizmetin ifa süresi" iki kez yazıyor |
| 40 | E-16 | Misafir sipariş sayfası (kapanış sonrası) | "Kargolanmadan kapandı / Kısmen geri ödendi"; "Geri ödemeler: 3 Aralık 2026 · 360 TL · IBAN'a · Sofra Tabağı (2 adet)" ve yastık 300 TL; `refunds` tek satır/kalem | P2-13 (geri ödeme) → **düzeldi** | Kapanmış siparişte "Teslimat: 2 iş günü içinde kargoya verilir" duruyor |
| 41 | E-18 | Ayşe giriş; 3UKV6Y kupa ×1 cayma (IBAN), onay penceresi | "Geri ödeme malın firmaya ulaşmasından itibaren 14 gün içinde IBAN'ınıza yapılır."; son gün 17 Ara | P1-5 (cayma geri ödeme süresi) → **düzeldi** | Cayma beyanından sonra başarı mesajı yok. Teslim edilmiş siparişte de "Teslimat: 2 iş günü içinde kargoya verilir" duruyor. Giriş bağlantısı 404 sayfasından tıklanınca giriş sonrası yine 404'e dönüyor (gözlem) |
| 42 | E-19 | Tabak için ayıp talebi | Kalem başına "Ayıplı adet: 1" gösteriliyor; açıklama zorunlu; talep "Açık" | P2-12 → **kısmen doğrulandı** (açık adedi 1 olan kalemlerde; 2+ adette seçim denenemedi) | Ayıp talebinde onay adımı yok (gözlem) |
| 43 | E-38 | Panel: kupa iadesini teslim al → tek bekleyen geri ödeme 225 TL → işle; "Müşteriden IBAN iste" (kupa) → müşteri IBAN girer | `refunds` kupa için tek satır (225 TL); IBAN girildikten sonra ikinci geri ödeme **yok** | P0-1 çift geri ödeme → **düzeldi** | "Müşteriden IBAN iste" geri ödemesi biten kalem için de kabul ediliyor; müşteriye "Bu ürünün geri ödemesi için IBAN'ınızı girin" soruluyor, ortada ödenecek bir şey yok. Müşteri IBAN kaydedince ekranda "Kaydedildi" yok (adres `notice=Saved`) |
| 44 | E-38 | Ayıplı tabağı teslim al → geri ödeme 162 TL → işle; tutar bazlı 600 TL → hata; ayıp talebini çöz | "Tutar sıfırdan büyük olmalı ve siparişte ödenmiş, henüz geri ödenmemiş tutarı aşmamalı." | — | Hata metni kalan tutarı (531 TL) söylemiyor (küçük) |
| 45 | E-39/E-40 | Talepler; iletişim talebi; "E-posta ile cevapla"; kapat | Bağlantı `mailto:` + konu "Ürün hakkında"; "Talep kapatıldı" | P2-18 → **düzeldi** | Talep ayrıntısında telefon "5325551122" biçimsiz (panel genelinde aynı) |
| 46 | E-16/E-38 | Ayşe yeni sipariş 2026-XLCDUB (kupa, kargo 89,90 TL); panelden ödenmeden firma iptali | "İptal edildi / Ödenmedi" | P2-10 → **düzeldi** | İptalden sonra "Kalem işlemleri" altında işlemsiz "Kalem kargoya verilmemiş; müşterinin vazgeçmesi … firma iptalidir." ipucu kalıyor (küçük) |
| 47 | E-24, e-posta | E-posta değişikliği (yeniden doğrulama → yeni adrese bağlantı → doğrula); eski adrese bildirim; "Bu değişikliği ben yapmadım" → geri al | Her adım okunur; geri alma oturumları kapatıyor, şifre sıfırlama e-postası geliyor | — | Başarı metinlerinde koşullu dil: "hesabın şifresi varsa geçersiz oldu … şifresi varsa … gönderildi" (sistem biliyor; küçük) |
| 48 | E-28 | Şifre sıfırlama bağlantısı → yeni şifre → giriş | "Şifreniz kuruldu ve hesabınızın bütün oturumları kapatıldı."; yeni şifreyle giriş | — | — |
| 49 | E-20/E-21/E-25 | Misafir Mehmet kayıt olur, doğrular, girer | "Siparişlerim"de misafir siparişi 2026-VQXUST görünüyor | — | Otomatik iptal edilen misafir siparişi AKEQ5Z hesaba düşmüyor (gözlem; kural olabilir) |
| 50 | E-24 | Mehmet hesabı sil (yeniden doğrulama → onay penceresi) | "/hesap/silindi": silinenler ve süren siparişler açık yazıyor | — | — |
| 51 | E-36 (yönetici hesapları) | Davet (ortak@) → kabul (e-posta salt okunur) → yöneticilere "Yönetici daveti kabul edildi" e-postası → kaldır (onay penceresi) | "Davet gönderildi", "Yönetici kaldırıldı" mesajları | P2-16 → **düzeldi** | Davet kabulü, aynı tarayıcıdaki yöneticinin oturumunu kapatıp giriş sayfasına atıyor (gözlem) |
| 52 | E-36 (Hesabım), E-48 | Yönetici e-postasını değiştir (yeniden doğrulama → bağlantı → doğrula); işlem izi | İzde iki satır: "İstenen yeni e-posta: …" ve "E-posta: admin@ → yonetici@" | P2-17 → **kısmen**: artık iki ayrı olay, ama ikisinin de işlem adı "Yönetici e-postasını değiştirdi" | **İşlem izinde teknik değerler sürüyor:** "PublishStatus: Draft → Published", kayıt adı "Announcement", "AboutPage", "Geçiş: S10", "ContentFirst → StoreFirst", "WhatsAppNumber", "BrandName", "Logo: — → <guid>", "ReturnProvinceId: — → 34", tutarlar "162.00" (P1-1 işlem izi kısmı → **kısmen**). Panel yeniden doğrulama ekranında "Vazgeç" yok |
| 53 | E-49 | Satış özeti: varsayılan "Son 30 gün", "Bu ay" | Sayılar, oranlar, en çok satanlar; dönem değişince sayfa kendiliğinden güncelleniyor | — | — |
| 54 | E-50 | Dışa aktarma: siparişler CSV (1 Kas–3 Ara) | 37 sütun, kalem başına satır, sayılar virgüllü | — | "Geri ödeme tarihi / tutarı" sütunları yalnız geç ödemenin iadesi için dolu; bu demodaki 4 geri ödeme (cayma, ayıp, gecikme feshi) dosyada yok. Sütun adı yanıltıcı (gözlem; kapsam kararı) |
| 55 | E-33, E-04 | Yastık stoğu 0 → ürün sayfası; ürünü arşive al (önce yanlışlıkla varyant düğmesi) | Ürün sayfası "Tükendi", kargo cümlesi yok; arşivden sonra "Bu ürün artık satılmıyor" | P2-14 → **düzeldi** | Varyant arşiv hatası "yayında kalan son **seçeneği**" diyor; öteki yerler "varyant" (terim birliği). Ürün kaydı ve arşive almada başarı mesajı yok |
| 56 | E-44, E-04 | Firma kimliği Kaydet (yeniden deneme); satışı geçici kapat → vitrin → yeniden aç | Bu kez "Kaydedildi" çıktı (adım 4 gözlemi tekrar etmedi). Kapalıyken ürün sayfasında "Satış şu anda kapalı.", sepete ekle yok | P2-15 → **kısmen**: satır "Satış kapalı değil: Satış geçici olarak kapatıldı" (Tamam/eksik işareti yok, çelişkili okunuyor) | Satış kapalıyken ürün sayfasında "2 iş günü içinde kargoya verilir" duruyor (küçük) |
