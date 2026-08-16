using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Vehicle;

public class VehicleVinProvider : IFieldTypeProvider
{
    public string Key => "vehicle.vin";
    public string Category => "Vehicle";
    public string DisplayName => "VIN-номер";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Vehicle.Vin();
}