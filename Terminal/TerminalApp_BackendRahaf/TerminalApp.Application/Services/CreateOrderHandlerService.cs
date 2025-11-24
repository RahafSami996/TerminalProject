using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TerminalApp.Application.Command;
using TerminalApp.Domain.TerminalApp.Domain;
using TerminalApp.Domain.TerminalApp.Domain.Models;


namespace TerminalApp.Application.Services
{
    public class CreateOrderHandlerService : IRequestHandler<CreateOrderCommand, string>
    {
        private readonly ILogger<CreateOrderHandlerService> _logger;
        private readonly TerminalDbContext _context;

        public CreateOrderHandlerService(ILogger<CreateOrderHandlerService> logger, TerminalDbContext context)
        {
            _logger = logger;
            _context = context;
        }

      
            public async Task<string> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling CreateOrderCommand for Notice {MsgEng}", request.MsgEng);

            var notice = new Notice
            {
                MsgEng = request.MsgEng
            };

            _context.Notices.Add(notice);
            await _context.SaveChangesAsync(cancellationToken);

            return request.MsgEng;
        }
    }
}
