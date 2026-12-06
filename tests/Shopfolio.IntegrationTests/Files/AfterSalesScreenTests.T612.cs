using System.Net;

using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Notices;
using Shopfolio.Infrastructure.Routing;
using Shopfolio.Infrastructure.Validation;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Pages.Components;
using Shopfolio.Pages.Orders;

namespace Shopfolio.IntegrationTests.Files;

/// <summary>
/// T612 (P5-1, P5-7; DEMO_E2E_F6_5 steps 41-42): the withdrawal form without a chosen item said "Items boş olamaz." - the list's property name - and the withdrawal and the defect claim
/// showed their field errors one per submission (first the item, then the IBAN; first the description, then the item). Now the empty choice says plain Turkish and every field error
/// of the request comes together (04 7.3.5, 2.3.2).
/// </summary>
public sealed partial class AfterSalesScreenTests
{
    [Fact]
    public async Task TheWithdrawalWithoutAChoiceAndWithoutAnIban_ShowsBothErrorsTogether_InPlainTurkish_P5_1_P5_7()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (_, string key, Guid itemId, _) = await SeedAsync(host, "Shipped", 1);

        using HttpResponseMessage sent = await PostAsync(host, Withdrawal(key), "SubmitWithdrawal", [new("Confirmed", "true")]);

        string html = WebUtility.HtmlDecode(await sent.Content.ReadAsStringAsync(Ct));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sent.StatusCode);
        Assert.Contains("Cayılacak ürünler için en az bir seçim yapın.", html, StringComparison.Ordinal);
        Assert.Contains(FieldMessageCatalog.Build(FieldCodes.FieldRequired, IbanFields.Label, null), html, StringComparison.Ordinal);
        Assert.Contains("2 alanda hata var", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Items boş olamaz.", html, StringComparison.Ordinal);
        Assert.Equal(0, await WithdrawalCountAsync(host, itemId));
    }

    [Fact]
    public async Task TheWithdrawalWithoutAChoiceAndAMalformedIban_ShowsBothErrorsTogether_P5_7()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (_, string key, _, _) = await SeedAsync(host, "Shipped", 1);

        using HttpResponseMessage sent = await PostAsync(host, Withdrawal(key), "SubmitWithdrawal", [new("Iban", "TR00"), new("Confirmed", "true")]);

        string html = WebUtility.HtmlDecode(await sent.Content.ReadAsStringAsync(Ct));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sent.StatusCode);
        Assert.Contains("Cayılacak ürünler için en az bir seçim yapın.", html, StringComparison.Ordinal);
        Assert.Contains(FieldMessageCatalog.Build(FieldCodes.InvalidIban, IbanFields.Label, null), html, StringComparison.Ordinal);
        Assert.Contains("2 alanda hata var", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task WithoutAnIban_TheClosedAndTheChangedQuantityAnswers_StayAsTheyWere_P5_7()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, Guid itemId, _) = await SeedAsync(host, "Shipped", 2);
        (Guid closedId, string closedKey, Guid closedItem, _) = await SeedAsync(host, "Preparing", 2);
        string screen = Withdrawal(key);

        // The IBAN's required rule moved before the closed and changed-quantity checks only for a request with other field errors; a valid choice still meets them first.
        using HttpResponseMessage exceeds = await PostAsync(host, screen, "SubmitWithdrawal", [.. Row(0, itemId, "3", 2), new("Confirmed", "true")]);
        using HttpResponseMessage stale = await PostAsync(host, screen, "SubmitWithdrawal", [.. Row(0, itemId, "1", 1)]);
        using HttpResponseMessage closed = await PostAsync(host, Withdrawal(closedKey), "SubmitWithdrawal", [.. Row(0, closedItem, "1", 2), new("Confirmed", "true")]);

        string exceeded = NoticeParameter.Address(OrderRoutes.AccessPath(key), NoticeCode.QuantityExceedsOpen);
        Assert.Equal((HttpStatusCode.SeeOther, exceeded), (exceeds.StatusCode, exceeds.Headers.Location!.OriginalString));
        Assert.Equal((HttpStatusCode.SeeOther, exceeded), (stale.StatusCode, stale.Headers.Location!.OriginalString));
        Assert.Equal(
            (HttpStatusCode.SeeOther, NoticeParameter.Address(OrderRoutes.AccessPath(closedKey), NoticeCode.OperationClosed)),
            (closed.StatusCode, closed.Headers.Location!.OriginalString));
        Assert.Equal(0, await WithdrawalCountAsync(host, itemId));
        Assert.Equal(0, await WithdrawalCountAsync(host, closedItem));
        await using AppDbContext db = host.NewContext();
        Assert.Equal([OrderStatus.Shipped, OrderStatus.Preparing], [await StatusOfAsync(db, orderId), await StatusOfAsync(db, closedId)]);
    }

    private static async Task<OrderStatus> StatusOfAsync(AppDbContext db, Guid orderId) =>
        await db.Orders.AsNoTracking().Where(o => o.Id == orderId).Select(o => o.OrderStatus).SingleAsync(Ct);

    [Fact]
    public async Task TheDefectClaimWithoutAnItemAndWithoutADescription_ShowsBothErrorsTogether_P5_7()
    {
        await using FileEndpointsHost host = new(_database.Dsn);
        (Guid orderId, string key, Guid[] items) = await SeedOrderAsync(host, 1, 1);
        await ChargeAndShipAsync(host, orderId, 0m);

        using HttpResponseMessage sent = await PostAsync(host, ClaimScreen(key), "SubmitDefectClaim", [new("Description", "  ")]);

        string html = WebUtility.HtmlDecode(await sent.Content.ReadAsStringAsync(Ct));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sent.StatusCode);
        Assert.Contains(FieldMessageCatalog.Build(FieldCodes.FieldRequired, OrderScreenTexts.DefectClaimItemLabel, null), html, StringComparison.Ordinal);
        Assert.Contains(FieldMessageCatalog.Build(FieldCodes.FieldRequired, OrderScreenTexts.DefectClaimDescriptionLabel, null), html, StringComparison.Ordinal);
        Assert.Contains("2 alanda hata var", html, StringComparison.Ordinal);
        await using AppDbContext db = host.NewContext();
        Assert.Equal(0, await db.DefectClaims.CountAsync(c => items.Contains(c.OrderItemId), Ct));
    }
}
