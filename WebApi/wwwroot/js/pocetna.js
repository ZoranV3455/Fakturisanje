(() => {
    if (!App.requireAuth()) return;
    App.setupHeader("pocetna");
    const user = App.getUser();
    document.getElementById("welcomeHeading").textContent = `Dobrodošao, ${user.name}`;
    document.getElementById("welcomeRole").textContent = user.roleText;
    if (!user.isAdmin) {
        document.getElementById("reportCard").hidden = true;
        document.getElementById("reportNote").hidden = false;
    }
})();
