using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models
{
    public class BookTag : BaseEntity
    {
        public string Name { get; set; } = null!;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
