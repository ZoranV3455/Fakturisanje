using Domain;
using Microsoft.AspNetCore.Identity;


namespace WebApi
{
    public static class IdentitySeeder
    {
        public static async Task NapuniAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<Korisnik>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("Korisnik"))
                await roleManager.CreateAsync(new IdentityRole("Korisnik"));

            var admin = await userManager.FindByNameAsync("admin");
            if (admin == null)
            {
                admin = new Korisnik
                {
                    UserName = "admin",
                    Email = "admin@fakturisanje.rs",
                    Ime = "Pera",
                    Prezime = "Peric"
                };
                await userManager.CreateAsync(admin, "admin123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
