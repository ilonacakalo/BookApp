using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Domain.Entities
{
    public class ReadingList
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;
         
        public ICollection<Book> Books { get; set; } = new List<Book>();

        public ICollection<ReadingListItem> Items { get; set; } = new List<ReadingListItem>();
    }
}
