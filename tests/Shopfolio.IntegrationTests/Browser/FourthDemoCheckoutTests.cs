using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T611 part B, the fourth demo's payment step (<c>DEMO_E2E_F6_4</c>, steps 10-11 and 29-33). P4-4: a chosen saved address closes the new address's fields and "Yeni adres" opens them, with and without a
/// script. P4-1 (K-1660): Enter in an address field (or the guest's e-mail) is the confirmation's send - the page answers with the confirmation's refusal, it does not leave for the sign-in page nor
/// apply the coupon; Enter in the coupon's field applies the coupon, with and without a script (the field and "Uygula" are a coupon form's of their own).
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

            // Enter in the coupon's field applies the coupon on both ways (the field is the coupon form's, whose first button is "Uygula"); the sent form's values stay.
            await p.Locator("input[name=CouponCode]:not([type=hidden])").FillAsync(Host.Seed.CouponCode);
            await NavigateAsync(page, () => p.Locator("input[name=CouponCode]:not([type=hidden])").PressAsync("Enter"));
            Expect(
                "üye, kupon alanında Enter",
                "/odeme; kupon uygulandı; onay reddi yok; alıcı Ali Veli",
                $"{new Uri(p.Url).AbsolutePath}; kupon {(await p.Locator(".coupon__applied").CountAsync() == 1 ? "uygulandı" : "uygulanmadı")}; {(await ConsentRefusedAsync(p) ? "onay reddi" : "onay reddi yok")}; alıcı {await p.Locator("[name=ShippingRecipientName]").InputValueAsync()}");
            await NavigateAsync(page, () => p.Locator("#coupon-field button[formaction$=RemoveCoupon]").ClickAsync());
        }

        // The guest: Enter in every one-line field of the step - the e-mail, the address's fields, the coupon's - stays on the step: no field's Enter leaves for the sign-in page or places the order
        // past the confirmation's boxes.
        await using (IBrowserContext guest = await Host.ContextAsync(engine, path))
        {
            WatchedPage page = await NewPageAsync(guest);
            IPage p = page.Page;
            await AddToCartAsync(page, Host.Seed.Product("plain").Slug);
            await GoAsync(page, "/odeme");
            await OpenTheSummaryAsync(p);
            const string lines = "#checkout-form input:not([type=hidden]):not([type=checkbox]):not([type=radio]):visible";
            int count = await p.Locator(lines).CountAsync();
            List<string> names = [];
            for (int i = 0; i < count; i++)
            {
                names.Add(await p.Locator(lines).Nth(i).GetAttributeAsync("name") ?? "?");
            }

            Expect("misafir, Enter denenen alanlar", "e-posta, alıcı, kupon var", names.Contains("ContactEmail") && names.Contains("ShippingRecipientName") && names.Contains("CouponCode") ? "e-posta, alıcı, kupon var" : string.Join(",", names));
            foreach (string name in names)
            {
                await OpenTheSummaryAsync(p);
                await NavigateAsync(page, () => p.Locator($"#checkout-form input[name={name}]:not([type=hidden])").PressAsync("Enter"));
                string at = new Uri(p.Url).AbsolutePath;
                Expect($"misafir, {name} alanında Enter", "/odeme; sipariş yok", $"{at}; {(at.StartsWith("/siparis", StringComparison.Ordinal) ? "sipariş verildi" : "sipariş yok")}");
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

    /// <summary>The summary - the coupon's field in it - is a folded row on the narrow and medium class with the script: it is opened.</summary>
    private static async Task OpenTheSummaryAsync(IPage p)
    {
        if (await p.Locator("[data-js=summary-fold][aria-expanded=false]:visible").CountAsync() == 1)
        {
            await p.Locator("[data-js=summary-fold]").ClickAsync();
        }
    }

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
