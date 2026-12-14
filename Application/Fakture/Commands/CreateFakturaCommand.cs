using System;
using System.Collections.Generic;
using System.Text;
using Application.Exceptions;
using Application.Interfaces;
using Domain;
using FluentValidation;
using MediatR;

namespace Application.Fakture.Commands
{
    public class CreateFakturaCommand : IRequest<int>
    {
        public string BrojFakture { get; set; } = "";
        public DateTime Datum { get; set; }
        public int KupacId { get; set; }
        public int ValutaId { get; set; }
        public int NacinPlacanjaId { get; set; }
        public int VrstaDokumentaId { get; set; }
        public int MagacinId { get; set; }
        public List<StavkaZahtev> Stavke { get; set; } = new();

        public class StavkaZahtev
        {
            public int ArtikalId { get; set; }
            public decimal Kolicina { get; set; }
            public decimal CenaPoJedinici { get; set; }
            public int PoreskaStopaId { get; set; }
        }
    }
}
