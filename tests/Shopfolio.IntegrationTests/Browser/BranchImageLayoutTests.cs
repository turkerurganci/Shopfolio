using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T612 KK16 (390/768/1280 shots of E-41 after P5-3's upload): the branch form's "Görsel" group was held to the thumbnail's 8rem box, so once an image was
/// uploaded its alt-text field, file field and "Görseli yükle" spilled out of the group and under "Kaydet". The group is as wide as the form column and
/// holds all its children; only the thumbnail is limited to 8rem.
/// </summary>
public sealed class BranchImageLayoutTests(BrowserHost host) : BrowserTestBase(host)
{
    // How far the group's children reach past its box (px) and the group's width against the form's.
    private const string GroupProbe = """
        () => {
          const group = document.querySelector('#content-branch-image');
          const box = group.getBoundingClientRect();
          let spill = 0;
          for (const child of group.querySelectorAll('*')) {
            const r = child.getBoundingClientRect();
            if (r.width === 0 && r.height === 0) continue;
            spill = Math.max(spill, r.bottom - box.bottom, r.right - box.right);
          }
          const form = group.closest('form').getBoundingClientRect();
          return JSON.stringify({ spill: Math.round(spill), narrow: box.width < form.width / 2 });
        }
        """;

    [Theory]
    [MemberData(nameof(Ways))]
    public async Task TheBranchImageGroup_HoldsItsFields_AfterAnUpload_T612_KK16(string engine, ScriptPath path)
    {
        await using IBrowserContext context = await Host.ContextAsync(engine, path, Actor.Admin);
        WatchedPage page = await NewPageAsync(context);
        IPage p = page.Page;
        await GoAsync(page, "/panel/kurumsal-icerik/sube/yeni");
        List<string> wrong = [];
        await MeasureAsync(p, "yüklemeden önce", wrong);
        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));

        await p.SetViewportSizeAsync(1280, 800);
        await p.Locator("#content-branch-image-file").SetInputFilesAsync(new FilePayload { Name = "sube.png", MimeType = "image/png", Buffer = BrowserSeed.LargePictureBytes() });
        await NavigateAsync(page, () => p.Locator("#content-branch-image button[type=submit]").ClickAsync(), 60000);
        await MeasureAsync(p, "yüklemeden sonra", wrong);

        Assert.True(await p.Locator("#content-branch-image img").CountAsync() == 1, "Yüklenen görsel grupta yok");
        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    private static async Task MeasureAsync(IPage p, string moment, List<string> wrong)
    {
        foreach (int width in new[] { 390, 768, 1280 })
        {
            await p.SetViewportSizeAsync(width, 800);
            using System.Text.Json.JsonDocument seen = System.Text.Json.JsonDocument.Parse(await p.EvaluateAsync<string>(GroupProbe));
            int spill = seen.RootElement.GetProperty("spill").GetInt32();
            bool narrow = seen.RootElement.GetProperty("narrow").GetBoolean();
            if (spill > 1 || narrow)
            {
                wrong.Add($"{moment}, {width} px: grup dışına taşan {spill} px; dar grup {narrow}");
            }
        }
    }
}
