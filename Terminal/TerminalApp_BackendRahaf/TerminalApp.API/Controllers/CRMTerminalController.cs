using CRMTerminalApp.Application.Abstraction.IServices;
using CRMTerminalApp.Domain.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TerminalApp.Application.Infstru.InterfacesServices;
using TerminalApp.Application.Services;

namespace TerminalApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CRMTerminalController : ControllerBase
    {
        private readonly ITerminalCRMServices _service;
        private readonly IConfiguration _config;

        public CRMTerminalController(ITerminalCRMServices service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTerminalById(string id)
        {

            if (!int.TryParse(id, out int terminalId))
                return BadRequest("Invalid terminal id");

            var terminal = await _service.GetTerminalById(terminalId);
            if (terminal == null)
                return NotFound();

            return Ok(terminal);
        }

        [HttpPut("{terminalId}/update16Id")]
        public async Task<IActionResult> Update16DigitId(int terminalId, [FromBody] Update16IdRequest request)
        {
             if (request == null || string.IsNullOrEmpty(request.NewId))
                return BadRequest(new { message = "NewId is required" });

            if (!long.TryParse(request.NewId, out long newIdLong))
                return BadRequest(new { message = "NewId must be a numeric value" });

            try
            {
                await _service.Update16DigitId(terminalId, newIdLong);
                return Ok(new { message = "16-digit ID updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        public class Update16IdRequest
        {
            public string NewId { get; set; }
        }
    }
}

