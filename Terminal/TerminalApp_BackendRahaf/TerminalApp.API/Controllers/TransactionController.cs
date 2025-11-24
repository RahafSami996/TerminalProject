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
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _service;
        private readonly IConfiguration _config;

        public TransactionController(ITransactionService service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }
        [HttpGet("GetTopTransactionsForUser")]
        public async Task<IActionResult> GetTopTransactionsForUser()
        {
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
                    ValidateLifetime = false, // تحقق من انتهاء الصلاحية
                }, out SecurityToken validatedToken);


                var userId = claimsPrincipal.Claims
           .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return BadRequest("User ID not found!");


                // استدعاء الفنكشن من الـ Repository
                var topTransactions = await _service.GetTopTransactionsForUserAsync(userId);

                if (topTransactions == null || !topTransactions.Any())
                {
                    return NotFound("No transactions found for the terminals of this user.");
                }

                return Ok(topTransactions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}