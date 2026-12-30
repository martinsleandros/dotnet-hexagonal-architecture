using ArquiteturaHexagonal.Domain;

namespace ArquiteturaHexagonal.Application.Ports;

public interface ICalculateTaxes
{
    Task<TaxCalculation> ExecuteAsync(decimal grossAmount, CancellationToken cancellationToken = default);
}
