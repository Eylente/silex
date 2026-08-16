using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Dates;

public class DateTimeWeekdayProvider : IFieldTypeProvider
{
    public string Key => "datetime.weekday";
    public string Category => "DateTime";
    public string DisplayName => "День недели (название)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => 7;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        bool abbreviation = fieldOptions?.GetValueOrDefault("abbreviation") is true;
        return faker.Date.Weekday(abbreviation);
    }
}