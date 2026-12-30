using ArquiteturaHexagonal.Application.Ports;
using ArquiteturaHexagonal.Domain;

namespace ArquiteturaHexagonal.Adapters.InMemory;

public sealed class InMemoryTaxProfileProvider : ITaxProfileProvider
{
    private static readonly TaxProfile DemonstrationProfile = new(
        "Perfil demonstrativo (alíquotas ilustrativas)",
        [
            new TaxRate("ISS", 2.00m),
            new TaxRate("PIS", 0.65m),
            new TaxRate("COFINS", 3.00m),
            new TaxRate("IRPJ", 4.80m),
            new TaxRate("CSLL", 2.88m)
        ]);

    public Task<TaxProfile> GetDefaultAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(DemonstrationProfile);
    }
}
