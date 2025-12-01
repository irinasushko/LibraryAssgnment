namespace LibService.Data
{
    using LibDomain;
    using Microsoft.EntityFrameworkCore;

    public class SeedLibraryDataService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SeedLibraryDataService> _logger;

        public SeedLibraryDataService(IServiceProvider serviceProvider, ILogger<SeedLibraryDataService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

            await db.Database.MigrateAsync(cancellationToken);

            if (await db.Books.AnyAsync(cancellationToken))
            {
                _logger.LogInformation("Database already seeded.");
                return;
            }           

            var user1 = new User { Name = "Alice" };
            var user2 = new User { Name = "Bob" };

            var book1 = new Book { Title = "Clean Code", Pages = 464 };
            var book2 = new Book { Title = "The Pragmatic Programmer", Pages = 352 };
            var book3 = new Book { Title = "Domain-Driven Design", Pages = 560 };

            var now = DateTime.UtcNow;

            var loans = new[]
            {
                new Loan { User = user1, Book = book1, BorrowedAt = now.AddDays(-20), ReturnedAt = now.AddDays(-15) },
                new Loan { User = user1, Book = book2, BorrowedAt = now.AddDays(-10), ReturnedAt = now.AddDays(-5) },
                new Loan { User = user2, Book = book1, BorrowedAt = now.AddDays(-7), ReturnedAt = now.AddDays(-3) },
                new Loan { User = user2, Book = book3, BorrowedAt = now.AddDays(-4), ReturnedAt = now.AddDays(-1) },
                new Loan { User = user2, Book = book1, BorrowedAt = now.AddDays(-1), ReturnedAt = null }
            };

            await db.AddRangeAsync(loans, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Database seeded with sample data.");
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

}
