namespace LibraryTests;

using LibDomain;
using LibService;
using LibService.Data;
using LibService.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;


public class TopBorrowersFunctionalTests
{
    private LibraryDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new LibraryDbContext(options);

        var now = DateTime.UtcNow;

        var alice = new User { Name = "Alice" };
        var bob = new User { Name = "Bob" };
        var book = new Book { Title = "Some Book", Pages = 100 };

        db.Loans.AddRange(
            new Loan { User = alice, Book = book, BorrowedAt = now.AddDays(-30), ReturnedAt = now.AddDays(-29) },
            new Loan { User = alice, Book = book, BorrowedAt = now.AddDays(-10), ReturnedAt = now.AddDays(-9) },
            new Loan { User = bob, Book = book, BorrowedAt = now.AddDays(-5), ReturnedAt = now.AddDays(-4) }
        );

        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task TopBorrowers_ReturnsMostActiveUsersInDateRange()
    {
        await using var db = CreateDb();
        var service = new LibraryService(db);

        var from = DateTime.UtcNow.AddDays(-20);
        var to = DateTime.UtcNow;

        var response = await service.GetTopBorrowers(new TopBorrowersRequest
        {
            From = from.ToString("O"),
            To = to.ToString("O"),
            Top = 5
        }, TestServerCallContext.Create());

        Assert.NotEmpty(response.Borrowers);
        Assert.Equal("Alice", response.Borrowers[0].Name);
        Assert.True(response.Borrowers[0].BorrowedCount >= response.Borrowers[1].BorrowedCount);
    }
}
