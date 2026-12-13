using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Opstina
    {
        public int Id { get; set; }
        public string Oznaka { get; set; } = "";
        public string Naziv { get; set; } = "";
        public int DrzavaId { get; set; }
        public Drzava Drzava { get; set; } = null!;
    }
}
