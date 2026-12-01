using Microsoft.Playwright;

using Npgsql;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// The brand colour as the browser computes it (T607, P1-2; DEMO_E2E_F6 steps 11 and 21): the value of <c>--brand-color</c> on the root is the colour the firm set - not the product's default that
/// <c>base.css</c> writes on the same selector - and the filled button that takes the brand colour has it as its background. The firm's colour is set for the observation and put back after it.
/// </summary>
public sealed class BrandColourObservationTests(BrowserHost host) : BrowserTestBase(host)
{
    private const string BrandColour = "#B5452F";

    private const string BrandColourRgb = "rgb(181, 69, 47)";

    private async Task SetBrandColourAsync(string? colour)
    {
        await using NpgsqlConnection connection = new(Host.Dsn);
        await connection.OpenAsync(Ct);
        await using NpgsqlCommand command = new("UPDATE brandings SET brand_color = @colour, version = version + 1", connection);
        command.Parameters.AddWithValue("colour", (object?)colour ?? DBNull.Value);
        await command.ExecuteNonQueryAsync(Ct);
    }

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task TheComputedBrandColour_IsTheFirmsColour_OnTheHomePageAndOnTheFilledButton_P12(string engine, ScriptPath path)
    {
        string label = $"renk{engine}{(path == ScriptPath.Scripted ? "b" : "s")}";
        SeededProduct product = await BrowserSeed.NewShowcaseProductAsync(Host.Dsn, label, new BrowserSeed.ShowcaseSpec());
        await SetBrandColourAsync(BrandColour);
        try
        {
            await using IBrowserContext context = await Host.ContextAsync(engine, path);
            WatchedPage page = await NewPageAsync(context);

            IResponse? response = await GoAsync(page, "/");
            string variable = (await page.Page.EvaluateAsync<string>("() => getComputedStyle(document.documentElement).getPropertyValue('--brand-color')")).Trim();
            await ObserveAsync(
                "DEMO-21", path, engine, page, "ziyaretçi ana sayfası, firmanın marka rengi #B5452F", "kök öğenin hesaplanan --brand-color değeri marka ayarına eşittir",
                $"yanıt {response?.Status}; hesaplanan --brand-color \"{variable}\"", response?.Status == 200 && string.Equals(variable, BrandColour, StringComparison.OrdinalIgnoreCase));

            response = await GoAsync(page, $"/urun/{product.Slug}");
            string background = await page.Page.EvaluateAsync<string>("() => { const b = document.querySelector('main button.button--primary'); return b ? getComputedStyle(b).backgroundColor : ''; }");
            await ObserveAsync(
                "DEMO-21", path, engine, page, "yayında ürünün sayfası, \"Sepete ekle\" düğmesi", "dolu düğmenin hesaplanan arka planı marka rengidir",
                $"yanıt {response?.Status}; düğmenin hesaplanan arka planı \"{background}\"", response?.Status == 200 && background == BrandColourRgb);
        }
        finally
        {
            await SetBrandColourAsync(null);
        }

        Assert.Empty(Failures);
    }
}
