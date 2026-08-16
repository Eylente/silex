using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Finance;

public class FinanceCreditCardCvvProvider : IFieldTypeProvider
{
    public string Key => "finance.credit_card_cvv";
    public string Category => "Finance";
    public string DisplayName => "CVV карты";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Finance.CreditCardCvv();
}