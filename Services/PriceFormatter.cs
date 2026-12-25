using System.Globalization;
using Microsoft.Extensions.Options;
using PustokMvcApp.Options;
namespace PustokMvcApp.Services;
// Transient: lightweight stateless formatting helper.
public sealed class PriceFormatter(IOptions<StoreOptions> options)
{
    public string Format(decimal amount) => string.Format(CultureInfo.CurrentCulture, "{0:N2} {1}", amount, options.Value.Currency);
}
