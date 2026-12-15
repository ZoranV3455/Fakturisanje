using Application.Exceptions;
using Application.Interfaces;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands
{
    public class LoginHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly UserManager<Korisnik> userManager;
        private readonly IJwtService jwtService;

        public LoginHandler(UserManager<Korisnik> userManager, IJwtService jwtService)
        {
            this.userManager = userManager;
            this.jwtService = jwtService;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var korisnik = await userManager.FindByNameAsync(request.Username);
            if (korisnik == null)
                throw new AuthException();

            var lozinkaTacna = await userManager.CheckPasswordAsync(korisnik, request.Password);
            if (!lozinkaTacna)
                throw new AuthException();

            var uloge = await userManager.GetRolesAsync(korisnik);
            var token = jwtService.GenerateToken(korisnik.UserName!, uloge.First());
            return token;
        }
    }
}