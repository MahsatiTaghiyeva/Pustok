using PustokMvcApp.Models;
namespace PustokMvcApp.ViewModels;
public sealed class BookDetailVm
{
    public Book Book { get; set; } = null!;
    public string Currency { get; set; } = "USD";
    public List<BookComment> Comments => Book.Comments.OrderByDescending(x => x.CreatedAt).ToList();
    public bool HasDiscount => Book.DiscountPrice > 0 && Book.DiscountPrice < Book.Price;
}
