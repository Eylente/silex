using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Lorem;

public class LoremSentenceProvider : IFieldTypeProvider
{
    public string Key => "lorem.sentence";
    public string Category => "Lorem";
    public string DisplayName => "Предложение (для текста сообщения и т.п.)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new SingleIntSettings(Value: 8));
        return faker.Lorem.Sentence(settings.Value);
    }
}