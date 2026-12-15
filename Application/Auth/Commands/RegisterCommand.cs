using MediatR;

namespace Application.Auth.Commands
{
    public class RegisterCommand : IRequest
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
    }
}