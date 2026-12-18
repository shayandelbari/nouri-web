/*
  Writes how long is left to pick an order up, in every element with data-pickup-end (Orders/_PickupCard.cshtml).
  In the browser, because the page stays open on the counter while the time passes.
*/
(() => {
    const ALMOST_OVER = 10; // minutes

    function update() {
        for (const element of document.querySelectorAll("[data-pickup-end]")) {
            const minutes = Math.ceil((Date.parse(element.dataset.pickupEnd) - Date.now()) / 60_000);
            element.textContent = minutes <= 0 ? "The pickup time is over"
                : minutes === 1 ? "1 minute left"
                : `${minutes} minutes left`;
            element.classList.toggle("text-warning", minutes <= ALMOST_OVER);
        }
    }

    update();
    setInterval(update, 10_000);
})();
