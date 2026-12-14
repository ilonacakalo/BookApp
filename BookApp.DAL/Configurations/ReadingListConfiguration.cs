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
                .UsingEntity<Dictionary<string, object>>(
                    "ReadingListBooks",

                    right => right
                        .HasOne<Book>()
                        .WithMany()
                        .HasForeignKey("BookId")
                        .OnDelete(DeleteBehavior.Restrict),

                    left => left
                        .HasOne<ReadingList>()
                        .WithMany()
                        .HasForeignKey("ReadingListId")
                        .OnDelete(DeleteBehavior.Cascade),

                    join =>
                    {
                        join.ToTable("ReadingListBooks");

                        join.HasKey("ReadingListId", "BookId");

                        join.HasIndex("BookId");
                    });
        }
    }
}
