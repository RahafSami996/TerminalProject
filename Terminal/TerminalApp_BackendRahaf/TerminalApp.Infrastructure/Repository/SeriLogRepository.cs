using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerminalApp.Application.Abstraction.IRepository;
using TerminalApp.Domain.TerminalApp.Domain;
using TerminalApp.Domain.TerminalApp.Domain.Models;

namespace TerminalApp.Infrastructure.Repository
{
    public class SeriLogRepository:ISeriLogRepository
    {
        private readonly ILogger<SeriLogRepository> _logger;
        private readonly TerminalDbContext _context;
        public SeriLogRepository(ILogger<SeriLogRepository> logger, TerminalDbContext context)
        {
            _logger = logger;
            _context = context;
        }
        //public async Task<Notice?> GetByIdAsync(int id)
        //{
        //    _logger.LogInformation("Fetching notice with id {Id}", id);

        //    return await _context.Notices.FirstOrDefaultAsync(t => t.Id == id);
        //}
    }
}
