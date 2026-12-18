(() => {
    if (!App.requireAuth()) return;
    const user = App.getUser();
    const alertBox = document.getElementById("reportAlert");
    const controls = document.getElementById("reportControls");
    const results = document.getElementById("reportResults");
    const loading = document.getElementById("reportLoading");
    const loadingSeconds = document.getElementById("loadingSeconds");
    const loadingNote = document.getElementById("loadingNote");

    if (!user.isAdmin) {
        App.setAlert(alertBox, "Izveštaj može da vidi samo administrator.", "info");
        controls.hidden = true;
        return;
    }

    App.setupHeader("izvestaj");
    const form = document.getElementById("reportForm");
    const button = document.getElementById("reportButton");
    const rowsPerPage = 50;
    const reportColumns = [
        ["brojFakture", "text"], ["datum", "date"], ["kupac", "text"], ["opstina", "text"],
        ["drzava", "text"], ["valuta", "text"], ["nacinPlacanja", "text"], ["vrstaDokumenta", "text"],
        ["magacin", "text"], ["artikal", "text"], ["jedinicaMere", "text"], ["kolicina", "number"],
        ["cenaPoJedinici", "number"], ["poreskaStopa", "number"]
    ];
    let reportRows = [];
    let page = 1;

    function updatePagination() {
        const pageCount = Math.max(1, Math.ceil(reportRows.length / rowsPerPage));
        document.getElementById("pageLabel").textContent = `Strana ${page} od ${pageCount}`;
        document.getElementById("previousPage").disabled = page <= 1;
        document.getElementById("nextPage").disabled = page >= pageCount;
    }

    function renderPage() {
        const body = document.getElementById("reportBody");
        body.replaceChildren();
        const start = (page - 1) * rowsPerPage;
        for (const item of reportRows.slice(start, start + rowsPerPage)) {
            const row = document.createElement("tr");
            for (const [key, type] of reportColumns) {
                const cell = document.createElement("td");
                const raw = App.value(item, key);
                if (type === "date" && raw) cell.textContent = App.formatDate(raw);
                else if (type === "number" && raw !== undefined && raw !== null) cell.textContent = App.formatNumber(raw, 4);
                else cell.textContent = raw ?? "";
                if (type === "number") cell.classList.add("numeric");
                row.append(cell);
            }
            const amountCell = document.createElement("td");
            const quantity = Number(App.value(item, "kolicina")) || 0;
            const price = Number(App.value(item, "cenaPoJedinici")) || 0;
            amountCell.textContent = App.formatNumber(quantity * price, 2);
            amountCell.className = "numeric";
            row.append(amountCell);
            body.append(row);
        }
        document.getElementById("emptyReport").hidden = reportRows.length !== 0;
        updatePagination();
    }

    document.getElementById("previousPage").addEventListener("click", () => {
        if (page > 1) { page--; renderPage(); }
    });
    document.getElementById("nextPage").addEventListener("click", () => {
        if (page < Math.ceil(reportRows.length / rowsPerPage)) { page++; renderPage(); }
    });

    form.addEventListener("submit", async event => {
        event.preventDefault();
        App.setAlert(alertBox);
        const from = form.elements.od.value;
        const to = form.elements.do.value;
        if (!from || !to || from > to) {
            App.setAlert(alertBox, "Unesite ispravan period: datum „Od“ mora biti pre datuma „Do“.", "error");
            return;
        }
        const params = new URLSearchParams({ od: from, do: to });
        const startedAt = performance.now();
        const fromField = form.elements.od;
        const toField = form.elements.do;
        let secondsTimer;
        let noteTimer;
        results.hidden = true;
        loading.hidden = false;
        loadingSeconds.textContent = "0 s";
        loadingNote.hidden = true;
        fromField.disabled = true;
        toField.disabled = true;
        App.setLoading(button, true);
        secondsTimer = window.setInterval(() => {
            loadingSeconds.textContent = `${Math.floor((performance.now() - startedAt) / 1000)} s`;
        }, 1000);
        noteTimer = window.setTimeout(() => {
            loadingNote.hidden = false;
        }, 10000);
        try {
            const response = await App.api(`/api/izvestaji/fakture?${params}`);
            if (response.status === 403) {
                results.hidden = true;
                App.setAlert(alertBox, "Izveštaj može da vidi samo administrator.", "error");
                return;
            }
            if (!response.ok) {
                results.hidden = true;
                if (response.status !== 401) App.setAlert(alertBox, await App.problemMessage(response), "error");
                return;
            }
            reportRows = await response.json();
            const duration = performance.now() - startedAt;
            const total = reportRows.reduce((sum, item) => {
                const explicitAmount = App.value(item, "iznos");
                const amount = explicitAmount === undefined || explicitAmount === null
                    ? (Number(App.value(item, "kolicina")) || 0) * (Number(App.value(item, "cenaPoJedinici")) || 0)
                    : Number(explicitAmount) || 0;
                return sum + amount;
            }, 0);
            document.getElementById("itemCount").textContent = App.formatNumber(reportRows.length, 0);
            document.getElementById("totalAmount").textContent = App.formatNumber(total, 2);
            document.getElementById("requestDuration").textContent = `${App.formatNumber(duration, 1)} ms`;
            page = 1;
            results.hidden = false;
            renderPage();
            App.setAlert(alertBox);
        } catch (error) {
            results.hidden = true;
            App.setAlert(alertBox, `Greška pri povezivanju: ${error.message}`, "error");
        } finally {
            window.clearInterval(secondsTimer);
            window.clearTimeout(noteTimer);
            loading.hidden = true;
            loadingNote.hidden = true;
            fromField.disabled = false;
            toField.disabled = false;
            App.setLoading(button, false);
        }
    });
})();
