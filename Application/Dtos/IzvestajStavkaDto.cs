using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos
{
    public record IzvestajStavkaDto
    (
        string BrojFakture,
        DateTime Datum,
        string Kupac,
        string Opstina,
        string Drzava,
        string Valuta,
        string NacinPlacanja,
        string VrstaDokumenta,
        string Magacin,
        string Artikal,
        string JedinicaMere,
        decimal Kolicina,
        decimal CenaPoJedinici,
        decimal PoreskaStopa
        );
    
}
