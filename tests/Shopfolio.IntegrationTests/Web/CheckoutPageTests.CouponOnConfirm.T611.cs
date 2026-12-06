using System.Net;
using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Infrastructure;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Pages.Components;
using Shopfolio.Pages.Storefront;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T611 fix round 2 (validation round 1, finding 1; 04 2.7.3.1, 5.13.15; VAL-A342 / WCAG 3.3.7): the coupon's answer keeps what was typed in the step. The code's field and "Uygula" are the step's
/// one form's (a formaction button, as before T611), so without a script "Uygula" sends the fields as typed. Enter in the code's field sends the form's first button, the confirmation's send: the
/// confirmation applies a sent code that the shown summary has not applied - it places no order, judges the code as "Uygula" does and shows the step again with the sent values -, and places the
/// order as before when the code is the applied one.
/// </summary>
public sealed partial class CheckoutPageTests
{
    private const string ConfirmCoupon = "T611K";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TheCodeFieldAndUygula_AreTheStepsOneForms_T611_P41(bool member)
    {
        string html = await StepPageAsync(member);

        Assert.DoesNotContain("coupon-form", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Kept.", html, StringComparison.Ordinal);
        Match field = Regex.Match(html, "<input [^>]*name=\"CouponCode\"[^>]*>", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        Match apply = Regex.Match(html, "<button [^>]*data-js=\"apply-coupon\"[^>]*>", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        Assert.True(field.Success && apply.Success);
        Assert.DoesNotContain(" form=", field.Value, StringComparison.Ordinal);
        Assert.DoesNotContain(" form=", apply.Value, StringComparison.Ordinal);
        Assert.Contains("formaction=\"/odeme?handler=ApplyCoupon\"", apply.Value, StringComparison.Ordinal);
        int formEnd = html.IndexOf("</form>", html.IndexOf("id=\"checkout-form\"", StringComparison.Ordinal), StringComparison.Ordinal);
        Assert.True(field.Index < formEnd && apply.Index < formEnd, "kupon alanı ya da Uygula ödeme formunun dışında");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TheConfirmation_WithACodeNotYetApplied_AppliesIt_KeepsTheTypedValues_AndPlacesNoOrder_T611_P41(bool valid)
    {
        string guest = await SeedGuestCartAsync(ProductType.Physical, price: 100m);
        await SeedCouponAsync(ConfirmCoupon, minimumBasket: null);
        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        string page = (await GetAsync(factory, GuestCart(guest))).Html;

        using HttpResponseMessage response = await PostAsync(client, "PlaceOrder", [.. Complete(page), ("CouponCode", valid ? "t611k" : "YOKBOYLEKOD")], GuestCart(guest));
        string html = await BodyOf(response);

        Assert.Equal(valid ? HttpStatusCode.OK : HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(0, await ScalarAsync("SELECT count(*) FROM orders"));
        if (valid)
        {
            Assert.Contains("class=\"coupon__applied\"", html, StringComparison.Ordinal);
            Assert.Contains(ConfirmCoupon, html, StringComparison.Ordinal);
            Assert.Contains(DisplayFormat.Amount(-10m), html, StringComparison.Ordinal);
        }
        else
        {
            Assert.Contains(CouponFields.RejectedMessage, html, StringComparison.Ordinal);
            Assert.DoesNotContain("class=\"coupon__applied\"", html, StringComparison.Ordinal);

            // The refused code stays in its field, which is marked and names the field's own message (04 2.12.1.1): the customer sees why no order was placed, beside the code.
            Match field = Regex.Match(html, "<input [^>]*name=\"CouponCode\"[^>]*>", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
            Assert.True(field.Success);
            Assert.Contains("value=\"YOKBOYLEKOD\"", field.Value, StringComparison.Ordinal);
            Assert.Contains("aria-invalid=\"true\"", field.Value, StringComparison.Ordinal);
            string describedBy = Regex.Match(field.Value, "aria-describedby=\"([^\"]+)\"", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1)).Groups[1].Value;
            Match message = Regex.Match(
                html,
                "<div class=\"message [^\"]*message--field\"[^>]*id=\"(?<id>[^\"]+)\"[^>]*>(?:(?!</div>).)*" + Regex.Escape(CouponFields.RejectedMessage),
                RegexOptions.CultureInvariant | RegexOptions.Singleline,
                TimeSpan.FromSeconds(1));
            Assert.True(message.Success, "kupon reddi alan iletisi olarak çizilmedi");
            Assert.Contains(message.Groups["id"].Value, describedBy.Split(' '));
            Assert.True(message.Index > field.Index, "kupon reddi alanın yanında değil");
        }

        // The coupon's answer, not the confirmation's: no box is marked; the typed values - the guest's e-mail included - stay; the ticks stay while the summary stays (a refused code), an applied code changes the summary and clears them (04 2.12.7.3).
        Assert.DoesNotContain(
            Regex.Matches(html, "<input [^>]*>", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1)).Select(m => m.Value),
            tag => tag.Contains("type=\"checkbox\"", StringComparison.Ordinal) && tag.Contains("aria-invalid=\"true\"", StringComparison.Ordinal));
        Assert.Contains("value=\"alici@example.com\"", html, StringComparison.Ordinal);
        Assert.Contains("value=\"Ayşe Yılmaz\"", html, StringComparison.Ordinal);
        Assert.Contains("value=\"Çankaya\"", html, StringComparison.Ordinal);
        Assert.Contains(">Kızılay Mah. 1</textarea>", html, StringComparison.Ordinal);
        Assert.Equal(!valid, Regex.IsMatch(html, "<input[^>]*name=\"AcceptPreInformation\"[^>]*checked", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1)));
    }

    [Fact]
    public async Task TheConfirmation_WithTheAppliedCode_PlacesTheOrderAsBefore_T611_P41()
    {
        string guest = await SeedGuestCartAsync(ProductType.Physical, price: 100m);
        await SeedCouponAsync(ConfirmCoupon, minimumBasket: null);
        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        string page = (await GetAsync(factory, GuestCart(guest))).Html;
        using HttpResponseMessage applied = await PostAsync(client, "ApplyCoupon", [.. Complete(page), ("CouponCode", ConfirmCoupon)], GuestCart(guest));
        string appliedPage = await BodyOf(applied);
        Assert.Equal(ConfirmCoupon, Hidden(appliedPage, "CouponCode"));

        using HttpResponseMessage placed = await PostAsync(client, "PlaceOrder", [.. Complete(appliedPage), ("CouponCode", Hidden(appliedPage, "CouponCode"))], GuestCart(guest));

        Assert.Equal(HttpStatusCode.SeeOther, placed.StatusCode);
        Assert.StartsWith("/siparis/erisim/", placed.Headers.Location?.OriginalString ?? string.Empty, StringComparison.Ordinal);
        Assert.Equal(ConfirmCoupon, await ScalarTextAsync("SELECT coupon_code FROM orders"));
    }

    private async Task<string> StepPageAsync(bool member)
    {
        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);
        if (member)
        {
            (string key, Guid memberId) = await TestSessions.CustomerAsync(_database.Dsn);
            await SeedMemberCartAsync(memberId);
            return (await GetAsync(factory, Customer(key))).Html;
        }

        string guest = await SeedGuestCartAsync(ProductType.Physical);
        return (await GetAsync(factory, GuestCart(guest))).Html;
    }
}
