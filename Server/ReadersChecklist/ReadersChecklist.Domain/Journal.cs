using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadersChecklist.Domain
{
    public class Journal
    {
        public int JournalId { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public DateTime EntryDate { get; set; } = DateTime.Now;

        public string Content { get; set; } = string.Empty;
    }
}
