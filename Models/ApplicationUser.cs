using Microsoft.AspNetCore.Identity;

namespace PustokMvcApp.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<BookComment> Comments { get; set; } = new List<BookComment>();
}
