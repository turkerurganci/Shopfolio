using Microsoft.Playwright;

using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>The closing steps of the flow (T608 continuation 3A): the requests (41), the order export (54), the archived product (55), the sold-out product (56) and the sales switched off and on (57).</summary>
public sealed partial class EndToEndFlowTests
{
    /// <summary>
    /// Step 41: the owner closes the contact request the visitor wrote and opens it again. Step 54: the order export is fetched in the page (nothing is written to disk) - the file starts with the byte order
    /// mark and its columns are cut by semicolons. Steps 55 and 56: a product of its own is published, its stock goes to zero ("Tükendi" on its page), then it is archived ("Bu ürün artık satılmıyor", no
    /// price). Step 57: the sales are closed for a while - the product page says so - and opened again.
    /// </summary>
    private async Task ClosingAsync(FlowRun run)
    {
        IPage p = P(run);
        string today = BrowserSeed.TurkeyToday.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        // Step 41 - the request: closed, opened again.
        await GoToAsync(run.App, run.Page, "/panel/talepler");
        string listText = Flat(await p.Locator("main").InnerTextAsync());
        ILocator rows = p.Locator("main table a[href^='/panel/talepler/']");
        if (await rows.CountAsync() == 0)
        {
            await ObserveAsync("E2E-41", run.Path, run.Engine, run.Page, "talepler listesi", "iletişim talebi listede", $"satır yok; sayfa [{listText[..Math.Min(200, listText.Length)]}]", false);
        }
        else
        {
            await NavigateAsync(run.Page, () => rows.First.ClickAsync());
            string openText = Flat(await p.Locator("main").InnerTextAsync());
            ILocator reply = p.Locator("a.request-detail__reply");
            string replyHref = await reply.CountAsync() > 0 ? await reply.First.GetAttributeAsync("href") ?? string.Empty : "bağlantı yok";
            string replyLabel = await reply.CountAsync() > 0 ? Flat(await reply.First.InnerTextAsync()) : string.Empty;
            await ObserveAsync("E2E-41", run.Path, run.Engine, run.Page, "talep ayrıntısı, cevap bağlantısı (P2-18)", "gönderenin adresine e-posta bağlantısı (konu: talep konusu) \"E-posta ile cevapla\" yazar", $"bağlantı [{replyHref}]; yazı [{replyLabel}]", replyHref.StartsWith("mailto:ayse.musteri%40example.com?subject=", StringComparison.Ordinal) && replyLabel == RequestDetailModel.ReplyLabel);
            string closeErrors = await SaveAsync(run, "section[aria-label='İşlem'] form", "button[type=submit]");
            string closedText = Flat(await p.Locator("main").InnerTextAsync());
            string reopenErrors = await SaveAsync(run, "section[aria-label='İşlem'] form", "button[type=submit]");
            string reopenedText = Flat(await p.Locator("main").InnerTextAsync());
            await ObserveAsync("E2E-41", run.Path, run.Engine, run.Page, "talebi kapat, yeniden aç", "talep kapatılır (\"Talep kapatıldı\"), yeniden açılır (\"Talep yeniden açıldı\"); ham alan adı yok", $"kapatma bildirimi {closedText.Contains("kapatıldı", StringComparison.Ordinal)}; yeniden açma bildirimi {reopenedText.Contains("yeniden açıldı", StringComparison.Ordinal)}; hata [{closeErrors}] [{reopenErrors}]; ham ad {string.Join(",", RawNamesIn(openText + closedText + reopenedText))}", closedText.Contains("kapatıldı", StringComparison.Ordinal) && reopenedText.Contains("yeniden açıldı", StringComparison.Ordinal) && RawNamesIn(openText + closedText + reopenedText).Count == 0);
        }

        // Step 54 - the order export, fetched in the page.
        await GoToAsync(run.App, run.Page, "/panel/disa-aktarma");
        ILocator range = p.Locator("#export-orders form .form-fields input:not([type=hidden])");
        await range.Nth(0).FillAsync(BrowserSeed.TurkeyToday.AddDays(-30).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        await range.Nth(1).FillAsync(today);
        await PaceAsync(run.Page);
        string head = await p.EvaluateAsync<string>("async () => { const form = document.querySelector('#export-orders form'); const r = await fetch(form.action, { method: 'POST', body: new URLSearchParams(new FormData(form)) }); const b = new Uint8Array(await r.arrayBuffer()); const t = new TextDecoder('utf-8', { ignoreBOM: true }).decode(b); return r.status + '|' + r.headers.get('content-type') + '|' + t.charCodeAt(0) + '|' + t.replace(/^\\uFEFF/, '').split('\\n')[0] + '|' + t.split('\\n').length; }");
        string[] parts = head.Split('|');
        int columns = parts.Length > 3 ? parts[3].Split(';').Length : 0;
        await ObserveAsync("E2E-54", run.Path, run.Engine, run.Page, "sipariş dışa aktarma (CSV)", "dosya iner (200), BOM ile başlar, sütunlar noktalı virgülle ayrılır; sipariş satırı vardır", $"durum {parts[0]}; tür {(parts.Length > 1 ? parts[1] : string.Empty)}; ilk karakter kodu {(parts.Length > 2 ? parts[2] : string.Empty)}; sütun {columns}; satır {(parts.Length > 4 ? parts[4] : string.Empty)}", parts[0] == "200" && parts.Length > 4 && parts[2] == "65279" && columns > 10 && int.Parse(parts[4], System.Globalization.CultureInfo.InvariantCulture) > 2);

        // Steps 55 and 56 - a product of its own: sold out, then archived.
        string seramik = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM categories WHERE name = 'Seramik'");
        string id = await NewProductAsync(run, "Arşiv Kupası", "Physical", "120", "5", seramik);
        await PublishProductAsync(run, id);
        string slug = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT slug FROM products WHERE id = @id", ("id", Guid.Parse(id)));
        await GoToAsync(run.App, run.Page, "/urun/" + slug);
        string inStock = Flat(await p.Locator("main").InnerTextAsync());
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        await p.Locator("#product-variant-0-stock").FillAsync("0");
        string stockErrors = await SaveAsync(run, "#product-save", "button[type=submit]:not([formaction])");
        await GoToAsync(run.App, run.Page, "/urun/" + slug);
        string soldOut = Flat(await p.Locator("main").InnerTextAsync());
        const string shipsSentence = "iş günü içinde kargoya verilir";
        await ObserveAsync("E2E-56", run.Path, run.Engine, run.Page, "stok sıfır", "ürün sayfasında \"Tükendi\" yazar; stoklu iken yazan kargo cümlesi tükenmişte yazılmaz (P2-14); ham alan adı yok", $"\"Tükendi\" {soldOut.Contains("Tükendi", StringComparison.Ordinal)}; kargo cümlesi stoklu {inStock.Contains(shipsSentence, StringComparison.Ordinal)}, tükenmiş {soldOut.Contains(shipsSentence, StringComparison.Ordinal)}; hata [{stockErrors}]; ham ad {string.Join(",", RawNamesIn(soldOut))}", soldOut.Contains("Tükendi", StringComparison.Ordinal) && inStock.Contains(shipsSentence, StringComparison.Ordinal) && !soldOut.Contains(shipsSentence, StringComparison.Ordinal) && stockErrors.Length == 0 && RawNamesIn(soldOut).Count == 0);
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + id);
        string archiveErrors = await SaveAsync(run, "form.product-form__move:has(input[name='Input.PublishStatus'][value='Archived'])", "button[type=submit]");
        string status = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT publish_status FROM products WHERE id = @id", ("id", Guid.Parse(id)));
        await GoToAsync(run.App, run.Page, "/urun/" + slug);
        string archived = Flat(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-55", run.Path, run.Engine, run.Page, "ürünü arşive al", "ürün sayfası \"Bu ürün artık satılmıyor\" der, fiyat ve sepete ekle yoktur", $"durum {status}; ileti {archived.Contains("artık satılmıyor", StringComparison.Ordinal)}; sepete ekle düğmesi {await p.Locator("form.buy-form button[type=submit]").CountAsync()}; hata [{archiveErrors}]", status == "Archived" && archived.Contains("artık satılmıyor", StringComparison.Ordinal) && await p.Locator("form.buy-form button[type=submit]").CountAsync() == 0);

        // Step 57 - the sales closed for a while and opened again.
        string sellable = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT slug FROM products WHERE name = 'Tabak'");
        await GoToAsync(run.App, run.Page, "/panel/firma-kimligi-ve-satis");
        await PaceAsync(run.Page);
        await NavigateAsync(run.Page, () => p.Locator("form[action*='handler=SuspendSales'] button[type=submit]").ClickAsync());
        long windows = await p.Locator("dialog.confirm, section.confirm").CountAsync();
        string windowText = windows > 0 ? Flat(await p.Locator("dialog.confirm, section.confirm").First.InnerTextAsync()) : "pencere yok";
        if (windows > 0)
        {
            await PaceAsync(run.Page);
            await NavigateAsync(run.Page, () => p.Locator("form[action*='handler=SuspendSales'] button.confirm__submit, .confirm button.confirm__submit").First.ClickAsync());
        }

        string closeSalesErrors = await ErrorTextAsync(run.Page) + " [onay penceresi: " + windowText + "; adres " + p.Url + "; kayıt " + await DataRecord.ScalarAsync(run.App.Dsn, "SELECT is_sales_temporarily_closed::text FROM company_settings LIMIT 1") + "; pencere sonrası " + await p.Locator("dialog.confirm, section.confirm").CountAsync() + "]";
        string firstRead = Flat(await p.Locator("#sales-state").InnerTextAsync());
        await GoToAsync(run.App, run.Page, "/panel/firma-kimligi-ve-satis");
        string stateClosed = Flat(await p.Locator("#sales-state").InnerTextAsync());
        string dbAfterReload = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT is_sales_temporarily_closed::text || '/' || count(*) OVER () FROM company_settings LIMIT 1");
        string reasonClosed = await p.Locator("#sales-temporary-closure").CountAsync() > 0 ? Flat(await p.Locator("#sales-temporary-closure").InnerTextAsync()) : string.Empty;
        await GoToAsync(run.App, run.Page, "/urun/" + sellable);
        string shop = Flat(await p.Locator("main").InnerTextAsync());
        await GoToAsync(run.App, run.Page, "/panel/firma-kimligi-ve-satis");
        string reopenSalesErrors = string.Empty;
        if (await p.Locator("form[action*='handler=ResumeSales']").CountAsync() == 0)
        {
            reopenSalesErrors = "açma formu yok; durum [" + Flat(await p.Locator("#satis-durumu").InnerTextAsync()) + "] kapatma hatası [" + closeSalesErrors + "]";
        }
        else
        {
            reopenSalesErrors = await SaveAsync(run, "form[action*='handler=ResumeSales']", "button[type=submit]");
        }

        string stateOpen = Flat(await p.Locator("#sales-state").InnerTextAsync());
        await GoToAsync(run.App, run.Page, "/urun/" + sellable);
        long buyable = await p.Locator("form.buy-form button[type=submit]").CountAsync();
        await ObserveAsync("E2E-57", run.Path, run.Engine, run.Page, "satışı geçici kapat, yeniden aç", "kapalıyken ürün sayfası \"Satış şu anda kapalı.\" der; durum satırı kendi kendisiyle çelişmez; açınca satın alma düğmesi döner", $"kapatma yanıtında durum [{firstRead}]; yeniden yüklenince [{stateClosed}] kayıt {dbAfterReload}; neden [{reasonClosed}]; vitrinde ileti {shop.Contains("Satış şu anda kapalı.", StringComparison.Ordinal)}; açık durum [{stateOpen}]; satın alma düğmesi {buyable}; hata [{closeSalesErrors}] [{reopenSalesErrors}]", shop.Contains("Satış şu anda kapalı.", StringComparison.Ordinal) && !stateClosed.Contains("kapatılmadı", StringComparison.Ordinal) && buyable == 1);
    }
}
