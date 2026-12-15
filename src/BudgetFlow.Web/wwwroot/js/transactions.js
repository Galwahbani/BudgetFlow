// Ocean Blue 2.0 — Transaction motion

(() => {
    "use strict";

    const reducedMotion = window.matchMedia(
        "(prefers-reduced-motion: reduce)"
    );

    document.querySelectorAll(
        ".bf-evo-tx-item"
    ).forEach(item => {

        const summary = item.querySelector("summary");

        if (!summary || typeof item.animate !== "function")
            return;

        let animation = null;
        let targetOpen = item.open;

        item.classList.add("bf-tx-motion");

        summary.addEventListener("click", event => {

            if (reducedMotion.matches) {
                if (animation) {
                    animation.cancel();
                    animation = null;
                }

                item.open = targetOpen;
                item.classList.remove("is-animating");

                item.style.removeProperty("overflow");
                item.style.removeProperty("height");

                targetOpen = !item.open;
                return;
            }

            event.preventDefault();

            const startHeight =
                item.getBoundingClientRect().height;

            targetOpen = !targetOpen;

            if (animation) {
                animation.cancel();
                animation = null;
            }

            // Measure the natural height of the target state.

            item.open = targetOpen;

            const endHeight =
                item.getBoundingClientRect().height;

            // Keep the content visible until closing completes.

            item.open = true;

            item.classList.add("is-animating");

            item.classList.toggle(
                "is-closing", !targetOpen
            );

            item.style.overflow = "hidden";

            const current = item.animate(
                [
                    { height: startHeight + "px" },
                    { height: endHeight + "px" }
                ],
                {
                    duration: 220,
                    easing: "cubic-bezier(.2, .8, .2, 1)",
                    fill: "both"
                }
            );

            animation = current;

            current.onfinish = () => {

                if (animation !== current)
                    return;

                item.open = targetOpen;

                current.cancel();
                animation = null;

                item.style.removeProperty("overflow");
                item.style.removeProperty("height");

                item.classList.remove(
                    "is-animating",
                    "is-closing"
                );
            };
        });

        item.addEventListener("toggle", () => {
            if (!animation)
                targetOpen = item.open;
        });
    });
})();
