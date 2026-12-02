using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shopfolio.Infrastructure.Migrations
{
    /// <summary>
    /// T605 P0-1 (06 4.33; K-1647): a withdrawn unit is paid back once - the refunds of a withdrawal that are not voided never add up to more units than the withdrawal's.
    /// The rule spans two rows of the same table and the withdrawal's row, so it is a constraint trigger, not a check constraint; it is checked for the rows a statement
    /// inserts or changes, so the rows already written are not judged and the migration does not fail on a database that holds an earlier double refund (a refund row is a
    /// commercial record and is never deleted - 06 4.33 "Silme davranışı"; such a pair is left to the firm). Voiding a row only lowers the sum and passes.
    /// The trigger locks the withdrawal's row before it sums (T605 validation round 1, D-1900): without it two open transactions that skip the order's lock each saw only
    /// their own row and both committed; with it the second waits and, under READ COMMITTED (the application's level), its sum sees the first's row and is refused.
    /// The migration was not yet on main, so the branch's own file was changed (09 10.6 item 7 bars that only for a released migration).
    /// </summary>
    public partial class AddRefundWithdrawalQuantityRule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE FUNCTION public.refunds_withdrawal_quantity_check()
RETURNS trigger
LANGUAGE plpgsql
SET search_path = pg_catalog, public
AS $$
BEGIN
    IF NEW.withdrawal_id IS NULL OR NEW.voided_at IS NOT NULL THEN
        RETURN NULL;
    END IF;

    -- Two open transactions each see only their own row: the withdrawal's row is locked first, so the second waits for the first and sums after its commit (D-1900).
    -- NO KEY UPDATE, not UPDATE: the refund's foreign key holds KEY SHARE on the same row, and UPDATE would deadlock two inserts against each other.
    PERFORM 1 FROM public.withdrawals w WHERE w.id = NEW.withdrawal_id FOR NO KEY UPDATE;
    IF (SELECT coalesce(sum(r.quantity), 0) FROM public.refunds r WHERE r.withdrawal_id = NEW.withdrawal_id AND r.voided_at IS NULL)
           > (SELECT w.quantity FROM public.withdrawals w WHERE w.id = NEW.withdrawal_id) THEN
        RAISE EXCEPTION 'The refunds of withdrawal % pay back more units than were withdrawn (06 4.33).', NEW.withdrawal_id
            USING ERRCODE = 'check_violation', CONSTRAINT = 'refunds_withdrawal_quantity', TABLE = 'refunds';
    END IF;
    RETURN NULL;
END;
$$;");
            migrationBuilder.Sql(
                "CREATE CONSTRAINT TRIGGER refunds_withdrawal_quantity AFTER INSERT OR UPDATE OF withdrawal_id, quantity, voided_at ON public.refunds "
                + "FOR EACH ROW EXECUTE FUNCTION public.refunds_withdrawal_quantity_check();");
        }

        // A migration is forward only (09 10.6 item 11): the rule is taken back by a new migration whose Up drops it -
        // DROP TRIGGER refunds_withdrawal_quantity ON public.refunds; DROP FUNCTION public.refunds_withdrawal_quantity_check(); (T605 report, "Para kalemleri").
    }
}
