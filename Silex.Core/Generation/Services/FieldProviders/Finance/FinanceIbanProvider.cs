using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Finance;

public class FinanceIbanProvider : IFieldTypeProvider
{
    public string Key => "finance.iban";
    public string Category => "Finance";
    public string DisplayName => "IBAN";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Finance.Iban();
}