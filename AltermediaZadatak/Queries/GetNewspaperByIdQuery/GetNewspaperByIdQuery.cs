using AltermediaZadatak.Dto;
using MediatR;

namespace AltermediaZadatak.Queries.GetNewspaperByIdQuery
{
    public record GetNewspaperByIdQuery(string id):IRequest<NewspaperDto>;
}
