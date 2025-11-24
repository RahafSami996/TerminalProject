using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerminalApp.Application.Abstraction.IRepository;
using TerminalApp.Application.Infstru.InterfacesServices;
using TerminalApp.Domain.TerminalApp.Domain.Models;

namespace TerminalApp.Application.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionsRepository _transactionRepository;

        public TransactionService(ITransactionsRepository  transactionsRepository)
        {
            _transactionRepository = transactionsRepository;
        }
        public Task<List<Transaction>> GetTopTransactionsForUserAsync(string userId, int topCount = 10)
        {
           return _transactionRepository.GetTopTransactionsForUserAsync(userId,topCount);
        }
    }
}
