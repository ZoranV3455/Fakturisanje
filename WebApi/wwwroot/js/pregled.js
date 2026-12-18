(() => {
    if (!App.requireAuth()) return;
    App.setupHeader("pregled");

    const form = document.getElementById("lookupForm");
    const idField = form.elements.invoiceId;
    const button = document.getElementById("lookupButton");
    const alertBox = document.getElementById("lookupAlert");
    const details = document.getElementById("invoiceDetails");
    const itemsCard = document.getElementById("itemsCard");
    const detailGrid = document.getElementById("detailGrid");
    const itemsBody = document.getElementById("invoiceItems");
    const labels = [
        ["brojFakture", "Broj fakture"], ["datum", "Datum"], ["kupac", "Kupac"],
        ["valuta", "Valuta"], ["nacinPlacanja", "Način plaćanja"],
        ["vrstaDokumenta", "Vrsta dokumenta"], ["magacin", "Magacin"]
    ];

    function setDetails(data) {
        detailGrid.replaceChildren();
        for (const [key, label] of labels) {
            const item = document.createElement("div");
            item.className = "detail-item";
            const caption = document.createElement("span");
            caption.textContent = label;
            const value = document.createElement("strong");
            const raw = App.value(data, key);
            value.textContent = key === "datum" && raw ? App.formatDate(raw) : raw ?? "—";
            item.append(caption, value);
            detailGrid.append(item);
        }
        itemsBody.replaceChildren();
        let total = 0;
        for (const item of App.value(data, "stavke") || []) {
            const row = document.createElement("tr");
            const quantity = Number(App.value(item, "kolicina")) || 0;
            const price = Number(App.value(item, "cenaPoJedinici")) || 0;
            const amount = quantity * price;
            total += amount;
            const values = [
                App.value(item, "artikal"), App.value(item, "jedinicaMere"), App.formatNumber(quantity),
                App.formatNumber(price), App.formatNumber(App.value(item, "poreskaStopa")), App.formatNumber(amount)
            ];
            values.forEach((text, index) => {
                const cell = document.createElement("td");
                cell.textContent = text ?? "";
                if (index >= 2) cell.classList.add("numeric");
                row.append(cell);
            });
            itemsBody.append(row);
        }
        document.getElementById("invoiceTotal").textContent = App.formatNumber(total);
        details.hidden = false;
        itemsCard.hidden = false;
    }

    async function loadInvoice(id) {
        if (!Number.isInteger(Number(id)) || Number(id) < 1) {
            idField.setAttribute("aria-invalid", "true");
            document.getElementById("invoiceIdError").textContent = "Unesite ispravan Id fakture.";
            return;
        }
        idField.setAttribute("aria-invalid", "false");
        document.getElementById("invoiceIdError").textContent = "";
        details.hidden = true;
        itemsCard.hidden = true;
        App.setAlert(alertBox);
        App.setLoading(button, true);
        try {
            const response = await App.api(`/api/fakture/${encodeURIComponent(id)}`);
            if (response.status === 404) {
                App.setAlert(alertBox, "Faktura ne postoji.", "error");
                return;
            }
            if (!response.ok) {
                if (response.status !== 401) App.setAlert(alertBox, await App.problemMessage(response), "error");
                return;
            }
            setDetails(await response.json());
        } catch (error) {
            App.setAlert(alertBox, `Greška pri povezivanju: ${error.message}`, "error");
        } finally {
            App.setLoading(button, false);
        }
    }

    form.addEventListener("submit", event => {
        event.preventDefault();
        loadInvoice(idField.value);
    });

    const invoiceId = new URLSearchParams(window.location.search).get("id");
    if (invoiceId) {
        idField.value = invoiceId;
        loadInvoice(invoiceId);
    }
})();
