using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    public class AuthException : Exception
    {
        public AuthException() : base("Prijava nije uspesna")
        {
        }

        public AuthException(string poruka) : base(poruka)
        {
        }
    }
}