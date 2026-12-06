using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T612 P5-8 (KK12; DEMO_E2E_F6_5 step 17): on E-35 at 1280 px "Sabit tutar · 50 TL" laid "50" and "TL" on two lines - the word probe of the wide class measures one word at a time and an
/// amount is two. An amount and its unit stay on one line (04 8.2.4): no amount of the coupon table is laid over two lines at the wide class's widths, and none may be - the space between the
/// number and "TL" is one the line cannot break at.
/// </summary>
public sealed partial class WideTableTests
{
    // Every "number TL" of the main region's table cells: how many lines it is laid over and whether the line may break between the two (an ordinary space in a cell that wraps).
    private const string AmountProbe = """
        () => {
          const faults = [];
          let seen = 0;
          for (const cell of document.querySelectorAll('main table td')) {
            if (cell.getClientRects().length === 0) continue;
            const walker = document.createTreeWalker(cell, NodeFilter.SHOW_TEXT);
            for (let n = walker.nextNode(); n; n = walker.nextNode()) {
              const re = /\d[\d.,]*(\s+)TL/g;
              let m;
              while ((m = re.exec(n.data))) {
                seen++;
                const range = document.createRange();
                range.setStart(n, m.index);
                range.setEnd(n, m.index + m[0].length);
                const tops = [];
                for (const r of range.getClientRects()) {
                  if (r.width >= 1 && !tops.some(t => Math.abs(t - r.top) < 4)) tops.push(r.top);
                }
                const ws = getComputedStyle(n.parentElement).whiteSpace;
                const breakable = /[ \t\n]/.test(m[1]) && !ws.startsWith('nowrap') && !ws.startsWith('pre');
                if (tops.length > 1 || breakable) faults.push(m[0] + (tops.length > 1 ? ' (iki satır)' : ' (bölünebilir)'));
              }
            }
          }
          return JSON.stringify({ seen, faults });
        }
        """;

    private static readonly SemaphoreSlim AmountCouponGate = new(1, 1);

    private static readonly HashSet<string> AmountCouponReady = [];

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task TheCouponTable_NeverSplitsAnAmountFromItsUnit_T612_P58_KK12(string engine, ScriptPath path)
    {
        await SeedAmountCouponAsync();
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;
        List<string> wrong = [];
        foreach ((int width, bool scrollbar) in new[] { (1024, false), (1100, false), (1280, false), (1280, true), (390, false) })
        {
            await p.SetViewportSizeAsync(width, 800);
            await GoAsync(page, "/panel/kuponlar");
            if (scrollbar)
            {
                await p.EvaluateAsync(Scrollbar);
            }

            using System.Text.Json.JsonDocument seen = System.Text.Json.JsonDocument.Parse(await p.EvaluateAsync<string>(AmountProbe));
            if (seen.RootElement.GetProperty("seen").GetInt32() == 0)
            {
                wrong.Add($"{width} px: tabloda tutar yok; ölçü boş");
            }

            string[] faults = [.. seen.RootElement.GetProperty("faults").EnumerateArray().Select(f => f.GetString() ?? string.Empty)];
            if (faults.Length > 0)
            {
                wrong.Add($"{width} px{(scrollbar ? " (kaydırma çubuklu)" : string.Empty)}: {string.Join(" | ", faults.Distinct().Take(6))}");
            }
        }

        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    // A fixed-amount coupon with a minimum basket, once per host: the demo's "Sabit tutar · 50 TL" row. A new record only.
    private async Task SeedAmountCouponAsync()
    {
        await AmountCouponGate.WaitAsync();
        try
        {
            if (!AmountCouponReady.Add(Host.Dsn))
            {
                return;
            }

            await DataRecord.ScalarAsync(
                Host.Dsn,
                "INSERT INTO coupons (id, created_at, code, normalized_code, amount, minimum_basket_amount, start_date, end_date, total_usage_limit, used_count, reserved_count, version) " +
                "VALUES (gen_random_uuid(), now(), 'SABIT50T612', 'SABIT50T612', 50, 1250, DATE '2026-01-01', DATE '2030-12-31', 100, 0, 0, 1); SELECT 1");
        }
        finally
        {
            AmountCouponGate.Release();
        }
    }
}
