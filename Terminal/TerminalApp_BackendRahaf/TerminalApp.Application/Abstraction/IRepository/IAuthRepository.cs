using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerminalApp.Domain.TerminalApp.Domain.Models;

namespace TerminalApp.Application.Abstraction.IRepository
{
    public interface IAuthRepository
    {
        Task<AspNetUser?> GetUserByEmailAsync(string email);
    }
}