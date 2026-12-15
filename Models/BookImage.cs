using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models
{
    public class BookImage : BaseEntity
    {
        public string ImageUrl { get; set; } = null!;

        public bool IsMain { get; set; }

        public Guid BookId { get; set; }

        public Book Book { get; set; } = null!;
    }
}
