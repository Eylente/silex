using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Lorem;

public class LoremParagraphProvider : IFieldTypeProvider
{
    public string Key => "lorem.paragraph";
    public string Category => "Lorem";
    public string DisplayName => "Абзац";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new SingleIntSettings(Value: 3));
        return faker.Lorem.Paragraph(settings.Value);
    }
}