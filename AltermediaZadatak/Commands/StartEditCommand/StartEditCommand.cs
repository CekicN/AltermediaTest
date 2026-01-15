using AltermediaZadatak.Dto;
using MediatR;

namespace AltermediaZadatak.Commands.StartEditCommand
{
    public record StartEditCommand(StartEditDto startEditDto):IRequest<string>;
}
