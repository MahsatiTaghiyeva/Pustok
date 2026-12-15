using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models
{
    public class Author : BaseEntity
    {
        public string FullName { get; set; } = null!;

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
