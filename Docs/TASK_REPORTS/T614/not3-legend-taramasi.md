# T614 not 3 — "görünür başlık = altındaki legend" taraması

Yöntem: `src/Shopfolio.Web` altında bütün `<legend` kullanımları (`grep -rn "<legend"`, 28 yer) ve her legend'in üstündeki bölüm başlığı (`<h1>`–`<h4>`, `<summary>`, `<caption>`); ayrıca legend metinlerinin (sabitleri dahil) bütün sayfalardaki başlık metinleriyle eşleştirilmesi. Ölçü: aynı metin arka arkaya iki kez görünmez; radyo grubunun erişilebilir adı korunur.

| Yer | Legend | Üstündeki başlık | Sonuç |
|---|---|---|---|
| `Storefront/Checkout.cshtml:131` (ödeme yöntemi) | "Ödeme yöntemi" | `<h2 id="checkout-method">Ödeme yöntemi</h2>` | **İKİLEME — düzeltildi:** legend `u-visually-hidden` (erişilebilir ad korunur, ekranda başlık bir kez) |
| `Storefront/Checkout.cshtml:89` (adres defteri) | "Adres defteriniz" | `<h2>Teslimat adresi</h2>` | farklı metin, değişmedi |
| `Shared/_ConsentBoxes.cshtml:10` (Ödeme/onay) | "Onaylar" | `<h2>Onay</h2>` | farklı metin ("Onay" ≠ "Onaylar"), değişmedi |
| `Orders/_DefectClaimScreen.cshtml:52` | "Sorunlu ürün" | sayfa başlığı farklı | değişmedi |
| `Orders/_WithdrawalScreen.cshtml:37` | "Cayılacak ürünler" | sayfa başlığı farklı | değişmedi |
| `Shared/_GalleryUpload.cshtml:10` | "Görseller (isteğe bağlı)" | hiçbir sayfada kullanılmıyor (partial çağrısı yok) | değişmedi |
| `Panel/Orders.cshtml:32,39,46` | Sipariş durumu / Ödeme durumu / Bekleyen iş ve işaret | `<summary>Arama ve süzgeçler</summary>` | farklı, değişmedi |
| `Panel/Requests.cshtml:30,37` | Tür / Durum | `<summary>Süzgeçler</summary>` | farklı, değişmedi |
| `Panel/SalesSummary.cshtml:29` | "Özel aralık" | `<h1>Satış özeti</h1>` | farklı, değişmedi |
| `Panel/ShippingAndDefaults.cshtml:55` | "Teslimat yapılan iller" | `<h2 id="provinces-heading">Teslimat illeri</h2>` + `<summary>Seçili il: N</summary>` | benzer ama aynı metin değil (üç ayrı söz), değişmedi |
| `Panel/_ContentFormBody.cshtml:127,151,185` | Görsel / Görseller / İlgili ürünler | `<h2>` yalnız geçit başlığı; formda eşit başlık yok | değişmedi |
| `Panel/_OrderDeliveryFields.cshtml:27`, `_OrderDetailCorrections.cshtml:135,193`, `_OrderDetailItemSteps.cshtml:45,88,117` | soru metni / Düzeltilecek geçiş / İptal edilecek kalemler ve adetleri / Cayılan kalemler ve adetleri | `<h2>Kalem işlemleri</h2>` (itemSteps) | farklı, değişmedi |
| `Panel/_ProductFormBody.cshtml:106,130,198,224,244,256` | Kategoriler / Seçenekler / Görseller / Varyant bilgileri / Dijital dosya / İndirim | `<h2>Yayın durumu</h2>`, `<h2>Seçenekler ve varyantlar</h2>` (başka bölümde) | "Seçenekler" ≠ "Seçenekler ve varyantlar"; "Kategoriler" yalnız `Panel/Categories.cshtml` `<h1>` (başka sayfa); değişmedi |

Metin eşleştirmesi: legend metni kümesi { Ödeme yöntemi, Adres defteriniz, Onaylar, Sorunlu ürün, Cayılacak ürünler, Sipariş durumu, Ödeme durumu, Bekleyen iş ve işaret, Tür, Durum, Özel aralık, Teslimat yapılan iller, Görsel, Görseller, İlgili ürünler, Düzeltilecek geçiş, Kategoriler, Seçenekler, Varyant bilgileri, Dijital dosya, İndirim, … } ile `<h1>`–`<h4>` metinleri `grep -rnE "<h[1-4][^>]*>(…)<"` ile karşılaştırıldı: tek eşleşme aynı sayfadaki `Checkout` "Ödeme yöntemi" (düzeltildi); `Panel/Categories` "Kategoriler" ve `_ContentRecordBody` "İlgili ürünler" başka sayfalarda/formda olmayan başlıklardır.

Bulunan ve düzeltilen: **1 yer** (ödeme adımı). Öteki formlarda aynı ikileme yok.
