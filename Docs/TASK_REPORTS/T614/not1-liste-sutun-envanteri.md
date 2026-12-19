# T614 not 1 — panel listeleri liste × sütun envanteri

Ölçü (K-1678): bütün panel listelerinin dar ve orta sınıf kartında **kendini anlatmayan** her hücre (çıplak sayı, tarih, kod) etiketiyle okunur; ad (kaydın bağlantısı), rozet, görsel, para tutarı ve kendi metninde etiketi taşıyan cümle etiketsiz kalabilir. Geniş sınıfta tablo başlığı etiketi taşır; etiket orada çizilmez (değişmedi).

Mekanizma: `PanelTableColumn.ShowsLabel` (birincil sütunun etiketi kartta ve orta sınıf satırında ikincil hücre gibi `Başlık: ` olarak çizilir; `panel-table__cell--labelled`, `admin.css`). Boş etiketli hücre etiket çizmez (`data-empty`).

Not: `_PanelTable` ortak bileşeninin beş kullanıcısı (aşağıdaki ilk beş tablo) ve bileşeni kullanmayıp aynı `panel-table` sınıflarını elle yazan altı tablo tarandı (toplam 11 tablo).

| Liste (sayfa) | Sütun | Birincil mi | Kartta kendini anlatıyor mu | Karar |
|---|---|---|---|---|
| Ürünler (`Products.cshtml.cs`) | Görsel | evet | evet (görsel) | etiketsiz |
| Ürünler | Ürün | evet | evet (ad, kaydın bağlantısı) | etiketsiz |
| Ürünler | Tip | hayır | etiketli (ikincil) | değişmedi |
| Ürünler | Durum | evet | evet (rozet) | etiketsiz |
| Ürünler | Varyant | hayır | etiketli (ikincil) | değişmedi |
| Ürünler | Fiyat | evet | evet (para tutarı, "180 TL") | etiketsiz |
| Ürünler | **Stok** | evet | **hayır (çıplak sayı "4")** | **etiketlendi: "Stok: 4"**; stoksuz (dijital) üründe boş hücre etiket çizmez |
| Siparişler (`Orders.cshtml.cs`) | Sipariş | evet | evet (sipariş numarası = kaydın bağlantısı, kartın başlığı) | etiketsiz |
| Siparişler | **Tarih** | evet | **hayır (çıplak tarih)** | **etiketlendi: "Tarih: 5 Aralık 2026, 05:29"** |
| Siparişler | Alıcı, Kalemler, Ödeme yöntemi | hayır | etiketli | değişmedi |
| Siparişler | Toplam | evet | evet (para tutarı) | etiketsiz |
| Siparişler | Sipariş durumu, Ödeme durumu | evet | evet (rozet) | etiketsiz |
| Siparişler | İşaretler | evet | evet (rozet) | etiketsiz |
| Siparişler | Süre | evet | evet (cümlenin kendisi "Son ödeme günü: …", "Kargoya verme sözü: …") | etiketsiz |
| Talepler (`Requests.cshtml.cs`) | Tür | evet | evet (metin "Ayıp talebi", kaydın bağlantısı) | etiketsiz |
| Talepler | Talep | evet | evet (cümle "Tabak · 1 adet ayıplı") | etiketsiz |
| Talepler | E-posta / sipariş, Açılış tarihi | hayır | etiketli | değişmedi |
| Talepler | Durum, İşaret | evet | evet (rozet) | etiketsiz |
| Kuponlar (`Coupons.cshtml.cs`) | Kod | evet | evet (kod = kaydın bağlantısı, kartın başlığı) | etiketsiz |
| Kuponlar | Tür ve değer | evet | evet (cümle "Sabit tutar · 50 TL") | etiketsiz |
| Kuponlar | Kullanım | evet | evet (cümle "0 kullanıldı · 0 ayrıldı · 100 toplam") | etiketsiz |
| Kuponlar | Hâl | evet | evet (durum sözcüğü "Geçerli") | etiketsiz |
| Kuponlar | Asgari sepet tutarı, Geçerlilik aralığı | hayır | etiketli | değişmedi |
| İşlem izi (`AuditTrail.cshtml.cs`) | **Tarih ve saat** | evet | **hayır (çıplak tarih, kartın ilk satırı)** | **etiketlendi: "Tarih ve saat: 5 Aralık 2026, 05:30"** |
| İşlem izi | Yönetici | evet | evet (ad · e-posta) | etiketsiz |
| İşlem izi | İşlem | evet | evet (cümle "Yayın durumunu değiştirdi") | etiketsiz |
| İşlem izi | Alan, Kayıt, Değerler | hayır | etiketli | değişmedi |
| Üye ayrıntısı → Bağlı siparişler (`Members.cshtml`, elle yazılmış) | Sipariş numarası | evet | evet (kaydın bağlantısı) | etiketsiz |
| Bağlı siparişler | Sipariş tarihi, Toplam | hayır | etiketli | değişmedi |
| Bağlı siparişler | Durum | evet | evet (rozet) | etiketsiz |
| Yönetici hesapları → hesap listesi (`AdminAccounts.cshtml`) | Ad | evet | evet (ad) | etiketsiz |
| Hesap listesi | E-posta | hayır | etiketli | değişmedi |
| Hesap listesi | İşlemler | evet | evet (menü, "İşlemler" kendi etiketi) | etiketsiz |
| Yönetici hesapları → davetler | Davet edilen adres | evet | evet (e-posta adresi) | etiketsiz |
| Davetler | Gönderen, Gönderim tarihi | hayır | etiketli | değişmedi |
| Davetler | Son gün | evet | evet (hücre kendi etiketini `panel-table__cell-label` ile taşır) | değişmedi |
| Davetler | İşaret | evet | evet (rozet) | etiketsiz |
| Davetler | İşlemler | evet | evet (menü) | etiketsiz |
| Satış özeti → en çok satan ürünler (`SalesSummary.cshtml`) | Ürün | evet | evet (ad) | etiketsiz |
| En çok satanlar | Satılan adet, Tutar | hayır | etiketli | değişmedi |
| Satış özeti → ödeme yöntemi dağılımı | Ödeme yöntemi | evet | evet (ad) | etiketsiz |
| Ödeme dağılımı | Sipariş sayısı, Pay | hayır | etiketli | değişmedi |
| Ürün formu → indirimli fiyatlar (`_ProductFormBody.cshtml`) | Varyant | evet | evet (varyant adı) | etiketsiz |
| İndirimli fiyatlar | Fiyat, Referans fiyat, İndirimli fiyat | hayır | etiketli | değişmedi |
| Ürün formu → varyantlar | Varyant | evet | evet (ad) | etiketsiz |
| Varyantlar | Stok kodu, Stok/Kontenjan, Ayrılmış, İşlemler | hayır | etiketli | değişmedi |
| Varyantlar | Fiyat | evet | evet (para tutarı) | etiketsiz |
| Varyantlar | Durum | evet | evet (rozet) | etiketsiz |

Sonuç: ortak bileşenin tablolarında üç birincil sütun kendini anlatmıyordu (Ürünler/Stok, Siparişler/Tarih, İşlem izi/Tarih ve saat); üçü etiketlendi. Elle yazılmış altı tabloda kendini anlatmayan birincil hücre yok (çıplak sayı/tarih/kod olan sütunların hepsi ikincil ve zaten etiketli).

Karar notu: kaydın bağlantısı olan birincil hücre (sipariş numarası, kupon kodu) kartın başlığıdır ve etiketsiz kalır — etiketlenirse başlığın okunuşu bozulur ("Sipariş: 2026-95JHKE"); K-1678 "ad, rozet, görsel ve para tutarı gibi kendini anlatan" sınıfına girer (kod burada kaydın adıdır). Doğrulayıcı farklı okursa bu satır değişir.

## Düzeltme 1 (doğrulama tur 1, Bulgu 1) — sayfa dosyalarından yeniden çıkarılan envanter

Yöntem: yukarıdaki envanter ortak tablo bileşeninden ve `panel-table` sınıfından çıkmıştı; bu tur `src/Shopfolio.Web/Pages/Panel/**/*.cshtml` ve panelin kullandığı `Pages/Shared/*.cshtml` parçaları `grep -E "<ul|<ol|<li|<dl|<table|<tr|<td|foreach"` ile tarandı; kart ya da satır listesi kuran her sayfa tek tek okundu. Ölçü aynı: kendini anlatmayan (çıplak sayı, tarih, kod) hücre etiketli; ad, rozet, görsel, para, kendi sözünde etiketi taşıyan cümle etiketsiz kalır.

| Liste (sayfa / parça) | Hücre | Kartta kendini anlatıyor mu | Karar |
|---|---|---|---|
| Kurumsal içerik → yedi grubun satırları (`ContentList.cshtml`; E-41, `04` 9.13.3, 9.13.17): Hakkımızda, Hizmetlerimiz, Referanslarımız, SSS, Şubeler, Genel sayfalar, Duyuru | Ad (kaydın bağlantısı), yayın rozeti | evet (ad, rozet) | etiketsiz |
| Kurumsal içerik satırları | "Ana sayfada", "Menüde" işareti | evet (kendi sözü) | etiketsiz |
| Kurumsal içerik satırları | "Yayında; ancak tarih aralığının dışında…" notu | evet (cümle) | etiketsiz |
| Kurumsal içerik satırları | "İşlemler — ad" menüsü (Yukarı, Aşağı) | evet (düğme sözü) | etiketsiz |
| Kurumsal içerik → Duyuru satırı | **Tarih aralığı "04.12.2026 – 04.01.2027"** | **hayır (çıplak tarih aralığı)** | **etiketlendi: "Tarih aralığı: 04.12.2026 – 04.01.2027"** (`ContentListModel.DatesLabel`) |
| Kategoriler → ağaç düğümü (`Categories.cshtml`) | Ad; sayım satırı "3 ürün · 2 alt kategori"; "Menüde gizli" notu | evet (ad, birimli cümle, cümle) | etiketsiz |
| Yasal metinler → satırlar (`LegalTexts.cshtml`) | Metin adı; durum sözcüğü | evet (ad, sözcük) | etiketsiz |
| Panel ana sayfa → Bekleyen işler (`_PendingCounters.cshtml`) | Sayı + yanında adı ("1 Ödeme onayı bekleyen") | evet (sayı kendi adıyla bir kartta) | etiketsiz |
| Panel ana sayfa → Kurulum listesi (`Index.cshtml`) | Bağlantı metni | evet (cümle) | etiketsiz |
| Panel ana sayfa → Müşteriden beklenenler (`_AwaitingCustomerList.cshtml`) | Sipariş numarası (bağlantı), kalem adı, "IBAN bekleniyor", sebep, "İade süresi: …" göstergesi | evet (bağlantı, ad, cümle, etiketli gösterge) | etiketsiz |
| Müşteriden beklenenler | **İstek tarihi (çıplak tarih)** | **hayır** | **etiketlendi: "İstek tarihi: 5 Aralık 2026"** (bu listede kart/orta ayrımı yok, satır her genişlikte aynı; ölçü "çıplak tarih" olduğu için aynı biçim) |
| E-posta ulaşmadı listesi (`_UndeliveredEmails.cshtml`) | Bildirim adı; "İlk gönderim: …"; "Gittiği adres: …" | evet (ad, etiketli) | değişmedi |
| Sipariş ayrıntısı → Kalemler (`OrderDetail.cshtml`) | "Adet: …", "Birim fiyat: … · Satır tutarı: …", "Teslim tarihi: …" | evet (hepsi kendi etiketiyle) | değişmedi |
| Sipariş ayrıntısı → Kalem kayıtları (`_ItemRecords.cshtml`) | Kayıt adı + "n adet" + an (örn. "İptal kaydı · 2 adet · 5 Aralık 2026") | evet (an, kaydın adının hemen yanında; kendi birimli adet) | etiketsiz |
| Sipariş ayrıntısı → Ayıp talepleri | "Ayıplı adet: …", "Açılış: …", "İade adresi: …" | evet (etiketli) | değişmedi |
| Sipariş ayrıntısı → Geri ödemeler ve tutarlar (`dl`) | Tarih · tutar · yol cümlesi; "Kalemlerin toplamı" vb. | evet (cümle; `dt`/`dd` çifti) | etiketsiz |
| Talep ayrıntısı, Üye ayrıntısı (`RequestDetail.cshtml`, `Members.cshtml`) | `dt`/`dd` çiftleri | evet (her değer başlığıyla) | etiketsiz |
| Ürün formu → bağlı ürünler ve arama sonuçları (`_ContentFormBody.cshtml`) | Ürün adı, rozet, "Sıra" etiketli kutu, "Çıkar" | evet | etiketsiz |
| Ana sayfa ve menü → menü sayfaları (`HomeAndMenu.cshtml`) | Sayfa adı | evet (ad) | etiketsiz |
| Firma kimliği ve satış → koşullar (`FirmIdentity.cshtml`, `_PanelSalesStatus.cshtml`) | Koşul cümlesi | evet (cümle) | etiketsiz |
| Panel işaretleri (`_PanelMarks.cshtml`) | İşaret metni | evet (kendi sözü) | etiketsiz |
| Dışa aktarma, Kargo ve varsayılanlar, ödeme, ürün varyantı girişi, sipariş formları | form alanları | liste değil; her alanın görünür etiketi var | kapsam dışı |

Tablo sayfaları (11 tablo) yukarıdaki ilk envanterde; bu turda aynı sayfalar `Pages/Panel` dosyalarından yeniden okundu, yeni birincil çıplak hücre bulunmadı. Bu turdaki iki etiketlenen hücre: kurumsal içerik duyurusu tarih aralığı, Müşteriden beklenenler istek tarihi. Görüntü: kurumsal içerik listesi 390/768/1280 (Müşteriden beklenenler yerel çekim verisinde satır içermiyor; etiketi bileşen sayfası Integration testi `TheAwaitingCustomerList_…` doğruluyor).
