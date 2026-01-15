using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AltermediaZadatak.Commands.EditNewspaperCommand
{
    public class EditNewspaperHandler : IRequestHandler<EditNewspaperCommand, string>
    {
        private readonly AltermediaDbContext _context;

        public EditNewspaperHandler(AltermediaDbContext context)
        {
            _context = context;
        }

        public async Task<string> Handle(EditNewspaperCommand request, CancellationToken cancellationToken)
        {
            var user = _context.Users.Where(u => u.Email == request.dto.userEmail).FirstOrDefault();
            if (user == null) {
                throw new Exception("User not found");
            }

            var newspaper = _context.Newspapers
                .Where(npl => npl.Id == request.dto.newspaperId)
                .Include(np => np.NewspaperLock)
                .FirstOrDefault();


            if (newspaper?.NewspaperLock == null)
            {
                throw new Exception("Newspaper lock not found");
            }

            if (newspaper.NewspaperLock.UserId != user.Id)
            {
                throw new Exception("Newspaper is already being edited by another user");
            }


            newspaper.Text = request.dto.Text;
            newspaper.Title = request.dto.Title;

            _context.Newspapers.Update(newspaper);

            _context.NewspaperLocks.Remove(newspaper.NewspaperLock); 
            await _context.SaveChangesAsync();

            return "Edited";
        }
    }
}
