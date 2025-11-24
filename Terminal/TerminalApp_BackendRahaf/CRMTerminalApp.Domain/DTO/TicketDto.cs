using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRMTerminalApp.Domain.DTO
{
    public class TicketDto
    {
        public int TicketId { get; set; }
        public string TicketPriority { get; set; }
        public string TicketAssignDateTime { get; set; } // TODO : change Datetime to string
        public string TicketTypeName { get; set; }
        public string Technician {  get; set; }
        public string Status { get; set; }
        public string LastResponse { get; set; }
        public string LastResponseDate { get; set; }


    }
}
