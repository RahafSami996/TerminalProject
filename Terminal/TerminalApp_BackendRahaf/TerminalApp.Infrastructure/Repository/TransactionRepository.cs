
using Microsoft.EntityFrameworkCore;
using TerminalApp.Application.Abstraction.IRepository;
using TerminalApp.Domain.TerminalApp.Domain;
using TerminalApp.Domain.TerminalApp.Domain.DTO;
using TerminalApp.Domain.TerminalApp.Domain.Models;


namespace TerminalApp.Infrastructure.Repository
{
    public class TransactionRepository : ITransactionsRepository
    {
        private readonly TerminalDbContext _context;
        public TransactionRepository(TerminalDbContext context)
        {
            _context = context;
        }
        public async Task<List<Transaction>> GetTopTransactionsForUserAsync(string userId, int topCount = 10)
        {

            var result = await _context.Transactions
        .FromSqlRaw("EXEC GetTopTransactionForUser @UserId = {0}, @TopCount = {1}", userId, topCount)
        .ToListAsync();

            return result;
        }
    }
}
