using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Artikal
    {
        public int Id {  get; set; }
        public string Naziv { get; set; } = "";
        public int JedinicaMereId { get; set; }
        public JedinicaMere JedinicaMere { get; set; } = null;

    }
}
