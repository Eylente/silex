using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Address;

public class AddressLatitudeProvider : IFieldTypeProvider
{
    public string Key => "address.latitude";
    public string Category => "Address";
    public string DisplayName => "Широта";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Address.Latitude();
    }
}