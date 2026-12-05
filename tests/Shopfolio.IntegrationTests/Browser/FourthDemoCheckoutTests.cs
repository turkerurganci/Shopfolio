using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T611 part B, the fourth demo's payment step (<c>DEMO_E2E_F6_4</c>, steps 10-11 and 29-33). P4-4: a chosen saved address closes the new address's fields and "Yeni adres" opens them, with and without a
/// script. P4-1 (K-1660): Enter in an address field (or the guest's e-mail) is the confirmation's send - the page answers with the confirmation's refusal, it does not leave for the sign-in page nor
/// apply the coupon; Enter in the coupon's field applies the coupon, with and without a script (without it the confirmation's send applies a code not yet applied, fix round 2).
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

            // Enter in the coupon's field applies the coupon on both ways (without a script the confirmation's send applies a code not yet applied); the sent form's values stay.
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

    /// <summary>
    /// T611 fix round 2 (validation round 1, finding 1; 04 2.7.3.1, 5.13.15; VAL-A342): the coupon's answer keeps what was typed in the step - a member's new address, a guest's e-mail and address -
    /// whether the code is applied by "Uygula", by Enter in the code's field or by the confirmation's send with a code not yet applied (which places no order and applies the code first).
    /// </summary>
    [Theory]
    [MemberData(nameof(Ways))]
    public async Task TheCouponsAnswer_KeepsTheTypedValues_P41(string engine, ScriptPath path)
    {
        string[] ways = path == ScriptPath.Scriptless ? ["Uygula", "Enter", "onay"] : ["Uygula", "Enter"];
        foreach (bool member in new[] { true, false })
        {
            // Every row tries its refused code on a fresh cart: the guest's context has a cart of its own and the member is one of the row's own (one saved address), not the shared listed
            // customer - L-6 counts five refused codes a cart in fifteen minutes, so the rows of one run (three engines, two ways) must not add up on one cart (T611 fix round 3).
            await using IBrowserContext context = member
                ? await Host.ContextAsync(engine, path, memberKey: await BrowserSeed.NewMemberWithAddressAsync(Host.Dsn))
                : await Host.ContextAsync(engine, path);
            WatchedPage page = await NewPageAsync(context);
            IPage p = page.Page;
            await AddToCartAsync(page, Host.Seed.Product("plain").Slug);
            foreach (string way in ways)
            {
                // A refused code is one of L-6's five attempts on the cart (15 minutes): it is tried by "Uygula" only, so a row's cart counts one.
                foreach (string code in way == "Uygula" ? new[] { "YOKBOYLEKOD", Host.Seed.CouponCode } : [Host.Seed.CouponCode])
                {
                    bool valid = code == Host.Seed.CouponCode;
                    string who = member ? "üye" : "misafir";
                    await GoAsync(page, "/odeme");
                    if (member)
                    {
                        if (path == ScriptPath.Scripted)
                        {
                            await NavigateAsync(page, () => p.Locator("label[for=book-new]").ClickAsync());
                        }
                        else
                        {
                            await p.Locator("label[for=book-new]").ClickAsync();
                        }
                    }
                    else
                    {
                        await p.Locator("[name=ContactEmail]").FillAsync("p41-kupon@example.com");
                    }

                    await p.Locator("[name=ShippingRecipientName]").FillAsync("Doğrulama Kişisi");
                    await p.Locator("[name=ShippingDistrict]").FillAsync("Kadıköy");
                    await p.Locator("[name=ShippingAddressLine]").FillAsync("Deneme Sok. 7");
                    ILocator field = p.Locator("input[name=CouponCode]:not([type=hidden])");
                    await field.FillAsync(code);
                    await NavigateAsync(page, () => way switch
                    {
                        "Enter" => field.PressAsync("Enter"),
                        "onay" => p.Locator("section[aria-labelledby=checkout-confirm] button[data-js=submit-once]").ClickAsync(),
                        _ => path == ScriptPath.Scripted ? field.PressAsync("Tab") : p.Locator("button[data-js=apply-coupon]").ClickAsync(),
                    });

                    string at = new Uri(p.Url).AbsolutePath;
                    bool applied = await p.Locator(".coupon__applied").CountAsync() == 1;
                    bool refused = await p.Locator("#coupon-field .message").CountAsync() > 0;
                    string chosen = member ? (await p.Locator("input[name=AddressBookId]:checked").GetAttributeAsync("value") ?? "?") : string.Empty;
                    string email = member ? string.Empty : await p.Locator("[name=ContactEmail]").InputValueAsync();
                    string values = string.Join(" | ", email, chosen, await p.Locator("[name=ShippingRecipientName]").InputValueAsync(), await p.Locator("[name=ShippingDistrict]").InputValueAsync(), await p.Locator("[name=ShippingAddressLine]").InputValueAsync());
                    Expect(
                        $"{who}, {way}, {(valid ? "geçerli" : "geçersiz")} kod",
                        $"/odeme; {(valid ? "kupon uygulandı" : "kupon reddi")}; onay reddi yok; {string.Join(" | ", member ? string.Empty : "p41-kupon@example.com", string.Empty, "Doğrulama Kişisi", "Kadıköy", "Deneme Sok. 7")}",
                        $"{at}; {(applied ? "kupon uygulandı" : refused ? "kupon reddi" : "kupon yok")}; {(await ConsentRefusedAsync(p) ? "onay reddi" : "onay reddi yok")}; {values}");
                }
            }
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
