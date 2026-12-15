using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models
{
    public class Book : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;


        public decimal DiscountPrice { get; set; }
        public decimal Price { get; set; }
        public string Code { get; set; } = null!;
        public bool InStock { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsNew { get; set; }
        public string? MainImageUrl { get; set; }
        public string? HoverImageUrl { get; set; }
        public Guid AuthorId { get; set; }
        public Author Author { get; set; } = null!;
        public List<BookTag> BookTags { get; set; }
        public List<BookImage> BookImages { get; set; }
        public Book()
        {
            BookTags = [];
            BookImages = [];
        }
    }
}
