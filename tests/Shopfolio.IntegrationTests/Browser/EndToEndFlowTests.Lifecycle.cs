using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>The account lifecycle steps of the flow (T608 continuation 3A): the password reset (45), the guest who becomes a member (47) and the member who deletes the account (46).</summary>
public sealed partial class EndToEndFlowTests
{
    private const string MemberEmail = "ayse.musteri@example.com";

    private const string NewMemberPassword = "Yeni-Sifre-2026x";

    private static async Task<string> LinkKeyOfAsync(FlowRun run, string email, string linkType) => run.App.LinkKeys.Derive(Guid.Parse(await DataRecord.ScalarAsync(run.App.Dsn, "SELECT l.id FROM link_records l JOIN customers c ON c.id = l.customer_id WHERE c.email = @e AND l.link_type = @t AND l.used_at IS NULL ORDER BY l.created_at DESC LIMIT 1", ("e", email), ("t", linkType))));

    /// <summary>
    /// Step 45: a request for an address that is not a member answers the same neutral sentence (nothing leaks), the member's request makes a link, the link sets a new password, the sessions close and the new
    /// password signs in. Step 47: the guest of the first order registers with the address of the order and the order is in the new account. Step 46: the member deletes the account - a wrong password at the
    /// re-check is refused, the right one goes on to the confirmation, and the deleted screen answers.
    /// </summary>
    private async Task AccountLifecycleAsync(FlowRun run)
    {
        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage visitor = await NewPageAsync(context);
        FlowRun v = run with { Page = visitor };
        IPage p = P(v);

        // Step 45 - the password reset.
        await GoToAsync(v.App, v.Page, "/sifre-sifirlama");
        await p.Locator("[name='Input.Email']").FillAsync("yok.kimse@example.com");
        await SaveAsync(v, "#reset-request-form", "button.button--primary");
        string unknown = Flat(await p.Locator("#reset-requested").InnerTextAsync());
        await GoToAsync(v.App, v.Page, "/sifre-sifirlama");
        await p.Locator("[name='Input.Email']").FillAsync(MemberEmail);
        await SaveAsync(v, "#reset-request-form", "button.button--primary");
        string known = Flat(await p.Locator("#reset-requested").InnerTextAsync());
        string resetKey = await LinkKeyOfAsync(v, MemberEmail, "PasswordReset");
        await GoToAsync(v.App, v.Page, "/sifre-sifirlama/" + Uri.EscapeDataString(resetKey));
        await p.Locator("[name='Input.NewPassword']").FillAsync(NewMemberPassword);
        string setErrors = await SaveAsync(v, "#reset-set-form", "button.button--primary");
        string done = Flat(await p.Locator("#reset-completed").InnerTextAsync());
        await ObserveAsync("E2E-45", v.Path, v.Engine, v.Page, "şifre sıfırlama: var olmayan adres, sonra üye adresi, bağlantıyla yeni şifre", "iki istek aynı tarafsız cümleyi verir (adres sızmaz); bağlantı yeni şifreyi kurar ve oturumları kapatır", $"tarafsız aynı {unknown == known}; cümle [{known}]; son durum [{done}]; hata [{setErrors}]", unknown == known && unknown.Contains("kayıtlıysa", StringComparison.Ordinal) && done.Contains("Şifreniz kuruldu", StringComparison.Ordinal) && setErrors.Length == 0);

        // Step 47 - the guest of the first order registers with the address of that order.
        const string guestEmail = "mehmet.misafir@example.com";
        await GoToAsync(v.App, v.Page, "/kayit");
        await p.Locator("[name=Name]").FillAsync("Mehmet Misafir");
        await p.Locator("[name=Email]").FillAsync(guestEmail);
        await p.Locator("[name=Password]").FillAsync("Misafir-Sifre-2026");
        await NavigateAsync(v.Page, () => p.Locator("#registration-form button.button--primary").ClickAsync());
        string guestKey = await LinkKeyOfAsync(v, guestEmail, "EmailVerification");
        await GoToAsync(v.App, v.Page, "/dogrulama/" + Uri.EscapeDataString(guestKey));
        await NavigateAsync(v.Page, () => p.Locator("main form button.button--primary").ClickAsync());
        long linked = await DataRecord.CountAsync(v.App.Dsn, "SELECT count(*) FROM orders o JOIN customers c ON c.id = o.customer_id WHERE c.email = @e", ("e", guestEmail));
        long orders = await DataRecord.CountAsync(v.App.Dsn, "SELECT count(*) FROM orders WHERE contact_email = @e", ("e", guestEmail));
        await ObserveAsync("E2E-47", v.Path, v.Engine, v.Page, "misafir alıcı üye olur", "misafirin siparişleri yeni hesaba bağlanır", $"misafir siparişi {orders}; hesaba bağlı {linked}", orders >= 1 && linked == orders);

        // Step 46 - the member deletes the account: the wrong password, then the right one, then the confirmation.
        await GoToAsync(v.App, v.Page, "/giris");
        await p.Locator("[name='Input.Email']").FillAsync(MemberEmail);
        await p.Locator("[name='Input.Password']").FillAsync(NewMemberPassword);
        await NavigateAsync(v.Page, () => p.Locator("form:has([name='Input.Email']) button.button--primary").First.ClickAsync());
        string signedIn = new Uri(p.Url).AbsolutePath;
        await GoToAsync(v.App, v.Page, "/hesap");
        await NavigateAsync(v.Page, () => p.Locator("#account-delete-start").ClickAsync());
        await p.Locator("[name='Input.Password']").FillAsync("yanlis-sifre-1");
        string wrongErrors = await SaveAsync(v, "#reauth-form", "button.button--primary");
        string wrongText = Flat(await p.Locator("main").InnerTextAsync());
        await p.Locator("[name='Input.Password']").FillAsync(NewMemberPassword);
        await SaveAsync(v, "#reauth-form", "button.button--primary");
        string beforeConfirm = new Uri(p.Url).AbsolutePath;
        ILocator confirm = p.Locator("main .confirm form button.button--primary, main dialog[open] form button[type=submit]:not([data-cancel])");
        long confirmButtons = await confirm.CountAsync();
        if (confirmButtons > 0)
        {
            await PaceAsync(v.Page);
            await NavigateAsync(v.Page, () => confirm.First.ClickAsync());
        }

        long remaining = await DataRecord.CountAsync(v.App.Dsn, "SELECT count(*) FROM customers WHERE email = @e", ("e", MemberEmail));
        string deletedText = new Uri(p.Url).AbsolutePath;
        await ObserveAsync("E2E-46", v.Path, v.Engine, v.Page, "hesap silme: yanlış şifre, sonra doğrusu", "yanlış şifre \"Şifre hatalı.\" ile döner; doğrusu onay adımına, onaydan sonra silindi sayfasına gider", $"giriş {signedIn}; yanlış şifrede [{wrongErrors}{(wrongText.Contains("Şifre hatalı.", StringComparison.Ordinal) ? " + sayfada hata" : string.Empty)}]; onay düğmesi {confirmButtons} ({beforeConfirm}); son adres {deletedText}; kalan hesap {remaining}", (wrongErrors + wrongText).Contains("Şifre hatalı.", StringComparison.Ordinal) && deletedText == "/hesap/silindi" && remaining == 0);
    }
}
