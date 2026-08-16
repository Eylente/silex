using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.System;

public class SystemVersionProvider : IFieldTypeProvider
{
    public string Key => "system.version";
    public string Category => "System";
    public string DisplayName => "Версия (System.Version, напр. 2.0.1.5)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.System.Version().ToString();
    }
}