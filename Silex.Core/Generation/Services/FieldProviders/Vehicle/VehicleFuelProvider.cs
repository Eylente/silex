using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Vehicle;

public class VehicleFuelProvider : IFieldTypeProvider
{
    public string Key => "vehicle.fuel";
    public string Category => "Vehicle";
    public string DisplayName => "Тип топлива (Electric/Gasoline/Diesel и т.п.)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Vehicle.Fuel();
    }
}