using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerminalApp.Domain.TerminalApp.Domain.DTO;
using TerminalApp.Domain.TerminalApp.Domain.Models;



namespace TerminalApp.Application.Infstru.InterfacesServices
{
    public interface ITerminaService
    {
        Task<PaginatedTerminalsDTO> GetTerminalsByLevel(string userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10);


        Task<TerminalDTO?> GetTerminalById(int id);
        

    }
}
