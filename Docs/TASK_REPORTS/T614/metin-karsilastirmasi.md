# T614 görünür metin karşılaştırması (K-1679)

Yöntem: `git diff origin/main...HEAD -- src/Shopfolio.Web` içindeki `.cshtml`/`.cs`/`.css` değişikliklerinin tamamı tarandı; sabit metin (`const string`, metin sözlüğü, Razor düz metni) değişikliği aranıp bulunamadı. Metin testleri (Unit TAM 8520, ilgili Integration sınıfları 228 + yeni 5) yeşil; mevcut hiçbir metin beklentisi değiştirilmedi.

| # | Not | Görünür metin değişimi | Nerede |
|---|---|---|---|
| 1 | 1 | "Stok: 4" etiketi (daha önce yalnız "4") | `PanelTableColumn.ShowsLabel` + `admin.css` `::before` (sütun başlığı "Stok" aynen) |
| 2 | 1 | "Tarih: 5 Aralık 2026, 05:29" (Siparişler) | aynı mekanizma, sütun başlığı "Tarih" |
| 3 | 1 | "Tarih ve saat: 5 Aralık 2026, 05:30" (İşlem izi) | aynı mekanizma, sütun başlığı "Tarih ve saat" |
| 4 | 2 | "Kategoriler" görünür başlığı (daha önce yalnız `aria-label`) | `Pages/Index.cshtml` `<h3 id="home-showcase-categories-title">` |
| 5 | 3 | Ödeme adımında kutu başlığı "Ödeme yöntemi" ekrandan kalktı (erişilebilir ad aynı) | `Pages/Storefront/Checkout.cshtml` legend `u-visually-hidden` |
| 6 | 1 (düzeltme 1) | "Tarih aralığı: 04.12.2026 – 04.01.2027" etiketi (daha önce yalnız tarihler) | `ContentList.cshtml` duyuru kartı, `ContentListModel.DatesLabel` |
| 7 | 1 (düzeltme 1) | "İstek tarihi: 5 Aralık 2026" etiketi (daha önce yalnız tarih) | `_AwaitingCustomerList.cshtml` |

Düzeltme 1: 6 ve 7 yalnız etiket ekler (yeni sabit `ContentListModel.DatesLabel`); "Tarih aralığı" mevcut bir ekran notunda ("tarih aralığının dışında") geçen sözcüktür, "İstek tarihi" iki yeni sözcüktür (not 1 etiketi, K-1679 kapsamı). Ana turda: 1–3'te etiket sözcükleri mevcut sütun başlıklarıdır; 4'teki "Kategoriler" `aria-label` değeriyle aynı sözcüktür; 5 yalnız bir kopyanın gizlenmesidir. Başka hiçbir ekran metni, akış, işleyici, doğrulama, JS davranışı, veri, para/stok/durum kuralı değişmedi (`git diff --stat` yalnız görünüş ve etiket dosyalarını gösterir).
