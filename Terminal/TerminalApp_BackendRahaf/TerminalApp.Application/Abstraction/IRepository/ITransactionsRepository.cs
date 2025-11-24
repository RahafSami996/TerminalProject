using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerminalApp.Domain.TerminalApp.Domain.Models;

namespace TerminalApp.Application.Abstraction.IRepository
{
    public interface ITransactionsRepository
    {
        Task<List<Transaction>> GetTopTransactionsForUserAsync(string userId, int topCount = 10);
    }
}
