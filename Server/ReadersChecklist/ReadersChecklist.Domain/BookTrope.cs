using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadersChecklist.Domain
{
    public class BookTrope
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public int TropeId { get; set; }
        public Trope Trope { get; set; } = null!;
    }
}
