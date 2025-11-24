using MediatR;


namespace TerminalApp.Application.Command
{
    public record CreateOrderCommand(string MsgEng) : IRequest<string>;
    //ليش record؟
    // لأنه command = data carrier فقط.
}
