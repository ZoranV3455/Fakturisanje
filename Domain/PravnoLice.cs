using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Domain
{
    public class PravnoLice: Kupac
    {
        public string Pib { get; set; } = "";
        public string MaticniBroj { get; set; } = "";
    }
}
