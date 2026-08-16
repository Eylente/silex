using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Dates;

public class DateTimeMonthProvider : IFieldTypeProvider
{
    public string Key => "datetime.month";
    public string Category => "DateTime";
    public string DisplayName => "Месяц (название)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => 12;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        bool abbreviation = fieldOptions?.GetValueOrDefault("abbreviation") is true;
        return faker.Date.Month(abbreviation);
    }
}