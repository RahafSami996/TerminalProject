using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerminalApp.Domain.TerminalApp.Domain.DTO
{
    public class PaginatedTerminalsDTO
    {
        public List<TerminalDTO> Data { get; set; }
        public int Total { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}
