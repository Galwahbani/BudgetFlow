// Accessible password visibility controls.

document.querySelectorAll(
    'input[type="password"]:not([name="invitation"])'
).forEach(input => {
    const wrapper = document.createElement("div");
    wrapper.className = "bf-auth-password";

    input.parentNode.insertBefore(wrapper, input);
    wrapper.appendChild(input);

    const button = document.createElement("button");

    button.type = "button";
    button.className = "bf-auth-password-toggle";
    button.textContent = "Anzeigen";
    button.setAttribute("aria-controls", input.id);
    button.setAttribute("aria-label", "Passwort anzeigen");

    button.addEventListener("click", () => {
        const show = input.type === "password";

        input.type = show ? "text" : "password";

        button.textContent = show
            ? "Verbergen"
            : "Anzeigen";

        button.setAttribute(
            "aria-label",
            show
                ? "Passwort verbergen"
                : "Passwort anzeigen"
        );
    });

    wrapper.appendChild(button);
});
