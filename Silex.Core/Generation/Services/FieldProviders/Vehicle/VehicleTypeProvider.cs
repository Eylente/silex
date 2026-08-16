using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Vehicle;

public class VehicleTypeProvider : IFieldTypeProvider
{
    public string Key => "vehicle.type";
    public string Category => "Vehicle";
    public string DisplayName => "Тип кузова (Minivan/SUV/Sedan и т.п.)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Vehicle.Type();
    }
}