using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Dates;

public class DateTimeFutureProvider : IFieldTypeProvider
{
    public string Key => "datetime.future";
    public string Category => "DateTime";
    public string DisplayName => "Дата в будущем (N лет вперёд)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new SingleIntSettings(Value: 1));
        return faker.Date.Future(settings.Value);
    }
}