using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Vehicle;

public class VehicleModelProvider : IFieldTypeProvider
{
    public string Key => "vehicle.model";
    public string Category => "Vehicle";
    public string DisplayName => "Марка и модель";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        $"{faker.Vehicle.Manufacturer()} {faker.Vehicle.Model()}";
}