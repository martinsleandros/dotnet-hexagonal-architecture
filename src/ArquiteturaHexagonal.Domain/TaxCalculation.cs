namespace ArquiteturaHexagonal.Domain;

public sealed record TaxCalculationLine(string TaxName, decimal Percentage, decimal Amount);

public sealed class TaxCalculation
{
    private TaxCalculation(
        string profileName,
        decimal grossAmount,
        IReadOnlyList<TaxCalculationLine> lines,
        decimal totalTax,
        decimal netAmount)
    {
        ProfileName = profileName;
        GrossAmount = grossAmount;
        Lines = lines;
        TotalTax = totalTax;
        NetAmount = netAmount;
    }

    public string ProfileName { get; }

    public decimal GrossAmount { get; }

    public IReadOnlyList<TaxCalculationLine> Lines { get; }

    public decimal TotalTax { get; }

    public decimal NetAmount { get; }

    public static TaxCalculation Calculate(TaxProfile profile, decimal grossAmount)
    {
        ArgumentNullException.ThrowIfNull(profile);

        if (grossAmount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(grossAmount), "O valor bruto deve ser maior que zero.");
        }

        var lines = profile.Rates
            .Select(rate => new TaxCalculationLine(
                rate.Name,
                rate.Percentage,
                decimal.Round(grossAmount * rate.Percentage / 100m, 2, MidpointRounding.AwayFromZero)))
            .ToArray();
        var totalTax = lines.Sum(line => line.Amount);
        var netAmount = decimal.Round(grossAmount - totalTax, 2, MidpointRounding.AwayFromZero);

        return new TaxCalculation(profile.Name, grossAmount, Array.AsReadOnly(lines), totalTax, netAmount);
    }
}
