using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Internet;

public class InternetIpAddressProvider : IFieldTypeProvider
{
    public string Key => "internet.ip_address";
    public string Category => "Internet";
    public string DisplayName => "IP-адрес";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        bool useIPv6 = fieldOptions?.GetValueOrDefault("ipv6") is true;
        return useIPv6 ? faker.Internet.Ipv6().ToString() : faker.Internet.Ip();
    }
}