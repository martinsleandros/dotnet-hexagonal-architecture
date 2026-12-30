using ArquiteturaHexagonal.Domain;

namespace ArquiteturaHexagonal.Application.Ports;

public interface ITaxProfileProvider
{
    Task<TaxProfile> GetDefaultAsync(CancellationToken cancellationToken = default);
}
