using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Finance;

public class FinanceEthereumAddressProvider : IFieldTypeProvider
{
    public string Key => "finance.ethereum_address";
    public string Category => "Finance";
    public string DisplayName => "Ethereum-адрес";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Finance.EthereumAddress();
}