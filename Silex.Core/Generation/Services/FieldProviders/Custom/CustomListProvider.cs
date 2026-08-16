using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Custom;

public class CustomListProvider : IFieldTypeProvider
{
    public string Key => "custom.list";
    public string Category => "Custom";
    public string DisplayName => "Список значений (свой)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new StringListSettings(Values: []));
        return settings.Values.Count > 0 ? settings.Values.Count : null;
    }

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new StringListSettings(Values: []));
        if (settings.Values.Count == 0)
        {
            throw new InvalidOperationException("Для типа 'custom.list' нужно передать непустой список значений в опции 'values'.");
        }
        return faker.PickRandom(settings.Values);
    }
}