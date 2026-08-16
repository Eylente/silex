using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Person;

public class PersonPasswordProvider : IFieldTypeProvider
{
    public string Key => "person.password_plaintext";
    public string Category => "Person";
    public string DisplayName => "Пароль (открытый текст)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new PasswordGenerationSettings());
        return faker.Internet.Password(settings.Length, settings.Memorable);
    }
}