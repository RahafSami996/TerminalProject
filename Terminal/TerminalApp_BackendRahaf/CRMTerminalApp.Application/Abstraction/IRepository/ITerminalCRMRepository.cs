using CRMTerminalApp.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRMTerminalApp.Application.Abstraction.IRepository
{
    public interface ITerminalCRMRepository
    {
        Task<CRMTerminalDto?> GetTerminalById(int id);
        Task Update16DigitId(int terminalId, long newId);
    }
}
