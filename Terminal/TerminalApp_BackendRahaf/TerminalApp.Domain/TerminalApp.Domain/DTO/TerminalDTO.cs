using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TerminalApp.Domain.TerminalApp.Domain.DTO
{
    public class TerminalDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string BankName { get; set; }
        public string RetailerName { get; set; }
        public string LevelName { get; set; }
        public bool IsActive { get; set; }
        public string LastTransactionDate { get; set; }
        public int TotalCount { get; set; }
    }
}
