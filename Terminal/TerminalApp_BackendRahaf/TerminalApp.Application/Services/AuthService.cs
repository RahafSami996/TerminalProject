using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using TerminalApp.Application.Abstraction.IRepository;
using TerminalApp.Application.Infstru.InterfacesServices;
using TerminalApp.Domain.TerminalApp.Domain.DTO;
using TerminalApp.Domain.TerminalApp.Domain.Entites;

namespace TerminalApp.Application.Services
{
  
        public class AuthService : IAuthService
        {
        private readonly IAuthRepository _repo;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<object> _hasher = new PasswordHasher<object>();
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthService(IAuthRepository repo, IConfiguration config, UserManager<ApplicationUser> userManager)
        {
            _repo = repo;
            _config = config;
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        public bool VerifyPassword(string enteredPassword, string hashedPasswordFromDb)
        {
            
            var result = _hasher.VerifyHashedPassword(null, hashedPasswordFromDb, enteredPassword);
            return result == PasswordVerificationResult.Success
        || result == PasswordVerificationResult.SuccessRehashNeeded;
        }


        public async Task<string?> LoginAsync(string email, string password)
        {
            var user = await _repo.GetUserByEmailAsync(email);
            if (user == null) return null;
            var isValid = VerifyPassword(password, user.PasswordHash);
            if (!isValid) return null;

            // Create JWT
            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            // نجيب ال secret الموجود بال appsetting.json ونحوله لمصفوفة 
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Secret"]);

            // Create Clime وبحط فيها المعلومات يلي بدي اياها 

            var claims = new List<Claim>
            {
                 new Claim(ClaimTypes.NameIdentifier, user.Id),
                 new Claim(ClaimTypes.Email, user.Email),
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                // Identity Token
                Subject = new ClaimsIdentity(claims),
                // يحدد صلاحية ل token
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                // يحدد الخوارزمية يلي هي HmacSha256
                 SecurityAlgorithms.HmacSha256Signature
              )
            };
            var tokenObj = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(tokenObj);
            Console.WriteLine("TOKEN RECEIVED: " + token);

            return token;
        }

        public async Task<IdentityResult> RegisterAsync(RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email,
            };

            return await _userManager.CreateAsync(user, dto.Password);
        }

    }
}