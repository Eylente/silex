using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Dates;

public class DateTimeBetweenProvider : IFieldTypeProvider
{
    public string Key => "datetime.between";
    public string Category => "DateTime";
    public string DisplayName => "Дата в диапазоне";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new DateRangeSettings(
            From: DateTime.UtcNow.AddYears(-2), To: DateTime.UtcNow));
        return faker.Date.Between(settings.From, settings.To);
    }
}