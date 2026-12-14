using System;
using System.Collections.Generic;
using System.Text;
using Domain;

namespace Infrastructure
{
    public static class PocetniPodaci
    {
        public static void Napuni(FakturisanjeContext context)
        {
            if (context.Fakture.Any())
            {
                return;
            }
            var random = new Random(42);

            var artikli = new List<Artikal>();
            for(int i = 1; i <= 50; i++)
            {
                artikli.Add(new Artikal { Naziv = $"Artikal {i}", JedinicaMereId = i % 2 == 0 ? 1 : 2 });
            }
            context.Artikli.AddRange(artikli);

            var kupci = new List<Kupac>();
            for(int i= 1; i<=10; i++)
            {
                kupci.Add(new FizickoLice { Naziv = $"Fizicko lice {i}", Adresa = $"Ulica {i}", OpstinaId = 1, Jmbg = $"0101990{i:D6}" });
                kupci.Add(new PravnoLice { Naziv = $"Firma {i} doo", Adresa = $"Bulevar {i}", OpstinaId = 2, Pib = $"10{i:D7}", MaticniBroj = $"2{i:D7}" });
            }
            context.Kupci.AddRange(kupci);

            context.SaveChanges();

            var fakture = new List<Faktura>();
            for(int i =1; i <= 1000; i++)
            {
                var faktura = new Faktura
                {
                    BrojFakture = $"2026-{i:D4}",
                    Datum = new DateTime(2026, 1, 1).AddDays(random.Next(0, 330)),
                    KupacId = kupci[random.Next(kupci.Count)].Id,
                    ValutaId = 1,
                    NacinPlacanjaId = random.Next(1, 3),
                    VrstaDokumentaId=1,
                    MagacinId = 1
                };

                var izabraniArtikli = artikli.OrderBy(a => random.Next()).Take(10).ToList();
                foreach( var artikal in izabraniArtikli)
                {
                    faktura.Stavke.Add(new StavkaFakture
                    {
                        ArtikalId = artikal.Id,
                        Kolicina = random.Next(1, 20),
                        CenaPoJedinici = random.Next(100, 100000),
                        PoreskaStopaId = random.Next(1, 3)
                    });
                }
                fakture.Add(faktura);
            }
            context.Fakture.AddRange(fakture);
            context.SaveChanges();
        }
    }
}
