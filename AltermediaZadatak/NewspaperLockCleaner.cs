using Microsoft.EntityFrameworkCore;

namespace AltermediaZadatak
{
    public class NewspaperLockCleaner:IHostedService, IDisposable
    {

        private Timer _timer;
        private readonly IServiceScopeFactory _scopeFactory;

        public NewspaperLockCleaner(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(CleanNewspaperLock, null, TimeSpan.Zero, TimeSpan.FromMinutes(15));
            return Task.CompletedTask;
        }

        private void CleanNewspaperLock(object state)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AltermediaDbContext>();

            var now = DateTime.UtcNow;

            var newspaperLocks = db.NewspaperLocks
                .Where(npl => npl.Expired <= now)
                .ToList();

            db.NewspaperLocks.RemoveRange(newspaperLocks);
            db.SaveChangesAsync();
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose() => _timer?.Dispose();
    }
}
