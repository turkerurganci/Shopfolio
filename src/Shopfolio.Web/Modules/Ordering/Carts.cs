using Microsoft.EntityFrameworkCore;

using Shopfolio.Infrastructure;
using Shopfolio.Infrastructure.Security;
using Shopfolio.Modules.Catalog.Contracts;
using Shopfolio.Modules.Ordering.Contracts;
using Shopfolio.Modules.Settings.Contracts;

namespace Shopfolio.Modules.Ordering;

/// <summary>
/// The cart's own operations (T346; 02 3.16.1-3.16.7; 06 4.15, 4.16): who owns it, the page's live read, the add, and the sign-in merge. The cart has no timer and no lifetime of its own: nothing here
/// empties it (02 3.16.2). Every method joins the caller's transaction, takes the cart's advisory lock first (09 10.2 item 5) and leaves the save to the transaction's owner (09 6 item 3).
/// The rows that two requests may write at once - the cart itself and an item of the same variant - are written by the one conditional statement of <see cref="CartStatements"/>
/// (<c>ON CONFLICT</c>), so a request that lost the race adds to the winner's row and no unique-index exception reaches the customer.
/// </summary>
internal sealed class Carts
{
    private readonly AppDbContext _db;
    private readonly AdvisoryLocks _locks;
    private readonly ICatalogModule _catalog;
    private readonly CartStatements _statements;
    private readonly AttemptCounter _attempts;
    private readonly TimeProvider _time;

    public Carts(AppDbContext db, AdvisoryLocks locks, ICatalogModule catalog, CartStatements statements, AttemptCounter attempts, TimeProvider time)
    {
        _attempts = attempts;
        _db = db;
        _locks = locks;
        _catalog = catalog;
        _statements = statements;
        _time = time;
    }

    /// <summary>The once-told items taken off the showcase: their names, deleted in the same call. The caller holds the cart's lock.</summary>
    public async Task<IReadOnlyList<string>> TakeRemovedNamesAsync(Guid cartId, CancellationToken ct)
    {
        List<CartItem> marked = await _db.CartItems
            .Where(i => i.CartId == cartId && i.RemovedProductName != null)
            .OrderBy(i => i.CreatedAt).ThenBy(i => i.Id)
            .ToListAsync(ct);
        if (marked.Count == 0)
        {
            return [];
        }

        string[] names = [.. marked.Select(i => i.RemovedProductName!)]; // non-null: the Where above keeps only lines with a removed product name
        _db.CartItems.RemoveRange(marked);
        return names;
    }

    /// <summary>
    /// The frame's cart badge (T537; 07 5.5.1): the number of the owner's live lines and whether a sign-in merge mark waits to be told. A plain read: no lock, no cart made, no guest access
    /// moment renewed. A line taken off the showcase (marked removed) is not live; a member with no cart, and a guest whose cookie matches no cart, read zero.
    /// </summary>
    public async Task<CartBadge> ReadBadgeAsync(CartOwner owner, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(owner);
        Guid? cartId = await FindCartIdAsync(owner, ct);
        if (cartId is not Guid id)
        {
            return CartBadge.Empty;
        }

        IQueryable<CartItem> live = _db.CartItems.AsNoTracking().Where(i => i.CartId == id && i.RemovedProductName == null && i.VariantId != null);
        int count = await live.CountAsync(ct);
        bool hasMergeNotice = owner.CustomerId is not null && await live.AnyAsync(i => i.IsMergeNoticePending, ct);
        return new CartBadge(count, hasMergeNotice);
    }

    /// <summary>
    /// The once-told merge message (T537; 07 4.34.3; 02 3.16.4): the product names of the member's lines still marked by the sign-in merge, the marks cleared in the same call. The caller holds nothing;
    /// the method takes the cart's lock first, so a request that arrived together waits, finds no mark and tells nothing. Joins the caller's transaction and does not save.
    /// </summary>
    public async Task<IReadOnlyList<string>> TakeMergeNoticeAsync(Guid customerId, CancellationToken ct)
    {
        Guid? cartId = await FindCartIdAsync(CartOwner.ForMember(customerId), ct);
        if (cartId is not Guid id)
        {
            return [];
        }

        await _locks.LockAsync(AdvisoryLockScope.Cart, id, ct);
        List<CartItem> marked = await _db.CartItems
            .Where(i => i.CartId == id && i.RemovedProductName == null && i.VariantId != null && i.IsMergeNoticePending)
            .OrderBy(i => i.CreatedAt).ThenBy(i => i.Id)
            .ToListAsync(ct);
        if (marked.Count == 0)
        {
            return [];
        }

        Dictionary<Guid, CartVariantFact> facts = (await _catalog.ListCartVariantFactsAsync([.. marked.Select(i => i.VariantId!.Value)], null, ct)).ToDictionary(f => f.VariantId); // non-null: the Where above keeps only lines with a variant
        List<string> names = [];
        foreach (CartItem item in marked)
        {
            item.IsMergeNoticePending = false;
            if (facts.TryGetValue(item.VariantId!.Value, out CartVariantFact? fact)) // non-null: marked holds only lines with a variant (the Where above)
            {
                names.Add(fact.ProductName);
            }
        }

        return [.. names.Distinct()];
    }

    public Task<CartView> OpenAsync(CartOwner owner, ShippingFeeSection shippingTerms, CancellationToken ct) => OpenCoreAsync(owner, shippingTerms, null, false, ct);

    /// <summary>
    /// The cart page's read (T508; 07 UC-19): the read of <see cref="OpenAsync(CartOwner, ShippingFeeSection, CancellationToken)"/> that also takes the cart's once-told "no payment method" mark
    /// (06 4.15; K-1183, K-1200): the view tells it and the mark is cleared in the same transaction, under the cart's lock.
    /// </summary>
    public Task<CartView> OpenPageAsync(CartOwner owner, ShippingFeeSection shippingTerms, CancellationToken ct) => OpenCoreAsync(owner, shippingTerms, null, true, ct);

    /// <summary>
    /// The cart's read with a step between the cart's lock and the read of its lines (T348; 02 3.17.7): the confirmation cancels the cart's earlier unpaid order there, so the lines are
    /// judged against the stock without the reservation the customer's own earlier order held. The step runs after the cart's lock, which heads the transaction (05 7.3.5).
    /// </summary>
    public Task<CartView> OpenAsync(CartOwner owner, ShippingFeeSection shippingTerms, Func<Guid, CancellationToken, Task>? afterLock, CancellationToken ct) =>
        OpenCoreAsync(owner, shippingTerms, afterLock, false, ct);

    /// <summary>
    /// Writes a line's quantity (T508; 07 UC-20). The line is looked up in the owner's cart only, under the cart's lock; a raise is judged as the add judges it, from the other lines as they stand
    /// now (02 3.16.8, 3.16.9), and a refusal writes nothing. A lower quantity is never refused: it is the customer's way out of a line the stock or the limit does not hold (02 3.16.10).
    /// </summary>
    public async Task<CartItemUpdateResult> UpdateItemAsync(CartOwner owner, Guid cartItemId, int quantity, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (quantity < 1)
        {
            return new CartItemUpdateResult(CartItemUpdateOutcome.InvalidQuantity);
        }

        if (await LockedItemAsync(owner, cartItemId, ct) is not CartItem item)
        {
            return new CartItemUpdateResult(CartItemUpdateOutcome.NotInCart);
        }

        if (item.RemovedProductName is not null || item.VariantId is not Guid variantId)
        {
            return new CartItemUpdateResult(CartItemUpdateOutcome.TakenOffShowcase);
        }

        // The cart's own unpaid order does not stop its customer (02 3.17.7; D-1759): its units are sellable to the quantity change as on the cart's read.
        IReadOnlyDictionary<Guid, int> own = await OwnReservedUnitsAsync(item.CartId, ct);
        IReadOnlyList<CartVariantFact> facts = await _catalog.ListCartVariantFactsAsync([variantId], own, ct);
        if (facts.Count == 0)
        {
            return new CartItemUpdateResult(CartItemUpdateOutcome.TakenOffShowcase);
        }

        CartVariantFact fact = facts[0];
        if (fact.ProductType == ProductType.Digital && quantity != 1)
        {
            return new CartItemUpdateResult(CartItemUpdateOutcome.InvalidQuantity);
        }

        if (quantity > item.Quantity)
        {
            if (!fact.IsOnShowcase || fact.IsSoldOut)
            {
                return new CartItemUpdateResult(CartItemUpdateOutcome.NoStock);
            }

            List<CartQuantityLine> others = [.. (await _db.CartItems.AsNoTracking()
                .Where(i => i.CartId == item.CartId && i.Id != item.Id && i.RemovedProductName == null && i.VariantId != null)
                .Select(i => new { VariantId = i.VariantId!.Value, i.Quantity }) // non-null: the Where above keeps only lines with a variant
                .ToListAsync(ct)).Select(i => new CartQuantityLine(i.VariantId, i.Quantity))];
            CartQuantityVerdict verdict = await _catalog.JudgeCartAddAsync(new CartQuantityLine(variantId, quantity), others, own, ct);
            switch (verdict.Problem)
            {
                case CartQuantityProblem.NoStock:
                    return new CartItemUpdateResult(CartItemUpdateOutcome.NoStock);
                case CartQuantityProblem.OverOrderLimit:
                    return new CartItemUpdateResult(CartItemUpdateOutcome.OverOrderLimit, verdict.OrderLimit);
            }
        }

        // The quantity is absolute; the price of the first add and its moment stay (02 3.16.5).
        item.Quantity = quantity;
        await RenewGuestAccessAsync(item.CartId, ct);
        return new CartItemUpdateResult(CartItemUpdateOutcome.Updated);
    }

    /// <summary>
    /// Removes a line from the owner's cart (T508; 07 UC-21): a marked line too - the removal does not depend on the showcase (K-1209 (2)). A line of another cart, one that never was or one just
    /// removed is not found and nothing is written.
    /// </summary>
    public async Task<CartItemRemovalResult> RemoveItemAsync(CartOwner owner, Guid cartItemId, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (await LockedItemAsync(owner, cartItemId, ct) is not CartItem item)
        {
            return new CartItemRemovalResult(false, false);
        }

        _db.CartItems.Remove(item);
        await RenewGuestAccessAsync(item.CartId, ct);
        // Empty as the cart page counts it: no live line is left - a marked line is told once and goes at the next read (07 UC-19).
        bool empty = !await _db.CartItems.AnyAsync(i => i.CartId == item.CartId && i.Id != item.Id && i.RemovedProductName == null && i.VariantId != null, ct);
        return new CartItemRemovalResult(true, empty);
    }

    // The owner's line, read under the cart's lock (09 10.2 item 5); null when the owner has no cart or the line is not in it (07 2.1.6 ownership; K-1011).
    private async Task<CartItem?> LockedItemAsync(CartOwner owner, Guid cartItemId, CancellationToken ct)
    {
        if (await FindCartIdAsync(owner, ct) is not Guid cartId)
        {
            return null;
        }

        await _locks.LockAsync(AdvisoryLockScope.Cart, cartId, ct);
        return await _db.CartItems.SingleOrDefaultAsync(i => i.Id == cartItemId && i.CartId == cartId, ct);
    }

    // A guest cart that is written lives again for the full cookie life (06 9.4.3); a member's cart has no access moment.
    private async Task RenewGuestAccessAsync(Guid cartId, CancellationToken ct)
    {
        Cart? cart = await _db.Carts.SingleOrDefaultAsync(c => c.Id == cartId, ct);
        if (cart?.GuestCartKeyHash is not null)
        {
            cart.LastAccessedAt = _time.GetUtcNow();
        }
    }

    private async Task<CartView> OpenCoreAsync(
        CartOwner owner, ShippingFeeSection shippingTerms, Func<Guid, CancellationToken, Task>? afterLock, bool takesPaymentNotice, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(owner);
        Guid? found = await FindCartIdAsync(owner, ct);
        if (found is not Guid cartId)
        {
            return Empty(null, shippingTerms);
        }

        // The lock heads the transaction: a merge or an add that arrived together with this read is waited for, and what it wrote is read after it (09 10.2 item 5).
        await _locks.LockAsync(AdvisoryLockScope.Cart, cartId, ct);
        Cart? cart = await _db.Carts.SingleOrDefaultAsync(c => c.Id == cartId, ct);
        if (cart is null)
        {
            return Empty(null, shippingTerms);
        }

        if (afterLock is not null)
        {
            await afterLock(cartId, ct);
        }

        // A guest cart that is opened lives again for the full cookie life (06 9.4.3); a member's cart has no access moment.
        if (cart.GuestCartKeyHash is not null)
        {
            cart.LastAccessedAt = _time.GetUtcNow();
        }

        IReadOnlyList<string> removed = await TakeRemovedNamesAsync(cartId, ct);
        List<CartItem> items = await _db.CartItems
            .Where(i => i.CartId == cartId && i.RemovedProductName == null && i.VariantId != null)
            .OrderBy(i => i.CreatedAt).ThenBy(i => i.Id)
            .ToListAsync(ct);

        // 02 3.17.7 (D-769): the customer is not stopped by the stock its own earlier unpaid order of this cart reserved - the confirmation cancels that order first, so the cart, the payment
        // step and its summary count those units as sellable. Read after the hook: on the confirmation the earlier order is already cancelled and nothing is credited twice.
        IReadOnlyDictionary<Guid, int> own = await OwnReservedUnitsAsync(cartId, ct);
        Dictionary<Guid, CartVariantFact> facts = (await _catalog.ListCartVariantFactsAsync([.. items.Select(i => i.VariantId!.Value)], own, ct)).ToDictionary(f => f.VariantId); // non-null: the Where above keeps only lines with a variant

        // The quantity of every line goes through the one stock and per-order-limit rule, the merged lines too; a quantity is never lowered here (02 3.16.8-3.16.10).
        Dictionary<Guid, CartQuantityVerdict> verdicts = (await _catalog.JudgeCartQuantitiesAsync([.. items.Select(i => new CartQuantityLine(i.VariantId!.Value, i.Quantity))], own, ct)) // non-null: items holds only lines with a variant (the Where above)
            .ToDictionary(v => v.VariantId);

        List<CartLine> lines = [];
        List<string> mergeAdded = [];
        foreach (CartItem item in items)
        {
            if (!facts.TryGetValue(item.VariantId!.Value, out CartVariantFact? fact)) // non-null: items holds only lines with a variant (the Where above)
            {
                continue;
            }

            CartQuantityVerdict verdict = verdicts.TryGetValue(fact.VariantId, out CartQuantityVerdict? judged) ? judged : new CartQuantityVerdict(fact.VariantId, CartQuantityProblem.None, null);
            lines.Add(new CartLine(
                item.Id,
                fact.VariantId,
                fact.ProductId,
                fact.ProductName,
                fact.ProductSlug,
                fact.ProductType,
                item.Quantity,
                fact.UnitPrice,
                CartRules.PriceChanged(item.FirstAddedUnitPrice, fact.UnitPrice),
                fact.IsSoldOut,
                CartRules.EntersOrder(fact.IsOnShowcase, fact.IsSoldOut, verdict.Problem),
                verdict.Problem,
                verdict.OrderLimit,
                fact.ImageId,
                fact.OptionValues,
                fact.IsOnShowcase,
                fact.ImageAltText));
            if (item.IsMergeNoticePending)
            {
                // Told once: the mark goes in the request that tells it (06 4.16; K-1183).
                item.IsMergeNoticePending = false;
                mergeAdded.Add(fact.ProductName);
            }
        }

        // Told once: the mark goes in the request that tells it (06 4.15; K-1183, K-1200).
        bool paymentNotice = takesPaymentNotice && cart.IsPaymentUnavailableNoticePending;
        if (paymentNotice)
        {
            cart.IsPaymentUnavailableNoticePending = false;
        }

        ShippingAssessment shipping = CartRules.AssessShipping(lines, shippingTerms);
        // The cart stays full after a bank transfer order until its payment is confirmed (02 3.16.12); the orders it is still tied to are named on the cart and the payment step (T607, P2-9; K-1643).
        List<string> linkedUnpaid = await _db.Orders.AsNoTracking()
            .Where(o => o.CartId == cartId && o.OrderStatus == OrderStatus.Placed && o.PaymentStatus == PaymentStatus.Pending)
            .OrderBy(o => o.Id)
            .Select(o => o.OrderNumber)
            .ToListAsync(ct);
        return new CartView(cartId, lines, removed, [.. mergeAdded.Distinct()], CartRules.PaymentBlockOf(lines, shipping), CartRules.OrderableSubtotal(lines), shipping, paymentNotice, linkedUnpaid);
    }

    public async Task<CartAddResult> AddAsync(CartOwner owner, Guid variantId, int quantity, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (quantity <= 0)
        {
            return new CartAddResult(CartAddOutcome.InvalidQuantity, null);
        }

        // The cart's own unpaid order does not stop its customer (02 3.17.7; D-1759): its units are sellable to the add as on the cart's read. A cart not opened yet has no order.
        Guid? existingCartId = await FindCartIdAsync(owner, ct);
        IReadOnlyDictionary<Guid, int>? own = existingCartId is { } existing ? await OwnReservedUnitsAsync(existing, ct) : null;
        IReadOnlyList<CartVariantFact> facts = await _catalog.ListCartVariantFactsAsync([variantId], own, ct);
        if (facts.Count == 0)
        {
            return new CartAddResult(CartAddOutcome.VariantNotFound, null);
        }

        CartVariantFact fact = facts[0];
        if (!fact.IsOnShowcase)
        {
            return new CartAddResult(CartAddOutcome.NotOnSale, null);
        }

        if (fact.IsSoldOut)
        {
            return new CartAddResult(CartAddOutcome.SoldOut, null);
        }

        // A digital variant is bought one at a time (02 3.12.4; D-637): the rule of CheckDigitalAddAsync, refused before a cart is opened.
        if (!DownloadRules.IsQuantityAllowed(fact.ProductType, quantity))
        {
            return new CartAddResult(CartAddOutcome.InvalidQuantity, null);
        }

        // A cart that does not exist yet holds nothing else: a refusal on the first add must not leave an empty cart behind.
        if (existingCartId is null && await RefusalAsync(variantId, quantity, [], null, ct) is { } firstRefusal)
        {
            return firstRefusal;
        }

        Guid cartId = existingCartId ?? await EnsureCartAsync(owner, ct);
        await _locks.LockAsync(AdvisoryLockScope.Cart, cartId, ct);

        // The sign-in merge of the same browser may have taken this guest cart's lock first and ended the cart while this add waited: the add then starts the browser's new guest cart. The new cart is
        // written by the conditional statements and has no earlier request to wait for (D-589).
        Cart? guestCart = owner.GuestCartKey is null ? null : await _db.Carts.SingleOrDefaultAsync(c => c.Id == cartId, ct);
        if (owner.GuestCartKey is not null && guestCart is null)
        {
            cartId = await EnsureCartAsync(owner, ct);
            guestCart = await _db.Carts.SingleAsync(c => c.Id == cartId, ct);
        }

        // The quantity the line would hold is judged under the cart's lock, from the lines as they stand now (02 3.16.8, 3.16.9).
        List<CartQuantityLine> held = [.. (await _db.CartItems.AsNoTracking()
            .Where(i => i.CartId == cartId && i.RemovedProductName == null && i.VariantId != null)
            .Select(i => new { VariantId = i.VariantId!.Value, i.Quantity }) // non-null: the Where above keeps only lines with a variant
            .ToListAsync(ct)).Select(i => new CartQuantityLine(i.VariantId, i.Quantity))];

        // The same digital variant a second time is refused, not raised (02 3.12.4 "Bu ürün zaten sepetinizde"; D-637); a marked line is no line of the cart (06 4.16).
        if (fact.ProductType == ProductType.Digital && held.Any(l => l.VariantId == variantId))
        {
            return new CartAddResult(CartAddOutcome.AlreadyInCart, null);
        }

        // The cart's own reservations are read again under its lock - the order may have been born meanwhile; a new guest cart has none (D-1759).
        own = await OwnReservedUnitsAsync(cartId, ct);
        if (await RefusalAsync(variantId, quantity, held, own, ct) is { } refusal)
        {
            return refusal;
        }

        DateTimeOffset now = _time.GetUtcNow();
        if (guestCart is not null)
        {
            guestCart.LastAccessedAt = now;
        }

        // The first add remembers the price of this moment; the same variant again only raises the quantity and leaves that price and its moment alone (02 3.16.5).
        await _statements.UpsertItemAsync(EntityIds.New(), cartId, variantId, quantity, fact.UnitPrice, now, ct);
        return new CartAddResult(CartAddOutcome.Added, cartId);
    }

    // The refusal of an add, or null when the quantity the line would hold is allowed. The quantity is the line's own plus the added one; the firm's limit is judged over the product's lines
    // together and wins over the stock (02 3.16.8, 3.16.9). A total no count can hold is the stock's refusal too.
    private async Task<CartAddResult?> RefusalAsync(
        Guid variantId, int added, IReadOnlyList<CartQuantityLine> held, IReadOnlyDictionary<Guid, int>? ownReservedUnits, CancellationToken ct)
    {
        long own = held.Where(l => l.VariantId == variantId).Sum(l => (long)l.Quantity) + added;
        if (own > int.MaxValue)
        {
            return new CartAddResult(CartAddOutcome.NoStock, null);
        }

        CartQuantityVerdict verdict = await _catalog.JudgeCartAddAsync(new CartQuantityLine(variantId, (int)own), held, ownReservedUnits, ct);
        return verdict.Problem switch
        {
            CartQuantityProblem.NoStock => new CartAddResult(CartAddOutcome.NoStock, null),
            CartQuantityProblem.OverOrderLimit => new CartAddResult(CartAddOutcome.OverOrderLimit, null, verdict.OrderLimit),
            _ => null,
        };
    }

    public async Task<CartMergeResult> MergeAsync(Guid customerId, string guestCartKey, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(guestCartKey);
        string hash = SecretKey.Hash(guestCartKey);
        Guid? found = await _db.Carts.AsNoTracking().Where(c => c.GuestCartKeyHash == hash).Select(c => (Guid?)c.Id).SingleOrDefaultAsync(ct);
        if (found is not Guid guestCartId)
        {
            return new CartMergeResult(null, false, 0);
        }

        // The guest cart ends here, so its lock is the one taken: a request of the same browser that arrived together is waited for and read after it. The member's side is written by
        // conditional statements, which another merge or add into the same account's cart does not disturb (05 7.3.5 allows one cart lock).
        await _locks.LockAsync(AdvisoryLockScope.Cart, guestCartId, ct);
        Cart? guestCart = await _db.Carts.SingleOrDefaultAsync(c => c.Id == guestCartId, ct);
        if (guestCart is null)
        {
            return new CartMergeResult(null, false, 0);
        }

        Guid memberCartId = await FindCartIdAsync(CartOwner.ForMember(customerId), ct) ?? await EnsureCartAsync(CartOwner.ForMember(customerId), ct);
        List<CartItem> guestItems = await _db.CartItems.Where(i => i.CartId == guestCartId).ToListAsync(ct);
        List<CartItem> guestLive = [.. guestItems.Where(i => i.RemovedProductName == null && i.VariantId != null)];

        // What the customer did not see in the guest cart is marked first, from the member's lines as they stood before the merge (02 3.16.4).
        Dictionary<Guid, int> seen = guestLive.ToDictionary(i => i.VariantId!.Value, i => i.Quantity); // non-null: guestLive holds only lines with a variant (the Where above)
        List<CartItem> memberItems = await _db.CartItems
            .Where(i => i.CartId == memberCartId && i.RemovedProductName == null && i.VariantId != null)
            .ToListAsync(ct);
        int unseen = 0;
        foreach (CartItem item in memberItems)
        {
            if (CartRules.MergeShowsNew(seen.TryGetValue(item.VariantId!.Value, out int guestQuantity) ? guestQuantity : null, item.Quantity)) // non-null: memberItems holds only lines with a variant (the Where above)
            {
                item.IsMergeNoticePending = true;
                unseen++;
            }
        }

        // The guest lines fall into the member's cart: the larger quantity stays, and the line added first sets the reference price (02 3.16.3, 3.16.5).
        foreach (CartItem item in guestLive)
        {
            await _statements.MergeItemAsync(EntityIds.New(), memberCartId, item.VariantId!.Value, item.Quantity, item.FirstAddedUnitPrice, item.CreatedAt, ct); // non-null: guestLive holds only lines with a variant (the Where above)
        }

        // The told-once marks of items taken off the showcase move with the cart, so the message is not lost; the rest of the guest cart goes with it (06 7.2).
        foreach (CartItem marked in guestItems.Where(i => i.RemovedProductName != null))
        {
            marked.CartId = memberCartId;
        }

        // The told-once "no payment method" mark moves with the cart too, so the message is not lost with the guest cart (D-579).
        if (guestCart.IsPaymentUnavailableNoticePending)
        {
            Cart memberCart = await _db.Carts.SingleAsync(c => c.Id == memberCartId, ct);
            memberCart.IsPaymentUnavailableNoticePending = true;
        }

        // The invalid coupon attempts (L-6) of the two carts meet in the same call: the cart with more attempts in the window keeps them under the member's cart, the counters
        // are not added and not reset (02 8.2.2; 05 6.3.2; 09 15.4 item 6; D-561).
        await _attempts.MergeCartAsync(guestCartId, memberCartId, ct);

        _db.CartItems.RemoveRange(guestLive);
        _db.Carts.Remove(guestCart);
        return new CartMergeResult(memberCartId, true, unseen);
    }

    /// <summary>
    /// Writes the cart's once-told mark of the return for an unusable payment method (07 UC-26; 06 4.15; K-1183): the cart's read tells it once and takes it. Under the cart's lock, like every
    /// write of the cart; an owner without a cart has nothing to mark. Joins the caller's transaction.
    /// </summary>
    public async Task MarkPaymentUnavailableAsync(CartOwner owner, CancellationToken ct)
    {
        if (await LockCartAsync(owner, ct) is Guid cartId)
        {
            await MarkPaymentUnavailableLockedAsync(cartId, ct);
        }
    }

    /// <summary>
    /// Takes the owner's cart lock and gives the cart's id, or null when the owner has no cart (nothing is locked). The cart's lock is the head of the lock order (05 7.3.5): a flow that
    /// marks the cart after it locked orders or variants takes this first and marks with <see cref="MarkPaymentUnavailableLockedAsync"/>. Joins the caller's transaction.
    /// </summary>
    public async Task<Guid?> LockCartAsync(CartOwner owner, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (await FindCartIdAsync(owner, ct) is not Guid cartId)
        {
            return null;
        }

        await _locks.LockAsync(AdvisoryLockScope.Cart, cartId, ct);
        return cartId;
    }

    /// <summary>The mark of <see cref="MarkPaymentUnavailableAsync"/> for a cart whose lock the transaction already holds (<see cref="LockCartAsync"/>).</summary>
    public async Task MarkPaymentUnavailableLockedAsync(Guid cartId, CancellationToken ct)
    {
        Cart? cart = await _db.Carts.SingleOrDefaultAsync(c => c.Id == cartId, ct);
        if (cart is not null)
        {
            cart.IsPaymentUnavailableNoticePending = true;
        }
    }

    /// <summary>The id of the owner's cart, or null when the owner has none yet (a plain read).</summary>
    public async Task<Guid?> FindCartIdAsync(CartOwner owner, CancellationToken ct)
    {
        if (owner.CustomerId is Guid customerId)
        {
            return await _db.Carts.AsNoTracking().Where(c => c.CustomerId == customerId).Select(c => (Guid?)c.Id).SingleOrDefaultAsync(ct);
        }

        string hash = SecretKey.Hash((owner.GuestCartKey ?? throw new InvalidOperationException("A cart owner without an account is a guest with a cart key.")));
        return await _db.Carts.AsNoTracking().Where(c => c.GuestCartKeyHash == hash).Select(c => (Guid?)c.Id).SingleOrDefaultAsync(ct);
    }

    // The owner's cart is made once: a request that lost the race finds the winner's row and writes nothing.
    private async Task<Guid> EnsureCartAsync(CartOwner owner, CancellationToken ct)
    {
        DateTimeOffset now = _time.GetUtcNow();
        Guid id = EntityIds.New();
        if (owner.CustomerId is Guid customerId)
        {
            await _statements.InsertMemberCartAsync(id, customerId, now, ct);
        }
        else
        {
            await _statements.InsertGuestCartAsync(id, (owner.GuestCartKey ?? throw new InvalidOperationException("A cart owner without an account is a guest with a cart key.")), now, ct);
        }

        return await FindCartIdAsync(owner, ct) ?? throw new InvalidOperationException("The cart that was just made is not found (06 4.15).");
    }

    /// <summary>The units the cart's own unpaid orders (Alındı + Bekliyor, the cart's id; 02 3.17.7) reserve, by variant; a merged guest cart's order carries the deleted cart's id and is not found.</summary>
    private async Task<IReadOnlyDictionary<Guid, int>> OwnReservedUnitsAsync(Guid cartId, CancellationToken ct) =>
        await _db.StockReservations.AsNoTracking()
            .Where(r => r.VariantId != null
                && _db.Orders.Any(o => o.Id == r.OrderId && o.CartId == cartId && o.OrderStatus == OrderStatus.Placed && o.PaymentStatus == PaymentStatus.Pending))
            .GroupBy(r => r.VariantId!.Value) // non-null: the Where above keeps only variant rows
            .Select(g => new { VariantId = g.Key, Units = g.Sum(r => r.Quantity) })
            .ToDictionaryAsync(g => g.VariantId, g => g.Units, ct);

    private static CartView Empty(Guid? cartId, ShippingFeeSection shippingTerms) => new(cartId, [], [], [], CartPaymentBlock.NoOrderableItem, 0m, CartRules.AssessShipping([], shippingTerms));
}
