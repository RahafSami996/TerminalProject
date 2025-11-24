using CRMTerminalApp.Application.Abstraction.IRepository;
using CRMTerminalApp.Application.Abstraction.IServices;
using CRMTerminalApp.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRMTerminalApp.Application.Services
{
    public class TerminalCRMServices : ITerminalCRMServices
    {
        private readonly ITerminalCRMRepository _terminalCRMRepository;

        public TerminalCRMServices(ITerminalCRMRepository terminalCRMRepository)
        {
            _terminalCRMRepository = terminalCRMRepository;
        }
        public Task<CRMTerminalDto?> GetTerminalById(int id)
        {
          return  _terminalCRMRepository.GetTerminalById(id);
        }

        public async Task Update16DigitId(int terminalId, long newId)
        {
            var newIdStr = newId.ToString();

            if (newIdStr.Length != 16)
                throw new ArgumentException("16-digit ID must be exactly 16 digits");

            await _terminalCRMRepository.Update16DigitId(terminalId, newId);
        }
    }
}
