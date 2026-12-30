namespace ArquiteturaHexagonal.Domain;

public sealed class TaxProfile
{
    private readonly IReadOnlyList<TaxRate> _rates;

    public TaxProfile(string name, IEnumerable<TaxRate> rates)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("O nome do perfil é obrigatório.", nameof(name));
        }

        ArgumentNullException.ThrowIfNull(rates);

        var rateList = rates.ToArray();
        if (rateList.Length == 0)
        {
            throw new ArgumentException("O perfil deve possuir ao menos um tributo.", nameof(rates));
        }

        if (rateList.Select(rate => rate.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != rateList.Length)
        {
            throw new ArgumentException("O perfil não pode possuir tributos com nomes duplicados.", nameof(rates));
        }

        Name = name.Trim();
        _rates = Array.AsReadOnly(rateList);
    }

    public string Name { get; }

    public IReadOnlyList<TaxRate> Rates => _rates;
}
