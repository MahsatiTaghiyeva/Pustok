using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.Services.Interfaces;
namespace PustokMvcApp.Services;
// Scoped because it uses the scoped EF Core DbContext.
public sealed class BookService(AppDbContext db) : IBookService
{
    public Task<Book?> GetDetailsAsync(Guid id, CancellationToken ct = default) => db.Books.AsNoTracking().Include(x => x.Author).Include(x => x.BookImages).Include(x => x.BookTags).Include(x => x.Comments).ThenInclude(x => x.User).FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<List<Book>> GetRecentAsync(int count, CancellationToken ct = default) => db.Books.AsNoTracking().Include(x => x.Author).OrderByDescending(x => x.Id).Take(count).ToListAsync(ct);
}
