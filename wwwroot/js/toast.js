/*
  Toasts: short pop-up messages in the bottom-right corner ("Saved", "New order", "Couldn't reach the server"...).
  Behaves like Sonner, the toast library shadcn/ui uses:
    - the newest toast is in front; older ones stack behind it, each a little higher and smaller;
    - hovering (or focusing) the stack expands it into a list and pauses every timer;
    - up to 3 toasts are visible; older ones stay hidden until those in front close.

  From JavaScript:
      toast.show({ message: "Saved", variant: "success" });
  From a controller (shown on the page that renders next, even after a redirect):
      TempData.AddToast(ToastVariant.Success, "Saved");

  Options:
      message   required text; "\n" starts a new line
      title     optional bold first line
      variant   "info" (default) | "success" | "warning" | "error"
      link      optional page on this site, shown as a "View" link (e.g. "/Restaurant/Orders/12")
      duration  ms before it closes on its own; 0 = stays until dismissed. Defaults depend on the variant.

  Class names are written out in full on purpose: Tailwind scans wwwroot/js and only generates
  classes it can read as complete strings.
*/
(() => {
    const VISIBLE_TOASTS = 3; // how many show at once (Sonner's default)
    const GAP = 14;           // px between toasts when expanded, and how far each stacked toast peeks out
    const SCALE_STEP = 0.05;  // each toast further back is 5% smaller
    const BORDER = 2;         // 1px top + 1px bottom border, added to the measured content height
    const EXIT_MS = 200;

    // Simple outline icons, drawn with the text color (currentColor). Fixed strings, never user content.
    const svg = (paths) =>
        `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" ` +
        `stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="size-5" aria-hidden="true">${paths}</svg>`;

    const VARIANTS = {
        info: {
            icon: svg('<circle cx="12" cy="12" r="9"/><path d="M12 11v5"/><path d="M12 8h.01"/>'),
            color: "text-muted-foreground",
            duration: 4000
        },
        success: {
            icon: svg('<circle cx="12" cy="12" r="9"/><path d="M8 12.5l2.5 2.5L16 9.5"/>'),
            color: "text-primary",
            duration: 4000
        },
        warning: {
            icon: svg('<path d="M12 3.5 21.5 20h-19z"/><path d="M12 10v4"/><path d="M12 17h.01"/>'),
            color: "text-warning",
            duration: 6000
        },
        error: {
            icon: svg('<circle cx="12" cy="12" r="9"/><path d="M9 9l6 6"/><path d="M15 9l-6 6"/>'),
            color: "text-destructive",
            duration: 8000
        },
    };

    /** Newest first. Each entry: { el, content, height, remaining, startedAt, timer }. */
    const toasts = [];
    let region = null;
    let expanded = false;

    const reducedMotion = () => window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    // Only links to pages on this site, so a message can never carry "javascript:" or an outside URL.
    const isLocalUrl = (url) => typeof url === "string" && url.startsWith("/") && !url.startsWith("//");

    // ---------- Showing and dismissing ----------

    function show({ message, title, variant = "info", link, duration } = {}) {
        region ??= setUpRegion();
        if (!region || !message) return null;

        const style = VARIANTS[variant] ?? VARIANTS.info;
        const { el, content } = build({ message, title, link, style, errorRole: variant === "error" });

        // Start just below its spot, invisible; layout() then moves it into place (the slide-in).
        el.style.transform = "translateY(100%)";
        el.style.opacity = "0";
        region.append(el);

        const entry = { el, content, height: measure(content), remaining: null, startedAt: 0, timer: 0 };
        toasts.unshift(entry);

        void el.offsetHeight; // make the browser apply the starting position before moving it
        layout();

        const ms = duration ?? style.duration;
        if (ms > 0) {
            entry.remaining = ms;
            if (!expanded && !document.hidden) resumeTimer(entry);
        }
        return el;
    }

    function dismiss(el) {
        const index = toasts.findIndex((t) => t.el === el);
        if (index === -1) return;

        const [entry] = toasts.splice(index, 1);
        clearTimeout(entry.timer);

        el.style.opacity = "0";
        el.style.pointerEvents = "none";
        setTimeout(() => el.remove(), reducedMotion() ? 0 : EXIT_MS);

        if (toasts.length === 0) expanded = false;
        layout();
    }

    // ---------- Building one toast ----------

    function build({ message, title, link, style, errorRole }) {
        const el = document.createElement("li");
        // Errors interrupt screen readers right away; everything else waits its turn.
        el.setAttribute("role", errorRole ? "alert" : "status");
        el.className =
            "absolute inset-x-0 bottom-0 origin-top overflow-hidden rounded-md border bg-card text-card-foreground shadow-lg " +
            "transition-[transform,opacity,height] duration-400 ease-out motion-reduce:transition-none";

        const content = document.createElement("div");
        content.className = "flex items-start gap-3 p-4 transition-opacity duration-400 motion-reduce:transition-none";

        const icon = document.createElement("span");
        icon.className = `mt-0.5 shrink-0 ${style.color}`;
        icon.innerHTML = style.icon; // fixed SVG from VARIANTS above

        // Text goes in with textContent, never innerHTML, so message content can't inject markup.
        const body = document.createElement("div");
        body.className = "min-w-0 flex-1";

        if (title) {
            const heading = document.createElement("p");
            heading.className = "text-sm font-semibold";
            heading.textContent = title;
            body.append(heading);
        }

        const text = document.createElement("p");
        text.className = title ? "mt-0.5 whitespace-pre-line text-sm text-muted-foreground" : "whitespace-pre-line text-sm";
        text.textContent = message;
        body.append(text);

        if (isLocalUrl(link)) {
            const anchor = document.createElement("a");
            anchor.href = link;
            anchor.className = "mt-2 inline-block text-sm font-medium text-primary hover:underline";
            anchor.textContent = "View";
            body.append(anchor);
        }

        const close = document.createElement("button");
        close.type = "button";
        close.className =
            "-m-1 rounded-sm p-1 text-muted-foreground hover:text-foreground focus-visible:outline-2 focus-visible:outline-ring";
        close.setAttribute("aria-label", "Dismiss");
        close.textContent = "✕";
        close.addEventListener("click", () => dismiss(el));

        content.append(icon, body, close);
        el.append(content);
        return { el, content };
    }

    /** The toast's natural height: its content plus the border. */
    const measure = (content) => content.offsetHeight + BORDER;

    // ---------- Stacked and expanded layout ----------

    /**
     * Positions every toast. All toasts sit at the bottom of the region and are moved up with translateY.
     *   Collapsed: toast i is lifted i × GAP and shrunk by i × 5%, with the front toast's height and its
     *              content hidden, so only its top edge peeks out behind the front toast.
     *   Expanded:  toast i is lifted by the heights of the toasts in front of it plus i × GAP: a plain list.
     */
    function layout() {
        if (!region) return;

        const frontHeight = toasts[0]?.height ?? 0;
        let lift = 0;

        toasts.forEach((t, i) => {
            const visible = i < VISIBLE_TOASTS;
            t.el.style.zIndex = String(toasts.length - i);
            t.el.style.opacity = visible ? "1" : "0";
            t.el.style.pointerEvents = visible ? "auto" : "none";

            if (expanded) {
                t.el.style.transform = `translateY(${-lift}px)`;
                t.el.style.height = `${t.height}px`;
                t.content.style.opacity = "1";
            } else {
                t.el.style.transform = `translateY(${-i * GAP}px) scale(${1 - i * SCALE_STEP})`;
                t.el.style.height = `${frontHeight}px`;
                t.content.style.opacity = i === 0 ? "1" : "0";
            }
            lift += t.height + GAP;
        });

        // The region is exactly as big as the stack, so the gaps between expanded toasts still count as
        // hovering it (instead of collapsing the stack while the pointer crosses a gap).
        const shown = toasts.slice(0, VISIBLE_TOASTS);
        const gaps = GAP * Math.max(shown.length - 1, 0);
        region.style.height = expanded
            ? `${shown.reduce((sum, t) => sum + t.height, 0) + gaps}px`
            : `${frontHeight + gaps}px`;
    }

    function setExpanded(value) {
        if (expanded === value || (value && toasts.length === 0)) return;
        expanded = value;
        value ? pauseAll() : resumeAll();
        layout();
    }

    // ---------- Timers (paused while the stack is expanded or the tab is hidden) ----------

    function resumeTimer(t) {
        if (t.remaining === null || t.timer) return;
        t.startedAt = Date.now();
        t.timer = setTimeout(() => dismiss(t.el), t.remaining);
    }

    function pauseTimer(t) {
        if (!t.timer) return;
        clearTimeout(t.timer);
        t.timer = 0;
        t.remaining -= Date.now() - t.startedAt;
    }

    const pauseAll = () => toasts.forEach(pauseTimer);
    const resumeAll = () => {
        if (expanded || document.hidden) return;
        toasts.forEach(resumeTimer);
    };

    // ---------- Setup ----------

    function setUpRegion() {
        const el = document.getElementById("toasts");
        if (!el) return null;

        el.addEventListener("mouseenter", () => setExpanded(true));
        el.addEventListener("mouseleave", () => setExpanded(false));
        el.addEventListener("focusin", () => setExpanded(true));
        el.addEventListener("focusout", (e) => {
            if (!el.contains(e.relatedTarget)) setExpanded(false);
        });

        document.addEventListener("visibilitychange", () => (document.hidden ? pauseAll() : resumeAll()));

        // A narrower window wraps text differently, so heights change.
        window.addEventListener("resize", () => {
            toasts.forEach((t) => (t.height = measure(t.content)));
            layout();
        });

        return el;
    }

    /** Shows the toasts the server queued with TempData.AddToast (rendered as JSON by _Toasts.cshtml). */
    function showServerToasts() {
        const data = document.getElementById("server-toasts");
        if (!data) return;
        try {
            for (const queued of JSON.parse(data.textContent || "[]")) show(queued);
        } catch {
            // Malformed data: skip it rather than break the page.
        }
    }

    window.toast = { show, dismiss };

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", showServerToasts);
    } else {
        showServerToasts();
    }
})();
