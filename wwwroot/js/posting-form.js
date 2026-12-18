/*
  The posting form (Areas/Restaurant/Views/Postings/Form.cshtml):
    - an expiry date when the branch is closed gives a warning. It's allowed: sending the form again keeps it;
    - a second click while the form is being sent does nothing, so the same food isn't posted twice.
*/
// $(...) runs after the validation has set itself up, so its check of the form comes before the one here.
$(() => {
    const form = document.querySelector("[data-posting-form]");
    if (!form) return;

    const expiryDate = form.querySelector("[data-expiry-date]");
    const hours = JSON.parse(expiryDate.dataset.hours);

    // ---------- Expiry date outside the opening hours ----------

    const minutes = (time) => Number(time.slice(0, 2)) * 60 + Number(time.slice(3, 5));
    const pastMidnight = (h) => minutes(h.closes) <= minutes(h.opens);

    /** What's wrong with the expiry date, like "Mile End closes at 17:00 that day.", or null. */
    function problem() {
        if (!expiryDate.value || hours.length === 0) return null;

        const [date, time] = expiryDate.value.split("T");
        const at = minutes(time);
        const day = new Date(`${date}T00:00`).getDay();
        const sameDay = hours.filter((h) => h.day === day);
        const nightBefore = hours.filter((h) => h.day === (day + 6) % 7 && pastMidnight(h));

        const isOpen =
            sameDay.some((h) => at >= minutes(h.opens) && (pastMidnight(h) || at <= minutes(h.closes))) ||
            nightBefore.some((h) => at <= minutes(h.closes));
        if (isOpen) return null;

        const name = expiryDate.dataset.branchName;
        if (sameDay.length === 0) return `${name} is closed that day.`;
        const closed = sameDay.filter((h) => !pastMidnight(h) && minutes(h.closes) < at).at(-1);
        return closed ? `${name} closes at ${closed.closes} that day.` : `${name} opens at ${sameDay[0].opens} that day.`;
    }

    let current = null; // the warning's toast, replaced instead of piling up
    let warnedFor = null; // the time the user has already been warned about

    function warn(ending = "") {
        const text = problem();
        expiryDate.classList.toggle("input-warning", text !== null);
        if (current) toast.dismiss(current);
        current = text && toast.show({ title: "Check the expiry date", message: text + ending, variant: "warning" });
    }

    function check() {
        if (expiryDate.value === warnedFor) return;
        warn();
        // Not right away: if this came from clicking Publish, there was no time to read it.
        const seen = expiryDate.value;
        setTimeout(() => (warnedFor = seen), 1000);
    }

    expiryDate.addEventListener("blur", check);

    // ---------- Sending ----------

    let sent = false;
    form.addEventListener("submit", (event) => {
        if (event.defaultPrevented) return; // the validation found mistakes

        if (problem() && expiryDate.value !== warnedFor) {
            event.preventDefault();
            warn(" Press the button again to keep this time.");
            warnedFor = expiryDate.value;
            return;
        }

        if (sent) event.preventDefault();
        sent = true;
    });
    // Going back to this page can bring it back as it was left, with "sent" still true.
    window.addEventListener("pageshow", () => (sent = false));
});
