using BookApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookApp.DAL.Data;

public class BookAppContext : DbContext
{
    public BookAppContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<BookAuthor> BookAuthors { get; set; }
    public DbSet<BookSubject> BookSubjects { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<BookCopy> BookCopies { get; set; }
    public DbSet<ReadingList> ReadingLists { get; set; }
    public DbSet<ReadingListItem> ReadingListItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookAppContext).Assembly);
    }
}
