using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// The pace of the flow (T608): the product limits the form submissions of one client address to thirty in a minute (09 3.5 table; <c>RateLimit:FormSubmissionsPerMinute</c>), and the demo's owner works
/// at the pace of a person. Every browser context of the flow has an address of its own (<see cref="BrowserHost.ContextAsync"/>), so the submissions of each context are counted, and the flow waits before a
/// press that would fill the context's window - the limit stays what the product says; the test keeps to it instead of closing it.
/// </summary>
public sealed partial class EndToEndFlowTests
{
    /// <summary>The submissions a context may have in the window before the flow waits (the limit is thirty; the window slides in ten-second segments, so the margin is three).</summary>
    private const int PacedSubmissions = 27;

    private static readonly TimeSpan _paceWindow = TimeSpan.FromSeconds(62);

    private static readonly ConditionalWeakTable<IBrowserContext, ConcurrentQueue<DateTime>> _byContext = new();

    private static readonly ConditionalWeakTable<IPage, object> _tracked = new();

    private static ConcurrentQueue<DateTime> PostsOf(IBrowserContext context) => _byContext.GetValue(context, _ => new ConcurrentQueue<DateTime>());

    private static void Track(IPage page)
    {
        if (!_tracked.TryGetValue(page, out _))
        {
            _tracked.Add(page, new object());
            ConcurrentQueue<DateTime> posts = PostsOf(page.Context);
            page.Request += (_, request) =>
            {
                if (string.Equals(request.Method, "POST", StringComparison.OrdinalIgnoreCase))
                {
                    posts.Enqueue(DateTime.UtcNow);
                }
            };
        }
    }

    /// <summary>Waits, when the page's context has had <see cref="PacedSubmissions"/> submissions in the window, until the window has room again.</summary>
    private static async Task PaceAsync(WatchedPage watched)
    {
        IPage page = watched.Page;
        Track(page);
        ConcurrentQueue<DateTime> posts = PostsOf(page.Context);
        while (true)
        {
            DateTime now = DateTime.UtcNow;
            if (posts.Count(t => now - t < _paceWindow) < PacedSubmissions)
            {
                return;
            }

            // The window has room when its oldest submission is older than the window: the page is asked for that moment (a condition the browser polls), not made to sleep for a length of time (D-1704).
            DateTime oldest = posts.Where(t => now - t < _paceWindow).Min();
            long opensAt = new DateTimeOffset(oldest.ToUniversalTime(), TimeSpan.Zero).ToUnixTimeMilliseconds() + (long)_paceWindow.TotalMilliseconds + 100;
            // The wait is asked of a page of a context of its own with the script on: the page of a scriptless run cannot evaluate a condition.
            IBrowser browser = page.Context.Browser ?? throw new InvalidOperationException("The context has no browser.");
            await using IBrowserContext waiting = await browser.NewContextAsync();
            IPage waiter = await waiting.NewPageAsync();
            await waiter.WaitForFunctionAsync("until => Date.now() >= until", opensAt, new PageWaitForFunctionOptions { PollingInterval = 500, Timeout = 90000 });
        }
    }
}
