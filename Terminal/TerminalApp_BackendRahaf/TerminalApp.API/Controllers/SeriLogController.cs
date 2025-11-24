using MediatR;
using Microsoft.AspNetCore.Mvc;
using TerminalApp.Application.Command;

namespace TerminalApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeriLogController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SeriLogController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("CreateNotice")]
        public async Task<IActionResult> CreateNotice([FromBody] CreateOrderCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);   // الآن يرجّع MsgEng
        }
    }
}
