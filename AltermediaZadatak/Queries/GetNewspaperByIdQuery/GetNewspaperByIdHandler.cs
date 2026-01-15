using AltermediaZadatak.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AltermediaZadatak.Queries.GetNewspaperByIdQuery
{
    public class GetNewspaperByIdHandler : IRequestHandler<GetNewspaperByIdQuery, NewspaperDto>
    {
        private readonly AltermediaDbContext _context;

        public GetNewspaperByIdHandler(AltermediaDbContext context)
        {
            _context = context;
        }

        public async Task<NewspaperDto> Handle(GetNewspaperByIdQuery request, CancellationToken cancellationToken)
        {
           var newspaper = await _context.Newspapers.Where(np => np.Id == request.id)
                .Include(np => np.CreatedByUser).Select(np => new NewspaperDto
           {
               Id = request.id,
               Text = np.Text,
               Title = np.Title,
               CreatedByEmail = np.CreatedByUser.Email,
           }).FirstOrDefaultAsync();

            if (newspaper == null)
                throw new Exception("Newspaper not found");
            return newspaper;
        }
    }
}
