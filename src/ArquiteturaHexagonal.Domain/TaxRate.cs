namespace ArquiteturaHexagonal.Domain;

public sealed record TaxRate
{
    public TaxRate(string name, decimal percentage)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("O nome do tributo é obrigatório.", nameof(name));
        }

        if (percentage is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percentage), "A alíquota deve estar entre 0 e 100.");
        }

        Name = name.Trim();
        Percentage = percentage;
    }

    public string Name { get; }

    public decimal Percentage { get; }
}
