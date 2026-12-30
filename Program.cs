using System.Globalization;
using ArquiteturaHexagonal.Application;
using ArquiteturaHexagonal.Application.Ports;
using ArquiteturaHexagonal.Adapters.InMemory;

var culture = CultureInfo.GetCultureInfo("pt-BR");
Console.WriteLine("Calculadora de impostos - POC de arquitetura hexagonal");
Console.WriteLine("Perfil demonstrativo: alíquotas ilustrativas, sem finalidade de apuração fiscal.");
Console.Write("Informe o valor bruto (ex.: 1000,00): ");

var input = Console.ReadLine();
if (!decimal.TryParse(input, NumberStyles.Number, culture, out var grossAmount) &&
    !decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out grossAmount))
{
    Console.Error.WriteLine("Valor inválido. Informe um número decimal maior que zero.");
    return 1;
}

if (grossAmount <= 0)
{
    Console.Error.WriteLine("O valor bruto deve ser maior que zero.");
    return 1;
}

ITaxProfileProvider profileProvider = new InMemoryTaxProfileProvider();
ICalculateTaxes calculateTaxes = new CalculateTaxesUseCase(profileProvider);
var calculation = await calculateTaxes.ExecuteAsync(grossAmount);

Console.WriteLine();
Console.WriteLine($"Perfil: {calculation.ProfileName}");
Console.WriteLine($"Valor bruto: {calculation.GrossAmount.ToString("C", culture)}");
foreach (var line in calculation.Lines)
{
    Console.WriteLine($"{line.TaxName} ({line.Percentage.ToString("0.##", culture)}%): {line.Amount.ToString("C", culture)}");
}

Console.WriteLine($"Total de tributos: {calculation.TotalTax.ToString("C", culture)}");
Console.WriteLine($"Valor líquido estimado: {calculation.NetAmount.ToString("C", culture)}");
return 0;
