using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T611 part B, the fourth demo's payment step (<c>DEMO_E2E_F6_4</c>, steps 10-11 and 29-33). P4-4: a chosen saved address closes the new address's fields and "Yeni adres" opens them, with and without a
/// script. P4-1 (K-1660): Enter in an address field (or the guest's e-mail) is the confirmation's send - the page answers with the confirmation's refusal, it does not leave for the sign-in page nor
/// apply the coupon; with the script Enter in the coupon's field applies the coupon.
/// </summary>
public sealed class FourthDemoCheckoutTests(BrowserHost host) : BrowserTestBase(host)
{
    private readonly List<string> _wrong = [];

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task ASavedAddress_ClosesTheNewAddressFields_AndYeniAdresOpensThem_P44(string engine, ScriptPath path)
    {
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.ListedCustomer);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;
        await AddToCartAsync(page, Host.Seed.Product("plain").Slug);
        await GoAsync(page, "/odeme");
        string chosen = await p.Locator("input[name=AddressBookId]:checked").GetAttributeAsync("value") ?? "yok";
        bool openWithSaved = await p.Locator("[name=ShippingRecipientName]").IsVisibleAsync();
        Expect("kayıtlı adres seçili", "seçili kayıtlı; alanlar kapalı", $"seçili {(chosen.Length > 0 ? "kayıtlı" : "yeni")}; alanlar {(openWithSaved ? "açık" : "kapalı")}");

        // "Yeni adres": with the script the choice sends the form (the summary is recalculated), without it the page stays; the fields open either way.
        if (path == ScriptPath.Scripted)
        {
            await NavigateAsync(page, () => p.Locator("label[for=book-new]").ClickAsync());
        }
        else
        {
            await p.Locator("label[for=book-new]").ClickAsync();
        }

        bool openWithNew = await p.Locator("[name=ShippingRecipientName]").IsVisibleAsync();
        Expect("\"Yeni adres\" seçildi", "alanlar açık", $"alanlar {(openWithNew ? "açık" : "kapalı")}");
        Assert.True(_wrong.Count == 0, string.Join(Environment.NewLine, _wrong));
    }

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task EnterInAnAddressField_IsTheConfirmationsSend_AndInTheCouponFieldItApplies_P41(string engine, ScriptPath path)
    {
        // The member: Enter in the new address's recipient field.
        await using (IBrowserContext context = await Host.ContextAsync(engine, path, Actor.ListedCustomer))
        {
            WatchedPage page = await NewPageAsync(context);
            IPage p = page.Page;
            await AddToCartAsync(page, Host.Seed.Product("plain").Slug);
            await GoAsync(page, "/odeme");
            if (path == ScriptPath.Scripted)
            {
                await NavigateAsync(page, () => p.Locator("label[for=book-new]").ClickAsync());
            }
            else
            {
                await p.Locator("label[for=book-new]").ClickAsync();
            }

            await p.Locator("[name=ShippingRecipientName]").FillAsync("Ali Veli");
            await NavigateAsync(page, () => p.Locator("[name=ShippingRecipientName]").PressAsync("Enter"));
            Expect("üye, alıcı alanında Enter", "/odeme; onay reddi", $"{new Uri(p.Url).AbsolutePath}; {(await ConsentRefusedAsync(p) ? "onay reddi" : "onay reddi yok")}");

            if (path == ScriptPath.Scripted)
            {
                await p.Locator("input[name=CouponCode]:not([type=hidden])").FillAsync(Host.Seed.CouponCode);
                await NavigateAsync(page, () => p.Locator("input[name=CouponCode]:not([type=hidden])").PressAsync("Enter"));
                Expect("üye, kupon alanında Enter", "kupon uygulandı; onay reddi yok", $"kupon {(await p.Locator(".coupon__applied").CountAsync() == 1 ? "uygulandı" : "uygulanmadı")}; {(await ConsentRefusedAsync(p) ? "onay reddi" : "onay reddi yok")}");
                await NavigateAsync(page, () => p.Locator("#coupon-field button[formaction$=RemoveCoupon]").ClickAsync());
            }
        }

        // The guest: Enter in the e-mail field does not leave for the sign-in page.
        await using (IBrowserContext guest = await Host.ContextAsync(engine, path))
        {
            WatchedPage page = await NewPageAsync(guest);
            IPage p = page.Page;
            await AddToCartAsync(page, Host.Seed.Product("plain").Slug);
            await GoAsync(page, "/odeme");
            await p.Locator("[name=ContactEmail]").FillAsync($"p41-{engine}-{path}@example.com".ToLowerInvariant());
            await NavigateAsync(page, () => p.Locator("[name=ContactEmail]").PressAsync("Enter"));
            Expect("misafir, e-posta alanında Enter", "/odeme; onay reddi", $"{new Uri(p.Url).AbsolutePath}; {(await ConsentRefusedAsync(p) ? "onay reddi" : "onay reddi yok")}");
        }

        Assert.True(_wrong.Count == 0, string.Join(Environment.NewLine, _wrong));
    }

    /// <summary>The confirmation's refusal: the boxes that must be ticked are marked invalid (the send was "Siparişi onayla"'s).</summary>
    private static async Task<bool> ConsentRefusedAsync(IPage p) => await p.Locator(".consents input[type=checkbox][aria-invalid=true]").CountAsync() > 0;

    private async Task AddToCartAsync(WatchedPage page, string slug)
    {
        await GoAsync(page, $"/urun/{slug}");
        await NavigateAsync(page, () => page.Page.Locator("form.buy-form button[type=submit]").First.ClickAsync());
    }

    private void Expect(string step, string expected, string observed)
    {
        if (expected != observed)
        {
            _wrong.Add($"{step}: beklenen [{expected}], görülen [{observed}]");
        }
    }
}
