using ArquiteturaHexagonal.Application.Ports;
using ArquiteturaHexagonal.Domain;

namespace ArquiteturaHexagonal.Application;

public sealed class CalculateTaxesUseCase(ITaxProfileProvider profileProvider) : ICalculateTaxes
{
    public async Task<TaxCalculation> ExecuteAsync(
        decimal grossAmount,
        CancellationToken cancellationToken = default)
    {
        var profile = await profileProvider.GetDefaultAsync(cancellationToken);
        return TaxCalculation.Calculate(profile, grossAmount);
    }
}
