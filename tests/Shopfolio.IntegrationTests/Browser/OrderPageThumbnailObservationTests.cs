using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// The item picture of the customer's order page as the browser lays it out (T607, P1-6; DEMO_E2E_F6 step 31): a thumbnail of the cart line's size, not the page's width. The seeded picture is 600 x 400, so a
/// picture shown at its own size or at the width of the page measures far above the thumbnail's size.
/// </summary>
public sealed class OrderPageThumbnailObservationTests(BrowserHost host) : BrowserTestBase(host)
{
    /// <summary>The thumbnail's side is 4rem = 64 px; the bound leaves room for the root font size of the observed browser.</summary>
    private const double LargestSide = 96;

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task TheItemPictureOfTheOrderPage_IsAThumbnail_NotThePagesWidth_P16(string engine, ScriptPath path)
    {
        string label = $"kalem{engine}{(path == ScriptPath.Scripted ? "b" : "s")}";
        SeededOrder order = await BrowserSeed.NewOrderWithPictureAsync(Host.Dsn, label);

        await using IBrowserContext context = await Host.ContextAsync(engine, path);
        WatchedPage page = await NewPageAsync(context);

        IResponse? response = await GoAsync(page, $"/siparis/erisim/{order.AccessKey}");
        await page.Page.WaitForFunctionAsync("() => { const i = document.querySelector('.order-items__image'); return !!i && i.complete && i.naturalWidth > 0; }");
        double[] size = await page.Page.EvaluateAsync<double[]>("() => { const r = document.querySelector('.order-items__image').getBoundingClientRect(); return [r.width, r.height, document.querySelector('.order-items__image').naturalWidth, document.documentElement.clientWidth]; }");
        bool thumbnail = size[0] is > 0 and <= LargestSide && size[1] is > 0 and <= LargestSide;
        await ObserveAsync(
            "DEMO-31", path, engine, page, "müşteri sipariş sayfası, resimli kalem", $"kalem görseli küçük resimdir (kenarı en çok {LargestSide} px), sayfa genişliğinde değil",
            $"yanıt {response?.Status}; görselin işlenmiş boyutu {size[0]} x {size[1]} px, kendi boyutu {size[2]} px, sayfa genişliği {size[3]} px", response?.Status == 200 && thumbnail);

        Assert.Empty(Failures);
    }
}
