using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Finance;

public class FinanceCurrencyProvider : IFieldTypeProvider
{
    public string Key => "finance.currency";
    public string Category => "Finance";
    public string DisplayName => "Валюта";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var currency = faker.Finance.Currency();
        string part = fieldOptions?.GetValueOrDefault("part") as string ?? "code";

        return part switch
        {
            "symbol" => currency.Symbol,
            "description" => currency.Description,
            _ => currency.Code
        };
    }
}