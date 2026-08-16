using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Person;

public class PersonLoginProvider : IFieldTypeProvider
{
    public string Key => "person.login";
    public string Category => "Person";
    public string DisplayName => "Логин";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new LoginGenerationSettings());

        string? firstName = settings.FirstNameColumn != null ? rowValuesSoFar.GetValueOrDefault(settings.FirstNameColumn) as string : null;
        string? lastName = settings.LastNameColumn != null ? rowValuesSoFar.GetValueOrDefault(settings.LastNameColumn) as string : null;

        return firstName != null && lastName != null
            ? faker.Internet.UserName(firstName, lastName)
            : faker.Internet.UserName();
    }
}