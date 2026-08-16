using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Internet;

public class InternetDomainWordProvider : IFieldTypeProvider
{
    public string Key => "internet.domain_word";
    public string Category => "Internet";
    public string DisplayName => "Слово для домена";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Internet.DomainWord();
    }
}