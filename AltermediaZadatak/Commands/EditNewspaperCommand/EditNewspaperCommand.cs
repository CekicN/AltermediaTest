using AltermediaZadatak.Dto;
using MediatR;

namespace AltermediaZadatak.Commands.EditNewspaperCommand
{
    public record EditNewspaperCommand(EditDto dto):IRequest<string>;
}
