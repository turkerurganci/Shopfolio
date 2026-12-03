using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Modules.Membership;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>
/// T609 düzeltme 1, B1 (Y3; DEMO_E2E_F6_2 step 30): when the payment step opens for a member with a saved address and a physical cart, the box "fatura adresi teslimat adresiyle aynı" the page draws
/// ticked is the value the model read the preview with - the form's delivery and billing lines and the contract's buyer carry the saved address's recipient, as the order made of the same form keeps them.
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
}
