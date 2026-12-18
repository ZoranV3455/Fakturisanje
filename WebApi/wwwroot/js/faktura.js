(() => {
    if (!App.requireAuth()) return;
    App.setupHeader("faktura");

    const form = document.getElementById("invoiceForm");
    const alertBox = document.getElementById("invoiceAlert");
    const submitButton = document.getElementById("submitInvoice");
    const itemsBody = document.getElementById("itemsBody");
    const emptyItems = document.getElementById("emptyItems");
    const taxRates = [];
    const selectFields = ["valutaId", "nacinPlacanjaId", "vrstaDokumentaId", "magacinId"];

    function setFieldError(name, text) {
        const field = form.elements[name];
        const error = document.getElementById(`${name}Error`);
        if (error) error.textContent = text;
        if (field) field.setAttribute("aria-invalid", text ? "true" : "false");
    }

    function clearFieldErrors() {
        for (const name of ["brojFakture", "datum", "kupacId", ...selectFields]) setFieldError(name, "");
        for (const row of itemsBody.rows) {
            for (const field of row.querySelectorAll("input, select")) field.setAttribute("aria-invalid", "false");
            for (const error of row.querySelectorAll(".cell-error")) error.textContent = "";
        }
    }

    function makeCellInput(type, label, min, step) {
        const cell = document.createElement("td");
        const input = document.createElement("input");
        input.className = "table-input";
        input.type = type;
        input.min = min;
        input.step = step;
        input.required = true;
        input.setAttribute("aria-label", label);
        const error = document.createElement("div");
        error.className = "cell-error";
        cell.append(input, error);
        return { cell, input, error };
    }

    function fillTaxSelect(select) {
        select.replaceChildren(new Option("Izaberite poresku stopu", ""));
        for (const rate of taxRates) {
            const id = App.value(rate, "id");
            const code = App.value(rate, "oznaka") || "";
            const name = App.value(rate, "naziv") || "";
            select.add(new Option(code && name ? `${code} – ${name}` : code || name, id));
        }
    }

    function addRow() {
        const row = document.createElement("tr");
        const article = makeCellInput("number", "Artikal (Id)", "1", "1");
        const quantity = makeCellInput("number", "Količina", "0.01", "any");
        const price = makeCellInput("number", "Cena po jedinici", "0.01", "any");
        const taxCell = document.createElement("td");
        const tax = document.createElement("select");
        tax.className = "table-select";
        tax.required = true;
        tax.setAttribute("aria-label", "Poreska stopa");
        fillTaxSelect(tax);
        const taxError = document.createElement("div");
        taxError.className = "cell-error";
        taxCell.append(tax, taxError);
        const amount = document.createElement("td");
        amount.className = "amount-cell";
        amount.textContent = "0,00";
        const removeCell = document.createElement("td");
        const remove = document.createElement("button");
        remove.type = "button";
        remove.className = "secondary remove-button";
        remove.textContent = "Ukloni";
        remove.setAttribute("aria-label", "Ukloni stavku");
        remove.addEventListener("click", () => {
            row.remove();
            updateTotal();
            updateEmptyState();
        });
        removeCell.append(remove);
        row.append(article.cell, quantity.cell, price.cell, taxCell, amount, removeCell);
        row._fields = { article: article.input, articleError: article.error, quantity: quantity.input, quantityError: quantity.error, price: price.input, priceError: price.error, tax, taxError, amount };
        for (const input of [quantity.input, price.input]) input.addEventListener("input", () => {
            updateRowAmount(row);
            updateTotal();
        });
        itemsBody.append(row);
        updateEmptyState();
    }

    function updateRowAmount(row) {
        const fields = row._fields;
        const amount = (Number(fields.quantity.value) || 0) * (Number(fields.price.value) || 0);
        fields.amount.textContent = App.formatNumber(amount, 2);
    }

    function updateTotal() {
        const total = [...itemsBody.rows].reduce((sum, row) => sum + (Number(row._fields.quantity.value) || 0) * (Number(row._fields.price.value) || 0), 0);
        document.getElementById("invoiceTotal").textContent = App.formatNumber(total, 2);
    }

    function updateEmptyState() {
        emptyItems.hidden = itemsBody.rows.length > 0;
    }

    function validate() {
        clearFieldErrors();
        let valid = true;
        const invoiceNumber = form.elements.brojFakture.value.trim();
        if (!invoiceNumber) { setFieldError("brojFakture", "Unesite broj fakture."); valid = false; }
        const dateValue = form.elements.datum.value;
        if (!dateValue) { setFieldError("datum", "Unesite datum fakture."); valid = false; }
        else {
            const selected = new Date(`${dateValue}T00:00:00`);
            const today = new Date();
            today.setHours(0, 0, 0, 0);
            if (selected > today) { setFieldError("datum", "Datum ne može biti u budućnosti."); valid = false; }
        }
        const customer = Number(form.elements.kupacId.value);
        if (!Number.isInteger(customer) || customer < 1) { setFieldError("kupacId", "Unesite ispravan Id kupca."); valid = false; }
        for (const name of selectFields) {
            if (!form.elements[name].value) { setFieldError(name, "Izaberite vrednost."); valid = false; }
        }
        const rows = [...itemsBody.rows];
        if (!rows.length) {
            App.setAlert(alertBox, "Dodajte najmanje jednu stavku fakture.", "error");
            valid = false;
        }
        const seenArticles = new Set();
        for (const row of rows) {
            const fields = row._fields;
            const articleId = fields.article.value.trim();
            const articleNumber = Number(articleId);
            if (!Number.isInteger(articleNumber) || articleNumber < 1) {
                fields.articleError.textContent = "Unesite ispravan Id artikla.";
                fields.article.setAttribute("aria-invalid", "true");
                valid = false;
            } else if (seenArticles.has(articleId)) {
                fields.articleError.textContent = "Artikal ne može biti ponovljen.";
                fields.article.setAttribute("aria-invalid", "true");
                valid = false;
            }
            seenArticles.add(articleId);
            if (!(Number(fields.quantity.value) > 0)) {
                fields.quantityError.textContent = "Količina mora biti veća od 0.";
                fields.quantity.setAttribute("aria-invalid", "true");
                valid = false;
            }
            if (!(Number(fields.price.value) > 0)) {
                fields.priceError.textContent = "Cena mora biti veća od 0.";
                fields.price.setAttribute("aria-invalid", "true");
                valid = false;
            }
            if (!fields.tax.value) {
                fields.taxError.textContent = "Izaberite poresku stopu.";
                fields.tax.setAttribute("aria-invalid", "true");
                valid = false;
            }
        }
        return valid;
    }

    function fillSelect(id, values, placeholder) {
        const select = document.getElementById(id);
        select.replaceChildren(new Option(placeholder, ""));
        for (const item of values || []) {
            const code = App.value(item, "oznaka") || "";
            const name = App.value(item, "naziv") || "";
            select.add(new Option(code && name ? `${code} – ${name}` : code || name, App.value(item, "id")));
        }
    }

    async function loadSifarnici() {
        try {
            const response = await App.api("/api/sifarnici");
            if (!response.ok) {
                App.setAlert(alertBox, await App.problemMessage(response), "error");
                return;
            }
            const data = await response.json();
            fillSelect("valutaId", App.value(data, "valute"), "Izaberite valutu");
            fillSelect("nacinPlacanjaId", App.value(data, "naciniPlacanja"), "Izaberite način plaćanja");
            fillSelect("vrstaDokumentaId", App.value(data, "vrsteDokumenta"), "Izaberite vrstu dokumenta");
            fillSelect("magacinId", App.value(data, "magacini"), "Izaberite magacin");
            taxRates.push(...(App.value(data, "poreskeStope") || []));
            for (const row of itemsBody.rows) fillTaxSelect(row._fields.tax);
        } catch (error) {
            App.setAlert(alertBox, `Greška pri učitavanju šifarnika: ${error.message}`, "error");
        }
    }

    form.elements.datum.value = new Date(Date.now() - new Date().getTimezoneOffset() * 60000).toISOString().slice(0, 10);
    document.getElementById("addItem").addEventListener("click", addRow);
    form.addEventListener("submit", async event => {
        event.preventDefault();
        App.setAlert(alertBox);
        if (!validate()) return;
        const rows = [...itemsBody.rows];
        const payload = {
            brojFakture: form.elements.brojFakture.value.trim(),
            datum: form.elements.datum.value,
            kupacId: Number(form.elements.kupacId.value),
            valutaId: Number(form.elements.valutaId.value),
            nacinPlacanjaId: Number(form.elements.nacinPlacanjaId.value),
            vrstaDokumentaId: Number(form.elements.vrstaDokumentaId.value),
            magacinId: Number(form.elements.magacinId.value),
            stavke: rows.map(row => ({
                artikalId: Number(row._fields.article.value),
                kolicina: Number(row._fields.quantity.value),
                cenaPoJedinici: Number(row._fields.price.value),
                poreskaStopaId: Number(row._fields.tax.value)
            }))
        };
        App.setLoading(submitButton, true);
        try {
            const response = await App.api("/api/fakture", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });
            if (response.status === 201) {
                const body = (await response.text()).trim();
                let id = body;
                try { id = JSON.parse(body); } catch { id = body.replace(/^"|"$/g, ""); }
                const success = document.createDocumentFragment();
                success.append(document.createTextNode(`Faktura je uspešno kreirana. Id: ${id}.`));
                const link = document.createElement("a");
                link.href = `/pregled.html?id=${encodeURIComponent(id)}`;
                link.textContent = "Pogledaj fakturu";
                success.append(link);
                App.setAlert(alertBox, success, "success");
                form.reset();
                form.elements.datum.value = new Date(Date.now() - new Date().getTimezoneOffset() * 60000).toISOString().slice(0, 10);
                itemsBody.replaceChildren();
                clearFieldErrors();
                updateTotal();
                updateEmptyState();
                return;
            }
            if (response.status === 400) {
                App.setAlert(alertBox, await App.problemMessage(response), "error");
                return;
            }
            if (response.status !== 401) App.setAlert(alertBox, await App.problemMessage(response), "error");
        } catch (error) {
            App.setAlert(alertBox, `Greška pri povezivanju: ${error.message}`, "error");
        } finally {
            App.setLoading(submitButton, false);
        }
    });

    updateEmptyState();
    loadSifarnici();
})();
