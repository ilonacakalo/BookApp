using BookApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookApp.DAL.Data;

public class BookAppContext : DbContext
{
    public BookAppContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookAppContext).Assembly);
    }
}
