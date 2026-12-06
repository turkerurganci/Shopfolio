using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T611 fourth validation round, finding 2 (04 2.13.4 "tablo hiçbir sınıfta yatay kaydırılmaz"; 9.20.17, 9.23): with an invitation of a long e-mail address, E-49's invitation table and E-52's trail
/// table scrolled the page sideways at 1024 px (1277 / 1009 and 1102 / 1009) - a cell of the wide class could not break the address. On the wide class's first width and at 1280 px the page does not
/// scroll sideways and no table leaves its container, with and without a script.
/// T611 fifth validation round, finding 1 (demo §2 item 4): the cure of the fourth broke short words, codes and titles letter by letter ("Va/ry/an/t", "HOSGELDIN1/0", "Öde/me", "2026-8VQMMX"); the
/// panel's tables are measured with long data at three widths of the wide class for both: no sideways scroll and no word split over two lines outside a long-text cell.
/// </summary>
public sealed partial class WideTableTests(BrowserHost host) : BrowserTestBase(host)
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

    // Every table of the main region: how far it passes its holder, its display, and the words of its cells and titles laid over more than one line - a long-text cell (an e-mail address, a
    // name, a free text) may break, nothing else; a row menu's label standing under its marker counts too. A text the layout hides (the narrow class's head, a reader-only label) is skipped.
    // With everyCell, long-text cells are measured too and only a word of more than 30 characters may break (T611 fix 7).
    private const string WordProbe = """
        (everyCell) => {
          const d = document.documentElement;
          const lines = (range) => {
            const tops = [];
            for (const r of range.getClientRects()) {
              if (r.width < 1) continue;
              if (!tops.some(t => Math.abs(t - r.top) < 4)) tops.push(r.top);
            }
            return tops.length;
          };
          const hidden = (el) => {
            for (let e = el; e && e !== document.body; e = e.parentElement) {
              const s = getComputedStyle(e);
              if (s.position === 'absolute' && (s.clipPath !== 'none' || parseFloat(s.width) <= 1)) return true;
            }
            return !el.checkVisibility();
          };
          const tables = [...document.querySelectorAll('main table')].map(t => {
            const over = Math.round(t.getBoundingClientRect().right - t.parentElement.getBoundingClientRect().right);
            const broken = [];
            for (const cell of t.querySelectorAll('th, td')) {
              if ((!everyCell && cell.matches('td.panel-table__cell--long-text')) || cell.getClientRects().length === 0) continue;
              const walker = document.createTreeWalker(cell, NodeFilter.SHOW_TEXT);
              for (let n = walker.nextNode(); n; n = walker.nextNode()) {
                if (hidden(n.parentElement)) continue;
                const re = /\S+/g;
                let m;
                while ((m = re.exec(n.data))) {
                  const range = document.createRange();
                  range.setStart(n, m.index);
                  range.setEnd(n, m.index + m[0].length);
                  if (lines(range) > 1 && (!everyCell || m[0].length <= 30)) broken.push(m[0]);
                }
              }
            }
            for (const s of t.querySelectorAll('summary')) {
              const text = [...s.childNodes].find(c => c.nodeType === 3 && c.data.trim());
              if (!text || hidden(s)) continue;
              const range = document.createRange();
              range.selectNodeContents(text);
              const lh = parseFloat(getComputedStyle(s).lineHeight) || 20;
              if (range.getBoundingClientRect().top - s.getBoundingClientRect().top > lh * 0.6) broken.push('[menü ' + text.data.trim() + ']');
            }
            const row = t.querySelector('tbody tr');
            return { name: t.id || t.className, over, display: row ? getComputedStyle(row).display : 'none', broken };
          });
          return JSON.stringify({ scroll: d.scrollWidth - d.clientWidth, client: d.clientWidth, tables });
        }
        """;

    // The date and time cells of the main region's tables (T611 fix 7c): a cell that holds nothing but moments (a date, a date and a time, a range of dates) is laid over at most two lines per moment
    // and no date ("5 Aralık 2026") and no time ("05:29") splits over two lines.
    private const string MomentProbe = """
        () => {
          const lines = (range) => {
            const tops = [];
            for (const r of range.getClientRects()) {
              if (r.width < 1) continue;
              if (!tops.some(t => Math.abs(t - r.top) < 4)) tops.push(r.top);
            }
            return tops.length;
          };
          const dateRe = /\d{1,2} \p{L}+ \d{4}/gu;
          const timeRe = /\d{2}:\d{2}/g;
          const faults = [];
          let seen = 0;
          for (const cell of document.querySelectorAll('main td')) {
            const text = cell.textContent.trim();
            const rest = text.replace(dateRe, '').replace(timeRe, '').replace(/son \p{L}+|[,\s–·-]/gu, '');
            const dates = (text.match(dateRe) || []).length;
            const times = (text.match(timeRe) || []).length;
            if (rest.length > 0 || dates === 0 || cell.getClientRects().length === 0 || !cell.checkVisibility()) continue;
            seen++;
            const whole = document.createRange();
            whole.selectNodeContents(cell);
            const allowed = 2 * Math.max(1, times);
            const count = lines(whole);
            if (count > allowed) faults.push(text + ' [' + count + ' satır, en çok ' + allowed + ']');
            const walker = document.createTreeWalker(cell, NodeFilter.SHOW_TEXT);
            for (let n = walker.nextNode(); n; n = walker.nextNode()) {
              for (const re of [dateRe, timeRe]) {
                re.lastIndex = 0;
                let m;
                while ((m = re.exec(n.data))) {
                  const range = document.createRange();
                  range.setStart(n, m.index);
                  range.setEnd(n, m.index + m[0].length);
                  if (lines(range) > 1) faults.push(text + ' [bölünen parça: ' + m[0] + ']');
                }
              }
            }
          }
          return JSON.stringify({ seen, faults });
        }
        """;

    private const string Scrollbar = "() => { const s = document.createElement('style'); s.textContent = 'html{overflow-y:scroll} ::-webkit-scrollbar{width:17px}'; document.head.append(s); return 1; }";

    // The long value each screen of the long data shows on its first page (the measure is worth nothing on a list that does not show it).
    private static readonly Dictionary<string, string> LongValues = new()
    {
        ["/panel/kuponlar"] = "YILBASIKAMPANYASIOZELINDIRIMKODU2026",
        ["/panel/siparisler"] = "cok.uzun.bir.siparis.eposta.adresi@ornek-alanadi.com.tr",
        ["/panel/talepler"] = "Velihan Abdurrahmangazi Kahramanmaraşlıoğulları",
    };

    private static readonly SemaphoreSlim LongDataGate = new(1, 1);

    private static readonly HashSet<string> LongDataReady = [];

    // An ordinary contact address of 26 characters (the demo's "mehmet.misafir@example.com").
    private const string OrdinaryEmail = "mehmet.misafir@example.com";

    private static readonly Dictionary<string, SeededOrder> OrdinaryDataReady = [];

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

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task WithLongData_ThePanelTables_NeitherScrollSideways_NorSplitAShortWord_AndAreCardsAt390_KK5_KK17_KK19_KK20(string engine, ScriptPath path)
    {
        await SeedLongDataAsync();
        string invitation = $"davet-{Interlocked.Increment(ref _unique)}-{engine[..2]}-{(path == ScriptPath.Scripted ? "s" : "n")}.genis.tablo.eposta.adresi@ornek-alanadi.com.tr";
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;
        await GoAsync(page, "/panel/yonetici-hesaplari");
        await p.Locator("input[name='Input.Email']:not([type=hidden])").FillAsync(invitation);
        await NavigateAsync(page, () => p.Locator("main form button[type=submit]").First.ClickAsync());

        string[] screens =
        [
            "/panel/urunler/" + Host.Seed.Product("variants").ProductId.ToString("D"), // E-33
            "/panel/kuponlar", // E-35
            "/panel/siparisler", // E-36
            "/panel/talepler", // E-38
            "/panel/yonetici-hesaplari", // E-49
            "/panel/islem-izi", // E-52
        ];
        List<string> wrong = [];
        await MeasureAsync(page, screens, wrong);

        await using IBrowserContext member = await Host.ContextAsync(engine, path, Actor.ListedCustomer);
        await MeasureAsync(await NewPageAsync(member), ["/hesap/siparisler"], wrong); // E-27

        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    // T611 sixth validation round, finding 1 (demo §2 item 4, step 52): the long-text cells broke ordinary values between two letters ("iban.iste@exam/ple.com", "sahip@example.c/om",
    // "Sipariş 2026-/8VQMMX") and the measure skipped those cells. With ordinary data - the seed and values of up to 30 characters - no word of up to 30 characters splits in ANY cell, long-text cells
    // included, at the wide class's widths (E-36 at 1280 also with a scroll bar), and nothing scrolls sideways (K-1665 (4), (7)).
    [Theory]
    [MemberData(nameof(Ways))]
    public async Task WithOrdinaryData_NoWordOfUpTo30Characters_SplitsInAnyCell_LongTextCellsIncluded_KK5_KK19_KK20(string engine, ScriptPath path)
    {
        SeededOrder order = await SeedOrdinaryDataAsync();
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;

        // An operation of the admin's own, so the trail shows the admin's name and address (E-52's "Yönetici" column).
        await GoAsync(page, "/panel/yonetici-hesaplari");
        await p.Locator("input[name='Input.Email']:not([type=hidden])").FillAsync($"davet{Interlocked.Increment(ref _unique)}{engine[..2]}{(path == ScriptPath.Scripted ? "s" : "n")}@example.com");
        await NavigateAsync(page, () => p.Locator("main form button[type=submit]").First.ClickAsync());

        (string Screen, string Shown)[] screens =
        [
            ("/panel/urunler/" + Host.Seed.Product("variants").ProductId.ToString("D"), string.Empty), // E-33
            ("/panel/kuponlar", string.Empty), // E-35
            ("/panel/siparisler", OrdinaryEmail), // E-36
            ("/panel/talepler", "Sipariş " + order.Number), // E-38
            ("/panel/yonetici-hesaplari", string.Empty), // E-49
            ("/panel/islem-izi", "@"), // E-52
        ];
        List<string> wrong = [];
        foreach ((int width, bool scrollbar) in new[] { (1024, false), (1100, false), (1280, false), (1280, true) })
        {
            await p.SetViewportSizeAsync(width, 800);
            foreach ((string screen, string shown) in screens)
            {
                await GoAsync(page, screen);
                if (scrollbar)
                {
                    await p.EvaluateAsync(Scrollbar);
                }

                List<string> faults = [];
                if (shown.Length > 0 && !(await p.Locator("main table").First.InnerTextAsync()).Contains(shown, StringComparison.Ordinal))
                {
                    faults.Add($"olağan değer listede yok [{shown}]");
                }

                using System.Text.Json.JsonDocument seen = System.Text.Json.JsonDocument.Parse(await p.EvaluateAsync<string>(WordProbe, true));
                int scroll = seen.RootElement.GetProperty("scroll").GetInt32();
                if (scroll > 0)
                {
                    faults.Add($"sayfa yatay taşma {scroll} px");
                }

                foreach (System.Text.Json.JsonElement table in seen.RootElement.GetProperty("tables").EnumerateArray())
                {
                    string name = table.GetProperty("name").GetString() ?? "table";
                    int over = table.GetProperty("over").GetInt32();
                    string[] broken = [.. table.GetProperty("broken").EnumerateArray().Select(b => b.GetString() ?? string.Empty)];
                    if (over > 0)
                    {
                        faults.Add($"{name} kabını {over} px aşıyor");
                    }

                    if (broken.Length > 0)
                    {
                        faults.Add($"{name} iki satıra bölünen ≤ 30 karakterlik sözcük [{string.Join(" | ", broken.Take(8))}]");
                    }
                }

                if (faults.Count > 0)
                {
                    wrong.Add($"{width} px{(scrollbar ? " (kaydırma çubuklu)" : string.Empty)} {screen}: {string.Join("; ", faults)}");
                }
            }
        }

        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    // T611 fix 7c (the previous worker's warning 3): E-36's "Tarih" column at 1440 laid "5 Aralık 2026, 05:29" over four lines. A cell of moments is at most two lines - the date and the time are two
    // one-line parts the line may break between - and no part splits, at the wide class's widths (1280 also with a scroll bar) and at 1440, in every panel table that holds a moment.
    [Theory]
    [MemberData(nameof(Ways))]
    public async Task WithOrdinaryData_ADateAndTimeCell_IsAtMostTwoLines_AndNeitherPartSplits_KK5_KK19_KK20(string engine, ScriptPath path)
    {
        await SeedOrdinaryDataAsync();
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;
        await GoAsync(page, "/panel/yonetici-hesaplari");
        await p.Locator("input[name='Input.Email']:not([type=hidden])").FillAsync($"davet{Interlocked.Increment(ref _unique)}{engine[..2]}{(path == ScriptPath.Scripted ? "m" : "k")}@example.com");
        await NavigateAsync(page, () => p.Locator("main form button[type=submit]").First.ClickAsync());

        string[] screens = ["/panel/kuponlar", "/panel/siparisler", "/panel/talepler", "/panel/yonetici-hesaplari", "/panel/islem-izi"];
        List<string> wrong = [];
        bool anyMoment = false;
        foreach ((int width, bool scrollbar) in new[] { (1024, false), (1100, false), (1280, false), (1280, true), (1440, false), (390, false) })
        {
            await p.SetViewportSizeAsync(width, 800);
            foreach (string screen in screens)
            {
                await GoAsync(page, screen);
                if (scrollbar)
                {
                    await p.EvaluateAsync(Scrollbar);
                }

                using System.Text.Json.JsonDocument seen = System.Text.Json.JsonDocument.Parse(await p.EvaluateAsync<string>(MomentProbe));
                anyMoment |= seen.RootElement.GetProperty("seen").GetInt32() > 0;
                string[] faults = [.. seen.RootElement.GetProperty("faults").EnumerateArray().Select(f => f.GetString() ?? string.Empty)];
                if (faults.Length > 0)
                {
                    wrong.Add($"{width} px{(scrollbar ? " (kaydırma çubuklu)" : string.Empty)} {screen}: {string.Join(" | ", faults.Distinct().Take(6))}");
                }
            }
        }

        Assert.True(anyMoment, "Hiçbir tabloda tarih hücresi bulunamadı; ölçü boş.");
        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    private async Task MeasureAsync(WatchedPage page, string[] screens, List<string> wrong)
    {
        IPage p = page.Page;
        foreach ((int width, bool scrollbar) in new[] { (1024, false), (1100, false), (1280, true), (390, false) })
        {
            await p.SetViewportSizeAsync(width, 800);
            foreach (string screen in screens)
            {
                await GoAsync(page, screen);
                if (scrollbar)
                {
                    await p.EvaluateAsync(Scrollbar);
                }

                using System.Text.Json.JsonDocument seen = System.Text.Json.JsonDocument.Parse(await p.EvaluateAsync<string>(WordProbe));
                int scroll = seen.RootElement.GetProperty("scroll").GetInt32();
                List<string> faults = [];
                if (width == 1024 && LongValues.TryGetValue(screen, out string? value) && !(await p.Locator("main").InnerTextAsync()).Contains(value, StringComparison.Ordinal))
                {
                    faults.Add($"uzun değer listede yok [{value}]");
                }

                if (scroll > 0)
                {
                    faults.Add($"sayfa yatay taşma {scroll} px");
                }

                int count = 0;
                foreach (System.Text.Json.JsonElement table in seen.RootElement.GetProperty("tables").EnumerateArray())
                {
                    count++;
                    string name = table.GetProperty("name").GetString() ?? "table";
                    int over = table.GetProperty("over").GetInt32();
                    string display = table.GetProperty("display").GetString() ?? string.Empty;
                    string[] broken = [.. table.GetProperty("broken").EnumerateArray().Select(b => b.GetString() ?? string.Empty)];
                    if (over > 0)
                    {
                        faults.Add($"{name} kabını {over} px aşıyor");
                    }

                    if (width >= 1024 && broken.Length > 0)
                    {
                        faults.Add($"{name} iki satıra bölünen sözcük [{string.Join(" | ", broken.Take(8))}]");
                    }

                    if (width == 390 && display == "table-row")
                    {
                        faults.Add($"{name} 390 px'te kart değil (satır display {display})");
                    }
                }

                if (count == 0)
                {
                    faults.Add("tablo yok");
                }

                if (faults.Count > 0)
                {
                    wrong.Add($"{width} px{(scrollbar ? " (kaydırma çubuklu)" : string.Empty)} {screen}: {string.Join("; ", faults)}");
                }
            }
        }
    }

    // Long values once per host: an order with a 55-character contact address and an 83-character item name (E-36); a 36-character coupon code (E-35); a contact request of a long name
    // from a 54-character address (E-38). New records only: the seeded ones other tests read stay as they are.
    private async Task SeedLongDataAsync()
    {
        await LongDataGate.WaitAsync();
        try
        {
            if (!LongDataReady.Add(Host.Dsn))
            {
                return;
            }

            (SeededOrder order, _) = await BrowserSeed.NewOrderWithItemsAsync(Host.Dsn, "wide-table", 1);
            await DataRecord.ScalarAsync(
                Host.Dsn,
                "UPDATE orders SET contact_email = @email, normalized_contact_email = @email WHERE id = @id; UPDATE order_items SET product_name = @item WHERE order_id = @id; " +
                "INSERT INTO coupons (id, created_at, code, normalized_code, percentage, start_date, end_date, total_usage_limit, used_count, reserved_count, version) VALUES (gen_random_uuid(), now(), @code, @code, 10, DATE '2026-01-01', DATE '2030-12-31', 100, 0, 0, 1); " +
                "INSERT INTO contact_requests (id, created_at, name, email, phone, contact_topic, message, contact_request_status) VALUES (gen_random_uuid(), now(), @name, @contact, NULL, 'GeneralQuestion', 'Uzun adresli talep', 'Open'); SELECT 1",
                ("email", "cok.uzun.bir.siparis.eposta.adresi@ornek-alanadi.com.tr"),
                ("name", "Velihan Abdurrahmangazi Kahramanmaraşlıoğulları"),
                ("item", "Elde Boyanmış Seramik Tabak Kırmızı Lale Desenli Büyük Boy Özel Koleksiyon Serisi"),
                ("code", "YILBASIKAMPANYASIOZELINDIRIMKODU2026"),
                ("contact", "iletisim.formu.uzun.eposta.adresi@ornek-alanadi.com.tr"),
                ("id", order.Id));
        }
        finally
        {
            LongDataGate.Release();
        }
    }

    // Ordinary values once per host, as the demo's data holds them: an order with a 26-character contact address and a defect claim on it (E-38's "Sipariş 2026-…"), and a contact request from
    // an ordinary address (E-38's "E-posta / sipariş"). New records only.
    private async Task<SeededOrder> SeedOrdinaryDataAsync()
    {
        await LongDataGate.WaitAsync();
        try
        {
            if (OrdinaryDataReady.TryGetValue(Host.Dsn, out SeededOrder? ready))
            {
                return ready;
            }

            (SeededOrder order, Guid[] items) = await BrowserSeed.NewOrderWithItemsAsync(Host.Dsn, "ordinary-table", 1);
            await DataRecord.ScalarAsync(
                Host.Dsn,
                "UPDATE orders SET contact_email = @email, normalized_contact_email = @email WHERE id = @id; " +
                "INSERT INTO defect_claims (id, created_at, order_item_id, quantity, description, defect_claim_status, status_history) VALUES (gen_random_uuid(), now(), @item, 1, 'Kusurlu', 'Open', '[]'::jsonb); " +
                "INSERT INTO contact_requests (id, created_at, name, email, phone, contact_topic, message, contact_request_status) VALUES (gen_random_uuid(), now(), 'İban İste', 'iban.iste@example.com', NULL, 'GeneralQuestion', 'Olağan adresli talep', 'Open'); SELECT 1",
                ("email", OrdinaryEmail),
                ("item", items[0]),
                ("id", order.Id));
            OrdinaryDataReady[Host.Dsn] = order;
            return order;
        }
        finally
        {
            LongDataGate.Release();
        }
    }
}
