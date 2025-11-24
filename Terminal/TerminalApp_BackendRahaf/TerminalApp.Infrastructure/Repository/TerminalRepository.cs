using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using TerminalApp.Application.Abstraction.IRepository;
using TerminalApp.Domain.TerminalApp.Domain;
using TerminalApp.Domain.TerminalApp.Domain.DTO;



namespace TerminalApp.Infrastructure.Repository
{
    public class TerminalRepository : ITerminalRepository
    {
        private readonly TerminalDbContext _context;
        private readonly IConfiguration _config;
        private readonly string _connectionString;

       
        public TerminalRepository(TerminalDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
            _connectionString = _config.GetConnectionString("DefaultConnection");
        }

        public async Task<PaginatedTerminalsDTO> GetTerminalsByLevel(string userId, int page = 1, int pageSize = 10)
        {

            if (page < 1) page = 1;

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            // 1️⃣ جلب الـ numeric UserId من AspNetUsers
            var parsedUserId = await connection.QueryFirstOrDefaultAsync<int?>(
     "SELECT UserId FROM AspNetUsers WHERE Id = @UserGuid",
     new { UserGuid = userId } // <-- هنا نستخدم الـ GUID من frontend
 );

            if (parsedUserId == null)
            {
                return new PaginatedTerminalsDTO
                {
                    Data = new List<TerminalDTO>(),
                    Total = 0,
                    TotalPages = 0,
                    CurrentPage = page
                };
            }

            // 2️⃣ استدعاء الـ SP مع الـ numeric UserId
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", parsedUserId.Value, DbType.Int32); // <-- تأكد من اسم الباراميتر @UserId
            parameters.Add("@Page", page, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);

            var terminals = await connection.QueryAsync<TerminalDTO>(
                "GetTerminalsByLevels",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            var terminalList = terminals.ToList();
            int totalCount = terminalList.FirstOrDefault()?.TotalCount ?? 0;

            return new PaginatedTerminalsDTO
            {
                Data = terminalList,
                Total = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                CurrentPage = page
            };
            //if (page < 1) page = 1;
            ////var Id=int.Parse(userId);
            //var user = await _context.AspNetUsers
            //    .FirstOrDefaultAsync(u => u.Id == userId);

            //if (user == null)
            //    return new PaginatedTerminalsDTO
            //    {
            //        Data = new List<TerminalDTO>(),
            //        Total = 0,
            //        TotalPages = 0,
            //        CurrentPage = page
            //    };
            //int parsedUserId = (int)user.UserId; 

            //// 🟢 نكمل كالمعتاد
            //List<int> userLevelId =  _context.UserLevels
            //    .Where(u => u.UserId == parsedUserId)
            //    .Select(u => u.LevelId).ToList();

            //if (userLevelId.Count == 0)
            //    return new PaginatedTerminalsDTO
            //    {
            //        Data = new List<TerminalDTO>(),
            //        Total = 0,
            //        TotalPages = 0,
            //        CurrentPage = page
            //    };

            //var query = _context.Terminals
            //    .Include(t => t.BankAccount).ThenInclude(ba => ba.Bank)
            //    .Include(t => t.Retailer)
            //    .Include(t => t.Level)
            //    .Where(t => userLevelId.Contains(t.LevelId))
            //    .OrderByDescending(t => t.LastTransactionDate);

            //var totalCount = await query.CountAsync();
            //var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            //var terminals = await query
            //    .Skip((page - 1) * pageSize)
            //    .Take(pageSize)
            //    .Select(t => new TerminalDTO
            //    {
            //        Id = t.Id,
            //        IsActive = t.IsActive,
            //        LastTransactionDate = t.LastTransactionDate,
            //        BankName = t.BankAccount.Bank.Name,
            //        RetailerName = t.Retailer.Name,
            //        LevelName = t.Level.Name
            //    })
            //    .ToListAsync();

            //return new PaginatedTerminalsDTO
            //{
            //    Data = terminals,
            //    Total = totalCount,
            //    TotalPages = totalPages,
            //    CurrentPage = page
            //};
        }

        public async Task<TerminalDTO?> GetTerminalById(int id)
            {
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var terminal = await connection.QueryFirstOrDefaultAsync<TerminalDTO>("GetTerminalById",
                    new { TerminalId = id }, commandType: System.Data.CommandType.StoredProcedure);
                return terminal;
            }
            //var terminal = await _context.Terminals
            // .Include(t => t.BankAccount)
            // .ThenInclude(ba => ba.Bank)
            // .Include(t => t.Retailer)
            // .Include(t => t.Level)
            // .FirstOrDefaultAsync(t => t.Id == id);

            //if (terminal == null) return null;

            //return new TerminalDTO
            //{
            //    Id = terminal.Id,
            //    Name = terminal.Name,
            //    BankName = terminal.BankAccount?.Bank?.Name,
            //    RetailerName = terminal.Retailer?.Name,
            //    LevelName = terminal.Level?.Name,
            //    LastTransactionDate = terminal.LastTransactionDate,
            //    IsActive = terminal.IsActive
            //};
        }
        }
    }

