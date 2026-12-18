(() => {
    const tokenKey = "jwtToken";
    const roleClaim = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
    const nameClaim = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";

    function getToken() {
        return localStorage.getItem(tokenKey);
    }

    function setToken(token) {
        localStorage.setItem(tokenKey, token);
    }

    function clearToken() {
        localStorage.removeItem(tokenKey);
    }

    function getClaims() {
        const token = getToken();
        if (!token) return {};
        try {
            const parts = token.split(".");
            if (parts.length < 2) return {};
            const base64 = parts[1].replace(/-/g, "+").replace(/_/g, "/");
            const padded = base64.padEnd(Math.ceil(base64.length / 4) * 4, "=");
            const bytes = Uint8Array.from(atob(padded), character => character.charCodeAt(0));
            return JSON.parse(new TextDecoder().decode(bytes));
        } catch {
            return {};
        }
    }

    function getUser() {
        const claims = getClaims();
        const name = claims.unique_name || claims.name || claims[nameClaim] || "Korisnik";
        const roleValue = claims.role ?? claims[roleClaim] ?? [];
        const roles = (Array.isArray(roleValue) ? roleValue : [roleValue]).filter(Boolean).map(String);
        const isAdmin = roles.some(role => role.toLowerCase() === "admin");
        return { name: String(name), roles, isAdmin, roleText: roles.join(", ") || "Korisnik" };
    }

    function requireAuth() {
        if (!getToken()) {
            window.location.replace("/index.html");
            return false;
        }
        return true;
    }

    async function api(url, options = {}) {
        if (typeof url !== "string" || !url.startsWith("/api/")) {
            throw new Error("API adresa mora biti relativna i počinjati sa /api/.");
        }
        const { auth = true, redirectOn401 = true, ...fetchOptions } = options;
        const headers = new Headers(fetchOptions.headers || {});
        const token = getToken();
        if (auth && token) headers.set("Authorization", `Bearer ${token}`);
        const response = await fetch(url, { ...fetchOptions, headers });
        if (response.status === 401 && redirectOn401) {
            clearToken();
            window.location.replace("/index.html?poruka=prijava");
        }
        return response;
    }

    async function problemMessage(response) {
        const text = await response.text();
        if (!text) return `Zahtev nije uspeo (HTTP ${response.status}).`;
        let problem;
        try {
            problem = JSON.parse(text);
        } catch {
            return text;
        }
        if (problem.errors && typeof problem.errors === "object") {
            const messages = Object.values(problem.errors).flatMap(value => Array.isArray(value) ? value : [value]).filter(Boolean);
            if (messages.length) return messages.join(" ");
        }
        return problem.detail || problem.title || text;
    }

    function setAlert(element, text = "", type = "") {
        element.replaceChildren();
        element.className = `alert${type ? ` ${type}` : ""}`;
        if (typeof text === "string") element.textContent = text;
        else if (text) element.append(text);
    }

    function setLoading(button, loading, text = "Učitavanje...") {
        if (loading) {
            if (!button.dataset.originalText) button.dataset.originalText = button.textContent;
            button.disabled = true;
            button.textContent = text;
        } else {
            button.disabled = false;
            if (button.dataset.originalText) button.textContent = button.dataset.originalText;
            delete button.dataset.originalText;
        }
    }

    function setupHeader(activePage) {
        const header = document.getElementById("appHeader");
        if (!header) return;
        const user = getUser();
        const links = [
            ["pocetna", "Početna", "/pocetna.html"],
            ["faktura", "Nova faktura", "/faktura.html"],
            ["pregled", "Pregled fakture", "/pregled.html"]
        ];
        if (user.isAdmin) links.push(["izvestaj", "Izveštaj", "/izvestaj.html"]);

        const nav = document.createElement("nav");
        nav.className = "main-nav";
        nav.setAttribute("aria-label", "Glavni meni");
        for (const [id, label, href] of links) {
            const link = document.createElement("a");
            link.href = href;
            link.textContent = label;
            if (id === activePage) {
                link.classList.add("active");
                link.setAttribute("aria-current", "page");
            }
            nav.append(link);
        }

        const brand = document.createElement("a");
        brand.className = "brand";
        brand.href = "/pocetna.html";
        brand.textContent = "Fakturisanje";
        const userArea = document.createElement("div");
        userArea.className = "user-area";
        const name = document.createElement("span");
        name.className = "user-name";
        name.textContent = user.name;
        const badge = document.createElement("span");
        badge.className = "role-badge";
        badge.textContent = user.roleText;
        const logout = document.createElement("button");
        logout.type = "button";
        logout.className = "secondary";
        logout.textContent = "Odjava";
        logout.addEventListener("click", () => {
            clearToken();
            window.location.replace("/index.html");
        });
        userArea.append(name, badge, logout);
        header.replaceChildren(brand, nav, userArea);
        header.className = "topbar";
    }

    function value(object, key) {
        if (!object) return undefined;
        return object[key] ?? object[key.charAt(0).toUpperCase() + key.slice(1)];
    }

    function formatNumber(number, maximumFractionDigits = 2) {
        return new Intl.NumberFormat("sr-RS", { maximumFractionDigits }).format(Number(number) || 0);
    }

    function formatDate(date) {
        return new Intl.DateTimeFormat("sr-RS", { day: "2-digit", month: "2-digit", year: "numeric" }).format(new Date(date));
    }

    window.App = { getToken, setToken, clearToken, getClaims, getUser, requireAuth, api, problemMessage, setAlert, setLoading, setupHeader, value, formatNumber, formatDate };
})();
