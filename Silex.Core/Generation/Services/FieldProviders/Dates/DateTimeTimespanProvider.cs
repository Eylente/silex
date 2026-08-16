using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Dates;

public class DateTimeTimespanProvider : IFieldTypeProvider
{
    public string Key => "datetime.timespan";
    public string Category => "DateTime";
    public string DisplayName => "Промежуток времени (TimeSpan)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Date.Timespan();
    }
}