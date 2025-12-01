using LibDomain;
using Microsoft.EntityFrameworkCore;

namespace LibService.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().Property(b => b.Title).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<User>().Property(u => u.Name).IsRequired().HasMaxLength(100);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book).WithMany(b => b.Loans).HasForeignKey(l => l.BookId);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.User).WithMany(u => u.Loans).HasForeignKey(l => l.UserId);

            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {               
                optionsBuilder.UseSqlite("Data Source=library.db");
            }
        }
    }
}
