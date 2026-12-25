using PustokMvcApp.Models;
namespace PustokMvcApp.Services.Interfaces;
public interface IBookService
{
    Task<Book?> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Book>> GetRecentAsync(int count, CancellationToken cancellationToken = default);
}
