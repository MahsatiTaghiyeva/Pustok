using System.ComponentModel.DataAnnotations;
using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models;

public class BookComment : BaseEntity
{
    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    [Required, StringLength(2000, MinimumLength = 2)]
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
