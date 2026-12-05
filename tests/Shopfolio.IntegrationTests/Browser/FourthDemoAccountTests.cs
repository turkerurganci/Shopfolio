using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T611 part E, the fourth demo's account screen (<c>DEMO_E2E_F6_4</c>, steps 49-50). P4-7: after the re-authentication of "Hesabı sil" the account screen opened at its head and the deletion's
/// last step stood below the fold. The step is on the screen when the page opens, with and without a script, on the narrow and on the wide class.
/// </summary>
public sealed class FourthDemoAccountTests(BrowserHost host) : BrowserTestBase(host)
{
    private static int _unique;

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task AfterTheReauthentication_TheDeletionStepIsOnTheScreen_P47(string engine, ScriptPath path)
    {
        List<string> wrong = [];
        foreach ((int width, int height) in new[] { (390, 844), (1280, 720) })
        {
            string email = $"p47-{Interlocked.Increment(ref _unique)}-{width}-{engine[..2]}-{(path == ScriptPath.Scripted ? "s" : "n")}@example.com";
            const string typed = "T611-Giris-Sifre-47!";
            await BrowserSeed.NewCustomerWithPasswordAsync(Host.Dsn, email, typed);
            await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Visitor);
            WatchedPage page = await NewPageAsync(context);
            IPage p = page.Page;
            await p.SetViewportSizeAsync(width, height);
            await GoAsync(page, "/giris");
            await p.Locator("[name='Input.Email']").FillAsync(email);
            await p.Locator("[name='Input.Password']").FillAsync(typed);
            await NavigateAsync(page, () => p.Locator("#sign-in-form button[type=submit]").ClickAsync());
            await GoAsync(page, "/hesap");
            await NavigateAsync(page, () => p.Locator("#account-delete-start").ClickAsync());
            await p.Locator("input[type=password]").First.FillAsync(typed);
            await NavigateAsync(page, () => p.Locator("main form button[type=submit]").First.ClickAsync());

            ILocator step = p.Locator("#account-delete .confirm");
            string seen = await step.CountAsync() == 0
                ? "adım yok"
                : await step.EvaluateAsync<bool>("e => { const r = e.getBoundingClientRect(); return r.top >= 0 && r.bottom <= window.innerHeight; }") ? "ekranda" : "ekran dışında";
            if (seen != "ekranda")
            {
                wrong.Add($"{width} px: silme adımı [{seen}], beklenen [ekranda]");
            }
        }

        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }
}
