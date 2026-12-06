using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T611 fourth validation round, finding 2 (04 2.13.4 "tablo hiçbir sınıfta yatay kaydırılmaz"; 9.20.17, 9.23): with an invitation of a long e-mail address, E-49's invitation table and E-52's trail
/// table scrolled the page sideways at 1024 px (1277 / 1009 and 1102 / 1009) - a cell of the wide class could not break the address. On the wide class's first width and at 1280 px the page does not
/// scroll sideways and no table leaves its container, with and without a script.
/// </summary>
public sealed class WideTableTests(BrowserHost host) : BrowserTestBase(host)
{
    private const string Measure = """
        () => {
          const d = document.documentElement;
          const tables = [...document.querySelectorAll('main table')].map(t => {
            const over = Math.round(t.getBoundingClientRect().right - t.parentElement.getBoundingClientRect().right);
            return (t.id || 'table') + ' ' + over;
          });
          return [d.scrollWidth - d.clientWidth, tables.length, ...tables].join(';');
        }
        """;

    private static int _unique;

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task WithALongEmailAddress_TheInvitationAndTrailTables_DoNotScrollSideways_KK5_E49_E52(string engine, ScriptPath path)
    {
        // A 52-character address: one word a cell has to break.
        string email = $"davet-{Interlocked.Increment(ref _unique)}-{engine[..2]}-{(path == ScriptPath.Scripted ? "s" : "n")}.cok.uzun.eposta.adresi@ornek-alanadi.com.tr";
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;
        await GoAsync(page, "/panel/yonetici-hesaplari");
        await p.Locator("input[name='Input.Email']:not([type=hidden])").FillAsync(email);
        await NavigateAsync(page, () => p.Locator("main form button[type=submit]").First.ClickAsync());

        List<string> wrong = [];
        foreach (int width in new[] { 1024, 1280 })
        {
            await p.SetViewportSizeAsync(width, 800);
            foreach (string screen in new[] { "/panel/yonetici-hesaplari", "/panel/islem-izi" })
            {
                await GoAsync(page, screen);
                string[] seen = (await p.EvaluateAsync<string>(Measure)).Split(';');
                bool listed = screen != "/panel/yonetici-hesaplari" || (await p.Locator("#admin-invitation-list").InnerTextAsync()).Contains(email, StringComparison.Ordinal);
                bool tableOut = seen.Skip(2).Any(t => int.Parse(t.Split(' ')[1], System.Globalization.CultureInfo.InvariantCulture) > 0);
                if (!listed || int.Parse(seen[0], System.Globalization.CultureInfo.InvariantCulture) > 0 || seen[1] == "0" || tableOut)
                {
                    wrong.Add($"{width} px {screen}: davet listede [{listed}], sayfa yatay taşma [{seen[0]} px], tablo sayısı [{seen[1]}], tablo kabını aşan px [{string.Join(", ", seen.Skip(2))}]; beklenen taşma 0");
                }
            }
        }

        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }
}
