using Microsoft.Extensions.Options;
using PustokMvcApp.Options;
namespace PustokMvcApp.Services;
// Singleton: immutable application-wide metadata only; no scoped dependencies.
public sealed class StoreMetadata(IOptions<StoreOptions> options)
{
    public string StoreName => options.Value.StoreName;
    public string ContactEmail => options.Value.ContactEmail;
}
