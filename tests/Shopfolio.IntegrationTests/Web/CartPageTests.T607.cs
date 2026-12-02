using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.Catalog;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Components;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T607 (DEMO_E2E_F6 steps 29, 31, 33): the cart says its change notice once, and says what it is tied to after a bank transfer order (K-1643; 02 3.16.12 stays).</summary>
public sealed partial class CartPageTests
{
    [Fact]
    public async Task TheChangeNotice_IsWrittenOnceOnACartWithSeveralLines_P28()
    {
        (string customerKey, Guid customerId) = await TestSessions.CustomerAsync(_database.Dsn);
        Variant first = await SeedVariantAsync(price: 100m);
        Variant second = await SeedVariantAsync(price: 50m);
        Variant third = await SeedVariantAsync(price: 25m);
        await SeedCartAsync(customerId, null, (first, 1, 100m), (second, 2, 50m), (third, 1, 25m));

        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);
        string html = (await GetAsync(factory, Customer(customerKey))).Html;

        Assert.Equal(3, System.Text.RegularExpressions.Regex.Count(html, "name=\"Quantity\"", System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)));
        Assert.Equal(1, System.Text.RegularExpressions.Regex.Count(html, "data-js=\"change-notice\"", System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)));
        Assert.Equal(1, System.Text.RegularExpressions.Regex.Count(html, System.Text.RegularExpressions.Regex.Escape(ChangeNotice.Text), System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2)));
    }

    [Fact]
    public async Task ACartTiedToAnUnpaidOrder_SaysSo_AndThatANewConfirmationCancelsIt_AndStaysFull_P29()
    {
        (string customerKey, Guid customerId) = await TestSessions.CustomerAsync(_database.Dsn);
        Variant variant = await SeedVariantAsync(price: 100m);
        Guid cartId = await SeedCartAsync(customerId, null, (variant, 1, 100m));
        (Guid orderId, string number, _) = await TestSessions.OrderAsync(_database.Dsn, customerId);
        await using (AppDbContext db = NewContext())
        {
            await db.Orders.Where(o => o.Id == orderId).ExecuteUpdateAsync(o => o.SetProperty(x => x.CartId, cartId), Ct);
        }

        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);
        string html = (await GetAsync(factory, Customer(customerKey))).Html;

        Assert.Contains(CartTexts.LinkedToUnpaidOrders([number]), html, StringComparison.Ordinal);
        Assert.Contains("id=\"cart-total\"", html, StringComparison.Ordinal); // the cart is still full: 02 3.16.12 does not change
    }

    [Fact]
    public async Task ACartWithoutAnUnpaidOrder_HasNoSuchSentence_P29()
    {
        (string customerKey, Guid customerId) = await TestSessions.CustomerAsync(_database.Dsn);
        Variant variant = await SeedVariantAsync(price: 100m);
        await SeedCartAsync(customerId, null, (variant, 1, 100m));

        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);
        string html = (await GetAsync(factory, Customer(customerKey))).Html;

        Assert.DoesNotContain("ödemesi beklenen", html, StringComparison.Ordinal);
    }
}
