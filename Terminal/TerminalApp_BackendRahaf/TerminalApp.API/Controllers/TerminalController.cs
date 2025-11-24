using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TerminalApp.Application.Infstru.InterfacesServices;

namespace TerminalApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TerminalController : ControllerBase
    {
        private readonly ITerminaService _service;
        private readonly IConfiguration _config;

        public TerminalController (ITerminaService service, IConfiguration config)
        {
            _service= service;
            _config = config;
        }
        
        [HttpGet("user/terminals")]
        public async Task<IActionResult> GetTerminalsForUserLevel([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {// 1️⃣ جلب الهيدر Authorization
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader == null || !authHeader.StartsWith("Bearer "))
                return Unauthorized("No token provided");

            var token = authHeader.Substring("Bearer ".Length).Trim();

            var key = Encoding.UTF8.GetBytes(_config["Jwt:Secret"]);
            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                // 2️⃣ التحقق من صحة التوكن
                var claimsPrincipal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false, // ⬅️ التحقق من انتهاء الصلاحية
                    ClockSkew = TimeSpan.Zero // ⬅️ مهم حتى ما يعطي وقت إضافي
                }, out SecurityToken validatedToken);

               
                var userId = claimsPrincipal.Claims
           .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return BadRequest("User ID not found!");

              
                var terminals = await _service.GetTerminalsByLevel(userId, page, pageSize);
                return Ok(terminals);
            }
            catch (SecurityTokenExpiredException)
            {
                return Unauthorized("Token expired");
            }
            catch (Exception ex)
            {
                return Unauthorized("Invalid token: " + ex.Message);
            }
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
    }
}
