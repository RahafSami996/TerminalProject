using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace CRMTerminalApp.Domain.DTO
{
    public class CRMTerminalDto
    {
        public int TerminalId { get; set; }
        public string TerminalSerialNo { get; set; }
        public long Terminal_16_Id { get; set; }

        public string SpanName { get; set; }
        public string SoftwareVersionName { get; set; }
        public string SIMProviderName { get; set; }
        public string SerialNo { get; set; }



    }
}
