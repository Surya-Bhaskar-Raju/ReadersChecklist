using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadersChecklist.Domain
{
    public class Trope
    {
        public int TropeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<BookTrope> BookTropes { get; set; } = new List<BookTrope>();
    }
}
