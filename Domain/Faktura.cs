using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Faktura
    {
        public int Id { get; set; }
        public string BrojFakture { get; set; } = "";
        public DateTime Datum { get; set; }
        public int KupacId {  get; set; }
        public Kupac Kupac { get; set; } = null!;
        public int ValutaId { get; set;}
        public Valuta Valuta { get; set; } = null!;
        public int NacinPlacanjaId {  get; set; }
        public NacinPlacanja NacinPlacanja { get; set; } = null!;
        public int VrstaDokumentaId { get; set; }
        public VrstaDokumenta VrstaDokumenta { get; set; } = null!;

        public int MagacinId { get; set;  }
        public Magacin Magacin { get; set; } = null!;

        public List<StavkaFakture> Stavke { get; set; } = new();
        public List<Artikal> Artikli {  get; set; } = new();
    }
}
