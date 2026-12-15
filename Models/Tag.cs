using System.ComponentModel.DataAnnotations;
using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models
{
    public class Tag : BaseEntity
    {
        [Required]
        public string Name { get; set; } = null!;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}