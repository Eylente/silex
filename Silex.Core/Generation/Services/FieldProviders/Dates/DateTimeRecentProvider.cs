using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Dates;

public class DateTimeRecentProvider : IFieldTypeProvider
{
    public string Key => "datetime.recent";
    public string Category => "DateTime";
    public string DisplayName => "Недавняя дата (N дней назад)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new SingleIntSettings(Value: 30));
        return faker.Date.Recent(settings.Value);
    }
}