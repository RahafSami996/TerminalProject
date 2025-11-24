using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TerminalApp.Application.Infstru.InterfacesServices;
using TerminalApp.Domain.TerminalApp.Domain.DTO;
using TerminalApp.Domain.TerminalApp.Domain.Entites;


namespace TerminalApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (!result.Succeeded) return BadRequest(result.Errors);
            return Ok("User created");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            
            var token = await _authService.LoginAsync(request.Email, request.Password);
            if (token == null)
                return Unauthorized("Invalid email or password");

            return Ok(new { Token = token });
        }
    }



    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}