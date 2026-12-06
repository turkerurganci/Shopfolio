// E-37's operation groups fold on the narrow class (T611; 04 9.9.42, 2.1.2): an operation is never hidden, its group is folded behind the group's title. Without this file every group is open on
// every class (the page draws no <details>: K-756). With it, on the narrow class the group's title becomes a button that opens and closes the group's body; a group that carries a message, a
// refused field, a field to focus or the address's target stays open. From the medium class on every group is open and its title is plain text again.

const narrow = window.matchMedia("(max-width: 767.98px)");
const groups = [...document.querySelectorAll('[data-js="operation-group"]')];

const mustStayOpen = (body) =>
    body.querySelector('.message, .field--invalid, [aria-invalid="true"], [autofocus]') !== null
    || (location.hash.length > 1 && body.querySelector(`[id="${CSS.escape(decodeURIComponent(location.hash.slice(1)))}"]`) !== null);

const folds = groups.map((group) => {
    const title = group.querySelector(":scope > h2");
    if (!title) {
        return null;
    }

    const text = title.textContent;
    const button = document.createElement("button");
    button.type = "button";
    button.className = "order-detail__fold";
    button.textContent = text;

    // The group's body: everything after its title, in the markup's order (the reading and the tab order stay as they were). It is made only when the narrow class first folds the group, so the
    // medium and wide classes keep the page's own markup; a control that had the focus (a refused field's autofocus) gets it back after the move.
    let body = null;
    const bodyOf = () => {
        if (body === null) {
            const focused = document.activeElement;
            body = document.createElement("div");
            body.id = `${group.id}-body`;
            body.className = "order-detail__body";
            while (title.nextSibling) {
                body.append(title.nextSibling);
            }
            group.append(body);
            button.setAttribute("aria-controls", body.id);
            if (focused instanceof HTMLElement && focused !== document.body && body.contains(focused)) {
                focused.focus({ preventScroll: true });
            }
        }
        return body;
    };

    const setOpen = (open) => {
        button.setAttribute("aria-expanded", String(open));
        bodyOf().hidden = !open;
    };
    button.addEventListener("click", () => setOpen(button.getAttribute("aria-expanded") !== "true"));

    return {
        fold: () => {
            title.replaceChildren(button);
            setOpen(mustStayOpen(bodyOf()));
        },
        unfold: () => {
            title.replaceChildren(text);
            if (body !== null) {
                body.hidden = false;
            }
        },
        openForTarget: () => {
            if (body !== null && title.contains(button) && mustStayOpen(body)) {
                setOpen(true);
            }
        },
    };
}).filter((fold) => fold !== null);

const apply = () => {
    for (const fold of folds) {
        if (narrow.matches) {
            fold.fold();
        } else {
            fold.unfold();
        }
    }
};

apply();
narrow.addEventListener("change", apply);
window.addEventListener("hashchange", () => folds.forEach((fold) => fold.openForTarget()));
