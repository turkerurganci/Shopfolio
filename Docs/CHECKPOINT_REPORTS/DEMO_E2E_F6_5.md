# Shopfolio — Beşinci uçtan uca demo bulguları (F6)

> **Kaynak:** 2026-12-06 tarihli, boş kurulumdan başlayan beşinci tarayıcı demosu (T611 sonrası main `1d4480b0`); depo dışı iki dosyadan aktarıldı: `demo5-duzeltme-plani.md` (bulgular ve düzeltme planı) ve `demo5-log.md` (56 adımlık gözlem kaydı). Adım numaraları ve bulgu adları kaynaktaki gibi korunur. Ekran görüntüleri (390, 768 ve 1280 px) depoya girmez.
> **Karar:** bulguların T612'ye toplanması K-1669'da, kapsam sınırı (gözlemler) K-1670'te, doğrulama biçimi ve altıncı tam demo yapılmaması K-1671'dedir ([`PRODUCT_DISCOVERY_STATUS.md`](../PRODUCT_DISCOVERY_STATUS.md)); task `11 §5` F6 — T612. Dördüncü demonun kaydı: [`DEMO_E2E_F6_4.md`](DEMO_E2E_F6_4.md).

## Bölüm A — Demo bulguları ve düzeltme planı (`demo5-duzeltme-plani.md`)

Demo: main `1d4480b0` (T611 sonrası), boş kurulumdan 56 adım; kayıt `demo5-log.md`, görüntüler `demo5-ekranlar/` (1280, 768, 390 px).

### 1. Dördüncü demo bulgularının durumu

G1 (yerleşim) ve P4-1…11 **düzeldi** (ekranda denendi, görüntüyle bakıldı). P4-12 doğrulanamadı: yasal metinler görüntü alınmadan yayına
alınmıştı. Görüntüsü alınan hiçbir sayfada 390 px'te yatay taşma yok. İşlev hatası yok: para, stok, durum, e-posta ve dışa aktarma doğru.

### 2. P2 bulgusu

| # | Ekran | Bulgu (adım) |
|---|---|---|
| P5-1 | E-18 | Cayma formunda hiç ürün seçilmeden gönderilince müşteriye **"Items boş olamaz."** çıkıyor: teknik alan adı (41). Beklenen: sade Türkçe, ör. "Cayacağınız en az bir ürünü seçin." Aynı kalıp (alan adı yerine model özelliği) öteki müşteri formlarında da taranır |

### 3. P3 bulguları (küçük)

| # | Ekran | Bulgu (adım) |
|---|---|---|
| P5-2 | E-43 | Logo ve simge yüklenince başarı mesajı yok; görsel görünüyor (10–11). Ürün formunda "Görsel yüklendi" çıkıyor |
| P5-3 | E-41 | Kurumsal içerikte görsel yüklenince başarı mesajı yok (18); ürünle aynı olmalı |
| P5-4 | E-44 | "Satışı yeniden aç" sonrası başarı mesajı yok; yalnız durum rozeti değişiyor (56). "Satışı geçici olarak kapat" bir durum metni gösteriyor |
| P5-5 | E-33 | Hata özeti yayın durumu kutusundan sonra geliyor; formun başında olmalı (16) |
| P5-6 | E-13 | Ödeme adımında hata özeti alan sırasını izlemiyor (31) |
| P5-7 | E-18, E-19 | Hatalar tek tek geliyor: cayma'da önce ürün, sonra IBAN; ayıp talebinde önce açıklama, sonra ürün (41–42). Bütün alan hataları birlikte gösterilmeli |
| P5-8 | E-35 | 1280 px'te "Sabit tutar · 50 TL" hücresinde "50" ile "TL" ayrı satırlara bölünüyor (17); tutar ile birimi bölünmez |
| P5-9 | E-37 | Panelde "Tutar ve ödeme kaydı"nda kupon satırı eksi işaretsiz ("102 TL"); vitrinde "-102 TL" (44) |
| P5-10 | E-37 | Kargosuz kapanan siparişte (dijital + hizmet + fesih; ZYKEQF) "Teslim tarihini düzelt" alanı boş geliyor ve hangi kalemin tarihi olduğu belli değil (37). Kargolu siparişte dolu geliyor (P4-6) |
| P5-11 | E-47 | Panelde yasal metin önizlemesinde listeler madde işaretsiz; vitrinde madde işaretli (G1 ortak parça 6'nın kalanı) |

### 4. Gözlemler (hata değil; kapsam dışı)

Ödenmeyen siparişin ürünü sepette kalır (sepet ödeme onayında boşalır; tasarım) · siparişte geri ödemesi bitmiş IBAN, sonraki ayıp geri ödemesinde
yeniden istenir · stoğa ekleme, ayıbı çözme ve iletişim talebini kapatma işlem izine yazılmaz (işlem izi listesi böyle) · gecikme feshi ve cayma
sunucu onay sayfasıyla, panel işlemleri onay penceresiyle onaylanıyor · panel menüsü kendi içinde kayıyor · e-postalar 20–60 sn gecikmeli.

### 5. Düzeltme planı (F6, sıradaki boş numara T612)

**Sahip yerine karar (önceki demolardaki düzenle aynı): bütün bulgular tek task'ta — T612; onay beklenmez.** Para, stok ve durum kuralına dokunulmaz.
Her düzelen ekran 390, 768 ve 1280 px'te görüntüyle kontrol edilir.

**Sonrası:** İşlev hatası olmadığı ve bulgular küçük olduğu için altıncı tam demo yapılmaz; ana oturum yalnız bu 11 maddenin ekranlarını boş
kurulumdan hedefli dener (görüntüyle). Temizse playbook öğrenim listesi sahiple konuşulur, ardından F6 kapısı.

### 6. Playbook öğrenim adayı

Başarı mesajı ve hata metni kuralları ekran ekran değil, ortak parçadan ölçülmeli: dört demo boyunca her turda birkaç ekranda "mesaj yok" ya da
"teknik metin" çıktı. Aday kural: her POST işleyicisinin sonucu bir bildirim taşır ve müşteriye giden doğrulama metninde model özelliği adı
geçmez — ikisi de mimari testle ölçülür.

## Bölüm B — Demo kaydı (`demo5-log.md`)

Boş kurulumdan aynı hikâye (`demo-plan.md`, adım sırası `demo4-log.md`). "Dördüncü demo" sütunu oradaki bulgunun (G1, P4-1…12)
şimdi düzelip düzelmediğini söyler. Her ekranın görüntüsü `demo5-ekranlar/` altında (1280, 768, 390 px; `araclar/shots.js`).
Tarayıcı penceresi görünmediği için Chrome eklentisinin ekran görüntüsü alınamadı; eylemler sayfa betiğiyle, görüntüler başsız Chrome ile.

| # | Ekran | Eylem | Gözlenen | Dördüncü demo bulgusu → şimdi | Yeni sorun |
|---|---|---|---|---|---|
| 0–3 | terminal, E-29, E-31 | Boş kurulum; yanlış şifre; doğru şifre; panel ana sayfası | "E-posta adresi ya da şifre hatalı."; uyarı + kurulum listesi + 6 sayaç | G1 (E-31) → **düzeldi** | — |
| 4 | E-44 | Önce boş, sonra tüzel kişi tam kaydet | "Kaydedildi" iki kez; telefon "0212 555 00 00" | G1 ortak düğme → **düzeldi**; P4-9 → **düzeldi** | — |
| 5 | E-45 | Geçersiz IBAN → hata; geçerli IBAN | Hata sonrası kutu işaretli; kaydedildi; kutu etiketinin yanında | G1 (onay kutusu) → **düzeldi** | — |
| 7 | E-46 | Kargo 89,90 / 750 / 150; iade adresi | "Kaydedildi"; il listesi beş sütun, kutular adlarının yanında | G1 (boşluk, il kutuları) → **düzeldi** | — |
| 8–9 | E-47 | Aydınlatma ve çerez politikası yayına | Her yayında "Kaydedildi"; satış açıldı | P4-3 (yasal metin) → **düzeldi** | — |
| 10–11 | E-43 | Ad alanında **Enter**; logo, simge, renk | Enter kaydetti ("Kaydedildi"); yardım metni "firma kimliğindeki işletme adı gösterilir: Demo Atölye" | P4-1 (E-43) → **düzeldi**; P4-8 → **düzeldi** | Logo ve simge yüklenince başarı mesajı yok (görsel görünüyor) |
| 12 | E-34 | Seramik, Ev Tekstili; Kupalar, Tabaklar | "Kaydedildi" | — | — |
| 13–16 | E-33 | Yedi ürün; kupa: görsel → Kaydet'siz varyant "Yayına al" → ürün "Yayına al"; taslak tabağın adı boşaltılıp kaydedildi | Görseller kalıyor; ürün formu iki sütun (yayın durumu solda); boş adda aynı ürünün formu, girilenler yerinde, "Ürün adı boş olamaz." | G1 (E-33) → **düzeldi**; P4-2 → **düzeldi** | Hata özeti yayın durumu kutusundan sonra geliyor (sayfanın başında değil) |
| 17 | E-35 | HOSGELDIN10 (%10), INDIRIM50 (50 TL, asgari sepet zorunlu → 500) | "Kaydedildi"; dar sınıfta kart | G1 (kupon tablosu) → **düzeldi** | 1280'de "Sabit tutar · 50 TL" hücresinde "50" ile "TL" ayrı satırlara bölünüyor |
| 18 | E-41 | Hakkımızda, hizmet (ana sayfada, iki ilgili ürün), referans, SSS, şube, duyuru; görsel → Kaydet'siz "Yayına al" | Görsel kalıyor, "Kaydedildi"; yayın rozeti bir kez; form iki sütun | G1 (E-41) → **düzeldi** | Kurumsal içerikte görsel yüklenince başarı mesajı yok (üründe "Görsel yüklendi" çıkıyor) |
| 19 | E-42 | Mağaza öncelikli; Instagram adresi şemasız → hata → tam adres; WhatsApp | Hata metni doğru; "Kaydedildi"; WhatsApp "0532 555 00 00" | — | — |
| 20–26 | E-01, E-03, E-04, E-06, E-08, E-10 | Ziyaretçi: ana sayfa, kategori, ürün, hizmet, iletişim formu (Zeynep), arama "kupa", 404 | Beklendiği gibi; talep panelde açık | G1 (kırıntı yolu, Paylaş, arama başlığı, altbilgi) → **düzeldi** | — |
| 27–33 | E-20…E-26, E-12…E-16 | Ayşe kayıt, doğrulama, giriş, adres; sepet, kupon (Enter), kutusuz onay → hata, ilçe alanında Enter; sipariş 2026-K7S5ZQ (918 TL); misafir Mehmet 2026-5BY8Z7, sonra 2026-ZYKEQF (1.410 TL) | İlk misafir siparişi ikincisiyle kendiliğinden iptal; Enter alanları silmiyor | G1 (sepet, ödeme, teyit, sipariş iki sütun) → **düzeldi**; P4-1 (E-13) → **düzeldi** | Ödeme adımında hata özeti alan sırasını izlemiyor |
| 34–37 | E-36, E-37, e-posta, E-16 | K7S5ZQ: ödendi; kargoya ver (takip "abc" → hata, sonra "YK 123456789"); teslim edildi. ZYKEQF: ödendi (dijital uyarılı onay); misafir sayfasından indir | Her adımda "Kaydedildi"; düzeltme alanları dolu geliyor (kargo, teslim tarihi); indirme hakkı 5 → 4; ödeme onayı e-postası geldi | P4-3 (kargo, teslim) → **düzeldi**; P4-6 → **düzeldi**; G1 (sipariş ayrıntısı iki sütun, düzeltmeler kalemlerden sonra) → **düzeldi** | ZYKEQF'de (kargosuz kapanan sipariş) "Teslim tarihini düzelt" alanı boş geliyor; hangi kalemin tarihi olduğu belli değil |
| 38–40 | E-17, E-37, E-16 | ZYKEQF 31 gün geriye; misafir gecikme feshi (IBAN "TR12 3456" → hata, sonra geçerli; sunucu onay sayfası); iki geri ödeme (300 + 360 TL); hizmeti tamamla; Desen için IBAN iste | "Kaydedildi" hepsinde; stok bir kez artıyor (TABAK-26 17→19, KIRLENT-45 0→1); sipariş "Kargolanmadan kapandı / Kısmen geri ödendi"; 390'da işlem grupları katlanıyor | P4-3 (geri ödeme, tamamlandı) → **düzeldi** | — |
| 41–42 | E-18, E-19, E-16 | Mehmet Desen için IBAN girdi. Ayşe: cayma (seçimsiz → hata; IBAN'sız → hata; yeşil kupa ×1 + IBAN, sunucu onay sayfası); ayıp talebi (boş → hata; ürünsüz → hata; tabak) | "Kaydedildi"; sipariş sayfası "Cayma beyanı 1 adet", iade adresi; ekranlar düzenli (1280/768/390) | G1 (cayma, ayıp, fesih ekranları) → **düzeldi** | (a) Cayma formunda hiç ürün seçilmezse müşteriye **"Items boş olamaz."** çıkıyor (teknik alan adı). (b) Cayma ve ayıp formlarında hatalar tek tek geliyor (önce ürün, sonra IBAN / önce açıklama, sonra ürün) |
| 43 | E-37 | Kupa iadesi: ulaşma tarihi boşken düğme → tarayıcı uyarısı; tarihle teslim al → Stoğa ekle → 225 TL işle | Her adımda "Kaydedildi"; KUPA-YESIL 13→14; müşteri sayfasında kupanın IBAN düzeltme alanı geri ödemeden sonra kalkıyor | P4-3 (iade malı, stok, geri ödeme) → **düzeldi** | — |
| 44 | E-37, E-16 | Ayıplı tabağı teslim al → geri ödeme satırı "IBAN bekleniyor" → IBAN iste → Ayşe IBAN girdi → 162 TL işle; ayıp talebini çöz; ZYKEQF'de 1.000 TL → hata, 150 TL (Desen) → işlendi | "Geri ödenebilecek en çok tutar: 750 TL."; her adımda "Kaydedildi" | P4-3 (çözüldü, tutar bazlı) → **düzeldi** | Panelde "Tutar ve ödeme kaydı"nda kupon satırı eksi işaretsiz ("102 TL"; vitrinde "-102 TL") |
| 45 | E-38, E-39 | Talepler; iletişim talebini kapat | "Talep kapatıldı"; "Bekleyen iş" rozeti kalktı | — | — |
| 46 | E-12, E-04, E-13, E-37 | Ayşe boş sepet; tabak → 2026-AZMZZW (269,90 TL); firma iptali (sebepsiz → tarayıcı uyarısı; "Stokta bulunamadı"); desen paketini iki kez sepete ekle | "Sepetiniz boş."; iptal sonrası "Kaydedildi"; ikinci eklemede "Bu ürün zaten sepetinizde"; ödenmeyen siparişin tabağı sepette kalıyor (tasarım gereği: sepet ödeme onayında boşalır) | P4-10 → **düzeldi** | — |
| 47 | E-25, E-28, e-posta | Ayşe yeniden doğrulama (**Enter** ile); e-posta değişikliği; yeni adresi doğrula; eski adresten geri al | Enter doğrulamayı gönderdi; her adımda açık başarı metni | — | — |
| 48 | e-posta, E-23 | Sıfırlama e-postası; kısa şifre → hata; yeni şifre; giriş | "Şifreniz kuruldu ve hesabınızın bütün oturumları kapatıldı." | — | — |
| 49–50 | E-20, E-25, E-15 | Mehmet kayıt → doğrulama → giriş → misafir siparişi hesapta; hesabı sil; sipariş takibi (yanlış e-posta → hata, doğru → sipariş) | Yeniden doğrulamadan sonra sayfa silme bölümüne kayıyor, "Hesabımı sil" onayı ekranda | P4-7 → **düzeldi** | — |
| 51 | E-49 | Zeynep'i davet et → hesap aç (e-posta salt okunur) → giriş → yönetici olarak kaldır | "Davet gönderildi", "Hesabınız açıldı", onay penceresi, "Yönetici kaldırıldı"; 390'da kart görünümü | — | — |
| 52 | E-50, E-52 | Yönetici e-posta değişikliği (yeniden doğrulama → yeni adresi doğrula); işlem izi | İşlem izinde "İade malını teslim aldı" satırı ürünü ve adedi söylüyor; sütunlar içeriğe göre, e-postalar bölünmüyor | P4-11 → **düzeldi**; G1 (işlem izi sütunları) → **düzeldi** | — |
| 53 | E-51 | Satış özeti (son 30 gün) | Sayılar tutarlı (1 sipariş, 918 TL, ödeme tamamlama 1/3); "Değerlendirilemez" kutuda; özel aralık alanları kapalı | G1 (satış özeti) → **düzeldi** | — |
| 54 | E-53 | Siparişler CSV (sayfa içinden okundu, diske yazılmadı) | 7 kalem satırı, 37 sütun; KDV tutarları doğru (75, 51, 27, 25, 100, 50, 60) | — | — |
| 55 | E-33, E-05 | Kırlent stok 0 → Tükendi; son varyantı arşivle → hata; ürünü arşivle | "Bu, yayındaki ürünün yayında kalan son varyantı…"; vitrinde "Bu ürün artık satılmıyor" | — | — |
| 56 | E-44, E-05 | Satışı geçici kapat (onay penceresi) → ürün sayfasında "Satış şu anda kapalı.", düğme yok → yeniden aç | Beklendiği gibi | — | "Satışı yeniden aç" sonrası başarı mesajı yok (durum rozeti değişiyor) |

**Ayrıca:** Panelde yasal metin önizlemesinde listeler hâlâ madde işaretsiz (vitrinde madde işaretli). P4-12 ("Henüz yayına alınmadı" iki kez) bu turda
doğrulanamadı: yasal metinler görüntü alınmadan yayına alınmıştı; kodda metin tek yerden geliyor.

**Telefon genişliği (390 px):** görüntüsü alınan hiçbir sayfada yatay taşma yok; panel sipariş ayrıntısında işlem grupları katlanıyor.

**Sonuç:** Dördüncü demonun bulguları (G1, P4-1…11) düzeldi; P4-12 doğrulanamadı. İşlev hatası yok. Kalan 11 küçük sorun (en belirgini cayma
formundaki teknik "Items boş olamaz." metni) `demo5-duzeltme-plani.md`'de.
