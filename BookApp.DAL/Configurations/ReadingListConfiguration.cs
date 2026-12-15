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
    public class ReadingListConfiguration
      : IEntityTypeConfiguration<ReadingList>
    {
        public void Configure(EntityTypeBuilder<ReadingList> builder)
        {
            builder.ToTable("ReadingLists");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.UserId)
                .IsUnique();

            builder.HasOne(x => x.User)
                .WithOne(x => x.ReadingList)
                .HasForeignKey<ReadingList>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Books)
                .WithMany(x => x.ReadingLists)
                .UsingEntity<ReadingListItem>(
                    right => right
                        .HasOne(x => x.Book)
                        .WithMany()
                        .HasForeignKey(x => x.BookId)
                        .OnDelete(DeleteBehavior.Restrict),

                    left => left
                        .HasOne(x => x.ReadingList)
                        .WithMany(x => x.Items)
                        .HasForeignKey(x => x.ReadingListId)
                        .OnDelete(DeleteBehavior.Cascade),

                    join =>
                    {
                        join.ToTable("ReadingListBooks");

                        join.HasKey(x => new { x.ReadingListId, x.BookId });

                        join.HasIndex(x => x.BookId);

                        join.Property(x => x.Status).IsRequired();
                        join.Property(x => x.ProgressPercent).IsRequired().HasDefaultValue(0);
                        join.Property(x => x.AddedAt).IsRequired();
                    });
        }
    }
}
