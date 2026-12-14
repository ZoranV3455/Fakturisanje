using Microsoft.AspNetCore.Identity;

namespace Domain
{
    public class Korisnik : IdentityUser
    {
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
    }
}
