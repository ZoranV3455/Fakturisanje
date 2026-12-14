using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Application.Fakture.Commands
{
    public class CreateFakturaValidator : AbstractValidator<CreateFakturaCommand>
    {
        public CreateFakturaValidator()
        {
            RuleFor(x => x.BrojFakture).NotEmpty().WithMessage("Broj fakture je obavezan");
            RuleFor(x => x.Datum).Must(d => d <= DateTime.Now).WithMessage("Datum ne sme biti u buducnosti");
            RuleFor(x => x.Stavke)
                .NotEmpty().WithMessage("Faktura mora imati bar jednu stavku")
                .Must(stavke => stavke.Count == stavke.DistinctBy(s => s.ArtikalId).Count())
                .WithMessage("Isti artikal ne sme biti dva puta na fakturi");
            RuleForEach(x => x.Stavke).ChildRules(stavka =>
            {
                stavka.RuleFor(s => s.Kolicina).GreaterThan(0).WithMessage("Kolicina mora biti veca od nule");
                stavka.RuleFor(s => s.CenaPoJedinici).GreaterThan(0).WithMessage("Cena mora biti veca od nule");
            });
        }
    }
}
