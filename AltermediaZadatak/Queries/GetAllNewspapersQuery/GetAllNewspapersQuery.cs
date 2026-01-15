using AltermediaZadatak.Dto;
using MediatR;

namespace AltermediaZadatak.Queries.GetAllNewspapersQuery
{
    public record GetAllNewspaperQuery():IRequest<List<NewspaperDto>>;
}
