using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using Application.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Infrastructure.Repositories
{
    public class IzvestajDapperRepository : IIzvestajRepository
    {
        private const string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Fakturisanje;Integrated Security=True";
        public async Task<List<IzvestajStavkaDto>> GetIzvestajAsync(DateTime od, DateTime doDatuma, CancellationToken cancellationToken)
        {
            var sql = @"
            SELECT f.BrojFakture, f.Datum,
                k.Naziv AS Kupac, o.Naziv AS Opstina, d.Naziv AS Drzava,
                v.Oznaka AS Valuta, np.Naziv AS NacinPlacanja, vd.Naziv AS VrstaDokumenta, m.Naziv AS Magacin,
                a.Naziv AS Artikal, jm.Oznaka AS JedinicaMere,
                s.Kolicina, s.CenaPoJedinici, ps.Procenat AS PoreskaStopa
                FROM StavkeFakture s
                JOIN Fakture f ON f.Id = s.FakturaId
                JOIN Kupci k ON k.Id = f.KupacId
                JOIN Opstine o ON o.Id = k.OpstinaId
                JOIN Drzave d ON d.Id = o.DrzavaId
                JOIN Valute v ON v.Id = f.ValutaId
                JOIN NaciniPlacanja np ON np.Id = f.NacinPlacanjaId
                JOIN VrsteDokumenta vd ON vd.Id = f.VrstaDokumentaId
                JOIN Magacini m ON m.Id = f.MagacinId
                JOIN Artikli a ON a.Id = s.ArtikalId
                JOIN JediniceMere jm ON jm.Id = a.JedinicaMereId
                JOIN PoreskeStope ps ON ps.Id = s.PoreskaStopaId
                WHERE f.Datum >= @Od AND f.Datum <= @Do";

            using var connection = new SqlConnection(connectionString);
            var stavke = await connection.QueryAsync<IzvestajStavkaDto>(sql, new { Od = od, Do = doDatuma });
            var rezultat = stavke.ToList();
            return rezultat;
        }
    }
}
