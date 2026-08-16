using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Internet;

public class InternetProtocolProvider : IFieldTypeProvider
{
    public string Key => "internet.protocol";
    public string Category => "Internet";
    public string DisplayName => "Протокол (http/https)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => 2;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Internet.Protocol();
    }
}