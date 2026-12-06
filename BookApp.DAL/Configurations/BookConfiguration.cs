using BookApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.DAL.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");
            builder.Property(b => b.Title).IsRequired().HasMaxLength(256);
            builder.Property(b => b.Description).HasMaxLength(500);
            builder.Property(b => b.Isbn).HasMaxLength(13);
            builder.Property(b => b.CoverImageUrl).HasMaxLength(2048);
            builder.Property(b => b.CreationAt).IsRequired();
            builder.Property(b => b.UpdatedAt).IsRequired();
            builder.Property(b => b.IsArchived).HasDefaultValue(false);

            builder.HasIndex(b => b.Isbn).IsUnique().HasFilter("[Isbn] IS NOT NULL");
            builder.HasIndex(b => b.Title);
        }
    }
}
