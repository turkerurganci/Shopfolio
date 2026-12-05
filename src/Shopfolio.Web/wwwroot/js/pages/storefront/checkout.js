// The payment step's progressive enhancement (T539; 04 5.13.5, 5.13.30, 7.1.5.5; 07 8.2.2). Without this file the summary is recalculated by "Hesapla", the coupon is applied by "Uygula" and the
// billing form is sent with the "teslimat adresimle aynı" box (the server reads the four delivery fields when the box is ticked). With it:
//  - a change of the delivery province, the saved address, the payment method or the coupon code sends the form with the matching button (09 16.2 item 1: requestSubmit with the submitter, the same
//    handler; the answer is a whole page, so no state is kept here);
//  - the billing fields fold away while "teslimat adresimle aynı" is ticked (state in hidden; the server still reads the box, not the fields).

const form = document.querySelector('form[data-js="checkout"]');

function sendWith(submitter) {
    if (form && submitter && form.getAttribute("aria-busy") !== "true") {
        form.requestSubmit(submitter);
    }
}

if (form) {
    const recalculate = form.querySelector('[data-js="recalculate"]');
    const applyCoupon = form.querySelector('[data-js="apply-coupon"]');

    // The code's field and "Uygula" are the coupon form's without the script (T611 P4-1: Enter there is "Uygula"); with it they are this form's again, so "Uygula" sends the fields as typed.
    for (const owned of form.querySelectorAll('[form="coupon-form"]')) {
        owned.removeAttribute("form");
    }

    form.addEventListener("change", (event) => {
        const field = event.target;
        if (!(field instanceof HTMLInputElement || field instanceof HTMLSelectElement)) {
            return;
        }

        const name = field.name;
        if (name === "CouponCode" && field.type !== "hidden") {
            sendWith(applyCoupon);
        } else if (name === "PaymentMethod" || name === "AddressBookId" || name === "ShippingProvinceId" || name === "BillingProvinceId") {
            sendWith(recalculate);
        }
    });

    // Enter in the coupon's field is "Uygula" (T611 P4-1); Enter in the form's other fields is the form's default button, the confirmation's send. Without the script the coupon form answers.
    form.addEventListener("keydown", (event) => {
        const field = event.target;
        if (event.key === "Enter" && !event.isComposing && field instanceof HTMLInputElement && field.name === "CouponCode" && field.type !== "hidden" && applyCoupon) {
            event.preventDefault();
            sendWith(applyCoupon);
        }
    });

    // The summary is a folded row on the narrow and medium class (04 5.13.32): open without the script and on the wide class; folded here unless it carries a message (a coupon's answer).
    // The wide class has no row (the style sheet hides it): the summary is open there.
    const fold = form.querySelector('[data-js="summary-fold"]');
    const body = fold && document.getElementById(fold.getAttribute("aria-controls"));
    const wide = window.matchMedia("(min-width: 1024px)");
    const setOpen = (open) => {
        fold.setAttribute("aria-expanded", String(open));
        body.hidden = !open;
    };
    if (fold && body) {
        fold.hidden = false;
        setOpen(wide.matches || body.querySelector(".message, .field--invalid, .coupon__applied") !== null);
        fold.addEventListener("click", () => setOpen(fold.getAttribute("aria-expanded") !== "true"));
        wide.addEventListener("change", () => {
            if (wide.matches) {
                setOpen(true);
            }
        });
    }

    for (const box of form.querySelectorAll('input[type="checkbox"][name="IsBillingSameAsShipping"]')) {
        const fields = box.closest('[data-js="address-form"]')?.querySelector(".form-fields");
        if (!fields) {
            continue;
        }

        const show = () => {
            fields.hidden = box.checked;
        };
        show();
        box.addEventListener("change", show);
    }
}
