using MediatR;

namespace AltermediaZadatak.Commands.AddUserCommand
{
    public record AddUserCommand(string email):IRequest<string>;
}
