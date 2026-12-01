# Shopfolio — Uçtan uca demo bulguları (F6)

> **Kaynak:** 2026-12-02 tarihli, boş kurulumdan başlayan, 53 ekranın hepsini gezen tarayıcı demosu; depo dışı iki dosyadan aktarıldı: `demo-duzeltme-plani.md` (bulgular ve düzeltme planı) ve `demo-log.md` (58 adımlık gözlem kaydı). Adım numaraları kaynaktaki gibidir; doğrulayıcılar "adım no" ile atıf yapar. Şifre ve sır içermez; sahte test IBAN'ları kalmıştır.
> **Karar:** bulguların F6'ya dağılımı K-1642…K-1646'dadır ([`PRODUCT_DISCOVERY_STATUS.md`](../PRODUCT_DISCOVERY_STATUS.md)); task'lar `11 §5` F6 — T605–T608.

## Bölüm A — Demo bulguları ve düzeltme planı (`demo-duzeltme-plani.md`)

Tarih: 2026-12-02 · Kaynak: boş kurulumdan başlayan, 53 ekranın hepsini gezen tarayıcı demosu (ayrıntılı adım kaydı: `demo-log.md`).
Ortam: yerel Docker, main `54fe7ebc`. Kart ödemesi ve Google girişi anahtar olmadığı için denenmedi.

### 1. Özet

| Öncelik | Sayı | Ne |
|---|---|---|
| P0 — para / satış durur | 2 | Aynı iade için çift geri ödeme · ödenmemiş siparişi olan müşteri yeni sipariş veremiyor |
| P1 — müşteri görür / yasal metin tutmuyor | 7 | Ham alan adları · marka rengi · seçenekli ürün açılamıyor · barındırma konumu metne yazılmıyor · ÖBF ile ekranlar çelişiyor · dev görseller · paragraflar kayboluyor |
| P2 — kullanılabilirlik ve tutarlılık | 20 | Ayrıntısı §3'te |

Demo, bu hataların neden daha önce yakalanmadığını da gösterdi: testler hazır kayıtla kestirmeden gidiyor, görünüşe bakmıyor, iki sipariş ya da iki geri ödeme gibi "ikinci kez" senaryolarını denemiyor (§5).

### 2. P0 ve P1 bulguları

#### P0-1 · Aynı cayma adedi için iki kez geri ödeme (PARA)
- **Görülen:** 2 kupadan 1'i için cayma → iade malı teslim alındı → panelde aynı adet için iki bekleyen geri ödeme (biri cayma kaydına, biri iade-teslim kaydına bağlı). Biri işlendi; öteki "Müşterinin IBAN'ı bekleniyor" diye kaldı, ana sayfada "Müşteriden beklenenler"e düştü, müşteriye "Bu ürünün geri ödemesi için IBAN'ınızı girin" soruldu. IBAN girilince panel ikinci 224,91 TL'yi işletti.
- **Kanıt:** `refunds` tablosunda T3MN87 için iki satır, ikisi de `Withdrawal`, `quantity = 1`, toplam 449,82 TL.
- **Düzeltme yönü:** Teslimden sonraki caymada geri ödeme yükümlülüğü tek kaynaktan doğmalı (ÖBF: "malın satıcıya ulaşmasından itibaren"). Bekleyen geri ödeme listesi ve `ProcessRefund` aynı birim için ikinci kaydı reddetmeli (veritabanı kısıtı + işlem kuralı). Ödenmiş tutar, ödenen toplamı aşamamalı.
- **Test:** cayma → iade teslim → geri ödeme → IBAN iste → ikinci işlem reddedilir (entegrasyon + tarayıcı).

#### P0-2 · Ödenmemiş siparişi olan sepette yeni sipariş çöküyor
- **Görülen:** Misafir havale siparişi beklerken aynı tarayıcıdan yeni sipariş. Ekran "önceki sipariş bu onayla iptal edilecek" diyor, onayda müşteri mesajsız "Sipariş takibi"ne atılıyor, sipariş oluşmuyor.
- **Kök neden:** `LockSequence.Check` → InvalidOperationException (UC-27): `OrderConfirmation.ConfirmAsync` → `OrderCounters.ReserveAsync` → `StockCounters.ApplyAsync` yeni sipariş varyantının kilidini, iptal edilen siparişin daha büyük kimlikli varyant kilitlerinden sonra istiyor ("variants by id" sırası bozuluyor).
- **Düzeltme yönü:** Onay işleminde iptal edilen ve yeni rezerve edilen bütün varyantların kilitleri tek seferde, kimlik sırasıyla alınmalı.
- **Test:** önceki siparişin varyant kimliği yenisinden büyük ve küçük iki durum.

#### P1-1 · Kullanıcı ekranında ham alan adları (sistemik)
"OriginCountryId boş olamaz", "FirstOptionValueId boş olamaz", **müşterinin ödeme ekranında** "AcceptDistanceSales onaylanmalıdır", "AcceptPreInformation onaylanmalıdır". İşlem izi değerleri de teknik ("RefundId: …; TransitionCode: S6").
- **Düzeltme yönü:** Doğrulama mesajları alanın görünen etiketini kullanmalı; ortak bir eşleme + bütün formlarda tarama. İşlem izi için okunur değer biçimi.
- **Test:** her hata özetinde `[A-Z][a-z]+[A-Z]\w*` kalıbı olmadığını tarayan tarayıcı kontrolü.

#### P1-2 · Marka rengi vitrine uygulanmıyor
Satır içi `:root{--brand-color}` stili `base.css`'ten önce geliyor, `base.css` varsayılan maviyle eziyor (hesaplanan değer `#1a56db`). Duyuru bandı, "Sepete ekle", sepet rozeti mavi kalıyor; panel önizlemesi ve e-postalar doğru.
- **Düzeltme yönü:** Marka stilini CSS dosyalarından sonra yaz ya da `base.css`'teki varsayılanı daha düşük öncelikli tanımla.
- **Test:** `getComputedStyle(...).getPropertyValue('--brand-color')` marka ayarına eşit.

#### P1-3 · Seçenekli (renk/beden) yeni ürün tek seferde açılamıyor
Varyant satırındaki seçenek değeri seçimi yalnız kayıtlı değerler için çıkıyor (`OptionValueChoices` kimlik istiyor). Yeni üründe seçim kutusu yok, kayıt reddediliyor. Çalışan yol: önce seçenekleri kaydet, sonra varyantları seç. Ayrıca tip Dijital/Hizmet seçilince form bir gönderim olmadan güncellenmiyor; yüklenen görselin küçük resmi yok; görsel yüklemeden sonra boş seçenek satırı çıkıyor; yayın eksiği "en az bir yayındaki seçenek" diyor (kastedilen varyant).
- **Düzeltme yönü:** Yeni değerler için geçici kimlikle seçim kutusu (betikli yol) ya da tek kayıtta seçenek+varyant eşleştirmesi; tip değişince ilgili alanlar; küçük resim; terim birliği.
- **Test:** boş formdan iki renkli ürün tek kayıtta.

#### P1-4 · Aydınlatma metni: barındırma konumu metne yazılmıyor
Alan yayın için zorunlu ve kaydediliyor ama vitrindeki `/aydinlatma-metni` sayfasında köşeli parantezli şablon cümlesi kalıyor. Köşeli parantezli yer tutucular kaldıkça yayına alma engellenmiyor.
- **Düzeltme yönü:** Konumu metindeki yerine yaz (ya da şablonda simge); yayında kalan `[...]` yer tutucuyu reddet.

#### P1-5 · Yasal metinler ile ekranlar çelişiyor
- ÖBF "istisna ve sebebi ürün sayfasında … yazar" diyor; ürün sayfası cayma istisnasını göstermiyor (04 §5.4.8 "ayrı blok yok").
- Teslimden sonraki caymada ekran "geri ödeme beyanınızdan itibaren 14 gün" diyor; ÖBF/MSS "malın satıcıya ulaşmasından itibaren" diyor.
- Gecikme feshinde kargo ücretsizken de "Kargo ücreti de geri ödenir" yazıyor.
- **Düzeltme yönü:** Tek kaynak: metin ile ekran aynı kuraldan beslenmeli; hangisi doğruysa öteki ona çekilir (ürün sayfası kararı için 04 ile ÖBF şablonu uzlaştırılır).

#### P1-6 · Müşteri sipariş sayfasında kalem görselleri sayfa genişliğinde
Bilinen hata, bu turda da görüldü.

#### P1-7 · İçerik sayfalarında paragraflar birleşiyor
Hakkımızda gibi uzun metinlerde boş satırla ayrılan paragraflar tek paragraf gösteriliyor.

### 3. P2 bulguları (kullanılabilirlik, tutarlılık)

| # | Ekran | Bulgu |
|---|---|---|
| 1 | Ödeme yöntemleri | Geçersiz IBAN hatasından sonra "Havale/EFT açık" kutusu boşalıyor |
| 2 | E-posta | İlk IBAN girişinde konu "değiştirildi", gövde "girildi" |
| 3 | Firma kimliği / iletişim | Firma telefonunun baştaki 0'ı düşüyor, biçimsiz ("2125550000"); öteki telefonlar "0212 555 00 00" |
| 4 | Vitrin | Marka adı yokken firma kimliğindeki "İşletme adı" yerine alan adı gösteriliyor |
| 5 | Kuponlar | Etiket "…sabit tutarlı kuponda zorunlu (isteğe bağlı)" |
| 6 | Kargoya ver | Takip numarası doğrulanmıyor ("abc" kabul, müşteriye bağlantı gidiyor) |
| 7 | Ödeme adımı | Kayıtlı adres varken "Yeni adres" seçili geliyor |
| 8 | Sepet/ödeme | Her satırda "Bu formdaki bir değeri değiştirmek…" tekrarı |
| 9 | Havale siparişi | Sepet ödeme onayına kadar dolu kalıyor (02 §3.16.12 gereği) — müşteri için kafa karıştırıcı; kural gözden geçirilmeli |
| 10 | İptal | Ödenmeden iptal edilen siparişte ödeme durumu "Başarısız" |
| 11 | Gecikme feshi | Hiç kargolanmamış sipariş fesihten sonra "Teslim edildi"; panelde "İade malını teslim al", "Kargo bilgisini düzelt" çıkıyor |
| 12 | Ayıp talebi | Ekran tanımındaki "ayıplı adet" alanı yok |
| 13 | Müşteri sipariş sayfası | Yapılan geri ödeme ve kalan indirme hakkı görünmüyor |
| 14 | Tükenmiş ürün | "X iş günü içinde kargoya verilir" yazmaya devam ediyor |
| 15 | Satış durumu | "Satış geçici olarak kapatılmadı: Satış geçici olarak kapatıldı" |
| 16 | Yönetici hesapları | Kaldırmadan sonra başarı mesajı yok; davet kabulünde yöneticilere bildirim yok |
| 17 | İşlem izi | Yönetici e-posta değişikliği iki kez yazılıyor |
| 18 | İletişim talebi | Cevap için e-posta bağlantısı yok |
| 19 | Arama/kategori | Sıralama seçeneği yok (gözlem; kapsam kararı) |
| 20 | Uygulama imajı | `create-admin` sırasında `libgssapi_krb5.so.2` yüklenemedi hatası basılıyor |

### 4. Düzeltme planı (F6 — Uçtan uca doğrulama fazına yeni task'lar)

Her task projenin task akışıyla yapılır (yapım → öz denetim → bağımsız doğrulama → merge). Para task'ları para etiketiyle.

Bütün maddeler dört task'ta toplanır; her task kendi düzeltmelerinin testlerini de yazar.

| Task | Kapsam | Bulgular | Tür |
|---|---|---|---|
| T605 | **Sipariş ve para:** çift geri ödemenin tek yükümlülük kuralı + DB kısıtı + panel listesi; onayda kilit sırası (UC-27); satış sonrası durum ve görünürlük (ödenmeden iptalde "Başarısız", fesihten sonra "Teslim edildi" ve kargolanmamış kalemde iade/kargo düğmeleri, müşteride geri ödeme ve kalan indirme hakkı, fesihte kargo cümlesi, cayma geri ödeme süresi metni, ayıp adedi) | P0-1, P0-2, P1-5 (cayma süresi, kargo cümlesi), P2-10, 11, 12, 13 | para |
| T606 | **Panel ve formlar:** görünen etiketle doğrulama mesajları + ham ad taraması; işlem izi okunur değerler ve çift kayıt; seçenekli yeni ürün, tip değişimi, küçük resim, boş satır, terim; aydınlatma metninde konum yazımı ve yer tutucu kapısı; panel küçükleri (IBAN kutusu, IBAN e-posta konusu, kupon etiketi, takip numarası doğrulama, satış durumu cümlesi, yönetici kaldırma/davet bildirimi, iletişim talebine cevap bağlantısı, imajda libgssapi) | P1-1, P1-3, P1-4, P2-1, 2, 5, 6, 15, 16, 17, 18, 20 | para dışı |
| T607 | **Vitrin ve müşteri:** marka rengi CSS sırası; sipariş sayfası görsel boyutu; paragraflar; ÖBF–ürün sayfası istisna uzlaştırması; telefon biçimi, marka adı yedeği, kayıtlı adresin seçili gelmesi, tekrarlanan form notu, tükenmiş üründe kargo cümlesi; sahibin kararına göre havale sonrası sepet ve sıralama | P1-2, P1-5 (istisna), P1-6, P1-7, P2-3, 4, 7, 8, 9, 14, 19 | para dışı |
| T608 | **Uçtan uca tarayıcı testi:** `demo-log.md` adımlarıyla boş kurulumdan siparişlere, satış sonrasına, hesap ve yönetime; ham ad taraması, marka rengi, görsel boyutu, "ikinci kez" senaryoları; ana akış CI'da merge'ü durdurur | hepsi | test |

Sıra: T605 önce (para); T606 ve T607 paralel; T608 iskeleti T605 ile başlar (kırmızı), en sonda tamamlanıp CI'da bloklayıcı olur.
Kararı sahipte olanlar: P2-9 (havale sonrası sepet kuralı), P2-19 (sıralama), P1-5'te ürün sayfasında istisna gösterilsin mi.

### 5. Sürece (playbook) eklenecekler

1. **Faz kapısında uçtan uca demo:** Boş kurulumdan, gerçek tarayıcıda, kullanıcı gibi; bulgu kaydı olmadan kapı kapanmaz.
2. **Kullanıcı gibi yazılan tarayıcı testleri:** Kullanıcı Akışları'ndaki her akış boş formdan, hazır kayıt kestirmesi olmadan; "ikinci kez" senaryoları (ikinci sipariş, ikinci geri ödeme, ikinci doğrulama) zorunlu.
3. **Görünüş ve mesaj kontrolleri:** Ham alan adı taraması, hesaplanan stil (marka rengi), görsel boyutu.
4. **Doğrulayıcı ekranda dener; ana akış testi CI'da bloklayıcı.**

Bunlar Playbook geri bildirim listesine aday olarak yazılır; metodoloji belgesine (00) girmesi sahibin onayıyla.

## Bölüm B — Demo gözlem kaydı (`demo-log.md`)

Her satır bir adımdır. "Beklenen" demo sırasında görülen doğru davranıştır; "Sorun" ürün hatası ya da tutarsızlıktır;
"Test notu" testi yazarken işe yarayacak bilgidir (seçici, ön koşul, bekleme, veri).

### Önceki demodan bilinen öğrenimler
- Antiforgery HTTPS ister: düz HTTP'de `X-Forwarded-Proto: https` gerekiyor; `__Host-` çerezleri localhost'ta çalışıyor.
- `admin create-admin` yalnız etkileşimli terminalde çalışır (girdi yönlendirilirse reddeder).
- Fiziksel ürün kaydında "Üretim yeri" isteğe bağlı yazıyor ama zorunlu; hata metninde ham alan adı `OriginCountryId`.
- Vitrinde marka rengi uygulanmıyor: satır içi `:root` stili `base.css`'ten önce geliyor, `base.css` varsayılanla eziyor.
- Müşteri sipariş sayfasında kalem görselleri tam genişlikte, çok büyük.
- Ürün formunda görsel yüklendikten sonra boş seçenek/varyant satırları görünüyor, küçük resim yok.
- Sipariş teyit ekranında sepet rozeti eski sayıyı gösteriyor.
- Kurumsal içerik formunda galeriye yükleme formu gönderir; girilen metinler korunuyor.
- E-posta bağlantıları `https://{domain}/` ile sabit kuruluyor (port yok).
- Boş veritabanının ilk açılışı `compose.install.yaml` ile yapılmalı (süper kullanıcı şifresi); yoksa veritabanı açılmıyor.
- Git Bash `/dev/null` argümanını `nul`'a çeviriyor: konteynere geçen yolda `MSYS_NO_PATHCONV=1` gerekli.
- `create-admin` çalışırken `libgssapi_krb5.so.2` yüklenemedi hatası basılıyor (komut yine başarılı). Uygulama imajında eksik kütüphane gürültüsü — üretim günlüğünde de çıkabilir, bakılmalı.
- Boş kurulumda vitrin marka adı yerine alan adını ("localhost") gösteriyor; ana sayfa bu iki satırdan ibaret.

### Adımlar

| # | Bölüm | Ekran | Adres | Eylem | Beklenen / gözlenen | Sorun | Test notu |
|---|---|---|---|---|---|---|---|
| 1 | 0 | — | `/` | Boş kurulumda vitrin | Marka yok → alan adı "localhost"; menüde yalnız İletişim | — | Boş kurulum tohumu |
| 2 | 1 | E-29 | `/panel/giris` | Yanlış şifre, sonra doğru | "E-posta adresi ya da şifre hatalı."; e-posta kalır, şifre silinir; doğru şifreyle `/panel` | — | get_page_text tıklamadan hemen sonra eski sayfayı okuyabiliyor: gezinmeyi bekle |
| 3 | 1 | E-31 | `/panel` | İlk bakış | Uyarı (5 eksik), kurulum listesi, 6 sayaç 0; üst şerit "Satış kapalı" | — | |
| 4 | 2 | E-44 | `/panel/firma-kimligi-ve-satis` | Tüzel kişi kimliği | Tipe göre zorunlular değişiyor (unvan, MERSİS, sicil); kayıt sonrası "Firma kimliği: Tamam" | — | Tip seçilince etiketler JS ile değişiyor |
| 5 | 2 | E-45 | `/panel/odeme-yontemleri` | Havale IBAN'sız → hata; geçersiz IBAN → hata; geçerli IBAN | "Havaleyi açmak için IBAN girin." / "IBAN geçerli bir IBAN olmalıdır." / "Satış yalnız havaleyle açık" | Geçersiz IBAN hatasından sonra "Havale/EFT açık" kutusu boşalıyor (kullanıcı girdisi kayboluyor); IBAN'sız hatada kalıyordu | Geçerli test IBAN: TR33 0006 1005 1978 6457 8413 26 |
| 6 | 2 | e-posta | Mailpit | IBAN bildirimi | Tüm yöneticilere "IBAN girildi, son dört hane" | Konu "değiştirildi", gövde "girildi" (ilk girişte) | E-posta birkaç saniye gecikmeli (outbox) |
| 7 | 2 | E-46 | `/panel/kargo-sureler-ve-varsayilanlar` | Kargo 89,90 / eşik 750 / asgari 150; iade adresi | Beş bölüm, ayrı Kaydet; varsayılanlar 2/2 iş günü, 5 indirme, %20 KDV | — | Her bölümün Kaydet'i ayrı form |
| 8 | 2 | E-47 | `/panel/yasal-metinler` | Aydınlatma metnini konumsuz yayına al → hata; doldur → yayında s1 | ÖBF/MSS ayarlarla kendiliğinden sürüm 4'e çıktı | **Barındırma konumu alanı zorunlu ve kaydediliyor ama vitrindeki metne yazılmıyor**; yayımlanan sayfada köşeli parantezli şablon cümlesi kalıyor. Köşeli parantezli yer tutucular kaldıkça yayına alma engellenmiyor | `/aydinlatma-metni` metni kontrol et |
| 9 | 2 | E-47 | `/panel/yasal-metinler` | Çerez politikası yayına al | Yayında s1; satış kendiliğinden açıldı (ayrı düğme yok); ürün yokken de satış açık | — | Yayından önce vitrin çerez yazmıyor |
| 10 | 2 | E-01 | `/` | Marka yokken vitrin | Sol üstte alan adı "localhost" | Firma kimliğindeki "İşletme adı" (Demo Atölye) vitrinde yedek olarak kullanılmıyor (gözlem) | |
| 11 | 2 | E-43 | `/panel/marka` | Ad, logo, simge, renk #B5452F | Logo/simge yükle formu gönderir, ad korunur; simge örneği baş harf; panel önizlemesi kırmızı | **Vitrinde marka rengi uygulanmıyor** (sepet rozeti mavi) — bilinen hata, tekrarlandı | Önizleme küçük; rengi kayıttan sonra gösteriyor |
| 12 | 3 | E-34 | `/panel/kategoriler` | Seramik, Ev Tekstili; Seramik > Kupalar, Tabaklar | Boş kategori "vitrin menüsünde görünmüyor"; işlemler: alt ekle/yeniden adlandır/taşı/sil | Her işlemden sonra açılan "İşlemler" kapanıyor (küçük) | `<details>` özeti tıklanmalı |
| 13 | 3 | E-33 | `/panel/urunler/yeni` | Renk seçenekli kupa (Mavi/Yeşil), 2 varyant | — | **Seçenekli yeni ürün kaydedilemiyor:** varyant satırında seçenek değeri seçme kutusu yalnız kayıtlı değerler için çıkıyor (`OptionValueChoices` OptionValueId ister); yeni üründe kutu yok, kayıt "FirstOptionValueId boş olamaz" ile reddediliyor. Hata metninde ham alan adı. Görsel yüklenince küçük resim yok, boş ikinci seçenek satırı çıkıyor | Önce seçeneksiz kaydet → düzenle yolunu dene |
| 14 | 3 | E-33 | `/panel/urunler/{id}` | Kupa: varyantları boşaltıp seçeneklerle kaydet → düzenlemede varyant başına Renk seç → kaydet | İki kayıtta çalışıyor (seçenek kutusu ancak ilk kayıttan sonra çıkıyor) | Kayıtlı ürün formunda yüklenen görselin küçük resmi yok (main içinde img 0) | |
| 15 | 3 | E-33 | aynı | Yayına alma | Önce varyant satırları ("Seçenekler ve varyantlar" tablosu) sonra ürün yayına alınır | Eksik metni "en az bir yayındaki seçenek" — formda "seçenek" renk/beden demek, burada varyant kastediliyor (terim karışıklığı) | Yayın düğmeleri: yan bölüm + tablo satırları |
| 16 | 3 | E-33 | `/panel/urunler/yeni` | Tabak, örtü (%15 indirim 1–31 Ara), yastık (stok 1), isimli kupa (cayma istisnası, kargo 7 gün), dijital desen paketi (zip), hizmet (ifa 21 gün) | Hepsi yayında; liste arama "kupa" 2 sonuç | **Tipi Dijital/Hizmet seçmek formu güncellemiyor**: dijital dosya alanı ancak bir gönderimden (görsel yükleme) sonra çıkıyor; ilk hâlde "Stok" alanı duruyor | Dijital dosya JS ile anında yüklenir ("Yüklendi: … KB") |
| 17 | 3 | E-35 | `/panel/kuponlar` | %10 HOSGELDIN10; sabit 50 TL asgari sepetsiz → hata; 500 ile kayıt | "Asgari sepet tutarı boş olamaz."; liste: tür, asgari, geçerlilik, kullanım, hâl | Etiket "…sabit tutarlı kuponda zorunlu (isteğe bağlı)" çelişkili | |
| 18 | 4 | E-41 | `/panel/kurumsal-icerik/...` | Hakkımızda (görselli), 2 hizmet (ana sayfada, biri ürüne bağlı), 1 referans, 2 SSS, şube (görsel, saatler, harita), genel sayfa (menüde), duyuru (bağlantı, 1–31 Ara) | Hepsi kaydet → yayına al ile yayında; ürün bağlama arama + işaret ile çalışıyor | — | Alan adları: hizmet `Input.Name`, referans `Input.Title`, şube `Input.ImageAltText`, duyuru `Input.LinkUrl/StartDate/EndDate` |
| 19 | 4 | E-42 | `/panel/ana-sayfa-ve-menu` | Mağaza öncelikli düzen, Instagram, WhatsApp; şemasız bağlantı → hata | "Bağlantı http:// ya da https:// ile başlayan tam bir adres olmalıdır."; hata sonrası girdiler korunuyor | — | |
| 20 | 5 | E-31 | `/panel` | Kurulum sonrası | Uyarı ve kurulum listesi kayboldu, yalnız sayaçlar | — | |
| 21 | 6 | E-01 | `/` | Ziyaretçi ana sayfası (mağaza öncelikli) | Duyuru bandı, sosyal bağlantılar, kategori menüsü, 2 satır ürün, indirim rozeti, kurumsal bant, hizmet ve referans kartları | Duyuru bandı ve "Sepete ekle" mavi: `--brand-color` hesaplanan değeri #1a56db (marka rengi hatası) | `getComputedStyle(documentElement).getPropertyValue('--brand-color')` |
| 22 | 6 | E-02/E-03 | `/kategori/seramik`, `/arama` | Fiyat süzgeci, alt kategori, arama, sonuçsuz arama | Süzgeç çalışıyor (≤300 → 2 ürün), kırıntı "Seramik > Kupalar", sonuçsuz aramada yönlendirme | Sıralama seçeneği yok (gözlem) | `minPrice/maxPrice/inStock` |
| 23 | 6 | E-04 | `/urun/...` | Varyantlı, istisnalı, dijital, hizmet ürün sayfaları | Renk seçimi sayfayı yeniler; yerli üretim rozeti; dijitalde "İndirme, ödeme onaylandığında açılır"; hizmette "21 gün içinde" | **Ön Bilgilendirme Formu "istisna ve sebebi ürün sayfasında yazar" diyor ama ürün sayfası cayma istisnasını göstermiyor** (04 §5.4.8 "ayrı blok yok" diyor → metin ile ekran çelişiyor) | |
| 24 | 6 | E-07/E-08/E-09 | `/hizmetler`, `/hizmet/..`, `/hakkimizda`, `/sss`, `/sayfa/..`, `/referanslar` | İçerik sayfaları | Bağlı ürün hizmet sayfasında görünüyor | **Uzun metindeki paragraf boşlukları kayboluyor** (iki paragraf tek satır) | |
| 25 | 6 | E-10 | `/iletisim` | İletişim formu gönder | "Mesajınız firmaya iletildi…"; firmaya "Yeni iletişim talebi" e-postası; şube kartı, harita bağlantısı | **Firma telefonu baştaki 0 düşmüş ve biçimsiz** ("2125550000"); şube ve müşteri telefonları "0212 555 00 00" biçiminde | Bal küpü alanı "Web sitesi" |
| 26 | 6 | E-06/E-11 | yasal sayfalar, 404 | — | 404 sayfası dönüş yolları ve kategoriler | — | |
| 27 | 7 | E-20/E-21/E-22 | `/kayit`, `/dogrulama/{key}`, `/giris` | Kısa şifre → hata; kayıt; e-postadaki bağlantı; ikinci kez açma; giriş | "Şifre en az 10 karakter…"; "Hesabınız açıldı… Doğrulama oturum açmaz"; tekrar: "Hesabınız zaten doğrulandı." | E-postada logo kırık (demo: https://localhost) | `mail-links.sh` bağlantıyı 8088'e çevirir |
| 28 | 7 | E-26 | `/hesap/adresler` | Adres ekle | Kaydedildi; telefon "0532 555 11 22" biçimli | — | |
| 29 | 7 | E-12 | `/sepet` | Yeşil kupa ×2, örtü, tabak | 750 üstü kargo ücretsiz; her satırda "Bu formdaki bir değeri değiştirmek sayfayı kendiliğinden günceller." tekrarı (gürültü) | Yastıkta stok 1 iken 2 adet → "Bu adette stok yok" (doğru) | |
| 30 | 7 | E-13 | `/odeme` | Kayıtlı adres, kupon HOSGELDIN10, kutusuz onay → hata, onay | Kupon -144,05 (indirimli fiyat üstüne); kalem başı kupon payı ve KDV özeti | **Müşteri ekranında ham alan adları: "AcceptDistanceSales onaylanmalıdır." "AcceptPreInformation onaylanmalıdır."**; kayıtlı adres varken "Yeni adres" seçili geliyor | |
| 31 | 7 | E-14/E-16/E-27 | `/siparis/{no}/teyit`, `/siparis/{no}`, `/hesap/siparisler` | Teyit, sipariş sayfası, geçmiş | IBAN, son ödeme günü (2 iş günü), kalemler, döküm, iptal işlemi | Havale siparişinden sonra sepet dolu kalıyor (02 §3.16.12: "ödeme başarılı olunca boşalır" — tasarım gereği ama müşteri için kafa karıştırıcı) | |
| 32 | 8 | E-13/E-14/E-15 | misafir `/odeme`, `/siparis/erisim/{key}`, `/siparis-takibi` | Dijital + hizmet + yastık misafir siparişi; yanlış e-postayla takip → hata; doğru → sipariş | Dijital ve hizmet için ek onay kutuları; takip hatası anlaşılır | — | |
| 33 | 8 | E-13 | misafir `/odeme` | Aynı tarayıcıda ödenmemiş sipariş varken yeni sipariş (tabak ×2) | Ekran "ödenmemiş 2026-RY2YTH bu onayla iptal edilecek" diyor | **KRİTİK: Sipariş verilemiyor.** `LockSequence.Check` InvalidOperationException (UC-27, StockCounters.ApplyAsync ← OrderCounters.ReserveAsync ← OrderConfirmation.ConfirmAsync): eski siparişin varyant kilitlerinden sonra daha küçük kimlikli varyant kilidi isteniyor. Müşteri mesajsız sipariş takibine atılıyor | `uc27-error.json` scratchpad'de |
| 34 | 9 | E-36 | `/panel/siparisler` | Liste | Arama, sipariş/ödeme durumu kutuları, bekleyen iş seçimi; süre sütunu "Son ödeme günü: 2 iş günü kaldı" | — | |
| 35 | 9 | E-37 | `/panel/siparisler/{id}` | Ödendi işaretle (onay penceresi) → iç not → kargoya ver (Aras, takip "abc") → ileri tarihli teslim → hata → bugünkü teslim | Sunucu tarafı onay penceresi (`main dialog`); "Teslim tarihi ileri bir tarih olamaz." | **Takip numarası hiç doğrulanmıyor** ("abc" kabul edildi) | Onay: dialog içindeki aynı adlı düğme |
| 36 | 9 | E-37 | aynı (RY2YTH) | Ödendi, hizmeti tamamlandı işaretle, dijital indirme | Dijital kalem ödeme onayıyla "teslim" sayılıyor; müşteri "İndir" ile 216.763 baytlık zip alıyor | Müşteri sipariş sayfasında **kalan indirme hakkı gösterilmiyor** (gözlem) | İndirme POST → 303 → dosya |
| 37 | 10 | E-17 | `/siparis/erisim/{key}/gecikme-feshi` | Sipariş 31 gün geriye alındı (demo DB) → IBAN → onay | Fesih kaydı, kalem "açık: 0", IBAN düzeltme | Ücretsiz kargoda da "Kargo ücreti de geri ödenir" yazıyor; fesihten sonra hiç kargolanmamış sipariş "Teslim edildi" görünüyor; panelde kargolanmamış kalem için "İade malını teslim al" / "Kargo bilgisini düzelt" çıkıyor | `backdate-order.sql` |
| 38 | 10 | E-18 | `/siparis/{no}/cayma` | 2 kupadan 1'i, IBAN | Son gün 15 Ara, iade adresi, karşı ödemeli gönderim, onay adımı | Ekran "geri ödeme beyanınızdan itibaren 14 gün" diyor; teslimden sonraki caymada ÖBF "malın satıcıya ulaşmasından itibaren" diyor (metin–ekran çelişkisi) | |
| 39 | 10 | E-19 | `/siparis/{no}/ayip-talebi` | Tabak için ayıp talebi | Onay adımı yok, doğrudan kaydediliyor; kalemde "Ayıp talebi Açık" | Ekran tanımı "ayıplı adedi seçtirir" diyor, adet alanı yok | |
| 40 | 10 | E-17 | `/siparis/{no}/iptal` | Ödenmemiş üye siparişini iptal | İptal edildi | Ödeme durumu "Başarısız" — ödenmeden iptalde yanıltıcı | |
| 41 | 11 | E-38/E-39 | `/panel/talepler` | İletişim talebini kapat → yeniden aç | Tek listede iki tür; "Talep kapatıldı/yeniden açıldı"; saklama süresi notu | Cevap için e-posta bağlantısı yok (gözlem) | |
| 42 | 11 | E-37 | T3MN87 | İade malını teslim al → geri ödemeyi işle → ayıp çözüldü | Geri ödeme kaydı (224,91), müşteriye e-posta | **PARA: Aynı iade adedi için iki bekleyen geri ödeme** (biri WithdrawalId, biri ReturnId). Biri işlenince öteki "Müşterinin IBAN'ı bekleniyor" diye kalıyor; ana sayfa sayacı 1 bekleyen gösteriyor → çift geri ödeme riski. Müşteri sayfasında yapılan geri ödeme görünmüyor | Panel ↔ `refunds` tablosu |
| 43 | 12 | E-25/E-24 | `/hesap`, `/hesap/yeniden-dogrulama` | E-posta değiştir: şifreyle yeniden doğrulama → yeni adres | "…doğrulanması bekleniyor; bağlantı 2 Aralık'a kadar" | — | Yeniden doğrulama `reauthenticatedOperation` |
| 44 | 12 | E-21/E-28 | `/dogrulama/{key}`, `/geri-al/{key}` | Yeni adresi doğrula → eski adrese gelen "ben yapmadım" ile geri al | Geri alma: oturumlar kapanır, şifre geçersiz, sıfırlama bağlantısı gider | — | Mailpit konu aramasında Türkçe karakter eşleşmiyor (test aracı notu) |
| 45 | 12 | E-23 | `/sifre-sifirlama`, `/sifre-sifirlama/{key}` | Var olmayan adrese istek; bağlantıyla yeni şifre | "Bu adres kayıtlıysa…" (sızdırmıyor); "Şifreniz kuruldu… oturumlar kapatıldı" | — | |
| 46 | 12 | E-25 | `/hesap` → `/hesap/silindi` | Yanlış şifreyle yeniden doğrulama → hata; doğru → hesabı sil | "Şifre hatalı."; silindi sayfası, e-posta | — | |
| 47 | 12 | E-20 | `/kayit` | Misafir alıcı (Mehmet) üye olunca | Misafir siparişi hesabına düştü | — | Gezinmeden hemen sonra JS tıklaması boşa gidiyor: yüklenmeyi bekle |
| 48 | 13 | E-40 | `/panel/uyeler?search=` | Üye görünümü → hesabı sil | Hesap, giriş yolları, bağlı siparişler; silinince açık oturum düşüyor | — | |
| 49 | 13 | E-49/E-30 | `/panel/yonetici-hesaplari`, `/panel/davet/{key}` | Davet → kabul (ad, şifre) → kaldır | Davet son günü, geri çek/yeniden gönder; kaldırma onayı ve tüm yöneticilere bildirim | Kaldırmadan sonra başarı mesajı yok; davet kabulünde yöneticilere bildirim yok (gözlem) | |
| 50 | 13 | E-29 | `/panel/sifre-sifirlama` | Panel şifre sıfırlama | Çalışıyor | — | |
| 51 | 13 | E-50/E-54 | `/panel/hesabim`, `/panel/yeniden-dogrulama`, `/panel/dogrulama/{key}`, `/panel/geri-al/{key}` | Yönetici e-posta değişikliği → doğrula → geri al → şifre sıfırla → giriş | Hepsi çalışıyor | İşlem izinde aynı değişiklik iki kez yazılmış | |
| 52 | 14 | E-51 | `/panel/satis-ozeti` | Son 30 gün | Sayılar ve oranlar, "Değerlendirilemez" açıklaması | — | Geri tarihlenen sipariş pencere dışında kaldı (beklenen) |
| 53 | 14 | E-52 | `/panel/islem-izi` | — | Yönetici işlemleri sırayla | **Değerler teknik: "RefundId: 01a2…; ItemId: …; TransitionCode: S6"** — dükkân sahibi için okunamaz | |
| 54 | 14 | E-53 | `/panel/disa-aktarma` | Sipariş CSV (fetch ile, diske yazılmadan) | 37 sütun, BOM + noktalı virgül (Excel uyumlu) | — | |
| 55 | 15 | E-05 | `/urun/{slug}` | Ürünü arşive al | "Bu ürün artık satılmıyor", fiyatsız | — | |
| 56 | 15 | E-04 | `/urun/isimli-kupa` | Stok 0 | Sayfada ve kartta "Tükendi" | Tükenmiş üründe de "7 iş günü içinde kargoya verilir" yazıyor (gözlem) | |
| 57 | 15 | E-44/OB-08 | `/panel/firma-kimligi-ve-satis` | Satışı geçici kapat → vitrin → yeniden aç | Ürün sayfasında "Satış şu anda kapalı." | Durum satırı "Satış geçici olarak kapatılmadı: Satış geçici olarak kapatıldı" (çelişkili okunuyor) | |
| 58 | 11 | E-31/E-37/E-16 | T3MN87 | Müşteriden IBAN iste → müşteri IBAN girer → panel ikinci geri ödemeyi işler | **PARA HATASI KANITLANDI: aynı cayılan 1 adet için iki geri ödeme (2 × 224,91 TL)**, ikisi de `refund_type = Withdrawal`; müşteriye "Bu ürünün geri ödemesi için IBAN'ınızı girin" soruluyor | `refunds` tablosu |
