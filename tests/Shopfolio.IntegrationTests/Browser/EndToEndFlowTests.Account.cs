using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>The account and the management steps of the flow (T608 continuation 2A): the member's address book (28), the owner's sales summary (52) and operation trail (53).</summary>
public sealed partial class EndToEndFlowTests
{
    /// <summary>
    /// Step 28: the member who registered in step 27 signs in and adds an address to the book; the form's fields are filled the way a person fills them and the entry shows in the list with no raw field
    /// name. Steps 52 and 53: the owner opens the sales summary and the operation trail and reads them as the owner does - no raw field name, no technical key (P2: "RefundId: ...; ItemId: ...").
    /// </summary>
    private async Task AccountAndReportsAsync(FlowRun run)
    {
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage member = await NewPageAsync(context);
        FlowRun m = run with { Page = member };
        IPage p = P(m);

        await GoToAsync(m.App, m.Page, "/giris");
        await p.Locator("[name='Input.Email']").FillAsync("ayse.musteri@example.com");
        await p.Locator("[name='Input.Password']").FillAsync("Uzun-Sifre-2026");
        await NavigateAsync(m.Page, () => p.Locator("form:has([name='Input.Email']) button.button--primary").First.ClickAsync());
        string signedIn = new Uri(p.Url).AbsolutePath;

        await GoToAsync(m.App, m.Page, "/hesap/adresler?create=true");
        ILocator inputs = p.Locator("#address-form input[type=text], #address-form input[type=tel], #address-form input:not([type])");
        for (int i = 0; i < await inputs.CountAsync(); i++)
        {
            string name = await inputs.Nth(i).GetAttributeAsync("name") ?? string.Empty;
            string value = name.Contains("Phone", StringComparison.Ordinal) ? "05325551122"
                : name.Contains("District", StringComparison.Ordinal) ? "Çankaya"
                : name.Contains("AddressLine", StringComparison.Ordinal) ? "Atatürk Cad. 5"
                : name.Contains("Recipient", StringComparison.Ordinal) ? "Ayşe Müşteri"
                : "Ev";
            await inputs.Nth(i).FillAsync(value);
        }

        await p.Locator("#address-form textarea").First.FillAsync("Atatürk Cad. 5");
        await PickProvinceAsync(p.Locator("#address-form select").First);
        string addressErrors = await SaveAsync(m, "#address-form", "button.button--primary");
        string book = Flat(await p.Locator("main").InnerTextAsync());
        long entries = await p.Locator("#address-list li").CountAsync();
        await ObserveAsync("E2E-28", m.Path, m.Engine, m.Page, "üye adres defterine adres ekler", "adres kaydedilir ve listede görünür; telefon biçimli; ham alan adı yok", $"giriş sonrası adres {signedIn}; listede kayıt {entries}; hata [{addressErrors}]; ham ad {string.Join(",", RawNamesIn(book))}", entries == 1 && addressErrors.Length == 0 && RawNamesIn(book).Count == 0);

        // Steps 29 and 30 as the member: a quantity the stock does not hold is told on the cart line, the paying step opens with the saved address chosen (P2-7), the coupon of step 17 is applied, then the order is placed.
        await AddLineAsync(m, "Kupa", "1");
        await GoToAsync(m.App, m.Page, "/sepet");
        ILocator quantity = p.Locator("main input[name$='Quantity']:not([type=hidden])").First;
        await quantity.FillAsync("99");
        await PaceAsync(m.Page);
        await NavigateAsync(m.Page, () => quantity.PressAsync("Enter"));
        string memberCart = Flat(await p.Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-29", m.Path, m.Engine, m.Page, "üye sepeti, stoktan fazla adet", $"\"{Shopfolio.Pages.Components.CartTexts.NoStock}\" satırda yazar", $"sepet metni [{memberCart[..Math.Min(200, memberCart.Length)]}]", memberCart.Contains(Shopfolio.Pages.Components.CartTexts.NoStock, StringComparison.Ordinal));
        quantity = p.Locator("main input[name$='Quantity']:not([type=hidden])").First;
        await quantity.FillAsync("1");
        await PaceAsync(m.Page);
        await NavigateAsync(m.Page, () => quantity.PressAsync("Enter"));

        await GoToAsync(m.App, m.Page, "/odeme");
        long chosenBooks = await p.Locator("input[type=radio][name=AddressBookId]:checked").CountAsync();
        string chosenValue = chosenBooks > 0 ? await p.Locator("input[type=radio][name=AddressBookId]:checked").First.GetAttributeAsync("value") ?? string.Empty : string.Empty;
        bool newChosen = await p.Locator("#book-new").CountAsync() > 0 && await p.Locator("#book-new").IsCheckedAsync();
        await ObserveAsync("E2E-30", m.Path, m.Engine, m.Page, "ödeme adımı, kayıtlı adresli üye (P2-7)", "kayıtlı adres seçili gelir; \"Yeni adres\" seçili değildir", $"seçili adres seçeneği {chosenBooks} (değer {(chosenValue.Length > 0 ? "var" : "boş")}); Yeni adres seçili {newChosen}", chosenBooks == 1 && chosenValue.Length > 0 && !newChosen);
        await p.Locator("[name=CouponCode]").FillAsync("HOSGELDIN10");
        await PaceAsync(m.Page);
        await NavigateAsync(m.Page, () => p.Locator("button[formaction*='ApplyCoupon']").ClickAsync());
        string applied = await p.Locator(".coupon__applied").CountAsync() > 0 ? Flat(await p.Locator(".coupon__applied").InnerTextAsync()) : "kupon uygulanmadı";
        await ObserveAsync("E2E-30", m.Path, m.Engine, m.Page, "ödeme adımı, kupon HOSGELDIN10 (adım 30)", "kupon uygulanır; kod ve indirim görünür", $"kupon satırı [{applied}]", applied.Contains("HOSGELDIN10", StringComparison.Ordinal));

        // Step 52 - the sales summary.
        await GoToAsync(run.App, run.Page, "/panel/satis-ozeti");
        string summary = Flat(await P(run).Locator("main").InnerTextAsync());
        run.RawNames.AddRange(RawNamesIn(await ErrorTextAsync(run.Page)));
        await ObserveAsync("E2E-52", run.Path, run.Engine, run.Page, "satış özeti", "sayfa açılır; ham alan adı yok", $"metin {summary.Length} karakter; ham ad {string.Join(",", RawNamesIn(summary))}", summary.Length > 0 && RawNamesIn(summary).Count == 0);

        // Step 53 - the operation trail reads in words (the demo showed "RefundId: ...; ItemId: ...; TransitionCode: S6").
        await GoToAsync(run.App, run.Page, "/panel/islem-izi");
        string trail = Flat(await P(run).Locator("main").InnerTextAsync());
        await ObserveAsync("E2E-53", run.Path, run.Engine, run.Page, "işlem izi (P2: teknik değerler)", "işlem izi okunur; \"RefundId:\", \"ItemId:\", \"TransitionCode:\" gibi teknik anahtar yok", $"metin {trail.Length} karakter; teknik anahtar {string.Join(",", System.Text.RegularExpressions.Regex.Matches(trail, @"\b(?:RefundId|ItemId|TransitionCode|OrderId)\b").Select(x => x.Value).Distinct())}", trail.Length > 0 && !System.Text.RegularExpressions.Regex.IsMatch(trail, @"\b(?:RefundId|ItemId|TransitionCode|OrderId)\b"));

        // T609 (P2-11; DEMO_E2E_F6_2 step 52): the raw-name scan (KK2) runs over the whole trail too - a stored name ("PublishStatus", "BrandName", "Announcement" is one capital only and has its own
        // check), a record's key, a transition code, an amount in the stored "162.00" form; none of them is in the rows. "WhatsApp" is the product's own name on its form.
        List<string> trailRaw = [.. TrailRawValuesIn(trail)];
        run.RawNames.AddRange(trailRaw);
        await ObserveAsync("E2E-53", run.Path, run.Engine, run.Page, "işlem izinde ham ad, kimlik, kod ve tutar (P2-11, ikinci demo adım 52)", "işlem izinde ham alan adı, kayıt adı, GUID, geçiş kodu ve \"0.00\" biçimli tutar yoktur", $"ham değer {string.Join(",", trailRaw)}", trailRaw.Count == 0);
    }
}
