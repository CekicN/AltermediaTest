using AltermediaZadatak.Dto;
using MediatR;

namespace AltermediaZadatak.Commands.CreateNewpaperCommand
{
    public record CreateNewspaperCommand(CreateNewspaperDto newspaper):IRequest<string>;
}
