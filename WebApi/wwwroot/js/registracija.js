(() => {
    const form = document.getElementById("registerForm");
    const button = document.getElementById("registerButton");
    const alertBox = document.getElementById("registerAlert");
    const fieldNames = ["username", "email", "password", "ime", "prezime"];

    form.addEventListener("submit", async event => {
        event.preventDefault();
        let valid = true;
        for (const name of fieldNames) {
            const field = form.elements[name];
            const error = document.getElementById(`${name}Error`);
            const empty = !field.value.trim();
            error.textContent = empty ? "Ovo polje je obavezno." : "";
            if (empty) valid = false;
        }
        if (!form.elements.email.validity.valid) {
            document.getElementById("emailError").textContent = "Unesite ispravnu imejl adresu.";
            valid = false;
        }
        if (!valid) return;

        App.setAlert(alertBox);
        App.setLoading(button, true);
        try {
            const response = await App.api("/api/auth/register", {
                method: "POST",
                auth: false,
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    username: form.elements.username.value.trim(),
                    email: form.elements.email.value.trim(),
                    password: form.elements.password.value,
                    ime: form.elements.ime.value.trim(),
                    prezime: form.elements.prezime.value.trim()
                })
            });
            if (!response.ok) {
                App.setAlert(alertBox, await App.problemMessage(response), "error");
                return;
            }
            window.location.replace("/index.html?poruka=registrovan");
        } catch (error) {
            App.setAlert(alertBox, `Greška pri povezivanju: ${error.message}`, "error");
        } finally {
            App.setLoading(button, false);
        }
    });
})();
