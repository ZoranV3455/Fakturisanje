using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class PoreskaStopa
    {
        public int Id { get; set; }
        public string Oznaka { get; set; } = "";
        public string Naziv { get; set; } = "";
        public decimal Procenat { get; set; }
    }
}
