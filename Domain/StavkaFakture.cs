using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class StavkaFakture
    {
        public int FakturaId {  get; set; }
        public Faktura Faktura { get; set; } = null!;
        public int ArtikalId {  get; set; }
        public Artikal Artikal { get; set; } = null!;
        public decimal Kolicina { get; set; }
        public decimal CenaPoJedinici {  get; set; }

        public int PoreskaStopaId {  get; set; }
        public PoreskaStopa PoreskaStopa { get; set; } = null!;
    }
}
