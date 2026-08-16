using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Finance;

public class FinanceTransactionAmountProvider : IFieldTypeProvider
{
    public string Key => "finance.transaction_amount";
    public string Category => "Finance";
    public string DisplayName => "Сумма транзакции";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new DecimalRangeSettings(Min: 0.01m, Max: 10000m));
        return faker.Finance.Amount(settings.Min, settings.Max);
    }
}