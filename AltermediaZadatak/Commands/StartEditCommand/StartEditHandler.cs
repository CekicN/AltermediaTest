using AltermediaZadatak.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Security.Cryptography;
using System.Text;

namespace AltermediaZadatak.Commands.StartEditCommand
{
    public class StartEditHandler : IRequestHandler<StartEditCommand, string>
    {
        private readonly AltermediaDbContext _context;

        private readonly NpgsqlDataSource _dataSource;
        public StartEditHandler(AltermediaDbContext context, NpgsqlDataSource dataSource)
        {
            _context = context;
            _dataSource = dataSource;
        }

        private static long HashKey(string key) => BitConverter.ToInt64(SHA256.HashData(Encoding.UTF8.GetBytes(key)), 0);

        public async Task<string> Handle(StartEditCommand request, CancellationToken cancellationToken)
        {
            await using var conn = await _dataSource.OpenConnectionAsync(cancellationToken);
            var key = HashKey($"edit-news-{request.startEditDto.NewspaperId}");

            using (var cmd = new NpgsqlCommand("SELECT pg_try_advisory_lock(@key);", conn))
            { 
                cmd.Parameters.AddWithValue("key", key); 
                var result = await cmd.ExecuteScalarAsync(cancellationToken); 
                bool acquired = result != null && (bool)result; 

                if (!acquired) { throw new Exception("Conflict: Newspaper is already being edited"); } 
            }

            try
            {
                var lockExist = _context.NewspaperLocks
                    .Where(npl => npl.NewspaperId == request.startEditDto.NewspaperId).FirstOrDefault();

                if (lockExist != null)
                {
                    throw new Exception("Newspaper is already locked");
                }

                var user = _context.Users.Where(u => u.Email == request.startEditDto.userEmail).FirstOrDefault();
                if (user == null)
                {
                    throw new Exception("User not found");
                }

                var editLock = new NewspaperLock
                {
                    Id = Guid.NewGuid().ToString(),
                    NewspaperId = request.startEditDto.NewspaperId,
                    Expired = DateTime.UtcNow.AddHours(6),
                    UserId = user.Id,
                };

                _context.NewspaperLocks.Add(editLock);
                await _context.SaveChangesAsync();

                return "Locked";
            }
            finally
            {
                using (var releaseCmd = new NpgsqlCommand($"SELECT pg_advisory_unlock(@key);", conn))
                {
                    releaseCmd.Parameters.AddWithValue("key", key);
                    await releaseCmd.ExecuteScalarAsync(cancellationToken);
                }
                conn.Close();
            }
        }
    }
}
