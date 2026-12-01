namespace Shopfolio.Modules.Payment.Contracts;

/// <summary>
/// The open surface of the Payment module (09 6 item 1; 05 3.4.1): what other modules, the pages and the commands may call. The module owns the payment records and the refund records (05 3.3.4).
/// The members arrive with the tasks that own the module's rules, as methods that take and give immutable records and join the caller's
/// database transaction (09 6 item 3).
/// The members of T317 are the payment axis's records (05 4.5.3, 4.6; 06 4.32-4.34): they are called by the transition unit under the order's row
/// lock, write into the caller's open transaction and save nothing; the unit raises the order's version once for the whole operation (06 2.6.4).
/// No member makes an amount: a refund's amount is the refund's own, and the late payment's refund is the paid total the caller hands in.
/// </summary>
public interface IPaymentModule
{
    /// <summary>True when a payment with the provider's transaction id is already in the payment records (05 4.5.3: the same payment is processed once; K-970).</summary>
    Task<bool> IsPaymentRecordedAsync(string providerTransactionId, CancellationToken ct);

    /// <summary>
    /// Writes the provider's card payment to the order's payment record (06 4.32): the transaction id, and the O1 that approved it - empty on a payment
    /// that came late to a cancelled order or a second payment to a paid one (02 6.2.16; K-1211). Returns the payment record's id.
    /// </summary>
    Task<Guid> RecordCardPaymentAsync(Guid orderId, string providerTransactionId, Guid? transitionRecordId, CancellationToken ct);

    /// <summary>Writes the firm's "paid" mark on a bank transfer to the order's payment record (06 4.32): no transaction id, the O1 that carries the administrator.</summary>
    Task<Guid> RecordTransferMarkAsync(Guid orderId, Guid transitionRecordId, CancellationToken ct);

    /// <summary>
    /// Starts the system's card refund of a payment that must not stay (02 6.2.16; 05 4.5.3): the refund of the payment record with the paid total, and
    /// its card refund job row in the same transaction (05 4.3.1). Returns the refund's id.
    /// </summary>
    Task<Guid> StartLatePaymentRefundAsync(Guid orderId, Guid paymentRecordId, decimal paidTotal, CancellationToken ct);

    /// <summary>
    /// Starts the firm's refund of a defect claim's remedy (02 7.5.3; 06 4.33): the rescission's refund with its units and shares, or the price reduction's amount-based
    /// refund of the item. On the card way the system sends it - its card refund job row is written with it (T405; D-878); on the transfer way the firm processes it
    /// on its line (03 1.11.31). Writes through the caller's change tracker under the
    /// order's row lock and saves nothing; returns the refund's id. The amount is the caller's (the rescission's split, or the firm's amount within its ceiling).
    /// </summary>
    Task<Guid> StartDefectRemedyRefundAsync(DefectRemedyRefundStart start, CancellationToken ct);

    /// <summary>
    /// The total of the order's refunds that are not voided - started, awaiting or sent - that pay the order's money back (the late payment's refund left out, 02 6.2.16),
    /// the open transaction's changes included: the order's paid total minus this is what an amount-based refund may still pay back (03 1.11.31). A plain read.
    /// </summary>
    Task<decimal> CommittedRefundTotalAsync(Guid orderId, CancellationToken ct);

    /// <summary>
    /// The total of the item's refunds that are not voided - started, awaiting or sent - without the order's shipping fee a refund of an item record carries
    /// (<paramref name="shippingFee"/>, the order's frozen fee), the open transaction's changes included: the item's paid amount minus this is what a defect remedy may
    /// still pay back for the item (T374 D-893: the item's refunds never pass its paid amount). A plain read.
    /// </summary>
    Task<decimal> CommittedItemRefundTotalAsync(Guid orderItemId, decimal shippingFee, CancellationToken ct);

    /// <summary>
    /// Writes the outcome of one card refund request (05 4.6.2): <see cref="RefundRecordState.Succeeded"/> - the provider carried it out, the refund is
    /// sent; <see cref="RefundRecordState.Failed"/> - refused or not sent; <see cref="RefundRecordState.OutcomePending"/> - unknown, to be asked. The
    /// record must be the order's card refund's and still open (sending or outcome pending); otherwise nothing is written and the result is null.
    /// </summary>
    Task<RefundFacts?> WriteCardRefundOutcomeAsync(Guid orderId, Guid refundRecordId, RefundRecordState outcome, CancellationToken ct);

    /// <summary>
    /// Writes the refund record in the "sending" state before the card request of <paramref name="refundId"/> goes (T405; 05 4.6.1, 4.3.3; MK-40; D-518, D-908): only
    /// while the refund is the order's, still on the card way, neither sent nor voided, has no open or successful request and no record written at or after
    /// <paramref name="jobCreatedAt"/> (the job row came back). Writes through the caller's change tracker under the order's row lock and saves nothing; otherwise
    /// nothing is written and the result is null - no request goes.
    /// </summary>
    Task<CardRefundSending?> WriteCardRefundSendingAsync(Guid orderId, Guid refundId, DateTimeOffset jobCreatedAt, CancellationToken ct);

    /// <summary>
    /// Keeps a success that came for a card request the firm had marked failed (T405; 05 4.6.2; 06 4.34 <c>LateSuccessAt</c>): the moment is written on the marked
    /// record once; the order is not changed by it. False when the record is not the order's marked record or the moment is written already.
    /// </summary>
    Task<bool> RecordLateCardRefundSuccessAsync(Guid orderId, Guid refundRecordId, CancellationToken ct);

    /// <summary>
    /// Marks the order's bank transfer refund as sent: the administrator processed it (02 5.5; 03 1.3 Ö3-Ö5). The refund must be the order's, on the
    /// transfer way, neither sent nor voided; otherwise nothing is written and the result is null.
    /// </summary>
    Task<RefundFacts?> MarkTransferRefundSentAsync(Guid orderId, Guid refundId, CancellationToken ct);

    /// <summary>
    /// The total of the order's sent refunds that pay the order's money back - voided ones and the late payment's refund left out, which pays back a
    /// payment the order never took (02 6.2.16) - the changes of the open transaction included.
    /// </summary>
    Task<decimal> SentRefundTotalAsync(Guid orderId, CancellationToken ct);

    /// <summary>
    /// The order's refunds that were carried out, in the order of their dates (04 5.16.7; K-826): sent and not voided - the late payment's refund included, the page shows it
    /// too (02 6.2.16). A refund still waiting to be processed or settled is not in the list. A plain read.
    /// </summary>
    Task<IReadOnlyList<SentRefund>> ListSentRefundsAsync(Guid orderId, CancellationToken ct);

    /// <summary>
    /// The order's refunds that have started and are neither sent nor voided, oldest first (T527; 04 9.9.6 "bekleyen geri ödeme"): the amount is the one the refund was started with - the panel
    /// works out no amount of its own (K-788). A plain read.
    /// </summary>
    Task<IReadOnlyList<PendingRefund>> ListPendingRefundsAsync(Guid orderId, CancellationToken ct);

    /// <summary>
    /// The start of every refund of the given orders that is neither sent nor voided (T527; 04 9.8.5, 9.8.7): the refund period (Z-16, Z-17) of the panel's order list runs from it, as on the order's page
    /// (<see cref="ListPendingRefundsAsync"/>). One query whatever the number of orders; a plain read.
    /// </summary>
    Task<IReadOnlyList<PendingRefundStart>> ListPendingRefundStartsAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken ct);

    /// <summary>The panel marks of the order's card refunds (02 7.2.8; 05 4.6.2), the changes of the open transaction included.</summary>
    Task<RefundMarks> ReadRefundMarksAsync(Guid orderId, CancellationToken ct);

    /// <summary>
    /// The panel marks of the card refunds of many orders at once (T527; 04 9.8.5): the rule of <see cref="ReadRefundMarksAsync"/> over the saved rows, in two queries whatever the number of orders.
    /// An order with no mark is not in the answer. A plain read.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, RefundMarks>> ReadRefundMarksOfOrdersAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken ct);

    /// <summary>
    /// The payment records of the given orders, as the values a caller needs to tell whether an order's payment was taken (06 4.32; 06 9.1 Z-28, Z-41, Z-43): the
    /// order and the transition (Ö1) that confirmed the payment, or null on a payment that came late to a cancelled order. A plain read; the caller reads the
    /// "corrected" mark from the transition records it owns - the payment record itself carries no such mark.
    /// </summary>
    Task<IReadOnlyList<PaymentSource>> FindPaymentSourcesAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken ct);

    /// <summary>
    /// The card payments that came late and were paid back by the system (T384; 02 10.7.1, 6.2.16; K-589; 06 4.32, 4.33): for each of the given orders, the first payment record that
    /// carries no confirming transition (a payment to a cancelled order, or a second one to a paid order) with the date of the payment and of its refund of the type
    /// <see cref="RefundType.LatePayment"/> and the refund's amount; a refund the system voided does not count and an order with none is not in the result. The refund's date is null
    /// until it was sent. The order export writes the four values to its late payment columns. A plain read.
    /// </summary>
    Task<IReadOnlyList<LatePaymentFact>> ListLatePaymentsAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken ct);

    /// <summary>
    /// True when the order has a refund that is not voided - started, sent or awaiting its outcome - the open transaction's changes included. The transfer's
    /// "paid" mark is not corrected after a refund (03 1.6.2.4; K-703).
    /// </summary>
    Task<bool> HasRefundAsync(Guid orderId, CancellationToken ct);

    /// <summary>
    /// True when a refund of the given cancellations that is not voided was sent, or has a card request that is being sent, whose outcome is awaited or that
    /// succeeded (06 4.22, 4.34; K-940): the money may have left, so the wrong cancellation is not corrected. A plain read under the caller's order lock.
    /// </summary>
    Task<bool> IsCancellationRefundUnderwayAsync(IReadOnlyCollection<Guid> cancellationIds, CancellationToken ct);

    /// <summary>
    /// The refund subjects among <paramref name="subjectIds"/> - cancellation, item removal, late delivery termination or goods' receipt ids, the id of a withdrawal
    /// whose refund is born with the declaration (no receipt carries it), or a refund's own id - that have a refund that was sent or voided (06 4.33): their refund
    /// no longer uses an IBAN (03 4.2.8; K-1127; D-910). A plain read under the caller's order lock.
    /// </summary>
    Task<IReadOnlySet<Guid>> FindSettledRefundSubjectsAsync(IReadOnlyCollection<Guid> subjectIds, CancellationToken ct);

    /// <summary>
    /// The correction of the firm's wrong cancellation (06 4.22, 4.33; 02 10.4.6; K-1056): the cancellations' refunds that are neither sent nor voided are voided
    /// now, and a voided refund is never sent (the card refund handler reads the mark - T405; D-518). Writes through the caller's change tracker and saves
    /// nothing; returns the voided ids.
    /// </summary>
    Task<IReadOnlyList<Guid>> VoidCancellationRefundsAsync(IReadOnlyCollection<Guid> cancellationIds, CancellationToken ct);

    /// <summary>
    /// What the defect claim rescissions of the items set aside (06 2.7.2, 4.33; 02 7.1.6, 7.1.7 (4); K-1077, K-1024 (3)): per item, the units, the coupon share and the VAT
    /// of its rescission refunds that are not voided, the open transaction's changes included. The rescinded units do not close the item but are no other operation's
    /// subject - the units open to an operation leave them out - and the record that closes the item's last open units takes the share they left. A plain read.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, RescindedShares>> RescindedSharesAsync(IReadOnlyCollection<Guid> orderItemIds, CancellationToken ct);

    /// <summary>
    /// The order's disposal (06 9.2.1; K-1059): empties the administrator link and name of every refund of the given orders and returns the ids of all their
    /// refunds. It writes through the caller's change tracker - the caller's transaction and order row lock hold, and the caller raises the order's version and
    /// saves. The payment records, the refund records and the inbound notification records are not touched (06 9.2.2).
    /// </summary>
    Task<IReadOnlyList<Guid>> ErasePersonalDataAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken ct);

    /// <summary>
    /// The number of open card refunds, for the server's status command (T389; 05 8.5.6; 08 2.1.2): the card refunds that are neither sent nor voided and whose latest request did not fail -
    /// the request is still to be sent (the job waits in the queue), is being sent, or its outcome is unknown. A refund whose latest request failed is the firm's to retry or to move to the
    /// bank transfer; it is not a running card job. A plain read; it counts and writes nothing.
    /// </summary>
    Task<int> CountOpenCardRefundsAsync(CancellationToken ct);

    /// <summary>
    /// The refund line's start of an item record's refund (T370; 02 7.2.8, 7.4.5; 06 4.33; 05 4.3.1): the way is the payment's; on the card the system starts the
    /// refund by itself - the refund row with the record's link, item, units, amount and fee flag, and its card refund job row in the same transaction, no approval
    /// window -; on the transfer the refund is the firm's step and no row is born yet. Writes through the caller's change tracker under the order's row lock and
    /// saves nothing.
    /// </summary>
    Task<RecordRefundStarted> StartRecordRefundAsync(RecordRefundStart start, CancellationToken ct);

    /// <summary>The order's refund as the refund line reads it, the open transaction's changes included; null when the refund is not the order's.</summary>
    Task<CardRefundLine?> ReadRefundLineAsync(Guid orderId, Guid refundId, CancellationToken ct);

    /// <summary>Of the given refunds, the ones that are the order's (K-1075), in one query - the order's itemless IBAN fields are read with it (T512; 09 20 item 4).</summary>
    Task<IReadOnlySet<Guid>> OrderRefundIdsAsync(Guid orderId, IReadOnlyCollection<Guid> refundIds, CancellationToken ct);

    /// <summary>
    /// The firm's retry of a failed card refund (02 7.2.8; 06 4.34; K-569): a new card refund job row for the same refund - its request is a new refund record.
    /// Only when <see cref="RefundLineRules"/> opens the retry; otherwise nothing is written and the result is false.
    /// </summary>
    Task<bool> RetryCardRefundAsync(Guid orderId, Guid refundId, bool isIbanEntered, CancellationToken ct);

    /// <summary>
    /// The customer entered an IBAN on the transfer path of a failed card refund (02 7.2.8; 06 4.33 <c>PaymentMethod</c>; K-569): the refund's way turns to the
    /// transfer once and the card refund is not retried again. Only on a refund whose latest card request failed; otherwise false.
    /// </summary>
    Task<bool> TurnRefundToTransferAsync(Guid orderId, Guid refundId, CancellationToken ct);

    /// <summary>
    /// The refunds that touch the given ids - item, cancellation, removal, termination, withdrawal or receipt ids, or refund ids - with their units and the moment
    /// they settled, the open transaction's changes included (T370; 02 7.4.5; K-1110). A plain read.
    /// </summary>
    Task<IReadOnlyList<RefundOfRecord>> FindRefundsOfRecordsAsync(IReadOnlyCollection<Guid> recordIds, CancellationToken ct);

    /// <summary>
    /// The order's refunds on the bank transfer way that are neither sent nor voided, whatever their source - a record's, a defect remedy's, the late payment's - with
    /// their links, the open transaction's changes included (T370; 02 7.4.5): the refunds that may still be paid to an IBAN. A plain read.
    /// </summary>
    Task<IReadOnlyList<RefundOfRecord>> FindPendingTransferRefundsAsync(Guid orderId, CancellationToken ct);

    /// <summary>What the firm and the customer may do with the refund now (02 7.2.8; K-569, K-940): the refund line's one rule, read by the order's operations and the panel.</summary>
    CardRefundActions RefundActionsOf(CardRefundLine line, bool isIbanEntered);

    /// <summary>The record ids among <paramref name="subjectIds"/> that have a refund row, sent, voided or open (T382; 06 4.33): the item record's refund exists. A plain read.</summary>
    Task<IReadOnlySet<Guid>> FindSubjectsWithRefundAsync(IReadOnlyCollection<Guid> subjectIds, CancellationToken ct);

    /// <summary>
    /// The withdrawals among <paramref name="withdrawalIds"/> whose refund was born at the declaration - a refund row of the withdrawal without a receipt, not voided (T605 P0-1; 06 4.33):
    /// such a withdrawal's units are paid back and its later receipts owe nothing more. A plain read.
    /// </summary>
    Task<IReadOnlySet<Guid>> FindWithdrawalsRefundedAtDeclarationAsync(IReadOnlyCollection<Guid> withdrawalIds, CancellationToken ct);

    /// <summary>
    /// The refunds the firm still has a step on (T382; 02 10.6.1, 7.2.8; K-521, K-525, K-621, K-940), neither sent nor voided: a card refund whose latest request failed ("geri ödeme
    /// gerçekleşmedi", the administrator's mark included) or whose result is awaited ("geri ödeme sonucu bekleniyor"), and a bank transfer refund whose row was born (the firm's
    /// step, or the customer's IBAN turning a failed card refund) and is not yet sent. A refund the customer still owes an IBAN on is the caller's to leave out: the IBAN request is the
    /// AfterSales module's (K-525). Read by the database; a plain read.
    /// </summary>
    Task<IReadOnlyList<OpenRefundWork>> ListOpenRefundWorkAsync(CancellationToken ct);

    /// <summary>The orders of the given refunds (T527; 06 4.32 <c>OrderId</c>), each once; a refund that does not exist is not in the answer. A plain read.</summary>
    Task<IReadOnlySet<Guid>> FindOrdersOfRefundsAsync(IReadOnlyCollection<Guid> refundIds, CancellationToken ct);

    /// <summary>
    /// The orders whose card refund did not go through, for the panel home's warnings (T521; 02 10.6.1; 04 3.4.3; K-940): the orders with a card refund, neither sent nor voided, whose latest request failed,
    /// and - apart - those whose latest request awaits its result. An order counts once in each. A plain read by the database.
    /// </summary>
    Task<CardRefundProblems> CountCardRefundProblemsAsync(CancellationToken ct);

    /// <summary>
    /// The firm's refund step (T529; 07 UC-131, UC-133; 05 4.6.1; 06 4.33): the refund row is born with the administrator, the type's links and the amount the caller worked out. On the transfer the
    /// refund is sent with the step (<c>SentAt</c>); on the card its job row goes in the same transaction and the provider's result moves it (K-970). Writes through the caller's change tracker
    /// under the order's row lock and saves nothing; the facts of the new row are returned for the payment axis.
    /// </summary>
    Task<RefundFacts> StartFirmRefundAsync(FirmRefundStart start, CancellationToken ct);

    /// <summary>
    /// The administrator's "gerçekleşmedi" mark on a card refund whose result is awaited (T529; 07 UC-137; 06 4.34; K-940, K-978): the latest request turns failed with the mark, so the outcome
    /// query stops and the retry and the transfer path open; no notice goes. Only on the order's open card refund whose latest request is "sonucu bekleniyor"; otherwise false and nothing is written.
    /// </summary>
    Task<bool> MarkCardRefundFailedByAdminAsync(Guid orderId, Guid refundId, CancellationToken ct);

    /// <summary>The order's refunds as the panel's refund lines read them (T529; 04 9.9.6, 9.9.8), oldest first, the open transaction's changes included. A plain read.</summary>
    Task<IReadOnlyList<PanelRefundFacts>> ListPanelRefundsAsync(Guid orderId, CancellationToken ct);
}

/// <summary>The count of orders with a failed card refund and of orders with a card refund whose result is awaited (T521).</summary>
public sealed record CardRefundProblems(int FailedOrders, int OutcomePendingOrders);

/// <summary>One refund the firm still has a step on (T382): the refund, its order and the item it is for (null when it is for no one item).</summary>
public sealed record OpenRefundWork(Guid RefundId, Guid OrderId, Guid? OrderItemId);

/// <summary>One payment record seen from another module (06 4.32): the order, and the transition that confirmed the payment - null on a late card payment.</summary>
public sealed record PaymentSource(Guid OrderId, Guid? TransitionRecordId);

/// <summary>A card payment that came late and was paid back by the system (T384; 02 10.7.1): the order, the moment of the payment, the moment the refund was sent (null until then) and the refund's amount.</summary>
public sealed record LatePaymentFact(Guid OrderId, DateTimeOffset PaidAt, DateTimeOffset? RefundSentAt, decimal RefundAmount);
