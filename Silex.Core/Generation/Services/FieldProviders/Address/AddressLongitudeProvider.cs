using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Address;

public class AddressLongitudeProvider : IFieldTypeProvider
{
    public string Key => "address.longitude";
    public string Category => "Address";
    public string DisplayName => "Долгота";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Address.Longitude();
    }
}