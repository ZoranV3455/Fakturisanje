using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace Application.Auth.Commands
{
    public class LoginCommand : IRequest<string>
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}