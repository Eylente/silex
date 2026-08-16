using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Finance;

public class FinanceTransactionTypeProvider : IFieldTypeProvider
{
    public string Key => "finance.transaction_type";
    public string Category => "Finance";
    public string DisplayName => "Тип транзакции";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => 4; // deposit, withdrawal, payment, invoice — фиксированный набор

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Finance.TransactionType();
}