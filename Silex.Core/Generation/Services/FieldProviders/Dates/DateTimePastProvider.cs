using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Dates;

public class DateTimePastProvider : IFieldTypeProvider
{
    public string Key => "datetime.past";
    public string Category => "DateTime";
    public string DisplayName => "Дата в прошлом (N лет назад)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new SingleIntSettings(Value: 1));
        return faker.Date.Past(settings.Value);
    }
}