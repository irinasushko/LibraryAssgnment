namespace LibraryTests
{
    using LibDomain;
    using LibService;
    using LibService.Data;
    using LibService.Services;
    using Microsoft.EntityFrameworkCore;
    using Xunit;



    public class LibraryServiceIntegrationTests
    {
        private LibraryDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<LibraryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var db = new LibraryDbContext(options);

            SeedData(db);
            return db;
        }

        private static void SeedData(LibraryDbContext db)
        {
            var alice = new User { Name = "Alice" };
            var bob = new User { Name = "Bob" };

            var cleanCode = new Book { Title = "Clean Code", Pages = 450 };
            var ddd = new Book { Title = "DDD", Pages = 560 };

            var now = DateTime.UtcNow;

            db.Loans.AddRange(
                new Loan { User = alice, Book = cleanCode, BorrowedAt = now.AddDays(-10), ReturnedAt = now.AddDays(-7) },
                new Loan { User = alice, Book = ddd, BorrowedAt = now.AddDays(-6), ReturnedAt = now.AddDays(-4) },
                new Loan { User = bob, Book = cleanCode, BorrowedAt = now.AddDays(-5), ReturnedAt = now.AddDays(-3) }
            );

            db.SaveChanges();
        }

        [Fact]
        public async Task GetMostBorrowedBooks_ReturnsBooksOrderedByBorrowCount()
        {
            // Arrange
            await using var db = CreateInMemoryDbContext();
            var service = new LibraryService(db);

            var request = new MostBorrowedRequest { Top = 2 };

            // Act
            var response = await service.GetMostBorrowedBooks(request, TestServerCallContext.Create());

            // Assert
            Assert.Equal(2, response.Books.Count);
            Assert.Equal("Clean Code", response.Books[0].Title);
            Assert.True(response.Books[0].BorrowCount > response.Books[1].BorrowCount);
        }

        [Fact]
        public async Task GetReadingPace_ComputesPagesPerDay()
        {
            // Arrange
            await using var db = CreateInMemoryDbContext();
            var aliceId = db.Users.Single(u => u.Name == "Alice").Id;

            var service = new LibraryService(db);
            var request = new ReadingPaceRequest { UserId = aliceId };

            // Act
            var response = await service.GetReadingPace(request, TestServerCallContext.Create());

            // Assert
            Assert.Equal(aliceId, response.UserId);
            Assert.True(response.PagesPerDay > 0);
        }
    }

}
