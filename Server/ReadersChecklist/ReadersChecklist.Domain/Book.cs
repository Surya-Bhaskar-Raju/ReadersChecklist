using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadersChecklist.Domain
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public BookStatus Status { get; set; } = BookStatus.TBR;

        public int? Rating { get; set; }  // Keep 1-5 scale enforced
        public bool IsFavorite { get; set; } = false;

        // User-specific ownership
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // Relationships
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public int? SeriesId { get; set; }
        public Series? Series { get; set; }
        public int? BookNumberInSeries { get; set; }

        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
        public ICollection<BookTrope> BookTropes { get; set; } = new List<BookTrope>();
        public ICollection<Journal> Journals { get; set; } = new List<Journal>();
    }


    public enum BookStatus
    {
        Purshased = 0,
        Completed = 1,
        Reading = 2,
        TBR = 3
    }
}
