using System.Net;
using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T607 on the storefront frame (DEMO_E2E_F6 steps 10, 11, 21; K-1649): the brand colour block is the last thing of the head's styles, and the header names the firm's "İşletme adı" until a brand name is entered.</summary>
public sealed partial class StorefrontFrameTests
{
    [Fact]
    public async Task TheBrandColourBlock_ComesAfterEveryStyleSheetOfTheHead_SoTheBrandColourIsNotOverwrittenByTheDefault_P12()
    {
        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = factory.CreateClient();

        (HttpStatusCode status, string html, _) = await GetHtmlAsync(client, "/sss/cerceve-ornegi");

        Assert.Equal(HttpStatusCode.OK, status);
        string head = html[..html.IndexOf("</head>", StringComparison.Ordinal)];
        int block = head.IndexOf("--brand-color:#", StringComparison.Ordinal);
        int lastSheet = head.LastIndexOf("rel=\"stylesheet\"", StringComparison.Ordinal);
        Assert.True(lastSheet > 0 && block > lastSheet, $"the brand block is at {block}, the last style sheet at {lastSheet}");
        Assert.Matches("href=\"/statik/[^\"]*base[^\"]*[.]css\"", head[..block]);
        Assert.Equal(1, Regex.Count(head, "--brand-color:#", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)));
    }

    [Fact]
    public async Task WithoutABrandName_TheHeaderShowsTheBusinessName_AndWithOneTheBrandName_P24()
    {
        await using (AppDbContext db = NewContext())
        {
            await db.Brandings.ExecuteUpdateAsync(b => b.SetProperty(x => x.BrandName, (string?)null), Ct);
            await db.Companies.ExecuteUpdateAsync(c => c.SetProperty(x => x.BusinessName, "Demo Atölye"), Ct);
        }

        await using WebApplicationFactory<Program> factory = Open();
        using HttpClient client = factory.CreateClient();
        (_, string withoutName, _) = await GetHtmlAsync(client, "/sss/cerceve-ornegi");
        Assert.Contains("<span class=\"u-single-line\">Demo Atölye</span>", withoutName, StringComparison.Ordinal);

        await using (AppDbContext db = NewContext())
        {
            await db.Brandings.ExecuteUpdateAsync(b => b.SetProperty(x => x.BrandName, "Örnek Mağaza"), Ct);
        }

        (_, string withName, _) = await GetHtmlAsync(client, "/sss/cerceve-ornegi");
        Assert.Contains("<span class=\"u-single-line\">Örnek Mağaza</span>", withName, StringComparison.Ordinal);
        Assert.DoesNotContain("<span class=\"u-single-line\">Demo Atölye</span>", withName, StringComparison.Ordinal);

        await using (AppDbContext db = NewContext())
        {
            await db.Companies.ExecuteUpdateAsync(c => c.SetProperty(x => x.BusinessName, (string?)null), Ct);
        }
    }
}
