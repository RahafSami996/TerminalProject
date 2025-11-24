using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerminalApp.Domain.TerminalApp.Domain.DTO;
using TerminalApp.Domain.TerminalApp.Domain.Models;



namespace TerminalApp.Application.Abstraction.IRepository
{
    public interface ITerminalRepository
    {
        Task<PaginatedTerminalsDTO> GetTerminalsByLevel(string userId, int page = 1, int pageSize = 10);
        Task<TerminalDTO?> GetTerminalById(int id);
    }
}
