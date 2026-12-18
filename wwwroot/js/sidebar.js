/*
  Opens and closes the sidebar in _DashboardLayout.cshtml.
    - Larger screens: switches between full width and icons only, and remembers it in a cookie.
    - Phones: slides it over the page.
  Any element with data-sidebar-toggle does it when clicked, and so does Ctrl+B (Cmd+B on a Mac).
  It only changes two attributes on <body>; the CSS in app.css does the rest.
*/
(() => {
    const body = document.body;
    const desktop = window.matchMedia("(min-width: 48rem)"); // Tailwind's md
    const ONE_YEAR = 60 * 60 * 24 * 365;

    const isOpen = () => desktop.matches ? body.dataset.state === "expanded" : body.dataset.mobile === "open";

    // Tells screen readers whether the sidebar is open
    function updateButtons() {
        for (const button of document.querySelectorAll("button[data-sidebar-toggle]")) {
            button.setAttribute("aria-expanded", isOpen());
        }
    }

    function toggle() {
        if (desktop.matches) {
            body.dataset.state = isOpen() ? "collapsed" : "expanded";
            document.cookie = `sidebar_state=${body.dataset.state}; path=/; max-age=${ONE_YEAR}; samesite=lax`;
        } else {
            body.dataset.mobile = isOpen() ? "closed" : "open";
        }
        updateButtons();
    }

    for (const element of document.querySelectorAll("[data-sidebar-toggle]")) {
        element.addEventListener("click", toggle);
    }

    document.addEventListener("keydown", (event) => {
        if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === "b") {
            event.preventDefault();
            toggle();
        } else if (event.key === "Escape" && !desktop.matches && isOpen()) {
            toggle();
        }
    });

    desktop.addEventListener("change", () => {
        body.dataset.mobile = "closed";
        updateButtons();
    });
    updateButtons();
})();
