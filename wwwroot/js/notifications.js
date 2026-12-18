/*
  The bell in the account card (Views/Shared/Dashboard): the unread badge, the panel's list, and when something new arrives,
  a toast and a reload, so the page shows it too (a new order, a changed status).

  The browser can't be told about a new notification, so it asks every 30 seconds ("polling").
  NotificationsController answers; the token for the Spring API never reaches the browser.
*/
(() => {
    const panel = document.getElementById("notifications-panel");
    if (!panel) return;

    const POLL_MS = 30_000;
    const SEEN_KEY = "notifications-seen"; // when the newest notification this tab already knows about was created
    const PENDING_KEY = "notifications-pending"; // toasts to show after a reload

    const list = panel.querySelector("[data-notifications-list]");
    const badges = document.querySelectorAll("[data-notifications-badge]");
    const pageTitle = document.title;
    let timer = 0;
    let polling = false;
    let signedOut = false;

    /** fetch with the header that makes ASP.NET answer 401 when signed out, instead of sending the login page. */
    async function request(url, options = {}) {
        const response = await fetch(url, { ...options, headers: { "X-Requested-With": "XMLHttpRequest" } });
        if (response.status === 401) signedOut = true;
        if (!response.ok) throw new Error(`${url} answered ${response.status}`);
        return response;
    }

    // ---------- Badge ----------

    function setCount(count) {
        for (const badge of badges) {
            badge.textContent = count > 99 ? "99+" : String(count);
            badge.hidden = count === 0;
        }
        // Also in the tab's title, so it shows while another tab is open.
        document.title = count > 0 ? `(${count}) ${pageTitle}` : pageTitle;
    }

    // ---------- Polling ----------

    async function poll() {
        if (polling || signedOut) return;
        polling = true;
        clearTimeout(timer);
        try {
            const { count, latest } = await (await request(panel.dataset.pollUrl)).json();
            setCount(count);
            announce(latest);
        } catch {
            // Offline, or the server is restarting: the next try may work.
        } finally {
            polling = false;
            if (!signedOut) timer = setTimeout(poll, POLL_MS);
        }
    }

    /**
     * Shows a toast for each notification that's newer than the last one this tab knew about.
     * sessionStorage survives going to another page, so nothing is shown twice, or missed in between.
     */
    function announce(latest) {
        const stored = sessionStorage.getItem(SEEN_KEY);
        const seen = Number(stored ?? 0);
        const fresh = latest.filter((n) => Date.parse(n.createdAt) > seen);

        sessionStorage.setItem(SEEN_KEY, String(Math.max(seen, ...latest.map((n) => Date.parse(n.createdAt)))));

        // The first time in this tab, everything is "new": the badge is enough.
        if (stored === null || fresh.length === 0) return;

        if (canReload()) {
            // The toasts would disappear with the page, so the reloaded one shows them.
            sessionStorage.setItem(PENDING_KEY, JSON.stringify(fresh));
            location.reload();
            return;
        }

        showToasts(fresh);
        if (panel.matches(":popover-open")) loadList();
    }

    /** Newest first from the server; shown oldest first, so the newest ends up in front. */
    function showToasts(items) {
        for (const { createdAt, duration, ...options } of items.reverse()) {
            toast.show({ ...options, duration: duration ?? undefined });
        }
    }

    function showPendingToasts() {
        const pending = sessionStorage.getItem(PENDING_KEY);
        if (pending === null) return;
        sessionStorage.removeItem(PENDING_KEY);
        showToasts(JSON.parse(pending));
    }

    /** Not while the user is in the middle of something a reload would throw away. They still get the toast. */
    function canReload() {
        return document.body.dataset.canReload === "true"
            && !document.querySelector(":popover-open, main details[open]")
            && ![...document.querySelectorAll("main input, main textarea, main select")].some(isChanged);
    }

    /** Whether a field has something else in it than when the page loaded. */
    function isChanged(field) {
        if (field.type === "hidden") return false;
        if (field.type === "checkbox" || field.type === "radio") return field.checked !== field.defaultChecked;
        if (field.type === "file") return field.files.length > 0;
        if (field.tagName === "SELECT") {
            const initial = Math.max(0, [...field.options].findIndex((option) => option.defaultSelected));
            return field.selectedIndex !== initial;
        }
        return field.value !== field.defaultValue;
    }

    // ---------- Panel ----------

    async function loadList() {
        try {
            list.innerHTML = await (await request(panel.dataset.listUrl)).text(); // HTML from _List.cshtml, already escaped
        } catch {
            list.innerHTML = '<p class="px-4 py-10 text-center text-sm text-muted-foreground">Couldn\'t load your notifications.</p>';
        }
    }

    panel.addEventListener("toggle", (event) => {
        if (event.newState === "open") loadList();
    });

    // One listener on the list, because its content is replaced each time.
    list.addEventListener("click", async (event) => {
        const button = event.target.closest("[data-load-more]");
        if (!button) return;
        button.disabled = true;
        try {
            button.outerHTML = await (await request(button.dataset.loadMore)).text();
        } catch {
            button.disabled = false;
        }
    });

    panel.querySelector("[data-mark-all-read]").addEventListener("submit", async (event) => {
        event.preventDefault();
        const form = event.target;
        try {
            await request(form.action, { method: "POST", body: new FormData(form) }); // includes the anti-forgery token
            setCount(0);
            await loadList();
        } catch {
            toast.show({ message: "Couldn't mark them as read. Please try again.", variant: "error" });
        }
    });

    // ---------- Start ----------

    // Browsers slow down timers in hidden tabs, so ask right away when the user comes back.
    document.addEventListener("visibilitychange", () => {
        if (!document.hidden) poll();
    });
    showPendingToasts();
    poll();
})();
