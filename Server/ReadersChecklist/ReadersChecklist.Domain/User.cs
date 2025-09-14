using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadersChecklist.Domain
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string passwordHash { get; set; }

        public ICollection<Book> Books { get; set; }

        public ICollection<Journal> Journals { get; set; }
    }
}
