using AltermediaZadatak.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AltermediaZadatak.Queries.GetAllNewspapersQuery
{
    public class GetNewspaperByIdHandler : IRequestHandler<GetAllNewspaperQuery, List<NewspaperDto>>
    {
        private readonly AltermediaDbContext _context;

        public GetNewspaperByIdHandler(AltermediaDbContext context)
        {
            _context = context;
        }

        public async Task<List<NewspaperDto>> Handle(GetAllNewspaperQuery request, CancellationToken cancellationToken)
        {
           var newspapers = await _context.Newspapers.Include(np => np.CreatedByUser).Select(np => new NewspaperDto
           {
               Id = np.Id,
               Text = np.Text,
               Title = np.Title,
               CreatedByEmail = np.CreatedByUser.Email,
           }).ToListAsync();

            return newspapers;
        }
    }
}
