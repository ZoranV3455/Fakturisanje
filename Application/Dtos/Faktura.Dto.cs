using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos
{
    public record FakturaStavkaDto(
        string Artikal,
        string JedinicaMere,
        decimal Kolicina,
        decimal CenaPoJedinici,
        decimal PoreskaStopa);

    public record FakturaDto(
        int Id,
        string BrojFakture,
        DateTime Datum,
        string Kupac,
        string Valuta,
        string NacinPlacanja,
        string VrstaDokumenta,
        string Magacin,
        List<FakturaStavkaDto> Stavke);
}