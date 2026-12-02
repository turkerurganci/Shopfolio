# T605 — Sipariş ve para: çift geri ödeme, onayda kilit sırası, satış sonrası durum ve görünürlük

**Faz:** F6 | **Durum:** ✓ Tamamlandı (doğrulama tur 2 ✓ PASS) | **Tarih:** 2026-12-02

> Taslağı **yapım chat'i** doldurur; **doğrulama chat'i** finalize eder.
> Validator bu raporu **Faz 3'e kadar açmaz** (izolasyon kuralı).

Bulgu kaynağı `Docs/CHECKPOINT_REPORTS/DEMO_E2E_F6.md` (P0-1, P0-2, P1-5 cayma süresi ve kargo cümlesi, P2-10…P2-13). İş üç işçide yapıldı (devir `2f4e2e28`, `a40e4b62`); bu rapor bütün task'ı anlatır.

---

## Yapılan İşler

- **P0-1 (KK1, KK2) — tek geri ödeme yükümlülüğü.** Teslimden önceki caymada geri ödeme beyanla, teslimden sonrakinde iade malının teslim almasıyla doğar; ikisi aynı adet için birlikte doğmaz (`AfterSalesModule.PendingWork.IsReceiptOwed`; `06 §4.33`, `02 §7.4.1`). Beyanında geri ödenmiş caymanın teslim alması da borçlanmaz (`IPaymentModule.FindWithdrawalsRefundedAtDeclarationAsync`). `PanelRefundSteps.ProcessRefundAsync`: geri ödemesi doğmamış anahtar siparişin kaydıysa 422 (`ConditionNotMet`), değilse 404 (`IAfterSalesModule.IsRefundCauseOfItemsAsync`); doğacak geri ödeme ödenen toplamdan başlatılmış geri ödemeler düşülünce kalanı aşarsa 422 `AmountExceeded`, yazım yok (siparişin satır kilidi altında; K-1078).
- **P0-1 — DB kuralı.** Göç `20261201225700_AddRefundWithdrawalQuantityRule`: kısıt tetikleyicisi `refunds_withdrawal_quantity` (fonksiyon `refunds_withdrawal_quantity_check`, SQLSTATE 23514) — bir caymanın geçersizleşmemiş geri ödemelerinin adetleri toplamı caymanın adedini aşamaz (K-1647 (1); `06 §4.33` Kısıtlar, v0.51).
- **P1-5 (KK4) — cayma süresi metni.** Kök neden: `AfterSalesPeriodRules.IsAfterDelivery` teslim günü firmanın cevabı olmayan sayfa beyanını "teslimden önce" sayıyordu. Cevap aynı günün beyanı teslim işaretiyle ya da tarih düzeltmesiyle karşılaşınca hep sorulur; cevapsız tek aynı gün beyanı teslim işaretinden sonra sayfadan gelen beyandır → teslimden sonra (K-608; K-1647 (2)). Ekran ve onay metni artık "malın satıcıya ulaşmasından itibaren" yazar (K-1646). Aynı kural P0-1'in demo kök nedenidir (adım 38 beyanı teslim günü sayfadan geldi).
- **P1-5 (KK5) — kargo cümlesi.** `CustomerOperationScreen.IsShippingFeeCharged`; `_OperationScreen.cshtml` gecikme feshinde "Kargo ücreti de geri ödenir" (`id="termination-fee"`) ve onay cümlesindeki "ve kargo ücreti" yalnız kargo ücreti alınmışsa (K-1646).
- **P2-10 (KK6).** `StatusBadges.NotPaid` — İptal edildi + Başarısız siparişte ödeme rozeti "Ödenmedi"; saklı değer Başarısız kalır (`06 §4.17` eksen kısıtı; K-1647 (3); `04 §2.5.1` v0.65). Müşteri, sipariş geçmişi ve panel listesi aynı `StatusBadges.ForOrder`'ı okur.
- **P2-11 (KK6).** Yeni `Modules/Ordering/ShipmentClosure.cs` (tek kural evi): Teslim edildi + fiziksel kalem + kargo bilgisi yok + teslim işaretli fiziksel kalem yok → sevkiyat rozeti "Kargolanmadan kapandı" (`StatusBadges.ClosedWithoutShipping`); `OrderOperationCatalog`'da `CorrectCarrier` ve `ReceiveReturnedGoods` o siparişte kapalı (`OrderOperationFacts.ClosedWithoutShipping`). `03` S10 durumu değişmez (K-1647 (4)).
- **P2-12 (KK7).** `_DefectClaimScreen.cshtml`: adedi birden büyük kalemde adet alanı (var olan OB-12) seçtirir; tek adetli kalemde alan görünmez (`04 §5.19.3`) ve satır "Ayıplı adet: 1" yazar — talep o adedi taşır.
- **P2-13 (KK8).** `OrderPageSummary.DownloadsLeft`; `_OrderPage.cshtml` "Kalan indirme hakkı: N" (`id="downloads-left-{kalem}"`). Gönderilmiş geri ödemeler bölümü zaten vardı; testle doğrulandı.
- **P0-2 (KK3) — UC-27 kilit sırası.** `OrderCounters.DeferReleases` / `ReleaseDeferredAsync` / `EndDeferral`; `OrderConfirmation.ConfirmAsync` sarmalayıcı → `ConfirmUnderLockAsync`: onayda iptal edilen eski siparişlerin serbest bırakması yeni rezervasyonla tek `StockCounters.ApplyAsync`'te — varyant kilitleri bir kez, kimlik sırasıyla, kupon en son (`05 §7.3.5`). `ICatalogModule.ReserveAsync` ikinci parametresi `IReadOnlyList<StockClaim>?` oldu.
- **Tarama:** `MigrationSourceScan.RowUpdate` `UPDATE OF … ON` (tetikleyici tanımı) için dar istisna; `ViolationSamples/Migrations/Clean.cs` geçen, `AuditTrail.cs` hâlâ yakalanan örnek taşır.
- **Var olan test tohumu:** `OrderDetailPageTests.Refunds.cs` `SeedOtherItemsCancellationAsync` sipariş toplamını kalemlerle tutarlı yapar (KK2 kuralı 100 TL toplamlı siparişe 130 TL geri ödeme yazan tohumu yakaladı).
- **Belgeler:** K-1647 (`PRODUCT_DISCOVERY_STATUS.md`); `06 §4.33` Kısıtlar notu (v0.51); `04 §2.5.1` iki rozet notu (v0.65) — tablo hücresine yazılmadı (`StatusComponentTests` hücreyi okur).

## Etkilenen Modüller / Dosyalar

- AfterSales: `AfterSalesModule.PendingWork.cs`, `.RefundLine.cs`, `.ItemRecords.cs`, `AfterSalesPeriodRules.cs`, `Contracts/IAfterSalesModule.cs`
- Payment: `PaymentModule.cs`, `Contracts/IPaymentModule.cs`
- Ordering: `PanelRefundSteps.cs`, `OrderConfirmation.cs`, `OrderCounters.cs`, `ShipmentClosure.cs` (yeni), `OrderOperationCatalog.cs`, `OrderOperationFacts.cs`, `OrderOperations.cs`, `OrderAccess.cs`, `CustomerOperations.cs`, `CustomerOrderReader.cs`, `PanelOrderListReader.cs`, sözleşmeler
- Catalog: `CatalogModule.cs`, `Contracts/ICatalogModule.cs`
- Sayfalar: `StatusBadges.cs`, `_OperationScreen.cshtml`, `_DefectClaimScreen.cshtml`, `_OrderPage.cshtml`, `OrderScreenModels.cs`, `OrderPageModels.cs`, `Panel/Orders.cshtml.cs`, `Panel/OrderDetail.cshtml.cs`, `Account/OrderHistory.cshtml.cs`
- Göç: `Infrastructure/Migrations/20261201225700_AddRefundWithdrawalQuantityRule.cs` (+ Designer, snapshot değişmedi — tetikleyici modelde değil)
- Testler: `OrderDetailPageTests.T605.cs`, `AfterSalesScreenTests.T605.cs`, `OrderConfirmationTests.Uc27.cs`, `StatusBadgesT605Tests.cs`, `AfterSalesPeriodRulesTests.cs`, `MigrationSourceScan*`, `OrderDetailPageTests.Refunds.cs`, `ConcurrencyTests.cs`, `SitemapSourceTests.cs`

## Para kalemleri

> Kalem başına: değişiklikten önce kırmızı (değişinim: düzeltmeyi geçici boz → test kırmızı → geri al → yeşil), sonra yeşil; çıkış yolu; geri alma.

Değişinim (kapanış işçisi, 2026-12-02): on iki düzeltme aynı anda geçici bozuldu (`IsAfterDelivery` `!= false` → `== true`; `IsReceiptOwed` `|| true`; 422 dalı → 404; toplam denetimi etkisiz; tetikleyici koşulu `IF false`; `DeferReleases()` silindi; kargo cümlesi koşulsuz; `NotPaid` koşulu `&& false`; `ClosedWithoutShipping` ve `GoodsNeverWentOut` `&& false`; tek adet satırı ve kalan indirme satırı kaldırıldı), derlendi, T605 testleri koşuldu: Unit 5/13 kırmızı, Integration 13/16 kırmızı; `git checkout -- src` ile geri alındı, yeniden derlendi, aynı testler yeşil (aşağıdaki "Test Sonuçları"). Önceki işçinin eski kodla (değişiklikten önce) aldığı kırmızılar da aynıdır (P0-1: `DoesNotContain`, `No exception was thrown`, `Values differ` 303; P0-2: kilit sırası istisnası).

| Bulgu / kalem | Test | Kırmızı (bozuk) | Yeşil |
|---|---|---|---|
| P0-1 KK1 — demo senaryosu (teslim günü sayfa beyanı, IBAN sonrası ikinci işlem) | `OrderDetailPageTests.ProcessRefund_TheDemosPageDeclarationOnTheDeliveryDay_…_TheSecondIsRefused422_P01_KK1` | `Assert.DoesNotContain() Failure: Sub-string found` (caymanın ikinci satırı panelde) | ✓ |
| P0-1 KK1 — ikinci kayıt 422 | `…_AWithdrawalTheFirmSaysCameBeforeTheDeliveryOfItsDay_AndItsReceipt_OweOneRefund_TheReceiptsSecondIs422_P01` | kırmızı (teslim almanın satırı doğdu / 404) | ✓ |
| P0-1 KK1 — DB kuralı | `ARefundRowBeyondTheWithdrawnUnits_IsRefusedByTheDatabase_P01` | `Assert.Throws() Failure: No exception was thrown` (beklenen `DbUpdateException`) | ✓ (23514) |
| P0-1 KK2 — ödenen toplam | `ProcessRefund_ARefundThatWouldPassThePaidTotal_Is422_AndWritesNothing_P01` | `Expected: UnprocessableEntity, Actual: SeeOther` | ✓ |
| P0-2 KK3 — küçük kimlik | `OrderConfirmationTests.ANewOrderFromTheSameCart_WhoseVariantIdIsSmallerThan…_P02` | `InvalidOperationException: The Variant lock … is asked after the Variant lock …: locks are taken as cart, orders by id, variants by id, coupon last (05 7.3.5)` | ✓ |
| P0-2 KK3 — kuponlu | `…_WithTheEarlierUnpaidOrdersCoupon_TakesTheCouponLast_P02` | `The Variant lock … is asked after the Coupon lock …` | ✓ |
| P0-2 KK3 — büyük kimlik | `…_WhoseVariantIdIsLargerThan…_P02` | yeşil kalır (beklenen: sıra zaten doğru; iki yönü birlikte sınar) | ✓ |
| P1-5 KK4 | `AfterSalesScreenTests.TheWithdrawalScreen_OnTheDeliveryDay_…_KK4_P15`; Unit `AfterSalesPeriodRulesTests.AfterDelivery_…_P15` | sayfa metni "beyanınızdan"; Unit `Assert.True() Failure` | ✓ |
| P1-5 KK5 | `TheTerminationScreen_AndItsLastStep_NameTheShippingFee_OnlyWhenTheOrderWasChargedOne_KK5_P15(fee: 0, named: False)` | `Expected: False, Actual: True` | ✓ |
| P2-10 KK6 | `TheOrderPage_OfAnOrderCancelledBeforeItWasPaid_ShowsNotPaid_NotFailed_KK6_P210`; Unit `StatusBadgesT605Tests…_P210` | Unit `Expected: Badge { Text = Ödenmedi }, Actual: Badge { Text = Başarısız }` | ✓ |
| P2-11 KK6 | `TheOrderPage_OfAnOrderThatClosedWithoutShipping_DoesNotSayDelivered_KK6_P211`; `OrderDetailPageTests.ThePanel_OfAnOrderThatClosedWithoutShipping_…_P211_KK6`; Unit `StatusBadgesT605Tests.ClosedWithoutShipping_…_P211`, `OrderOperationCatalogTests.ReceivingReturnedGoods_IsClosed_WhenTheOrdersGoodsNeverWentOut_…_P211_KK6` (Delivered ve Cancelled, kargo bilgisiz) | Unit `Expected: False, Actual: True` (iade teslim açık) | ✓ |
| P2-12 KK7 | `TheDefectClaimScreen_OfAOneUnitItem_SaysTheDefectiveUnits_AndOfAMultiUnitItemAsksThem_KK7_P212` | `Sub-string not found` ("Ayıplı adet: 1") | ✓ |
| P2-13 KK8 | `TheOrderPage_ShowsTheRefundMade_AndTheDownloadRightLeft_KK8_P213` | `Assert.Contains() Failure: Sub-string not found` | ✓ |

Değişinimde yeşil kalan ve kalması beklenen: `ProcessRefund_AWithdrawalAfterTheDelivery_OwesAtItsReceiptOnly_P01` (teslimden sonra teslim alma zaten borçlanır — gerileme koruması), KK5'in `fee > 0` kolu, P0-2 büyük kimlik.

**Çıkış yolları.**
- `ProcessRefund` ikinci kayıt: 422 (`ConditionNotMet`) — siparişin kaydı, kural ihlali; yabancı anahtar 404 (`07` hata kodu kuralı; yönetici ⚠1 kararı). Yazım yok, sipariş sürümü artmaz.
- Ödenen toplam aşımı: 422 `AmountExceeded`, yazım yok.
- DB tetikleyicisi: uygulama yolu önce kuralla reddeder; tetikleyiciye düşen yazım (kuralı atlayan yeni bir yol ya da elle SQL) 23514 ile işlemi bütünüyle geri alır — satır yazılmaz.
- UC-27: onay ya sipariş oluşturur ya da hiçbir sayacı değiştirmeden reddedilir; rezervasyondan önce reddedilen onayda ertelenen serbest bırakmalar sonda tek yazımla yapılır (`finally` ertelemeyi kapatır).

**Geri alma.**
- Kod: PR'ın geri alınması (revert) yeter; şema dışı değişiklikler durum tutmaz.
- Göç: `Down` yazılmadı — göçler ileri yönlüdür (`09 §10.6` m.11). Kural yeni bir ileri göçle kaldırılır: `DROP TRIGGER refunds_withdrawal_quantity ON public.refunds; DROP FUNCTION public.refunds_withdrawal_quantity_check();`. Tetikleyici var olan satırları yargılamaz: önceden çift geri ödemesi yazılmış veritabanında göç düşmez, geri ödeme satırı ticari kayıttır ve silinmez (`06 §4.33` Silme davranışı); böyle bir çifti firma bilir (demo veritabanı). Ön temizlik yapılmadı — gerekçe bu.
- Rozet metinleri yalnız gösterimdir; saklı değer değişmediği için geri almada veri işi yoktur.

## Kabul Kriterleri Kontrolü

| # | Kriter | Sonuç | Kanıt |
|---|---|---|---|
| 1 | P0-1 tek yükümlülük; ikinci kayıt DB kısıtı ve `ProcessRefund` kuralıyla reddedilir; bekleyen listede ve IBAN isteğinde ikinci kayıt yok | ✓ | `OrderDetailPageTests.ProcessRefund_TheDemosPageDeclarationOnTheDeliveryDay_…_TheSecondIsRefused422_P01_KK1`, `…_AWithdrawalTheFirmSaysCameBefore…_TheReceiptsSecondIs422_P01`, `…_AWithdrawalAfterTheDelivery_OwesAtItsReceiptOnly_P01`, `ARefundRowBeyondTheWithdrawnUnits_IsRefusedByTheDatabase_P01` |
| 2 | P0-1 ödenen toplam aşılamaz | ✓ | `ProcessRefund_ARefundThatWouldPassThePaidTotal_Is422_AndWritesNothing_P01` |
| 3 | P0-2 kilitler tek seferde, kimlik sırasıyla; iki kimlik sırası | ✓ | `OrderConfirmationTests.ANewOrderFromTheSameCart_WhoseVariantIdIs{Smaller,Larger}ThanTheEarlierUnpaidOrders_IsPlaced_P02`, `…_WithTheEarlierUnpaidOrdersCoupon_TakesTheCouponLast_P02` |
| 4 | P1-5 cayma süresi metni | ✓ | `AfterSalesScreenTests.TheWithdrawalScreen_OnTheDeliveryDay_SaysTheRefundRunsFromTheGoodsArrival_KK4_P15`; Unit `AfterSalesPeriodRulesTests.AfterDelivery_TheCustomersPageDeclarationOnTheDeliveryDay_…_P15` |
| 5 | P1-5 kargo cümlesi koşullu | ✓ | `AfterSalesScreenTests.TheTerminationScreen_AndItsLastStep_NameTheShippingFee_OnlyWhenTheOrderWasChargedOne_KK5_P15` |
| 6 | P2-10, P2-11 durum ve düğmeler | ✓ | `AfterSalesScreenTests…_ShowsNotPaid_NotFailed_KK6_P210`, `…_ClosedWithoutShipping_DoesNotSayDelivered_KK6_P211`; `OrderDetailPageTests.ThePanel_OfAnOrderThatClosedWithoutShipping_OffersNoReturnReceiptNorCarrierCorrection_…_P211_KK6`; Unit `StatusBadgesT605Tests` (3), `OrderOperationCatalogTests.ReceivingReturnedGoods_IsClosed_WhenTheOrdersGoodsNeverWentOut_…_P211_KK6` |
| 7 | P2-12 ayıplı adet | ✓ | `AfterSalesScreenTests.TheDefectClaimScreen_OfAOneUnitItem_SaysTheDefectiveUnits_AndOfAMultiUnitItemAsksThem_KK7_P212` (`04 §5.19.3`: tek adette alan görünmez, talep o adedi taşır) |
| 8 | P2-13 geri ödeme ve kalan indirme hakkı | ✓ | `AfterSalesScreenTests.TheOrderPage_ShowsTheRefundMade_AndTheDownloadRightLeft_KK8_P213` |

### CI düzeltmesi 1 (2026-12-02)

PR #606'nın CI Integration işinde (run 46783969771) var olan üç test kırmızıydı (4849'dan 3); üçü yerelde aynı iletilerle yeniden üretildi.

| Test | Kırmızı ileti | Kök neden | Karar |
|---|---|---|---|
| `StateRolePageTests.ThePanelsDetail_DrawsExactlyTheFormsOfTheOpenOperations_InEveryPairOfTheRows_KK2` | 6.3.9.9–6.3.9.10 `[Returns]` İptal edildi çiftlerinde "ReceiveReturnedGoods / RejectReturnedGoods is open but the page draws none of [receive-return-form-]" | **Ürün hatası (T605).** `ShipmentClosure.GoodsNeverWentOut`'un İptal edildi dalı teslim işaretli fiziksel kalemi görmüyordu: teslim işaretli kalemi olan kargo bilgisiz İptal siparişinde teslim almayı kapatıyor, reddetmeyi açık bırakıyordu; panel ikisini tek formda (`receive-return-form-`, 04 9.9.27) yalnız teslim alma açıkken çizdiğinden açık red çizilmiyordu. | Ürün düzeltildi: İptal dalı da "teslim işaretli fiziksel kalemi yok" koşulunu arar (`04 2.5.1`'in tanımı; `ShipmentClosure.cs:25-27`); red, teslim almanın formunda seçildiği için `GoodsNeverWentOut`'ta onunla birlikte kapanır (`OrderOperationCatalog.cs:87-89`). Test değişmedi. |
| `ItemRecordsTests.AwaitingReturnGoods_ShowsWhileUnitsAreOnTheWay_AndGoesWithTheLastOne` | `Assert.False() Failure — Expected: False, Actual: True` | **Testin beklentisi eski davranış.** Tohum teslim günü firma cevapsız beyanı "teslimden önce" sayıyordu; T605 P1-5 (K-1647 (2)) bu beyanı belgenin kuralıyla teslimden sonra sayar. | Spec gereği değişti (aşağıdaki tablo). |
| `PaymentAndShippingPagesTests.TheReturnAddressConfirmation_CountsTheItemsMarkedAwaitingTheReturnGoods_NotTheOtherAwaitedOnes_KK10` | `Expected [True, True, False], Actual [True, True, True]` | **Testin beklentisi eski davranış.** Üçüncü kalemin işaretsizliği aynı eski kurala (cevapsız teslim günü beyanı = teslimden önce) dayanıyordu. | Spec gereği değişti (aşağıdaki tablo). |

**Spec gereği değişen testler**

| Test | Değişiklik | Gerekçe ve belge atfı |
|---|---|---|
| `ItemRecordsTests.AwaitingReturnGoods_…` | Teslim günü beyanı firmanın "teslim beyandan sonra" cevabını taşır (`IsDeliveredBeforeDeclaration = false`) — işaret yine doğmaz; sona ters yön eklendi: cevap kaldırılınca (sayfa beyanı) işaret doğar (`ItemRecordsTests.cs:462-465, 486-488`). Beklenti gevşemedi, bir iddia arttı. | `02 §7.4.1` ve `06 §4.31` `IsDeliveredBeforeDeclaration`: cevapsız tek aynı gün beyanı teslim işaretinden sonra sayfadan gelen beyandır, teslimden sonra sayılır; "teslim beyandan sonra" cevabı beyanı teslimden önce sayar (K-608); K-1647 (2). |
| `PaymentAndShippingPagesTests.TheReturnAddressConfirmation_…_KK10` | İşaretsiz üçüncü kalemin teslim günü beyanı firmanın "teslim beyandan sonra" cevabını taşır (`PaymentAndShippingPagesTests.cs:816-823`); beklenen `[True, True, False]` ve onay cümlesindeki 2 değişmedi. | Aynı: `02 §7.4.1`, `06 §4.31`, K-608, K-1647 (2). Testin ölçtüğü şey (yalnız işaretli kalemler sayılır) korunur. |

Kırmızı → yeşil (ürün düzeltmesi): düzeltme geri alınmış kodla Unit `OrderOperationCatalogTests` 3/30 kırmızı (`…_StaysOpen_WhenAPhysicalItemCarriesTheDeliveryMark_…(Cancelled)` `Expected: False, Actual: True` — `GoodsNeverWentOut`; `…_IsClosed_WhenTheOrdersGoodsNeverWentOut_…(Delivered/Cancelled, false)` red açık), düzeltmeyle 30/30; Integration `StateRolePageTests` önce 1/1 kırmızı (yukarıdaki ileti), sonra 2/2 yeşil.

Tarayıcı gözlem testi (KK1 ekran davranışı) bu turda eklenmedi: KK1'in ekran davranışı (panel listesinde caymanın ikinci satırı yok, müşteride ikinci IBAN isteği yok) `OrderDetailPageTests.T605` KK1 testinde sunucunun çizdiği HTML ve veritabanı üzerinden zaten sınanıyor; tarayıcı düzeneğiyle aynı tohumu kurmak (panel oturumu + cayma → teslim → geri ödeme → IBAN zinciri) bu turun süre bütçesine sığmadı ve demo adımlarının tarayıcı senaryosu T608'in kapsamıdır (K-1642; aşağıdaki ⚠ 6).

### Öz denetim (bitiş kapısı 2)

> Bütün maddeler bu kapanış işçisi tarafından baştan, diff üzerinde `grep -n` ile denetlendi (önceki işçilerin bitmiş saydıkları dahil). CI düzeltmesi 1'de KK1–KK8 yeniden denetlendi; yalnız KK6 satırı ve "Sık FAIL (3), (4)" satırları değişti.

| Madde (kabul kriteri / KK) | Sonuç | Kanıt (dosya:satır, test adı) |
|---|---|---|
| KK1 — P0-1 kısıt ve kural; cayma → iade teslim → geri ödeme → IBAN → ikinci işlem reddedilir; kırmızı–yeşil, çıkış, geri alma | ✓ | `AfterSalesModule.PendingWork.cs:177-195` (`IsReceiptOwed`); `PanelRefundSteps.cs:76-81` (422/404); göç `20261201225700_AddRefundWithdrawalQuantityRule.cs:18-35`; `06 §4.33` Kısıtlar; test KK1 (IBAN girildikten sonra ikinci POST 422, yabancı anahtar 404, panelde caymanın satırı yok, kalemin açık IBAN isteği yok, tek `refunds` satırı); "Para kalemleri" bölümü |
| KK2 — ödenen toplam aşılamaz | ✓ | `PanelRefundSteps.cs:107-111`; `…_ARefundThatWouldPassThePaidTotal_Is422_AndWritesNothing_P01` |
| KK3 — P0-2 iki kimlik sırası | ✓ | `OrderConfirmation.cs:181-191`, `OrderCounters.cs:88-110`; `OrderConfirmationTests.Uc27.cs` (küçük, büyük, kuponlu) |
| KK4 — cayma süresi metni | ✓ | `AfterSalesPeriodRules.cs:93`; `OrderScreenTexts.cs:85-92` (`fromGoodsArrival`); `…_KK4_P15`, Unit `…_P15` |
| KK5 — kargo cümlesi koşullu | ✓ | `_OperationScreen.cshtml` `screen.IsShippingFeeCharged`; `OrderScreenModels.cs:391`; `…_KK5_P15` |
| KK6 — P2-10, P2-11 | ✓ | `StatusBadges.cs` `NotPaid`, `ClosedWithoutShipping`, `ForOrder`; `ShipmentClosure.cs` (tek kural evi: `ClosedWithoutShipping`, `GoodsNeverWentOut`); `OrderOperationCatalog.cs:82, 87-89`; bu kapanışta ek: bütünüyle iptal edilmiş, kargo bilgisi olmayan siparişte de iade teslim alma kapalı (`GoodsNeverWentOut`). **CI düzeltmesi 1:** İptal dalı da teslim işaretli fiziksel kalemi arar (`ShipmentClosure.cs:25-27`; `04 2.5.1`), red teslim almayla birlikte kapanır (aynı form, 04 9.9.27); Unit `…_StaysOpen_WhenAPhysicalItemCarriesTheDeliveryMark_…_P211_KK6`, `…_IsClosed_WhenTheOrdersGoodsNeverWentOut_…` (red iddiası); Integration `StateRolePageTests` KK2 yeşil |
| KK7 — P2-12 adet | ✓ | `_DefectClaimScreen.cshtml` (çok adette alan, tek adette "Ayıplı adet: 1"); `…_KK7_P212` |
| KK8 — P2-13 görünürlük | ✓ | `_OrderPage.cshtml:118-122`, `:174-175`; `…_KK8_P213` |
| `09 §25` ilgili satırlar; güvenlik taraması | ✓ | PR açıklamasında soru–cevap; yeni uç yok, yetki denetimi değişmedi (panel adımları var olan yetkiyle), SQL göçte sabit metin, kullanıcı girdisi yok |
| Sık FAIL (1) tarama istisnası dar mı | ✓ | `MigrationSourceScan.RowUpdate` istisnası yalnız `UPDATE OF … ON`; `AuditTrail.cs` karşı örneği hâlâ ihlal |
| Sık FAIL (2) hedefi bu task olan kalem | ✓ | `grep -rn "T605" Docs/DEFERRED_BACKLOG.md Docs/DEFERRED_BACKLOG.d/` — hedefi T605 olan açık kalem yok |
| Sık FAIL (3) tek kural evi | ✓ | Teslim sırası `AfterSalesPeriodRules.IsAfterDelivery` (bütün çağıranlar aynı işlev); kargolanmadan kapanış `ShipmentClosure` (`ClosedWithoutShipping` ve `GoodsNeverWentOut` aynı "teslim işaretli fiziksel kalem yok" koşulunu taşır — CI düzeltmesi 1); rozet `StatusBadges.ForOrder` |
| Sık FAIL (4) var olan testler | ✓ | CI'daki üç kırmızı kök nedeniyle kapatıldı (CI düzeltmesi 1); önceki işçinin koşamadığı sınıflar dahil "Test Sonuçları"ndaki bütün sınıflar yeşil |

## Test Sonuçları

| Tür | Sonuç | Komut | Çıktı özeti |
|---|---|---|---|
| Unit (CI düzeltmesi 2, birleştirme sonrası) | ✓ | `dotnet test --project tests/Shopfolio.UnitTests --no-build` (TAM) | 8370/8370 |
| Integration (CI düzeltmesi 2, birleştirme sonrası) | ✓ | üç çağrı: `--filter-class "*.OrderDetailPageTests" "*.AfterSalesScreenTests" "*.OrderPageTests" "*.StateRolePageTests" "*.PageFormPatternTests"` · `"*.CartPageTests" "*.CheckoutPageTests" "*.StorefrontFrameTests" "*.StorefrontSearchAndProductTests" "*.LegalTextTests" "*.OrderConfirmationTests"` · `"*.ConcurrencyTests" "*.MigrationBundleTests" "*.WithdrawalRightTests"` | 185/185 · 199/199 · 52/52. **TAM: CI** |
| Tarayıcı (CI düzeltmesi 2) | ✓ | `AccessibilityAuditTests.EveryScreenOfTheInventory_…_KK2` firefox betikli; chromium iki yol; `OrderPageThumbnailObservationTests` chromium | firefox 1/1, chromium 2/2, küçük resim 2/2 (tek yöntem koşusunda kümenin ölçüt kaydı eksik diye toplama temizliği uyarısı — küme tek çağrıda koşulmadığı için beklenen; test sonuçları yeşil) |
| Unit (CI düzeltmesi 1) | ✓ | `dotnet test --project tests/Shopfolio.UnitTests --no-build` (TAM) | 8341/8341 |
| Integration (CI düzeltmesi 1) | ✓ | üç çağrı: `--filter-class "*.ItemRecordsTests" "*.PaymentAndShippingPagesTests" "*.OrderAccessTests" "*.ConcurrencyTests" "*.CouponTests" "*.WithdrawalRightTests"` · `"*.BranchFlowTests" "*.DeliveryPeriodTests" "*.AccountAddressAndOrderHistoryPageTests" "*.PageFormPatternTests" "*.ModelRuleTests"` · `"*.StateRolePageTests"` | 207/207 · 72/72 · 2/2; CI'daki üç kırmızı yeşil. **TAM: CI** |
| Unit | ✓ | `dotnet test --project tests/Shopfolio.UnitTests --no-build` (TAM) | 8339/8339 |
| Integration (T605 testleri) | ✓ | `--filter-method "*_P01" "*_P01_KK1" "*_P02" "*_KK4_P15" "*_KK5_P15" "*_KK6_P210" "*_KK6_P211" "*_P211_KK6" "*_KK7_P212" "*_KK8_P213"` | değişinimde 13/16 kırmızı; geri alınınca ilgili sınıf koşusunda yeşil |
| Integration (ilgili sınıflar) | ✓ (kısmi) | `--filter-class "*.OrderDetailPageTests" "*.AfterSalesScreenTests" "*.OrderConfirmationTests" "*.OrderOperationScreenTests" "*.CustomerOperationsTests" "*.StateRolePageTests"` | 136/136 geçti, 0 kırmızı; koşu 590 sn sınırında kesildi (bütün sınıflar tamamlanmadı) |
| Integration — önceki işçi | ✓ | `OrderDetailPageTests` + `AfterSalesScreenTests` + `OrderConfirmationTests` | 173; üç kırmızı düzeltildi |
| Integration — önceki turda koşulmayanlar | ✓ | `OrderAccessTests`, `ConcurrencyTests`, `CouponTests`, `ItemRecordsTests`, `WithdrawalRightTests`, `BranchFlowTests`, `DeliveryPeriodTests`, `AccountAddressAndOrderHistoryPageTests`, `PageFormPatternTests`, `ModelRuleTests` | CI düzeltmesi 1'de koşuldu (yukarıdaki satır); **TAM: CI** |
| Biçim | ✓ | `dotnet format Shopfolio.slnx --no-restore --include <değişen .cs>` | değişiklik yok |

## Altyapı Değişiklikleri

- **Şema/migration:** Var — `20261201225700_AddRefundWithdrawalQuantityRule` (kısıt tetikleyicisi + fonksiyon; projede ilk tetikleyici, K-1647 (1)). Model anlık görüntüsü değişmez.
- **Config / ortam değişkeni:** Yok
- **Paketleme / dağıtım:** Yok
- **Yeni bağımlılık:** Yok

## Commit & PR

- **Branch:** `task/T605-siparis-ve-para`
- **Commit:** `589154e3`, `2f4e2e28`, `9b024e37`, `a40e4b62` (kod) ve bu kapanışın commit'leri
- **PR:** #606
- **CI:** doğrulayıcı okur
- **Post-merge run'lar:** *(validator doldurur)*

## Dış Varsayımlar

Dış varsayım: yok — iş veritabanı ve sayfa katmanında; dış sistem çağrısı eklenmedi.

## Known Limitations / Follow-up

| # | Kalem | Backlog ID | Neden ertelendi |
|---|---|---|---|
| — | Ertelenen kalem yok | — | Demo adımlarının tarayıcı senaryosu T608'in kapsamındadır (K-1642); backlog kalemi açılmadı |

## ⚠ Kararlar (yönetici kabulü, PR'da aynı numaralarla)

1. Rozet metinleri "Ödenmedi" ve "Kargolanmadan kapandı"; saklı durum değerleri değişmez (`06 §4.17` eksen kısıtı, `03` S10) — K-1647 (3), (4).
2. Göçte `Down` yok; geri alma tetikleyiciyi düşüren yeni ileri göç (`09 §10.6` m.11).
3. Göç taramasında `UPDATE OF … ON` için dar istisna; karşı örnek (`AuditTrail.cs`'teki satır güncellemesi) hâlâ yakalanır.
4. Var olan test tohumunun sipariş toplamı düzeltildi (`OrderDetailPageTests.Refunds.cs`); test beklentisi değişmedi.
5. `ProcessRefund` ikinci kayıt 422, yabancı anahtar 404 (`07` hata kodu kuralı).
6. Tarayıcı (E2E) senaryosu bu task'ta yazılmadı: demo adımlarının tarayıcı testi T608'in kapsamıdır (K-1642 — T608 bütün bulguları uçtan uca tarar); bu task Integration (sayfa HTML'i + veritabanı) ve Unit testleriyle kanıtlar.
7. (CI düzeltmesi 1) Malı hiç çıkmamış siparişte iade malını reddetmek de teslim almayla birlikte kapalıdır: red teslim almanın formunda seçilir (04 9.9.27) ve `04 2.5.1` "iade malını teslim alma işlemleri sunulmaz" der; teslim işaretli fiziksel kalemi olan sipariş "malı hiç çıkmamış" sayılmaz.

## Doğrulama — tur 1 (2026-12-02, bağımsız doğrulayıcı)

**Verdict: ✗ FAIL** — 3 bulgu, düzeltme gerekli.

| # | Bulgu | Sınıf / önem | Kanıt |
|---|---|---|---|
| 1 | Müşteri sipariş sayfasında indirme hakkı dolunca `04 §5.16.13`'ün kalıcı mesajı ("İndirme hakkınız doldu…") çıkmıyor; yerine "Kalan indirme hakkı: 0" yazıyor. `_OrderPage.cshtml`'e eklenen `@if (… DownloadsLeft …)` bloğu var olan `else if (download is { IsAvailable: false })` dalını kendine bağladı; izinli her dijital kalemde mesaj dalı ölü. | S2 · ORTA | Tarayıcı (chromium): `download_count = 3` → mesaj YOK, "Kalan indirme hakkı: 0", İndir düğmesi 0 |
| 2 | CI E2E (advisory) üç motorda 18 testte kırmızı (`AccessibilityAuditTests` ×6, `ValidationStateTests` ×6, `AccessibilityStatesTests` ×6): `form#correct-carrier-form` beklenirken zaman aşımı. Tarayıcı tohumunun "delivered" siparişi (Teslim edildi, kargo bilgisi ve teslim işareti yok) yeni kuralla "kargolanmadan kapandı" sayılıyor, kargo düzeltme formu kalkıyor. main'de E2E yeşil. | S2 · ORTA | run 46794654848 job 143168619084; yerelde `ValidationStateTests…_KK2` (E-37 CorrectCarrier) chromium iki yolda aynı hatayla kırmızı |
| 3 | Panel üye kaydının sipariş listesi (`Members.cshtml.cs:334`) `StatusBadges.ForOrder`'ı bayraksız çağırıyor; `CustomerOrderRow` kargolanmadan kapanma bilgisini taşımıyor — kargolanmadan kapanan sipariş orada "Teslim edildi" görünür (`04 §2.5.1` notu, K-1647 (4); KK6). Öz denetimin "tek kural evi" satırı bu çağıranı kaçırmış. | S1 · DÜŞÜK | `grep -rn "ForOrder(" src` — tek bayraksız çağıran |

Karşılanan: KK1, KK2, KK3, KK4, KK5, KK7 ekranda (tarayıcı) ve testte; KK6 ve KK8 bulgu 3 ve 1 dışında karşılandı. Değişinim kırmızı–yeşil doğrulayıcı tarafından iki turda yeniden yapıldı (11 düzeltme). K-notu: D-1900 (tetikleyici eşzamanlı iki işlemde tutmuyor; uygulama yolu sipariş kilidiyle güvende). Ayrıntı: doğrulama raporu r1.

## Düzeltme 1 (2026-12-02)

> Üç bulgu, D-1900 (yönetici kararı 1: bu PR'da kapanır) ve B-13 (yönetici kararı 2: durum düzeltme e-postası). Her kalem için önce kırmızı test, sonra düzeltme. Commit'ler `cba7616d`, `b4c6a571` ve bu turun commit'i.

| Kalem | Ne yapıldı | Test | Kırmızı (düzeltmeden önce) | Yeşil |
|---|---|---|---|---|
| Bulgu 1 (KK8, ORTA) | `_OrderPage.cshtml:117-125` kalan hak satırı `IsAvailable: true` dalının içine alındı; zincir main'deki gibi (ret → düğme + kalan hak → hak dolunca `AllowanceUsedText`) | `AfterSalesScreenTests.TheOrderPage_OfAUsedUpRight_ShowsTheLastingNotice_InTheButtonsPlace_KK8_P213` (`download_count = allowance = 3`); var olan KK8 testine `DoesNotContain(AllowanceUsedText)` | `Assert.Contains() Failure: Sub-string not found` (mesaj yok) | ✓ |
| Bulgu 2 (KK6, ORTA) | Kök neden: üretimde fiziksel kalemli siparişin kargo bilgisi olmadan Teslim edildi'ye giden meşru tek yolu kapanıştır (ödeme öncesi kapanan fiziksel kalem, S10); S6 ve S11 S5'ten sonradır, kargo bilgisi `RecordShipment` ile yazılır, boş bilgi reddedilir, silen yazım yok. **Kural doğru → tarayıcı tohumu gerçekçi yapıldı:** `BrowserSeed.RecordShipmentAsync` Teslim edildi tohumlarına kargo bilgisi yazar (`other_carrier_name = 'Örnek Kargo'`, `tracking_number = 'OK 123'`; listede olmayan firma → takip bağlantısı çizilmez). Teslim işareti eklenmedi (⚠ 8) | `ValidationStateTests`, `AccessibilityStatesTests` chromium iki yol | CI E2E 18 kırmızı (`form#correct-carrier-form` yok); yerelde `ValidationStateTests…_KK2` (E-37) aynı iletiyle | chromium iki yol: `ValidationStateTests` + `AccessibilityStatesTests` 115/117 (kalan 2 tek başına 2/2, aşağıda); `AccessibilityAuditTests` (`SHOPFOLIO_BROWSER_CLUSTER=audit`) Scripted 1/1, Scriptless 1/1 |
| Bulgu 3 (KK6, DÜŞÜK) | `CustomerOrderRow.ClosedWithoutShipping` (`required`), `CustomerOrderReader.ListAsync` `ShipmentClosure.FindAsync` ile doldurur, `Members.cshtml.cs:334` geçer. Yapısal güvence: `StatusBadges.ForOrder`'ın `= false` varsayılanı kaldırıldı; `MemberOrderRow`, `PanelOrderRow`, `OrderPageSummary` bayrağı `required` — unutulan yüzey derlenmez | `MemberRecordPageTests.TheBoundOrders_OfAnOrderThatClosedWithoutShipping_ShowItsBadge_AndAShippedOneStaysDelivered_KK6_P211` | `Assert.Equal() Failure: Expected: 1 Actual: 0` | ✓ |
| D-1900 (yönetici kararı 1; doğrulayıcı K1) | Tetikleyici toplamdan önce caymanın satırını kilitler: `PERFORM 1 FROM public.withdrawals w WHERE w.id = NEW.withdrawal_id FOR NO KEY UPDATE;` (`20261201225700_AddRefundWithdrawalQuantityRule.cs:33`). Düz `FOR UPDATE` değil: geri ödemenin yabancı anahtarı aynı satıra `KEY SHARE` ister, iki eklemeyi kilitlenmeye sokardı. Göç main'e girmediği için dal içi aynı göç düzeltildi (`09 §10.6` m.7 yalnız yayımlanmış göçü bağlar). Kilit yeri `09 §10.2` m.5'e yazıldı (v0.39); eşzamanlılık kaynak taraması kilit metnini yalnız `ProductLocks` ve bu göç dosyasında (tam yol, yalnız NO KEY biçimi) kabul eder | `OrderDetailPageTests.TwoOpenTransactions_EachWritingARefundOfTheSameWithdrawnUnit_TheSecondWaitsAndIsRefused_D1900` (iki `AppDbContext`, iki açık işlem, uygulama kilidi yok); Unit `ConcurrencySourceScanTests.Scan_InTheRefundWithdrawalQuantityRule_AllowsOnlyTheNoKeyRowLockText_AndAnotherMigrationNone_D1900` | göç dosyası `cba7616d` sürümüne alınıp derlendi, paket yeniden kuruldu: `Assert.Throws() Failure: No exception was thrown — Expected: typeof(DbUpdateException)` (iki satır da commit). Tarama: değişiklik önce `ApplicationSource_TakesLocksAndWritesCountersOnlyInTheirPlaces`'i kırdı | dosya geri alındı, yeniden derlendi + paket: 1/1 yeşil (ikinci `SaveChanges` bekler, birinci commit, ikinci 23514 `refunds_withdrawal_quantity`, sonda 1 satır); tarama yeşil |
| B-13 (yönetici kararı 2; ⚠ 2 eski) | `StatusCorrectedNotice` dördüncü zorunlu alan `bool ClosedWithoutShipping` (varsayılan yok); `OrderTransitions.Correction.cs` bayrağı `ShipmentClosure.FindAsync` ile doldurur (rozetle aynı kural evi); değer yalnız `true` ise yazılır (eski kayıtlar değişmez), Delivered dışında atar, okumada geçersiz değer → bildirim yok; şablon "Kargolanmadan kapandı" (`CustomerNoticeTemplates.AfterOrder.cs:122`) | `CustomerNoticeAfterOrderTemplateTests.B13_OfAnOrderThatClosedWithoutShipping_WritesTheBadgesText_NotDelivered_P211`; `B13_ClosedWithoutShipping_OnAnotherStatusThanDelivered_IsRefused_AndAnotherValueIsNoNotice`; round-trip listesine bayraklı satır | `Assert.Contains() Failure: Sub-string not found` | ✓ |

**Çıkış ve geri alma (D-1900).** Tetikleyiciye düşen ikinci yazım 23514 ile işlemi bütünüyle geri alır; uygulama yolu (sipariş kilidi + sürüm) önceki gibi 409/422 verir. Geri alma: yeni ileri göçle `DROP TRIGGER refunds_withdrawal_quantity ON public.refunds; DROP FUNCTION public.refunds_withdrawal_quantity_check();` (kilit fonksiyonla birlikte düşer). Backlog: `DEFERRED_BACKLOG.d/T605.md` D-1900 `✅ Çözüldü → T605`. Belgeler: `06 §4.33` Kısıtlar (v0.51 içinde), `09 §10.2` m.5 (v0.39), K-1647 (6), (7).

**Rozet yüzeyleri (Bulgu 3 + B-13) — hepsi `ShipmentClosure` tek kural evinden.**

| Yüzey | Yer | Bayrağın kaynağı |
|---|---|---|
| Müşteri sipariş sayfası | `OrderPageModels.cs` → `StatusBadges.ForOrder` | `ShipmentClosure.FindAsync` (`OrderAccess.cs`) |
| Müşteri sipariş geçmişi | `OrderHistory.cshtml.cs` | `CustomerOrderReader` → `ShipmentClosure.FindAsync` |
| Panel sipariş listesi | `Orders.cshtml.cs` | `PanelOrderListReader` → `ShipmentClosure.FindAsync` |
| Panel sipariş ayrıntısı | `OrderDetail.cshtml.cs` | `OrderOperationFacts` → `ShipmentClosure` |
| Panel üye kaydı listesi (Bulgu 3) | `Members.cshtml.cs:334` | `CustomerOrderReader` → `ShipmentClosure.FindAsync` |
| B-13 durum düzeltme e-postası (B-13) | `CustomerNoticeTemplates.AfterOrder.cs:122` | `OrderTransitions.Correction.cs` → `ShipmentClosure.FindAsync` |
| Panel süzgeç seçenekleri, düzeltme dönüş durumu, dışa aktarım | `Orders.cshtml.cs:104-111`, `OrderDetail.Corrections.cs:178`, `OrderExport` | rozet değil (saklı değerin adı / geçiş hedefi / durum yazmaz) |

**`AccessibilityStatesTests.EveryEmptyStateOfTheInventory_HasNoViolationOfTheScan_InTheWay_KK1`.** Önceki turda (sınıf koşusu içinde, Docker motoru çökmeden önce) iki yolda kırmızıydı. Bu turda tek başına koşuldu (`--filter-method "*EveryEmptyStateOfTheInventory*"`, chromium): Scripted + Scriptless **2/2 yeşil**. Tohum değişikliği bu testin yolunda kargo bilgisi dışında bir şey değiştirmiyor; CI r1 kırmızı listesinde de yoktu; tek başına iki yolda yeşil olduğu için main karşılaştırması gerekmedi (önceki kırmızı aynı koşudaki Docker motoru kararsızlığıyla örtüşür).

**Integration (bu tur):** `OrderDetailPageTests`, `MemberRecordPageTests`, `AfterSalesScreenTests`, `StateRolePageTests`, `PageFormPatternTests`, `OrderPageTests` 202/202 · `AccountAddressAndOrderHistoryPageTests`, `StatusCorrectionTests`, `CustomerNoticeAfterOrderQueueTests`, `NotificationMapQueueTests`, `DispatchRetryAndMarkTests`, `MigrationBundleTests` 125/125 · **TAM: CI**. Unit TAM (önceki adım, aynı kod): 2599/2599 + 5698/5698. Build `-warnaserror` 0/0.

**⚠ (düzeltme 1).**
8. Tarayıcı tohumuna teslim işareti eklenmedi (⚠ 1 kabul, yönetici kararı 3): teslim tarihi tarih düzeltme formunu açar ve `ValidationStateTests.EveryFormWithFieldsOfTheWalk…` vakası olmayan bir form bulur; cayma/ayıp süreleri de değişir. Kargo bilgisi tek başına üretimdeki Teslim edildi siparişin asgari gerçekçi hâlidir (kargo bilgisi S5'te yazılır, teslim işareti isteğe bağlı).

### Öz denetim (düzeltme 1, baştan)

| Madde | Sonuç | Kanıt |
|---|---|---|
| KK1 — P0-1 kısıt ve kural; kırmızı–yeşil, çıkış, geri alma | ✓ | Yukarıdaki "Para kalemleri" + D-1900 satırı: eşzamanlı iki açık işlemde de tutar (`…_D1900` kırmızı `No exception was thrown` → yeşil); `AddRefundWithdrawalQuantityRule.cs:33`; geri alma ileri göçle |
| KK2 — ödenen toplam | ✓ | `PanelRefundSteps.cs:107-111`; `…_ARefundThatWouldPassThePaidTotal_Is422_AndWritesNothing_P01` (bu tur 202/202 içinde) |
| KK3 — iki kimlik sırası | ✓ | Bu turda kod değişmedi; `OrderConfirmationTests.Uc27` (önceki tur yeşil, CI) |
| KK4 — cayma süresi metni | ✓ | Değişmedi; `AfterSalesScreenTests…_KK4_P15` (bu tur yeşil) |
| KK5 — kargo cümlesi | ✓ | Değişmedi; `…_KK5_P15` (bu tur yeşil) |
| KK6 — P2-10, P2-11 durum ve düğmeler | ✓ | Bulgu 3 (üye kaydı) + B-13 (e-posta) — yüzey tablosu, `ForOrder` varsayılansız; Bulgu 2 tohum (kural doğru, gerekçe yukarıda); `MemberRecordPageTests…_KK6_P211`, `B13_…_P211` |
| KK7 — ayıplı adet | ✓ | Değişmedi; `…_KK7_P212` (bu tur yeşil) |
| KK8 — görünürlük | ✓ | Bulgu 1: `_OrderPage.cshtml:117-125`; `…_OfAUsedUpRight_…_KK8_P213` |
| Sık FAIL (1) tarama istisnası dar | ✓ | `ConcurrencySourceScan.cs:47, 73` tam yol + yalnız NO KEY biçimi; başka göçte kilit metni ihlal (`…_AndAnotherMigrationNone_D1900`) |
| Sık FAIL (2) hedefi bu task olan kalem | ✓ | D-1900 `✅ Çözüldü → T605` ve karşılandı (test + belge) |
| Sık FAIL (3) tek kural evi | ✓ | `ShipmentClosure` bütün rozet yüzeylerinde ve B-13'te (tablo) |
| Sık FAIL (4) var olan testler | ✓ | Integration 327/327; tarayıcı chromium iki yol: 115/117 + KK1 2/2, `AccessibilityAuditTests` 1/1 + 1/1 (firefox/webkit CI E2E) |
| Sık FAIL (6) aynı kuralı anan öteki yerler | ✓ | `06 §4.33`, `09 §10.2` m.5, K-1647 (6), (7), STATUS 09 satırı v0.39 |

## CI düzeltmesi 2 (2026-12-02)

**1. main birleştirmesi (T607 #605, `f539eccf`).** `git merge origin/main` (rebase değil). Çakışan dört dosya:

- `Docs/04_UI_SPECS.md` — iki taraf da sürüm artırmıştı (dal v0.63, main v0.63 + v0.64). Main'in girişleri korundu, T605 girişi **v0.65** olarak en üste yazıldı (başlık v0.65).
- `Docs/06_DATA_MODEL.md` — iki taraf da v0.50 açmıştı. Main'in v0.50'si korundu, T605 girişi **v0.51** (başlık v0.51, tarih 2026-12-02).
- `Docs/PRODUCT_DISCOVERY_STATUS.md` — belge tablosunda main satırları; 04 ve 06 satırlarına T605 girişi yeni numarayla (v0.65, v0.51) eklendi; karar tablosunda K-1647 (dal) ve K-1649 (main) iki satır.
- `tests/Shopfolio.IntegrationTests/Browser/BrowserSeed.cs` — iki yardımcı da korundu: dalın `RecordShipmentAsync` (teslim edilmiş tohum siparişin kargo bilgisi) ve T607'nin `NewOrderWithPictureAsync`.

Otomatik birleşenler: `_OrderPage.cshtml` (T607 küçük resim `width/height` + T605 kalan indirme satırı, ikisi de duruyor), `IMPLEMENTATION_STATUS.md` (yalnız T605 satırı dalın). Bu rapordaki ve `STATUS_CHANGELOG.d/T605.md`'deki belge sürüm anmaları yeni numaralara çekildi (06 v0.51, 04 v0.65). T607 göç eklemedi; son göç T605'in `20261201225700_AddRefundWithdrawalQuantityRule`, sıra çakışması yok. Çakışma işaretçisi kalmadı (`git grep -nE "^(<{7}|>{7}) "` boş).

**2. CI E2E (advisory) firefox kırmızısı (koşu 46830500119).** Düşen: `AccessibilityAuditTests.EveryScreenOfTheInventory_…_KK2(firefox, Scripted)` — hata iletisi bölümünün bir form probunda gönderim düğmesinden sonra 30 sn içinde gezinme "Commit" olmadı (`ValidationStateTests.cs:388`). CI günlüğü hangi formun probu olduğunu yazmıyor. Değerlendirme:

- Dalın ürün değişikliği sipariş/satış sonrası ekranlarına dokunuyor (`git diff origin/main...HEAD --stat`: `_OrderPage`, `_OperationScreen`, `_DefectClaimScreen`, panel sipariş ekranları, tohumdaki kargo bilgisi). Bu yüzden "dokunmuyor" denmedi, aynı test bu dalın birleştirilmiş koduyla **yerelde firefox betikli yolda koşuldu: 1/1 yeşil** (bütün ekranların bütün form probları gönderildi ve cevap sayfası geldi). Chromium iki yol 2/2 yeşil. CI'da da öteki beş motor/yol birleşimi yeşildi.
- Aynı ekranlar her motorda aynı HTML'i verir; düğmenin gönderimi engelleyen bir değişikliği her motorda düşerdi. Firefox'a özgü, tek koşuda görülen gezinme zaman aşımı, testteki notta anılan bilinen Firefox kararsızlığıyla (T552 CI 44135791843; D-1740 (b)) aynı biçimde.
- Sonuç: kod ve test değiştirilmedi (süre artırılmadı). Firefox gezinme zaman aşımı; yerel firefox ve chromium koşuları yeşil; CI yeniden koşusunda bakılacak. Yeniden görülürse kayıt artefaktından (`browser-observations`) düşen formun anahtarı okunur.

**Öz denetim (birleştirme sonrası, değişen satırlar).** Birleştirmenin `src` altında dala getirdiği 20 dosyanın hiçbiri para dosyası değil (geri ödeme, cayma, UC-27, tetikleyici dosyaları değişmedi; `git diff origin/task/T605-siparis-ve-para HEAD --stat -- src`). Para kuralları yerinde: tetikleyici + `FOR NO KEY UPDATE` (`AddRefundWithdrawalQuantityRule.cs`), ödenen toplam tavanı (`PanelRefundSteps.cs`), UC-27 kilit sırası (`OrderConfirmation.cs:181` `DeferReleases`), rozetler (`StatusBadges.cs:56, 59`). Kabul kriterleri KK1–KK8'in testleri birleştirilmiş kodla yeşil (yukarıdaki Integration ve Unit satırları: `OrderDetailPageTests`, `AfterSalesScreenTests`, `OrderPageTests`, `OrderConfirmationTests`, `ConcurrencyTests`, `MigrationBundleTests`). T607 davranışı da korunuyor: T607'nin sınıfları (`CartPageTests`, `CheckoutPageTests`, `StorefrontFrameTests`, `StorefrontSearchAndProductTests`, `LegalTextTests`, `OrderPageThumbnailObservationTests`) yeşil. `dotnet format --include BrowserSeed.cs` değişiklik yok. Yeni backlog kalemi yok.

## Doğrulama — tur 2 (2026-12-02, bağımsız doğrulayıcı)

**Verdict: ✓ PASS** — doğrulanan uç `6a2f0cf2` (main `f539eccf` birleşik); bulgu yok, üç K-notu backlog'a.

- **Tur 1 bulguları kapandı:** (1) hak dolunca `04 §5.16.13`'ün kalıcı mesajı ekranda düğmenin yerinde, kalan hak satırı yok; (2) E2E CI koşusu 46932355198'de üç motor iki yolda yeşil (6 + 30 + 784), `form#correct-carrier-form` kargolanmış Teslim edildi siparişte var, kargolanmadan kapanmışta yok; (3) panel üye kaydı listesinde "Kargolanmadan kapandı". D-1900: iki açık psql bağlantısında ikinci ekleme birincinin bitişini ~4 sn bekledi, 23514 `refunds_withdrawal_quantity` ile reddedildi, tek satır kaldı.
- **Ekran (chromium, betikli):** adım 36 (kalan hak 2; dolan hakta kalıcı mesaj; geri ödeme listesi), 37 (kargo ücretsiz fesih ekranında kargo cümlesi yok; kargolanmadan kapanan sipariş müşteri sayfası, panel ayrıntı, panel liste ve üye kaydında "Kargolanmadan kapandı", panelde kargo düzeltme formu yok; fesihli kalemde iade teslim alma düğmesinin yokluğu `OrderDetailPageTests…_P211_KK6` ile), 38 (teslim günü cayma: "malın firmaya ulaşmasından"), 39 ("Ayıplı adet: 1"), 40 ("İptal edildi · Ödenmedi" müşteri, panel ayrıntı, panel liste), 42/58 (beyanda ödenmiş caymanın teslim alımında ikinci geri ödeme adımı yok, panel ana sayfada sipariş yok, DB tek satır). Adım 33 bu turda ekranda tekrarlanmadı: UC-27 kodu tur 1'den beri değişmedi (tur 1'de ekranda iki yön), `OrderConfirmationTests.Uc27` yeşil, `DeferReleases` bozulunca küçük kimlik ve kuponlu kırmızı.
- **Değişinim (14 bozma):** 13'ünde ilgili test kırmızı; `OrderTransitions.Correction.cs` B-13 bayrağı `false` yapılınca hiçbir test kırmızı olmadı (D-1913).
- **K-notları:** D-1912 (göç taramasının `OF` istisnası), D-1913 (B-13 bağlanış testi), D-1914 (K-1647'deki belge sürüm anmaları).
- **Yapım raporu karşılaştırması:** öz denetim tabloları ve kanıtlar var; uyuşmazlık: K-1647 satırındaki sürüm anmaları yeni numaralara çekilmemiş (D-1914); B-13 satırı kırmızı–yeşili şablon testine dayanıyor, bağlanışın değişinimi yapılmamış (D-1913).
