using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_Domain.Entities
{
    //https://bookcoverarchive.com/
    public class Book
    {
        public Guid Id { get; set; }
        public string? Title { get; set; } = default!;
        public string? ISBN { get; set; } = default!;
        public string? Description { get; set; } = default!;
        public string? Genre { get;set; } = default!;
        public DateTime? PublishedDate { get; set; } = default!;
        public bool IsArchived { get; set; }
        public Guid BookId { get; set; }
        public string AuthorName { get; set; }
        public string CoverImageUrl { get; set; }
        public IEnumerable<object> Copies { get; set; }
    }

    public class BookCopy
    {
        public Guid Id { get; set; }
        public Book Book { get; set; }

        public string CoverImageUrl { get; set; }
        public string Condition { get; set; }
        public string Source { get; set; }
        public DateTime AddedDate { get; set; }

        // Pull-out fields
        public DateTime? PulloutDate { get; set; }
        public string? PulloutReason { get; set; }
    }
 



    public class Author
    {
        public Guid Id { get; set; }
        public string? Name { get; set; } = default!;
        public string? Biography { get; set; } = default!;
        public DateTime? BirthDate { get; set; } = default!;
        public string? ProfileImageUrl { get; set; } = default!;
        public bool IsArchived { get; set; } = false;

        public List<Book> Books { get; set; } = [];
    }
}
