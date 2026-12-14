using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int? PublicationYear { get; set; }
        public string? Description { get; set; }
        public int? PageCount { get; set; }
        public string? Isbn { get; set; }
        public string? CoverImageUrl { get; set; }
        public bool IsArchived { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public ICollection<BookSubject> BookSubjects { get; set; } = new List<BookSubject>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
        public ICollection<ReadingList> ReadingLists { get; set; } = new List<ReadingList>();
    }
}
