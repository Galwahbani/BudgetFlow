(() => {
    const search = document.getElementById("bf-help-search");
    if (!search) return;

    const groups = document.querySelectorAll(".bf-help-group");
    const empty = document.getElementById("bf-help-empty");

    document.getElementById("bf-help-search-box").hidden = false;

    const normalize = value =>
        value.normalize("NFKC").toLocaleLowerCase().trim();

    search.addEventListener("input", () => {
        const query = normalize(search.value);
        let total = 0;

        groups.forEach(group => {
            let count = 0;

            group.querySelectorAll(".bf-help-item").forEach(item => {
                const visible = normalize(item.textContent).includes(query);
                item.hidden = !visible;
                if (visible) count++;
            });

            group.hidden = count === 0;
            total += count;
        });

        empty.hidden = total !== 0;
    });
})();
