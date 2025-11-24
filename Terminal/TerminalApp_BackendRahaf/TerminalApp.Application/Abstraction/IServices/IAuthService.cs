using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerminalApp.Domain.TerminalApp.Domain.DTO;
using TerminalApp.Domain.TerminalApp.Domain.Models;

namespace TerminalApp.Application.Infstru.InterfacesServices
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(string email, string password);
        bool VerifyPassword(string enteredPassword, string hashedPasswordFromDb);
        Task<IdentityResult> RegisterAsync(RegisterDto dto);
    }
}