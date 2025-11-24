using CRMTerminalApp.Application.Abstraction.IRepository;
using CRMTerminalApp.Domain.DTO;
using CRMTerminalApp.Infrastructure.CRMTerminalApp.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRMTerminalApp.Infrastructure.Repository
{
    public class TicketRepository : ITicketRepostory
    {
        private readonly CRMTerminalDbContext _context;
        private readonly IConfiguration _config;
        private readonly string _connectionString;


        public TicketRepository(CRMTerminalDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
            _connectionString = _config.GetConnectionString("CRMConnection");// TODO : remove it 
        }
        public async Task<List<TicketDto>> GetTicketsByTerminalId(int terminalId)
        {
            using (var connection = new SqlConnection(_config.GetConnectionString("CRMConnection")))
            {
                await connection.OpenAsync();
                var tickets = await connection.QueryAsync<TicketDto>(
                    "GetTickets_Rahaf",
                    new { TerminalId = terminalId },
                    commandType: CommandType.StoredProcedure
                );

                return tickets.ToList();
            }
        }

    }
}
