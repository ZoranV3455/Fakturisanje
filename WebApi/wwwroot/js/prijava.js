(() => {
    const alertBox = document.getElementById("loginAlert");
    const form = document.getElementById("loginForm");
    const button = document.getElementById("loginButton");

    if (App.getToken()) {
        window.location.replace("/pocetna.html");
        return;
    }

    const query = new URLSearchParams(window.location.search);
    if (query.get("poruka") === "registrovan") App.setAlert(alertBox, "Registracija uspešna, sada se prijavi.", "success");
    if (query.get("poruka") === "prijava") App.setAlert(alertBox, "Sesija je istekla. Prijavite se ponovo.", "info");

    form.addEventListener("submit", async event => {
        event.preventDefault();
        const username = form.elements.username.value.trim();
        const password = form.elements.password.value;
        document.getElementById("usernameError").textContent = username ? "" : "Unesite korisničko ime.";
        document.getElementById("passwordError").textContent = password ? "" : "Unesite lozinku.";
        if (!username || !password) return;

        App.setAlert(alertBox);
        App.setLoading(button, true);
        try {
            const response = await App.api("/api/auth/login", {
                method: "POST",
                auth: false,
                redirectOn401: false,
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ username, password })
            });
            if (!response.ok) {
                App.setAlert(alertBox, "Pogrešno korisničko ime ili lozinka.", "error");
                return;
            }
            let token = (await response.text()).trim();
            try {
                const parsed = JSON.parse(token);
                if (typeof parsed === "string") token = parsed;
            } catch {
                token = token.replace(/^"|"$/g, "");
            }
            if (!token) {
                App.setAlert(alertBox, "Server nije vratio token za prijavu.", "error");
                return;
            }
            App.setToken(token);
            window.location.replace("/pocetna.html");
        } catch (error) {
            App.setAlert(alertBox, `Greška pri povezivanju: ${error.message}`, "error");
        } finally {
            App.setLoading(button, false);
        }
    });
})();
