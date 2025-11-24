using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerminalApp.Application.Abstraction.IRepository;
using TerminalApp.Application.Infstru.InterfacesServices;
using TerminalApp.Domain.TerminalApp.Domain.DTO;
using TerminalApp.Domain.TerminalApp.Domain.Models;

namespace TerminalApp.Application.Services
{
    public class TerminalService : ITerminaService
    {
        private readonly ITerminalRepository _terminalRepository;

        public TerminalService(ITerminalRepository terminalRepository)
        {
            _terminalRepository = terminalRepository;
        }

        public Task<TerminalDTO?> GetTerminalById(int id)
        {
           return _terminalRepository.GetTerminalById(id);
        }

        public Task<PaginatedTerminalsDTO> GetTerminalsByLevel(string userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            return  _terminalRepository.GetTerminalsByLevel(userId, page, pageSize);
        }

       
       
           
        
    }
}
