using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Address;

public class AddressCountryProvider : IFieldTypeProvider
{
    public string Key => "address.country";
    public string Category => "Address";
    public string DisplayName => "Страна";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Address.Country();
    }
}