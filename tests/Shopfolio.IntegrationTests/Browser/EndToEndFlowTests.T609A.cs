using Microsoft.Playwright;

using Shopfolio.Pages.Components;
using Shopfolio.Pages.Panel;

namespace Shopfolio.IntegrationTests.Browser;

/// <summary>
/// T609 part A, the second demo's scenario (a) (<c>DEMO_E2E_F6_2</c> Y1, step 39; KK2, K-1651): a mixed order - a physical item and a service - is terminated for the late delivery before any shipping
/// information is written. The open service keeps the order "Hazırlanıyor"; the terminated units never left the firm, so the panel offers no "İade malını teslim al" and the stock grows once, by the
/// termination - before and after the service is marked completed. The scenario runs inside the main flow with the products and the sales the flow itself has set up.
/// </summary>
public sealed partial class EndToEndFlowTests
{
    private const string MixedOrderEmail = "karma.gecikme@example.com";

    private const string StockOfTabak = "SELECT v.stock_quantity FROM variants v JOIN products p ON p.id = v.product_id WHERE p.name = 'Tabak'";

    /// <summary>
    /// Scenario (a): the owner publishes the service the flow made at step 16, a guest orders two plates and the service, the owner marks the order paid, the legal delivery limit passes (the demo's
    /// "backdate-order.sql"), the guest terminates for the late delivery. If the panel offered the receipt of the returned goods, the owner would take it and add it to the stock as the demo did - the
    /// stock tells whether it grew twice.
    /// </summary>
    private async Task MixedOrderLateTerminationAsync(FlowRun run)
    {
        IPage owner = P(run);
        string serviceId = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT id FROM products WHERE name = 'Atölye Dersi'");

        // A service is published only with its fulfilment period (PublishGate); the owner writes it on the product form first, as the demo's owner did.
        await GoToAsync(run.App, run.Page, "/panel/urunler/" + serviceId);
        await owner.Locator("[name='Input.FulfilmentPeriod']").FillAsync("7");
        string serviceErrors = await SaveAsync(run, "#product-save", "button[type=submit]:not([formaction])");
        string serviceStatus = await PublishProductAsync(run, serviceId);
        await ObserveAsync("E2E-39", run.Path, run.Engine, run.Page, "karışık sipariş için hizmet yayına alınır (KK2)", "ifa süresi yazılır, hizmet yayında", $"yayın durumu {serviceStatus}; hata [{serviceErrors}]", serviceStatus == "Published" && serviceErrors.Length == 0);
        await ServiceOnlyPreviewAsync(run);
        long stockBefore = long.Parse(await DataRecord.ScalarAsync(run.App.Dsn, StockOfTabak), System.Globalization.CultureInfo.InvariantCulture);

        await using IBrowserContext context = await run.App.ContextAsync(run.Engine, run.Path);
        WatchedPage buyer = await NewPageAsync(context);
        FlowRun v = run with { Page = buyer };
        IPage p = P(v);
        (string number, string orderId) = await PlaceOrderOfAsync(v, MixedOrderEmail, "Karma Alıcı", ("Tabak", "2"), ("Atölye Dersi", "1"));
        await OwnerMarksPaidAsync(run, orderId);
        await DataRecord.ScalarAsync(run.App.Dsn, "UPDATE orders SET created_at = created_at - interval '31 days' WHERE id = @id", ("id", Guid.Parse(orderId)));
        string access = await OpenByTrackingAsync(v, number, MixedOrderEmail);
        await GoToAsync(v.App, v.Page, access + "/gecikme-feshi");
        await p.Locator("[name=Iban]").FillAsync(TestIban);
        string terminationErrors = await SaveAsync(v, ".operation-screen__form", "button.button--primary");
        long terminated = await DataRecord.CountAsync(run.App.Dsn, "SELECT count(*) FROM late_delivery_terminations t JOIN order_items i ON i.id = t.order_item_id WHERE i.order_id = @id", ("id", Guid.Parse(orderId)));
        string status = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT order_status FROM orders WHERE id = @id", ("id", Guid.Parse(orderId)));
        long stockAfterTermination = long.Parse(await DataRecord.ScalarAsync(run.App.Dsn, StockOfTabak), System.Globalization.CultureInfo.InvariantCulture);

        // The panel: no receipt of goods that never went out; had it been offered, the owner takes it and adds it to the stock (the demo's step 39).
        await GoToAsync(run.App, run.Page, "/panel/siparisler/" + orderId);
        long receiptForms = await owner.Locator("form[id^='receive-return-form-']").CountAsync();
        long receiptButtons = await owner.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = OrderDetailModel.ReceiveReturnLabel, Exact = true }).CountAsync();
        string ownerSteps = string.Empty;
        if (receiptForms > 0)
        {
            await owner.Locator("form[id^='receive-return-form-'] input[type=date]").First.FillAsync(BrowserSeed.TurkeyToday.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
            ownerSteps += await SaveAsync(run, "form[id^='receive-return-form-']", "button[type=submit]:not([formaction])");
            await GoToAsync(run.App, run.Page, "/panel/siparisler/" + orderId);
            if (await owner.Locator("form[id^='restock-return-form-']").CountAsync() > 0)
            {
                ownerSteps += await SaveAsync(run, "form[id^='restock-return-form-']", "button[type=submit]");
            }
        }

        long stockAfterPanel = long.Parse(await DataRecord.ScalarAsync(run.App.Dsn, StockOfTabak), System.Globalization.CultureInfo.InvariantCulture);
        await GoToAsync(v.App, v.Page, access);
        string orderPage = Flat(await p.Locator("main").InnerTextAsync());
        await ObserveAsync(
            "E2E-39",
            run.Path,
            run.Engine,
            run.Page,
            "karışık sipariş (Tabak ×2 + hizmet), kargolanmadan gecikme feshi (Y1, KK1, KK2)",
            "fesih kaydı yazılır, açık hizmet siparişi \"Hazırlanıyor\"da tutar; panelde \"İade malını teslim al\" yoktur; Tabak stoğu bir kez artar (siparişten önceki değerine döner); müşteri sayfasında \"İade teslim alma\" yoktur",
            $"fesih kaydı {terminated}; sipariş durumu {status}; teslim alma formu {receiptForms}, düğmesi {receiptButtons}; stok önce {stockBefore}, fesihten sonra {stockAfterTermination}, panelden sonra {stockAfterPanel}; müşteri sayfasında \"İade teslim alma\" {orderPage.Contains(ItemRecordLabels.Of(ItemRecordName.ReturnReceipt), StringComparison.Ordinal)}; hata [{terminationErrors}{ownerSteps}]",
            terminated >= 1 && status == "Preparing" && receiptForms == 0 && receiptButtons == 0 && stockAfterTermination == stockBefore && stockAfterPanel == stockBefore && !orderPage.Contains(ItemRecordLabels.Of(ItemRecordName.ReturnReceipt), StringComparison.Ordinal) && terminationErrors.Length == 0);

        // The service is completed: the order closes, and the terminated units still have no receipt to take.
        await GoToAsync(run.App, run.Page, "/panel/siparisler/" + orderId);
        // The panel's legal-interest warning of the late termination (role=alert, OrderDetailModel.LegalInterestWarningText) stays on the page by design; it is not an error of the completion.
        string completeErrors = string.Join(" | ", (await SaveAsync(run, "form[id^='complete-service']", "button[type=submit]")).Split(" | ").Where(t => t.Length > 0 && t != OrderDetailModel.LegalInterestWarningText));
        await GoToAsync(run.App, run.Page, "/panel/siparisler/" + orderId);
        long receiptAfterService = await owner.Locator("form[id^='receive-return-form-']").CountAsync();
        long restockAfterService = await owner.Locator("form[id^='restock-return-form-']").CountAsync();
        string closedStatus = await DataRecord.ScalarAsync(run.App.Dsn, "SELECT order_status FROM orders WHERE id = @id", ("id", Guid.Parse(orderId)));
        long stockAfterService = long.Parse(await DataRecord.ScalarAsync(run.App.Dsn, StockOfTabak), System.Globalization.CultureInfo.InvariantCulture);
        await ObserveAsync(
            "E2E-39",
            run.Path,
            run.Engine,
            run.Page,
            "karışık siparişte hizmet tamamlanır (Y1, KK2)",
            "hizmet tamamlanır; panelde teslim alma ve \"Stoğa ekle\" yine yoktur; Tabak stoğu değişmez",
            $"sipariş durumu {closedStatus}; teslim alma formu {receiptAfterService}; stoğa ekle formu {restockAfterService}; stok {stockAfterService}; hata [{completeErrors}]",
            receiptAfterService == 0 && restockAfterService == 0 && stockAfterService == stockBefore && completeErrors.Length == 0 && closedStatus != "Preparing");
    }
}
