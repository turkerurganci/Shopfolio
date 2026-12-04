using System.Net;
using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Membership;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T609 düzeltme 1, B1 (Y3; DEMO_E2E_F6_2 step 30): when the payment step opens for a member with a saved address and a physical cart, the box "fatura adresi teslimat adresiyle aynı" the page draws
/// ticked is the value the model read the preview with - the form's delivery and billing lines and the contract's buyer carry the saved address's recipient, as the order made of the same form keeps them.
/// T609 düzeltme 2, B1 (KK5): a digital or service basket asks no shipping address; its preview carries no saved address the page never shows, and the order keeps the text the preview was made of.
/// D-1945: a form kept across the sign-in keeps its "Yeni adres" (04 3.6.2).
/// </summary>
public sealed partial class CheckoutPageTests
{
    [Fact]
    public async Task TheFirstPreview_OfAMemberWithASavedAddress_CarriesTheBillingLineAndTheBuyer_AsTheTickedBoxSays_T609_Y3()
    {
        (string memberKey, Guid memberId) = await TestSessions.CustomerAsync(_database.Dsn);
        await SeedMemberCartAsync(memberId);
        AddressBook entry = AddressBook.Create(memberId, "Ev", "Ali Veli", _provinceId, "Çankaya", "Atatürk Bulvarı 1", "5321234567", DateTimeOffset.UtcNow);
        await using (Shopfolio.Infrastructure.AppDbContext db = NewContext())
        {
            db.AddressBooks.Add(entry);
            await db.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);

        string opened = (await GetAsync(factory, Customer(memberKey))).Html;
        Assert.Matches("<input [^>]*name=\"IsBillingSameAsShipping\"[^>]*checked", opened);
        Assert.Matches("Teslimat bilgileri: Ali Veli, [^,]+, Atatürk Bulvarı 1, Çankaya / Ankara", opened);
        Assert.Contains("Fatura bilgileri: Ali Veli, Atatürk Bulvarı 1, Çankaya / Ankara", opened, StringComparison.Ordinal);
        Assert.Contains("ALICI: Ali Veli", opened, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ProductType.Digital, "AcceptDigital")]
    [InlineData(ProductType.Service, "AcceptService")]
    public async Task AMemberWithASavedAddress_AndNoPhysicalItem_SeesNoSavedAddressInThePreview_AndTheOrderKeepsWhatThePreviewWasMadeOf_T609_Y3_KK5(ProductType type, string waiverBox)
    {
        (string memberKey, Guid memberId) = await TestSessions.CustomerAsync(_database.Dsn);
        await SeedMemberCartAsync(memberId, type);
        AddressBook entry = AddressBook.Create(memberId, "Ev", "Kayıtlı Alıcı", _provinceId, "Çankaya", "Atatürk Bulvarı 1", "5321234567", DateTimeOffset.UtcNow);
        await using (Shopfolio.Infrastructure.AppDbContext db = NewContext())
        {
            db.AddressBooks.Add(entry);
            await db.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);

        // The first showing: no shipping section, no address book, no "same" box - and nothing of the saved address in the preview of the form or the contract.
        string opened = (await GetAsync(factory, Customer(memberKey))).Html;
        Assert.DoesNotContain("id=\"checkout-shipping\"", opened, StringComparison.Ordinal);
        Assert.DoesNotContain("name=\"IsBillingSameAsShipping\"", opened, StringComparison.Ordinal);
        Assert.DoesNotContain("Kayıtlı Alıcı", opened, StringComparison.Ordinal);
        Assert.DoesNotContain("Atatürk Bulvarı 1", opened, StringComparison.Ordinal);
        string firstForm = LegalBox(opened, "checkout-pre-information");

        // The billing address as the page's fields have it. A ticked "same" value the page never drew (a form kept from a physical cart, a crafted send) makes no billing address of a
        // shipping one: the preview and the order both take the typed billing address.
        (string, string)[] billing =
        [
            ("IsBillingSameAsShipping", "true"),
            ("BillingRecipientName", "Fatura Kişi"),
            ("BillingProvinceId", _provinceId.ToString()),
            ("BillingDistrict", "Kadıköy"),
            ("BillingAddressLine", "Fatura Sokak 7"),
        ];
        const string BillingLine = "Fatura bilgileri: Fatura Kişi, Fatura Sokak 7, Kadıköy / Ankara";
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        using HttpResponseMessage recalculated = await PostAsync(client, "Recalculate", [.. Fields(opened, guest: false), .. billing], Customer(memberKey));
        string shown = await BodyOf(recalculated);
        string shownForm = LegalBox(shown, "checkout-pre-information");
        Assert.Contains(BillingLine, shownForm, StringComparison.Ordinal);
        Assert.DoesNotContain("Kayıtlı Alıcı", shown, StringComparison.Ordinal);

        using HttpResponseMessage placed = await PostAsync(
            client,
            "PlaceOrder",
            [.. Fields(shown, guest: false), .. billing, ("PaymentMethod", "BankTransfer"), ("AcceptPreInformation", "true"), ("AcceptDistanceSales", "true"), (waiverBox, "true")],
            Customer(memberKey));
        Assert.True(placed.StatusCode == HttpStatusCode.SeeOther, await BodyOf(placed));

        // The order keeps what the preview was made of. Its stored text keeps the personal values as places the order's own address fills: the delivery line
        // of the first preview has no address and the order has none; the billing line of the preview the confirmation was sent from is the order's billing address.
        Assert.Matches("^Teslimat bilgileri: [ ,/]*$", LineOf(firstForm, "Teslimat bilgileri:"));
        Assert.Equal(1, await ScalarAsync("SELECT count(*) FROM orders WHERE num_nonnulls(shipping_recipient_name, shipping_phone, shipping_province_id, shipping_district, shipping_address_line) = 0"));
        string keptBilling = await ScalarTextAsync(
            "SELECT 'Fatura bilgileri: ' || o.billing_recipient_name || ', ' || o.billing_address_line || ', ' || o.billing_district || ' / ' || p.name FROM orders o JOIN provinces p ON p.id = o.billing_province_id");
        Assert.Equal(LineOf(shownForm, "Fatura bilgileri:"), keptBilling);
    }

    [Fact]
    public async Task AFormKeptAcrossTheSignIn_KeepsItsNewAddress_AndDoesNotTurnToTheSavedOne_D1945()
    {
        (string memberKey, Guid memberId) = await TestSessions.CustomerAsync(_database.Dsn);
        await SeedMemberCartAsync(memberId);
        AddressBook entry = AddressBook.Create(memberId, "Ev", "Kayıtlı Alıcı", _provinceId, "Çankaya", "Atatürk Bulvarı 1", "5321234567", DateTimeOffset.UtcNow);
        await using (Shopfolio.Infrastructure.AppDbContext db = NewContext())
        {
            db.AddressBooks.Add(entry);
            await db.SaveChangesAsync(Ct);
        }

        await using WebApplicationFactory<Program> factory = Open(salesOpen: true);
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);

        // The member chose "Yeni adres", typed it and went to the sign-in; the step is opened again with the kept form.
        using HttpResponseMessage left = await PostAsync(
            client,
            "Leave",
            [
                ("AddressBookId", string.Empty),
                ("ShippingRecipientName", "Yeni Alıcı"),
                ("ShippingProvinceId", _provinceId.ToString()),
                ("ShippingDistrict", "Yenimahalle"),
                ("ShippingAddressLine", "Yeni Sokak 3"),
                ("ShippingPhone", Phone),
                ("IsBillingSameAsShipping", "true"),
                ("LeaveTarget", "login"),
            ],
            Customer(memberKey));
        Assert.Equal(HttpStatusCode.SeeOther, left.StatusCode);

        string returned = (await GetAsync(factory, Customer(memberKey), CheckoutCookieOf(left))).Html;
        Assert.Matches("<input type=\"radio\" id=\"book-new\"[^>]*checked", returned);
        Assert.DoesNotMatch($"<input type=\"radio\" id=\"book-{entry.Id:N}\"[^>]*checked", returned);
        string form = LegalBox(returned, "checkout-pre-information");
        Assert.Matches("Teslimat bilgileri: Yeni Alıcı, [^,]+, Yeni Sokak 3, Yenimahalle / Ankara", form);
        Assert.DoesNotContain("Kayıtlı Alıcı", form, StringComparison.Ordinal);

        // A step that opens with nothing kept still has the saved address chosen (T607 P2-7).
        string fresh = (await GetAsync(factory, Customer(memberKey))).Html;
        Assert.Matches($"<input type=\"radio\" id=\"book-{entry.Id:N}\"[^>]*checked", fresh);
    }

    // The line of a legal text that starts with the label, to its end; an empty text when the text has no such line.
    private static string LineOf(string text, string label)
    {
        Match line = Regex.Match(text, Regex.Escape(label) + "[^\\r\\n]*");
        return line.Success ? line.Value : string.Empty;
    }
}
