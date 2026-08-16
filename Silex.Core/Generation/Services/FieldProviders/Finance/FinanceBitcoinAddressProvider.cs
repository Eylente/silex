using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Finance;

public class FinanceBitcoinAddressProvider : IFieldTypeProvider
{
    public string Key => "finance.bitcoin_address";
    public string Category => "Finance";
    public string DisplayName => "Bitcoin-адрес";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Finance.BitcoinAddress();
}