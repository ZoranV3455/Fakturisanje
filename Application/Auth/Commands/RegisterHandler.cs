using Application.Exceptions;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands
{
    public class RegisterHandler : IRequestHandler<RegisterCommand>
    {
        private readonly UserManager<Korisnik> userManager;

        public RegisterHandler(UserManager<Korisnik> userManager)
        {
            this.userManager = userManager;
        }

        public async Task Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var korisnik = new Korisnik
            {
                UserName = request.Username,
                Email = request.Email,
                Ime = request.Ime,
                Prezime = request.Prezime
            };

            var rezultat = await userManager.CreateAsync(korisnik, request.Password);
            if (!rezultat.Succeeded)
            {
                var greske = string.Join("; ", rezultat.Errors.Select(e => e.Description));
                throw new AuthException(greske);
            }

            await userManager.AddToRoleAsync(korisnik, "Korisnik");
        }
    }
}
