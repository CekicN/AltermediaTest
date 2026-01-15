using AltermediaZadatak.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AltermediaZadatak.Commands.AddUserCommand
{
    public class AddUserHandler : IRequestHandler<AddUserCommand, string>
    {
        private readonly AltermediaDbContext _context;

        public AddUserHandler(AltermediaDbContext context)
        {
            _context = context;
        }

        public async Task<string> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            var userExist = await _context.Users.Where(u => u.Email == request.email).FirstOrDefaultAsync();
            if (userExist != null)
            {
                throw new Exception("User with that email exist");
            }

            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Email = request.email,
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return user.Id;
        }
    }
}
