using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos;
using Application.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Infrastructure.Repositories
{
    public class SifarniciDapperRepository: ISifarniciRepository
    {
        private const string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Fakturisanje;Integrated Security=True";

        public async Task<List<SifarnikDto>> GetValuteAsync(CancellationToken cancellationToken)
        {
            using var connection = new SqlConnection(connectionString);
            var valute = await connection.QueryAsync<SifarnikDto>("SELECT Id, Oznaka, Naziv FROM Valute");
            return valute.ToList();
        }
        public async Task<SifarniciZaFakturuDto> GetSviSifarniciAsync(CancellationToken cancellationToken)
        {
            using var connection = new SqlConnection(connectionString);
            return new SifarniciZaFakturuDto(
                (await connection.QueryAsync<SifarnikDto>("SELECT Id, Oznaka, Naziv FROM Drzave")).ToList(),
                 (await connection.QueryAsync<SifarnikDto>("SELECT Id, Oznaka, Naziv FROM Opstine")).ToList(),
                 (await connection.QueryAsync<SifarnikDto>("SELECT Id, Oznaka, Naziv FROM Valute")).ToList(),
                 (await connection.QueryAsync<SifarnikDto>("SELECT Id, Oznaka, Naziv FROM NaciniPlacanja")).ToList(),
                 (await connection.QueryAsync<SifarnikDto>("SELECT Id, Oznaka, Naziv FROM VrsteDokumenta")).ToList(),
                 (await connection.QueryAsync<SifarnikDto>("SELECT Id, Oznaka, Naziv FROM Magacini")).ToList(),
                 (await connection.QueryAsync<SifarnikDto>("SELECT Id, Oznaka, Naziv FROM JediniceMere")).ToList(),
                 (await connection.QueryAsync<SifarnikDto>("SELECT Id, Oznaka, Naziv FROM PoreskeStope")).ToList());
                
        }
    }
}
