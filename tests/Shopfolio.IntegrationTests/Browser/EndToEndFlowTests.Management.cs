using Microsoft.Playwright;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>The management steps of the flow (T608 continuation 4A): the owner deletes a member (48), invites a second administrator (49), who resets the password (50) and changes the e-mail address and takes it back (51).</summary>
public sealed partial class EndToEndFlowTests
{
    private const string GuestMemberEmail = "mehmet.misafir@example.com";

    private const string GuestMemberPassword = "Misafir-Sifre-2026";

    private const string SecondAdminEmail = "ikinci.yonetici@example.com";

    private const string SecondAdminNewEmail = "ikinci.yeni@example.com";

    private const string SecondAdminPassword = "Yonetici-Sifre-2026";

    private const string SecondAdminResetPassword = "Yonetici-Yeni-2026x";

    private static async Task<string> AdminLinkKeyAsync(FlowRun run, string adminEmail, string linkType) => run.App.LinkKeys.Derive(Guid.Parse(await DataRecord.ScalarAsync(
        run.App.Dsn,
        "SELECT l.id FROM link_records l JOIN admins a ON a.id = l.admin_id WHERE a.email = @e AND l.link_type = @t AND l.used_at IS NULL ORDER BY l.created_at DESC LIMIT 1",
        ("e", adminEmail),
        ("t", linkType))));

    /// <summary>
    /// Step 48: the owner finds the member by the address and reads the record (account, orders) and deletes the account with the confirmation; the member's open session ends with it.
    /// Step 49: the owner invites a second administrator, who accepts with a name and a password; the owner then removes the account again with the confirmation. Step 50: the second administrator forgets the
    /// password and sets a new one by the e-mailed link. Step 51: the second administrator changes the e-mail address after the re-check, verifies the new address and takes the change back with the old address's link.
    /// </summary>
    private async Task ManagementAsync(FlowRun run)
    {
        IPage owner = P(run);

        // Step 48 - the member the owner deletes has a session open in another window.
        await using IBrowserContext memberContext = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage memberPage = await NewPageAsync(memberContext);
        FlowRun m = run with { Page = memberPage };
        IPage mp = P(m);
        await GoToAsync(m.App, m.Page, "/giris");
        await mp.Locator("[name='Input.Email']").FillAsync(GuestMemberEmail);
        await mp.Locator("[name='Input.Password']").FillAsync(GuestMemberPassword);
        await NavigateAsync(m.Page, () => mp.Locator("form:has([name='Input.Email']) button.button--primary").First.ClickAsync());
        await GoToAsync(m.App, m.Page, "/hesap/adresler");
        string beforePath = new Uri(mp.Url).AbsolutePath;

        await GoToAsync(run.App, run.Page, "/panel/uyeler?search=" + Uri.EscapeDataString(GuestMemberEmail));
        string record = Flat(await owner.Locator("main").InnerTextAsync());
        long hasAccount = await owner.Locator("#member-account-heading").CountAsync();
        long hasOrders = await owner.Locator("#member-orders").CountAsync();
        string blocked = await owner.Locator("#member-deletion-blocked").CountAsync() > 0 ? Flat(await owner.Locator("#member-deletion-blocked").InnerTextAsync()) : string.Empty;
        string deleteErrors = string.Empty;
        if (blocked.Length == 0)
        {
            deleteErrors = await SaveAsync(run, "form:has(#member-delete-button)", "#member-delete-button");
        }

        long memberRows = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM customers WHERE email = @e", ("e", GuestMemberEmail));
        await GoToAsync(m.App, m.Page, "/hesap/adresler");
        string afterPath = new Uri(mp.Url).AbsolutePath;
        await ObserveAsync("E2E-48", run.Path, run.Engine, run.Page, "yönetici üyeyi bulur, kaydı okur, hesabı siler", "kayıtta hesap ve bağlı siparişler görünür; silinince hesap kalmaz ve açık oturum düşer", $"hesap bölümü {hasAccount}; sipariş tablosu {hasOrders}; engel [{blocked}]; hata [{deleteErrors}]; kalan hesap satırı {memberRows}; oturum açıkken {beforePath}; silinince {afterPath}", hasAccount == 1 && hasOrders == 1 && blocked.Length == 0 && deleteErrors.Length == 0 && memberRows == 0 && beforePath.Contains("adresler", StringComparison.Ordinal) && afterPath.Contains("giris", StringComparison.Ordinal));
        _ = record;

        // Step 49 - the invitation: sent, listed with its last day, accepted with a name and a password.
        long adminsBefore = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM admins");
        await GoToAsync(run.App, run.Page, "/panel/yonetici-hesaplari");
        await owner.Locator("[name='Input.Email']").FillAsync(SecondAdminEmail);
        string inviteErrors = await SaveAsync(run, "section[aria-labelledby=admin-invite-heading] form", "button.button--primary");
        string invitationList = await owner.Locator("#admin-invitation-list").CountAsync() > 0 ? Flat(await owner.Locator("#admin-invitation-list").InnerTextAsync()) : "davet listesi yok";
        string invitationKey = run.App.LinkKeys.Derive(Guid.Parse(await DataRecord.ScalarAsync(run.App.Dsn, "SELECT l.id FROM link_records l JOIN admin_invitations i ON i.id = l.admin_invitation_id WHERE i.email = @e AND l.used_at IS NULL ORDER BY l.created_at DESC LIMIT 1", ("e", SecondAdminEmail))));
        await using IBrowserContext secondContext = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage secondPage = await NewPageAsync(secondContext);
        FlowRun s = run with { Page = secondPage };
        IPage sp = P(s);
        await GoToAsync(s.App, s.Page, "/panel/davet/" + Uri.EscapeDataString(invitationKey));
        await sp.Locator("[name='Input.Name']").FillAsync("İkinci Yönetici");
        await sp.Locator("[name='Input.Password']").FillAsync(SecondAdminPassword);
        await NavigateAsync(s.Page, () => sp.Locator("main form button.button--primary").ClickAsync());
        string acceptErrors = await ErrorTextAsync(s.Page);
        long admins = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM admins WHERE email = @e", ("e", SecondAdminEmail));
        await ObserveAsync("E2E-49", run.Path, run.Engine, run.Page, "yönetici daveti: gönder, listele, kabul et", "davet listede son günüyle görünür; kabulle ikinci yönetici hesabı oluşur", $"davet listesi [{invitationList}]; hata [{inviteErrors}] [{acceptErrors}]; yönetici satırı {admins}", invitationList.Contains("Son gün", StringComparison.Ordinal) && inviteErrors.Length == 0 && acceptErrors.Length == 0 && admins == 1);

        // P2-16, the acceptance: every administrator is told in F-6 - the owner at his own address - and so is the new account.
        string newAdminId = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM admins WHERE email = @e", ("e", SecondAdminEmail));
        long ownerTold = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM dispatch_records WHERE dispatch_type::text = 'F6' AND recipient_email = @o AND related_record_id = @a", ("o", AdminEmail), ("a", Guid.Parse(newAdminId)));
        long allTold = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM dispatch_records WHERE dispatch_type::text = 'F6' AND related_record_id = @a", ("a", Guid.Parse(newAdminId)));
        await ObserveAsync("E2E-49", run.Path, run.Engine, run.Page, "davet kabulünde yöneticilere bildirim (P2-16)", "kabul bildirimi sahibin adresine ve yeni hesaba kuyruğa yazılır", $"sahibe bildirim {ownerTold}; kabul bildirimi toplam {allTold}", ownerTold == 1 && allTold == admins + adminsBefore);

        // Step 50 - the second administrator forgets the password.
        await using IBrowserContext resetContext = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage resetPage = await NewPageAsync(resetContext);
        FlowRun r = run with { Page = resetPage };
        IPage rp = P(r);
        await GoToAsync(r.App, r.Page, "/panel/sifre-sifirlama");
        await rp.Locator("[name='Input.Email']").FillAsync(SecondAdminEmail);
        string resetRequestErrors = await SaveAsync(r, "main form", "button.button--primary");
        string resetKey = await AdminLinkKeyAsync(r, SecondAdminEmail, "PasswordReset");
        await GoToAsync(r.App, r.Page, "/panel/sifre-sifirlama/" + Uri.EscapeDataString(resetKey));
        await rp.Locator("[name='Input.NewPassword']").FillAsync(SecondAdminResetPassword);
        string resetSetErrors = await SaveAsync(r, "main form", "button.button--primary");
        await GoToAsync(r.App, r.Page, "/panel/giris");
        await rp.Locator("[name='Input.Email']").FillAsync(SecondAdminEmail);
        await rp.Locator("[name='Input.Password']").FillAsync(SecondAdminResetPassword);
        await NavigateAsync(r.Page, () => rp.Locator("form:has([name='Input.Email']) button.button--primary").First.ClickAsync());
        string afterResetPath = new Uri(rp.Url).AbsolutePath;
        await ObserveAsync("E2E-50", run.Path, run.Engine, run.Page, "panel şifre sıfırlama", "bağlantı yeni şifreyi kurar; yeni şifreyle panele girilir", $"hata [{resetRequestErrors}] [{resetSetErrors}]; girişten sonra adres {afterResetPath}", resetRequestErrors.Length == 0 && resetSetErrors.Length == 0 && afterResetPath.StartsWith("/panel", StringComparison.Ordinal) && !afterResetPath.Contains("giris", StringComparison.Ordinal));

        // Step 51 - the e-mail change: re-check, new address, verification, and the old address's link takes it back.
        await GoToAsync(r.App, r.Page, "/panel/hesabim");
        await NavigateAsync(r.Page, () => rp.Locator("#change-email-link").ClickAsync());
        await rp.Locator("[name='Input.Password']").FillAsync(SecondAdminResetPassword);
        await NavigateAsync(r.Page, () => rp.Locator("main form button.button--primary").ClickAsync());
        await rp.Locator("[name='Input.NewEmail']").FillAsync(SecondAdminNewEmail);
        string changeErrors = await SaveAsync(r, "#change-email-form", "button.button--primary");
        string pending = await rp.Locator("#email-pending").CountAsync() > 0 ? Flat(await rp.Locator("#email-pending").InnerTextAsync()) : "bekleyen değişiklik yok";
        string verifyKey = await AdminLinkKeyAsync(r, SecondAdminEmail, "NewEmailVerification");
        await GoToAsync(r.App, r.Page, "/panel/dogrulama/" + Uri.EscapeDataString(verifyKey));
        await NavigateAsync(r.Page, () => rp.Locator("main form button.button--primary").ClickAsync());
        string verifyErrors = await ErrorTextAsync(r.Page);
        long changed = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM admins WHERE email = @e", ("e", SecondAdminNewEmail));
        string revertKey = await AdminLinkKeyAsync(r, SecondAdminNewEmail, "EmailChangeRevert");
        await GoToAsync(r.App, r.Page, "/panel/geri-al/" + Uri.EscapeDataString(revertKey));
        await NavigateAsync(r.Page, () => rp.Locator("main form button.button--primary").ClickAsync());
        string revertErrors = await ErrorTextAsync(r.Page);
        long reverted = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM admins WHERE email = @e", ("e", SecondAdminEmail));
        await ObserveAsync("E2E-51", run.Path, run.Engine, run.Page, "yönetici e-posta değişikliği: yeniden doğrula, yeni adres, doğrula, geri al", "değişiklik bekler, doğrulayınca adres değişir, geri alınca eski adres döner", $"hata [{changeErrors}] [{verifyErrors}] [{revertErrors}]; bekleyen [{pending}]; yeni adres satırı {changed}; geri alınca eski adres satırı {reverted}", changeErrors.Length == 0 && verifyErrors.Length == 0 && revertErrors.Length == 0 && changed == 1 && reverted == 1);

        // Step 51, the trail (P2-17): the e-mail change is told once per event - the request carries the requested address as its own value, the verification and the revert carry the change; no event is written twice.
        await GoToAsync(run.App, run.Page, "/panel/islem-izi");
        string trailText = Flat(await owner.Locator("main").InnerTextAsync());
        int changeRows = System.Text.RegularExpressions.Regex.Count(trailText, "Yönetici e-postasını değiştirdi");
        int requestedRows = System.Text.RegularExpressions.Regex.Count(trailText, "İstenen yeni e-posta");
        int requestRows = System.Text.RegularExpressions.Regex.Count(trailText, "Yönetici e-postası için değişiklik istedi");
        await ObserveAsync("E2E-51", run.Path, run.Engine, run.Page, "işlem izinde e-posta değişikliği (P2-17, adım 51 gözlemi; T609 P2-12, ikinci demo adım 52)", "istek, doğrulama ve geri alma üç ayrı satırdır; istek \"değişiklik istedi\", doğrulama ve geri alma \"değiştirdi\" adını taşır; istenen adres bir kez yazılır", $"\"Yönetici e-postasını değiştirdi\" satırı {changeRows}; \"değişiklik istedi\" satırı {requestRows}; \"İstenen yeni e-posta\" {requestedRows}", changeRows == 2 && requestRows == 1 && requestedRows == 1);

        // Step 49, the end - the owner removes the second administrator with the confirmation.
        await GoToAsync(run.App, run.Page, "/panel/yonetici-hesaplari");
        // T611 (04 9.20.17): the row is a table row whose operations sit in the card's menu - the menu is opened first.
        await owner.Locator($"tr:has-text('{SecondAdminEmail}') summary").ClickAsync();
        string removeErrors = await SaveAsync(run, $"tr:has-text('{SecondAdminEmail}') form", "button[type=submit]");
        string removeState = Flat(await owner.Locator("main").InnerTextAsync());
        long left = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM admins");
        await ObserveAsync("E2E-49", run.Path, run.Engine, run.Page, "yöneticiyi kaldır (onaylı)", "kaldırma onay penceresinden geçer; davetten önceki yöneticiler kalır", $"hata [{removeErrors}]; kalan yönetici {left}; sayfa [{removeState[..Math.Min(500, removeState.Length)]}]", removeErrors.Length == 0 && left == adminsBefore);
        await ObserveAsync("E2E-49", run.Path, run.Engine, run.Page, "yöneticiyi kaldırınca başarı mesajı (P2-16)", $"kaldırma sonrası sayfa \"Yönetici kaldırıldı\" der", $"sayfa \"Yönetici kaldırıldı\" {removeState.Contains("Yönetici kaldırıldı", StringComparison.Ordinal)}", removeState.Contains("Yönetici kaldırıldı", StringComparison.Ordinal));
    }
}
