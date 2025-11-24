using CRMTerminalApp.Application.Abstraction.IRepository;
using CRMTerminalApp.Application.Abstraction.IServices;
using CRMTerminalApp.Domain.DTO;

namespace CRMTerminalApp.Application.Services
{
    public class TicketServices : ITicketServices
    {
        private readonly ITicketRepostory _ticketRepository;

        public TicketServices(ITicketRepostory ticketRepository)
        {
            _ticketRepository = ticketRepository; 
        }

        public async Task<List<TicketDto>> GetTicketsByTerminalId(int terminalId)
        {
            return await _ticketRepository.GetTicketsByTerminalId(terminalId); 
        }
    }
}
