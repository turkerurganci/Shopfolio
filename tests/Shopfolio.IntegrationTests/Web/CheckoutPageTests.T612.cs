using System.Net;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Storefront;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T612 P5-6 (DEMO_E2E_F6_5 step 31; 04 5.13, 2.3.2): the payment step's error summary listed the wrong fields in the model state's alphabetical order (the boxes and the billing address before
/// the contact); it follows the page's order - the contact, the delivery address, the billing address, the method, the boxes (the shared check of KK11).
/// </summary>
public sealed partial class CheckoutPageTests
{
    [Fact]
    public async Task TheConfirmationWithEmptyFields_ListsTheErrorsInThePagesOrder_P5_6()
    {
        string guest = await SeedGuestCartAsync(ProductType.Physical);
        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        string page = (await GetAsync(factory, GuestCart(guest))).Html;

        using HttpResponseMessage response = await PostAsync(client, "PlaceOrder", [.. Fields(page, guest: true)], GuestCart(guest));
        string html = await BodyOf(response);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        IReadOnlyList<string> ids = ErrorSummaryOrder.AssertAtHeadInFieldOrder(html, null, "id=\"checkout-form\"");
        Assert.Equal(nameof(PlaceOrderInput.ContactEmail), ids[0]);
        Assert.Contains(nameof(PlaceOrderInput.ShippingRecipientName), ids);
        Assert.Equal(0, await ScalarAsync("SELECT count(*) FROM orders"));
    }
}
