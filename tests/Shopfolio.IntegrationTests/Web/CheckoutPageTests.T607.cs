using Microsoft.AspNetCore.Mvc.Testing;

using Shopfolio.Modules.Membership;

namespace Shopfolio.IntegrationTests.Web;

/// <summary>T607 P2-7 (DEMO_E2E_F6 step 30; 04 5.13.14): a member with a saved address finds it chosen when the payment step opens; "Yeni adres" is chosen only by the member's own choice.</summary>
public sealed partial class CheckoutPageTests
{
    [Fact]
    public async Task AMemberWithASavedAddress_FindsItChosen_WhenTheStepOpens_AndNewAddressOnlyWhenTheMemberChoseIt_P27()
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
        Assert.Matches($"<input type=\"radio\" id=\"book-{entry.Id:N}\"[^>]*checked", opened);
        Assert.DoesNotMatch("<input type=\"radio\" id=\"book-new\"[^>]*checked", opened);

        // The member chose "Yeni adres" and the step is shown again by a send (the recalculation): the choice is kept, the saved address is not forced back.
        using HttpClient client = ForgeryTokenHandler.CreateClient(factory);
        using HttpResponseMessage again = await PostAsync(client, "Recalculate", [.. Complete(opened, guest: false), ("AddressBookId", string.Empty)], Customer(memberKey));
        string shownAgain = await BodyOf(again);
        Assert.Matches("<input type=\"radio\" id=\"book-new\"[^>]*checked", shownAgain);
        Assert.DoesNotMatch($"<input type=\"radio\" id=\"book-{entry.Id:N}\"[^>]*checked", shownAgain);
    }
}
