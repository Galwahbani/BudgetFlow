// Authentication UX only. Server validation and Identity remain authoritative.
// Never store, log, or persist a password, invitation code or username in browser storage.
(() => {
    "use strict";
    const form = document.querySelector("form[data-bf-auth]");
    if (!form) return;
    const registering = form.dataset.bfAuth === "register";
    const fields = [...form.querySelectorAll("input[aria-invalid]")];
    const byId = id => form.querySelector(`#${id}`);
    const errorFor = field => byId(`${field.id}-error`);
    const serverErrors = new Set(fields.filter(f => !errorFor(f).hidden).map(f => f.id));
    const touched = new Set();
    const summary = document.querySelector("[data-bf-auth-summary]");
    const credentialsFailed = form.classList.contains("bf-auth-credentials-failed");
    const passwordRules = value => ({
        length: value.length >= 12 && value.length <= 128,
        upper: /[A-Z]/.test(value), lower: /[a-z]/.test(value),
        digit: /[0-9]/.test(value), special: /[^A-Za-z0-9]/.test(value)
    });
    const msg = (field) => {
        const v = field.value;
        switch (field.id) {
            case "username":
                if (!v.trim()) return form.dataset.usernameRequired;
                if (v.length > 30 || (registering && (!/^[A-Za-z0-9._-]+$/.test(v) || v.length < 3 || /[\r\n]/.test(v)))) return form.dataset.usernameFormat;
                break;
            case "password":
                if (!v) return form.dataset.passwordRequired;
                if (registering) {
                    const rules = passwordRules(v);
                    if (!rules.length) return form.dataset.passwordLength;
                    if (!Object.values(rules).every(Boolean)) return form.dataset.passwordPolicy;
                } else if (v.length > 128) return form.dataset.passwordTooLong;
                break;
            case "confirmation":
                if (!v) return form.dataset.confirmationRequired;
                if (v !== byId("password").value) return form.dataset.passwordMismatch;
                break;
            case "invitation":
                if (!v) return form.dataset.invitationRequired;
                if (v.length > 128) return form.dataset.invitationInvalid;
                break;
        }
        return "";
    };
    function paint(field, message) {
        const error = errorFor(field);
        error.textContent = message;
        error.hidden = !message;
        field.classList.toggle("is-invalid", !!message);
        field.setAttribute("aria-invalid", String(!!message));
    }
    function updateRules() {
        if (!registering) return;
        const list = byId("password-rules");
        const value = byId("password").value;
        const checks = passwordRules(value);
        list.querySelectorAll("[data-rule]").forEach(row => {
            const met = checks[row.dataset.rule];
            row.classList.toggle("bf-rule-met", met);
            row.classList.toggle("bf-rule-unmet", !met && !!value);
            row.querySelector(".bf-auth-rule-icon").textContent = met ? "✓" : value ? "×" : "○";
            row.querySelector("[data-rule-state]").textContent = met ? list.dataset.met : list.dataset.notMet;
        });
        const confirmation = byId("confirmation");
        byId("confirmation-match").hidden = !confirmation.value || confirmation.value !== value;
    }
    function reveal(field) {
        field.focus({preventScroll:true});
        field.scrollIntoView({block:"center", behavior:"instant"});
    }
    for (const field of fields) {
        field.addEventListener("input", () => {
            touched.add(field.id);
            serverErrors.delete(field.id);
            paint(field, msg(field));
            if (field.id === "password" && registering && byId("confirmation").value) {
                serverErrors.delete("confirmation");
                paint(byId("confirmation"), msg(byId("confirmation")));
            }
            if (credentialsFailed && (field.id === "username" || field.id === "password")) {
                form.classList.remove("bf-auth-credentials-failed");
                if (summary) summary.hidden = true;
            }
            updateRules();
        });
        field.addEventListener("blur", () => {
            if (touched.has(field.id) && !serverErrors.has(field.id)) paint(field, msg(field));
        });
    }
    form.addEventListener("submit", event => {
        // Do not validate invitation ownership in JavaScript. The server checks it.
        fields.forEach(field => { serverErrors.delete(field.id); paint(field, msg(field)); });
        updateRules();
        const first = fields.find(f => f.getAttribute("aria-invalid") === "true");
        if (first) {
            event.preventDefault();
            reveal(first);
        }
    });
    updateRules();
    const first = fields.find(f => f.getAttribute("aria-invalid") === "true");
    if (first) reveal(first);
    else if (summary && summary.classList.contains("validation-summary-errors")) reveal(summary);
})();
