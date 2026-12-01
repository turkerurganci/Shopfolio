using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shopfolio.Infrastructure.Migrations
{
    /// <summary>
    /// T605 P0-1 (06 4.33; K-1647): a withdrawn unit is paid back once - the refunds of a withdrawal that are not voided never add up to more units than the withdrawal's.
    /// The rule spans two rows of the same table and the withdrawal's row, so it is a constraint trigger, not a check constraint; it is checked for the rows a statement
    /// inserts or changes, so the rows already written are not judged and the migration does not fail on a database that holds an earlier double refund (a refund row is a
    /// commercial record and is never deleted - 06 4.33 "Silme davranışı"; such a pair is left to the firm). Voiding a row only lowers the sum and passes.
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
    IF NEW.withdrawal_id IS NOT NULL AND NEW.voided_at IS NULL
       AND (SELECT coalesce(sum(r.quantity), 0) FROM public.refunds r WHERE r.withdrawal_id = NEW.withdrawal_id AND r.voided_at IS NULL)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER refunds_withdrawal_quantity ON public.refunds;");
            migrationBuilder.Sql("DROP FUNCTION public.refunds_withdrawal_quantity_check();");
        }
    }
}
