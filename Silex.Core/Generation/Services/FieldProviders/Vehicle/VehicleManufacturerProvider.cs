using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Vehicle;

public class VehicleManufacturerProvider : IFieldTypeProvider
{
    public string Key => "vehicle.manufacturer";
    public string Category => "Vehicle";
    public string DisplayName => "Производитель";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Vehicle.Manufacturer();
    }
}