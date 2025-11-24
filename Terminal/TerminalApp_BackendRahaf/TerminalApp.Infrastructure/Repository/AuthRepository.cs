using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using TerminalApp.Application.Abstraction.IRepository;
using TerminalApp.Domain.TerminalApp.Domain;
using TerminalApp.Domain.TerminalApp.Domain.Models;

namespace TerminalApp.Infrastructure.Repository
{
   
    public class AuthRepository : IAuthRepository
    {
        private readonly TerminalDbContext _context;

        public AuthRepository(TerminalDbContext context)
        {
            _context = context;
        }

        public async Task<AspNetUser?> GetUserByEmailAsync(string email)
        {
            return await _context.AspNetUsers
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}