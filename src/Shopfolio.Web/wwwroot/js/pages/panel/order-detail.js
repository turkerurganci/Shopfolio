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

    // The group's body: everything after its title, in the markup's order (the reading and the tab order stay as they were).
    const body = document.createElement("div");
    body.id = `${group.id}-body`;
    while (title.nextSibling) {
        body.append(title.nextSibling);
    }
    group.append(body);

    const text = title.textContent;
    const button = document.createElement("button");
    button.type = "button";
    button.className = "order-detail__fold";
    button.setAttribute("aria-controls", body.id);
    button.textContent = text;

    const setOpen = (open) => {
        button.setAttribute("aria-expanded", String(open));
        body.hidden = !open;
    };
    button.addEventListener("click", () => setOpen(button.getAttribute("aria-expanded") !== "true"));

    return {
        fold: () => {
            title.replaceChildren(button);
            setOpen(mustStayOpen(body));
        },
        unfold: () => {
            title.replaceChildren(text);
            body.hidden = false;
        },
        openForTarget: () => {
            if (mustStayOpen(body) && title.contains(button)) {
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
