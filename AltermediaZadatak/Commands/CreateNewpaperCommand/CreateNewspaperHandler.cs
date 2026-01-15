using AltermediaZadatak.Models;
using MediatR;

namespace AltermediaZadatak.Commands.CreateNewpaperCommand
{
    public class CreateNewspaperHandler : IRequestHandler<CreateNewspaperCommand, string>
    {
        private readonly AltermediaDbContext _context;

        public CreateNewspaperHandler(AltermediaDbContext context)
        {
            _context = context;
        }

        public async Task<string> Handle(CreateNewspaperCommand request, CancellationToken cancellationToken)
        {
            var user = _context.Users.Where(u => u.Email == request.newspaper.createdByEmail).FirstOrDefault();
            if (user == null)
            {
                throw new Exception("User not found");
            }


            var newspaper = new Newspaper
            {
                Id = Guid.NewGuid().ToString(),
                Title = request.newspaper.Title,
                Text = request.newspaper.Text,
                CreatedByUserId = user.Id
            };

            _context.Newspapers.Add(newspaper);
            await _context.SaveChangesAsync();

            return "Newspaper is created";
        }
    }
}
