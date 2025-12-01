using Grpc.Core;
using LibService;
using LibService.Data;
using Microsoft.EntityFrameworkCore;

namespace LibService.Services
{
    public class LibraryService : LibraryStats.LibraryStatsBase
    {
        private readonly LibraryDbContext _db;

        public LibraryService(LibraryDbContext db)
        {
            _db = db;
        }

        public override async Task<MostBorrowedResponse> GetMostBorrowedBooks(
            MostBorrowedRequest request, ServerCallContext context)
        {
            int top = request.Top <= 0 ? 10 : request.Top;

            var query = await _db.Loans
                .GroupBy(l => new { l.BookId, l.Book.Title })
                .Select(g => new { g.Key.BookId, g.Key.Title, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToListAsync();

            var response = new MostBorrowedResponse();
            response.Books.AddRange(query.Select(x => new MostBorrowedBookDto
            {
                BookId = x.BookId,
                Title = x.Title,
                BorrowCount = x.Count
            }));
            return response;
        }

        public override async Task<TopBorrowersResponse> GetTopBorrowers(
            TopBorrowersRequest request, ServerCallContext context)
        {
            var from = DateTime.Parse(request.From);
            var to = DateTime.Parse(request.To);

            int top = request.Top <= 0 ? 10 : request.Top;

            var query = await _db.Loans
                .Where(l => l.BorrowedAt >= from && l.BorrowedAt <= to)
                .GroupBy(l => new { l.UserId, l.User.Name })
                .Select(g => new { g.Key.UserId, g.Key.Name, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToListAsync();

            var response = new TopBorrowersResponse();
            response.Borrowers.AddRange(query.Select(x => new BorrowerDto
            {
                UserId = x.UserId,
                Name = x.Name,
                BorrowedCount = x.Count
            }));
            return response;
        }

        public override async Task<ReadingPaceResponse> GetReadingPace(
            ReadingPaceRequest request, ServerCallContext context)
        {
            var loans = await _db.Loans
                .Include(l => l.Book)
                .Where(l => l.UserId == request.UserId && l.ReturnedAt != null)
                .ToListAsync();

            if (!loans.Any())
            {
                return new ReadingPaceResponse { UserId = request.UserId, PagesPerDay = 0 };
            }

            double totalPages = loans.Sum(l => (double)l.Book.Pages);
            double totalDays = loans.Sum(l =>
            {
                var days = (l.ReturnedAt!.Value.Date - l.BorrowedAt.Date).TotalDays;
                return days <= 0 ? 1 : days; // assume at least 1 day
            });

            var pace = totalPages / totalDays;

            return new ReadingPaceResponse
            {
                UserId = request.UserId,
                PagesPerDay = pace
            };
        }

        public override async Task<RelatedBooksResponse> GetRelatedBooks(
            RelatedBooksRequest request, ServerCallContext context)
        {
            // users who borrowed the specific book
            var userIds = await _db.Loans
                .Where(l => l.BookId == request.BookId)
                .Select(l => l.UserId)
                .Distinct()
                .ToListAsync();

            if (!userIds.Any())
            {
                return new RelatedBooksResponse();
            }

            var related = await _db.Loans
                .Include(l => l.Book)
                .Where(l => userIds.Contains(l.UserId) && l.BookId != request.BookId)
                .GroupBy(l => new { l.BookId, l.Book.Title })
                .Select(g => new { g.Key.BookId, g.Key.Title, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            var response = new RelatedBooksResponse();
            response.Books.AddRange(related.Select(x => new RelatedBookDto
            {
                BookId = x.BookId,
                Title = x.Title,
                CoBorrowCount = x.Count
            }));
            return response;
        }
    }
}