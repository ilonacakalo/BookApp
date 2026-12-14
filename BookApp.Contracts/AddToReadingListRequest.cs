using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Contracts
{
    public class AddToReadingListRequest
    {
        public int BookId { get; set; }

        [EnumDataType(typeof(ReadingListStatus), ErrorMessage = "Invalid reading status")]
        public ReadingListStatus Status { get; set; } = ReadingListStatus.WantToRead;
    }
}
