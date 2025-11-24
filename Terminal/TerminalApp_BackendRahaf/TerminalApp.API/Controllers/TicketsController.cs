using CRMTerminalApp.Application.Abstraction.IServices;
using Microsoft.AspNetCore.Mvc;

namespace TerminalApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketServices _service;
        private readonly IConfiguration _config;

        public TicketsController(ITicketServices service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }
        [HttpGet("{terminalId}")]
        public async Task<IActionResult> GetTicketByTerminalId(int terminalId)
        {

            if (terminalId <= 0)
                return BadRequest("Invalid terminal id");

            var tickets = await _service.GetTicketsByTerminalId(terminalId); // <-- ترجع List

            if (tickets == null || !tickets.Any())
                return NotFound($"No tickets found for terminalId {terminalId}");

            return Ok(tickets);
        }
    }
}
