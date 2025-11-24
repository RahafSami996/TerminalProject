using CRMTerminalApp.Application.Abstraction.IRepository;
using CRMTerminalApp.Domain.CRMTerminalApp.Domain;
using CRMTerminalApp.Domain.DTO;
using CRMTerminalApp.Infrastructure.CRMTerminalApp.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;


namespace CRMTerminalApp.Infrastructure.Repository
{
    public class TerminalCRMRepository : ITerminalCRMRepository
    {
        private readonly CRMTerminalDbContext _context;
        private readonly IConfiguration _config;
        private readonly string _connectionString;


        public TerminalCRMRepository(CRMTerminalDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
            _connectionString = _config.GetConnectionString("CRMConnection"); //TODO : delete it
        }
        public async Task<CRMTerminalDto?> GetTerminalById(int id)
        {
            using (var connection = new SqlConnection(_config.GetConnectionString("CRMConnection")))
            {
                await connection.OpenAsync();
                var terminal = await connection.QueryFirstOrDefaultAsync<CRMTerminalDto>("GetCRMTerminalsById",
                    new { TerminalId = id }, commandType: System.Data.CommandType.StoredProcedure);
                return terminal;
            }
        }

        public async Task Update16DigitId(int terminalId, long newId)
        {
            using (var connection = new SqlConnection(_config.GetConnectionString("CRMConnection")))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand("UpdateTerminal16Id_Rahaf", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TerminalId", terminalId);
                    command.Parameters.AddWithValue("@New16DigitId", newId);

                    await command.ExecuteNonQueryAsync();
                }
            }

        }
    }
}
