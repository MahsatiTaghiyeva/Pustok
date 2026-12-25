namespace PustokMvcApp.Options;
public sealed class StoreOptions
{
    public string StoreName { get; set; } = "Pustok Book Store";
    public string ContactEmail { get; set; } = "hello@pustok.local";
    public string Currency { get; set; } = "USD";
    public int BooksPerPage { get; set; } = 12;
}
