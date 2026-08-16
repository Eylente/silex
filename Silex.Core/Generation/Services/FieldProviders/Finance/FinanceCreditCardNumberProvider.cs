using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Finance;

public class FinanceCreditCardNumberProvider : IFieldTypeProvider
{
    public string Key => "finance.credit_card_number";
    public string Category => "Finance";
    public string DisplayName => "Номер карты";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Finance.CreditCardNumber();
}