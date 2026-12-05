// Shared progressive-enhancement behavior loaded on every page (09 section 16.1).
// Plain JavaScript module, no build step; pages must work with JavaScript disabled.

// The one "Share" button of a product and a content page (02 3.30.7; T363). The button is hidden in the markup and shown here, so a browser without
// JavaScript shows no button that does nothing. A phone opens the device's own share menu; a browser without one copies the page's link and says so next
// to the button. No platform's share code is loaded and no address of another site is written here: the link is this page's own path.
function pageLink() {
    return window.location.origin + window.location.pathname;
}

async function copyLink(link) {
    if (!navigator.clipboard || typeof navigator.clipboard.writeText !== "function") {
        return false;
    }

    try {
        await navigator.clipboard.writeText(link);
        return true;
    } catch {
        return false;
    }
}

async function share(button) {
    const message = button.parentElement.querySelector("[data-share-result]");
    const link = pageLink();
    if (typeof navigator.share === "function") {
        try {
            await navigator.share({ title: document.title, url: link });
        } catch {
            // The visitor closed the menu: nothing to say.
        }

        return;
    }

    const copied = await copyLink(link);
    if (message) {
        message.textContent = copied ? message.dataset.copied : message.dataset.failed;
    }
}

for (const button of document.querySelectorAll("button[data-share]")) {
    button.hidden = false;
    button.addEventListener("click", () => share(button));
}

// The "IBAN'ı kopyala" button of the order page's transfer block (04 5.16.14; T512, D-1258): the same script-free pattern as the share button - hidden in the markup,
// shown here only when the clipboard can be written, the result said in the line next to it. The text copied is the button's own data value.
for (const button of document.querySelectorAll("button[data-copy]")) {
    if (!navigator.clipboard || typeof navigator.clipboard.writeText !== "function") {
        continue;
    }

    button.hidden = false;
    button.addEventListener("click", async () => {
        const message = button.parentElement.querySelector("[data-copy-result]");
        const copied = await copyLink(button.dataset.copy);
        if (message) {
            message.textContent = copied ? message.dataset.copied : message.dataset.failed;
        }
    });
}

// The fold-out menu of the narrow class, in both frames (04 2.2.4, 2.2.8; T540). The toggle button is hidden in the markup and shown here, and the panel it controls starts folded;
// without JavaScript the toggle never shows and the whole menu stays open, so nothing is lost. The medium and wide classes never fold the panel: the style sheet shows it whatever
// state it is in, and the toggle is not drawn there. State lives in aria-expanded and data-collapsed (09 16.1 item 4); Escape folds the menu and gives the focus back to the toggle.
function bindMenuToggle(toggle) {
    const panel = document.getElementById(toggle.getAttribute("aria-controls"));
    if (!panel) {
        return;
    }

    const setOpen = (open) => {
        toggle.setAttribute("aria-expanded", open ? "true" : "false");
        panel.dataset.collapsed = open ? "false" : "true";
    };

    toggle.hidden = false;
    setOpen(false);
    toggle.addEventListener("click", () => setOpen(toggle.getAttribute("aria-expanded") !== "true"));
    panel.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && toggle.getAttribute("aria-expanded") === "true") {
            setOpen(false);
            toggle.focus();
        }
    });
}

for (const toggle of document.querySelectorAll('[data-js="menu-toggle"]')) {
    bindMenuToggle(toggle);
}

// The storefront menu's category tree under "Ürünler" (04 2.1.4 item 3, 2.2.4; T540). The title is a plain text in the markup and a hidden button beside it; once this script has run the button
// replaces the title and the tree folds on every class: click, Enter or Space opens and closes it, Escape closes it and gives the focus back to the button. Without the script the tree stays open.
function bindMenuTreeGroup(group) {
    const button = group.querySelector('[data-js="menu-tree-toggle"]');
    const panel = button ? document.getElementById(button.getAttribute("aria-controls")) : null;
    if (!button || !panel) {
        return;
    }

    const setOpen = (open) => {
        button.setAttribute("aria-expanded", open ? "true" : "false");
        group.dataset.collapsed = open ? "false" : "true";
    };

    button.hidden = false;
    group.dataset.jsReady = "true";
    setOpen(false);
    button.addEventListener("click", () => setOpen(button.getAttribute("aria-expanded") !== "true"));
    group.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && button.getAttribute("aria-expanded") === "true") {
            setOpen(false);
            button.focus();
        }
    });
}

for (const group of document.querySelectorAll('[data-js="menu-tree-group"]')) {
    bindMenuTreeGroup(group);
}

// "Diğer" (04 2.2.3; D-1134): on the medium and wide classes the menu is one row; the entries that do not fit it are moved, in their order, into the "Diğer" drop-down at its end. The item is hidden
// in the markup and shown here only when something moved, so without the script the entries wrap and nothing is lost (04 2.1.2). The narrow class has the fold-out panel and moves nothing. The
// drop-down opens by click, Enter or Space and closes on Escape, which gives the focus back to its button.
function bindMenuOverflow(item) {
    const list = item.parentElement;
    const button = item.querySelector('[data-js="menu-overflow-toggle"]');
    const moved = item.querySelector('[data-js="menu-overflow-list"]');
    if (!list || !button || !moved) {
        return;
    }

    const medium = window.matchMedia("(min-width: 768px)");
    const wraps = () => {
        const entries = [...list.children].filter((entry) => !entry.hidden);
        return entries.length > 1 && entries.some((entry) => entry.offsetTop > entries[0].offsetTop);
    };
    const setOpen = (open) => {
        button.setAttribute("aria-expanded", open ? "true" : "false");
        item.dataset.collapsed = open ? "false" : "true";
    };

    const reflow = () => {
        while (moved.firstElementChild) {
            list.insertBefore(moved.firstElementChild, item);
        }

        item.hidden = true;
        setOpen(false);
        if (!medium.matches || !wraps()) {
            return;
        }

        item.hidden = false;
        while (wraps()) {
            const last = item.previousElementSibling;
            if (!last) {
                break;
            }

            moved.insertBefore(last, moved.firstElementChild);
        }

        if (!moved.firstElementChild) {
            item.hidden = true;
        }
    };

    // A click does not give a button the focus in Safari; the focus is put on it when the drop-down opens, so Escape (heard on the item) closes it for a mouse user too (D-1811).
    button.addEventListener("click", () => {
        const open = button.getAttribute("aria-expanded") !== "true";
        setOpen(open);
        if (open) {
            button.focus();
        }
    });
    item.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && button.getAttribute("aria-expanded") === "true") {
            setOpen(false);
            button.focus();
        }
    });

    let pending = false;
    const schedule = () => {
        if (!pending) {
            pending = true;
            window.requestAnimationFrame(() => {
                pending = false;
                reflow();
            });
        }
    };

    setOpen(false);
    reflow();
    window.addEventListener("resize", schedule);
    window.addEventListener("load", schedule);
    if (document.fonts && document.fonts.ready) {
        document.fonts.ready.then(schedule);
    }
}

for (const item of document.querySelectorAll('[data-js="menu-overflow"]')) {
    bindMenuOverflow(item);
}

// The panel menu's groups fold on the narrow class and the active group arrives open (04 2.2.8). Each group's title is also a button that is shown only when this script has run; the
// wide and medium classes keep every group open in the style sheet.
function bindMenuGroup(group) {
    const button = group.querySelector('[data-js="group-toggle"]');
    if (!button) {
        return;
    }

    const setOpen = (open) => {
        button.setAttribute("aria-expanded", open ? "true" : "false");
        group.dataset.collapsed = open ? "false" : "true";
    };

    group.dataset.jsReady = "true";
    setOpen(group.dataset.active === "true");
    button.addEventListener("click", () => setOpen(button.getAttribute("aria-expanded") !== "true"));
}

for (const group of document.querySelectorAll('[data-js="menu-group"]')) {
    bindMenuGroup(group);
}

// A resend form is sent once (04 2.5.4, 2.7.2; 09 16.2 item 3): the first send marks the form busy and the button says it is sending; a second send is stopped. The button is not
// disabled, so the value of the pressed button still enters the form. A page restored from the back/forward cache is made usable again.
function bindResendOnce(form) {
    const button = form.querySelector('button[type="submit"]');
    const original = button ? button.textContent : "";
    form.addEventListener("submit", (event) => {
        if (form.getAttribute("aria-busy") === "true") {
            event.preventDefault();
            return;
        }
        form.setAttribute("aria-busy", "true");
        if (button && button.dataset.sendingLabel) {
            button.textContent = button.dataset.sendingLabel;
        }
    });
    window.addEventListener("pageshow", (event) => {
        if (event.persisted) {
            form.removeAttribute("aria-busy");
            if (button) {
                button.textContent = original;
            }
        }
    });
}

for (const form of document.querySelectorAll('[data-js="resend-once"]')) {
    bindResendOnce(form);
}

// The sign-in merge message can be closed (07 4.34.3; 04 2.7): the close button is hidden in the markup and shown here.
for (const button of document.querySelectorAll('[data-js="merge-notice-close"]')) {
    button.hidden = false;
    button.addEventListener("click", () => {
        const notice = button.closest('[data-js="merge-notice"]');
        if (notice) {
            notice.hidden = true;
        }
    });
}

// A message told once is closable (04 2.3.1.3): the close button is hidden in the markup and shown here, so a browser without JavaScript shows no button that does nothing.
for (const button of document.querySelectorAll('[data-js="message-close"]')) {
    button.hidden = false;
    button.addEventListener("click", () => {
        const message = button.closest('[data-js="message"]');
        if (message) {
            message.hidden = true;
        }
    });
}

// The focus goes to the first wrong field of a submitted form (04 2.3.2, T541). The page marks that field with autofocus already; this covers a browser that ignores it on a page load,
// and falls back to the summary itself when the field is not on the page.
for (const summary of document.querySelectorAll('[data-js="error-summary"]')) {
    // The first wrong field is the first one on the page, whatever order the list came in.
    const fields = Array.from(summary.querySelectorAll('a[href^="#"]'), (link) => document.getElementById(link.getAttribute("href").slice(1))).filter(Boolean);
    fields.sort((a, b) => (a.compareDocumentPosition(b) & Node.DOCUMENT_POSITION_FOLLOWING ? -1 : 1));
    const firstFieldId = summary.dataset.firstField;
    const field = fields[0] ?? (firstFieldId ? document.getElementById(firstFieldId) : null);
    (field ?? summary).focus();
}

// A form that carries submit-once can not be sent twice and says that the operation continues (04 2.4.6, 2.7.2; 09 16.2 item 3). The button is not disabled: a disabled button would drop the handler
// value from the form. State lives in aria-busy; a page that comes back from the back/forward cache is made ready again.
function bindSubmitOnce(form, only = null) {
    const labelOf = (button) => button.dataset.originalLabel ?? button.textContent;
    form.addEventListener("submit", (event) => {
        if (form.getAttribute("aria-busy") === "true") {
            event.preventDefault();
            return;
        }

        // The mark may sit on one button of a form that has several (the payment step: only the order's own button locks, the recalculation and the coupon do not).
        if (only !== null && event.submitter !== only) {
            return;
        }

        form.setAttribute("aria-busy", "true");
        const submitter = event.submitter ?? form.querySelector('button[type="submit"]');
        if (submitter && submitter.dataset.busyLabel) {
            submitter.dataset.originalLabel = labelOf(submitter);
            submitter.textContent = submitter.dataset.busyLabel;
        }
    });
    window.addEventListener("pageshow", (event) => {
        if (!event.persisted) {
            return;
        }

        form.removeAttribute("aria-busy");
        for (const button of form.querySelectorAll("button[data-original-label]")) {
            button.textContent = button.dataset.originalLabel;
        }
    });
}

// A form whose answer is a file (the panel's exports, 04 9.24.7; T524): while the file is prepared the button can not be pressed twice and says the work goes on (04 2.7.2). The form is sent the
// plain way: a field message, an empty set or an error is a new page, which starts ready. A file leaves the screen as it is and the browser gives the page no sign when the download begins (and the
// scripts load nothing from the network, so the answer is not read here); the button is therefore ready again when its busy animation ends (admin.css, export-busy). A second export is a new file
// and a new trail row, never a repeat.
function bindDownloadOnce(form) {
    const ready = () => {
        form.removeAttribute("aria-busy");
        for (const button of form.querySelectorAll("button[data-original-label]")) {
            button.textContent = button.dataset.originalLabel;
        }
    };
    form.addEventListener("submit", (event) => {
        if (form.getAttribute("aria-busy") === "true") {
            event.preventDefault();
            return;
        }

        form.setAttribute("aria-busy", "true");
        const submitter = event.submitter ?? form.querySelector('button[type="submit"]');
        if (submitter && submitter.dataset.busyLabel) {
            submitter.dataset.originalLabel = submitter.dataset.originalLabel ?? submitter.textContent;
            submitter.textContent = submitter.dataset.busyLabel;
        }
    });
    form.addEventListener("animationend", (event) => {
        if (event.animationName === "export-busy") {
            ready();
        }
    });
    window.addEventListener("pageshow", (event) => {
        if (event.persisted) {
            ready();
        }
    });
}

// The notice of a form whose change sends it by itself (T552, WCAG 2.2 3.2.2): drawn hidden by the server and told here, where the scripts that send the change run; without a script nothing is sent by a change.
for (const notice of document.querySelectorAll('[data-js="change-notice"]')) {
    notice.hidden = false;
}

// A reading form whose choice applies at once (the sales summary's period, 04 9.22.8): a change of the closed list sends the form, unless the choice is the custom range, whose two dates are sent by
// the form's button. Without a script the button sends the form. The send is the form's own button's send (09 16.2 item 1): requestSubmit with the submitter, so the same handler answers.
for (const form of document.querySelectorAll('[data-js="submit-on-change"]')) {
    const choice = form.querySelector("select");
    choice?.addEventListener("change", () => {
        if (choice.value !== "Custom") {
            form.requestSubmit(form.querySelector('button[type="submit"]'));
        }
    });
}

// Enter in a search field that stands in a larger form is the search's own button (K-1660); Enter in the form's other fields stays the form's save, so the word the page drew is not sent with it.
for (const field of document.querySelectorAll('[data-js="enter-search"]')) {
    field.form.elements.namedItem(field.dataset.drawnWord)?.removeAttribute("name");
    field.addEventListener("keydown", (event) => {
        if (event.key === "Enter" && !event.isComposing) {
            event.preventDefault();
            field.form.requestSubmit(document.getElementById(field.dataset.button));
        }
    });
}

for (const form of document.querySelectorAll('[data-js="download-once"]')) {
    bindDownloadOnce(form);
}

for (const element of document.querySelectorAll('[data-js="submit-once"]')) {
    if (element instanceof HTMLFormElement) {
        bindSubmitOnce(element);
    } else if (element.form) {
        bindSubmitOnce(element.form, element);
    }
}

// The administrator's confirmation window (04 2.4.4, T541): drawn open by the server, it is opened as a modal window here; the focus is on "Vazgeç"; Escape and a click outside the window are "Vazgeç".
function bindConfirmWindow(dialog) {
    const cancel = dialog.querySelector('[data-js="confirm-cancel"]');
    if (!cancel || typeof dialog.showModal !== "function") {
        return;
    }

    dialog.close();
    dialog.showModal();
    cancel.focus();
    const goBack = () => {
        window.location.assign(cancel.href);
    };
    dialog.addEventListener("cancel", (event) => {
        event.preventDefault();
        goBack();
    });
    dialog.addEventListener("click", (event) => {
        if (event.target === dialog) {
            goBack();
        }
    });
}

for (const dialog of document.querySelectorAll('[data-js="confirm-window"]')) {
    bindConfirmWindow(dialog);
}
