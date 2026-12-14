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
    public class CreateFakturaHandler : IRequestHandler<CreateFakturaCommand, int>
    {
        private readonly IFakturaRepository fakturaRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IValidator<CreateFakturaCommand> validator;

        public CreateFakturaHandler(IFakturaRepository fakturaRepository, IUnitOfWork unitOfWork, IValidator<CreateFakturaCommand> validator)
        {
            this.fakturaRepository = fakturaRepository;
            this.unitOfWork = unitOfWork;
            this.validator = validator;
        }

        public async Task<int> Handle(CreateFakturaCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var kupacPostoji = await fakturaRepository.KupacPostojiAsync(request.KupacId, cancellationToken);
            if (!kupacPostoji)
                throw new NotFoundException($"Kupac sa id {request.KupacId} ne postoji");

            var artikalIds = request.Stavke.Select(s => s.ArtikalId).ToList();
            var artikliPostoje = await fakturaRepository.ArtikliPostojeAsync(artikalIds, cancellationToken);
            if (!artikliPostoje)
                throw new NotFoundException("Neki od artikala ne postoji");

            var faktura = new Faktura
            {
                BrojFakture = request.BrojFakture,
                Datum = request.Datum,
                KupacId = request.KupacId,
                ValutaId = request.ValutaId,
                NacinPlacanjaId = request.NacinPlacanjaId,
                VrstaDokumentaId = request.VrstaDokumentaId,
                MagacinId = request.MagacinId
            };

            foreach (var s in request.Stavke)
            {
                faktura.Stavke.Add(new StavkaFakture
                {
                    ArtikalId = s.ArtikalId,
                    Kolicina = s.Kolicina,
                    CenaPoJedinici = s.CenaPoJedinici,
                    PoreskaStopaId = s.PoreskaStopaId
                });
            }

            fakturaRepository.Add(faktura);
            await unitOfWork.SaveAsync(cancellationToken);

            return faktura.Id;
        }

    }
    }
