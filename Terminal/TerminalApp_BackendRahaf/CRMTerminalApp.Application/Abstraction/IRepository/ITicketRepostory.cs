using CRMTerminalApp.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRMTerminalApp.Application.Abstraction.IRepository
{
    public interface ITicketRepostory
    {
        Task<List<TicketDto>> GetTicketsByTerminalId(int terminalId);
    }
}
