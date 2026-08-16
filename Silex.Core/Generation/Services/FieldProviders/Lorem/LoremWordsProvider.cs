using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Lorem;

public class LoremWordsProvider : IFieldTypeProvider
{
    public string Key => "lorem.words";
    public string Category => "Lorem";
    public string DisplayName => "Несколько слов (через пробел)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new SingleIntSettings(Value: 3));
        return string.Join(' ', faker.Lorem.Words(settings.Value));
    }
}