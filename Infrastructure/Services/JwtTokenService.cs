using Application.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace Infrastructure.Services
{
    public class JwtTokenService : IJwtService
    {
        public const string TajniKljuc = "ovojetajnikljuczafakturisanje1234567890";
        public string GenerateToken(string username, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };
            var credentials = new SigningCredentials(
    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TajniKljuc)),
    SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(claims: claims, signingCredentials: credentials);

            var tekst = new JwtSecurityTokenHandler().WriteToken(token);
            return tekst;

        }
    }
}