using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.System;

public class SystemDirectoryPathProvider : IFieldTypeProvider
{
    public string Key => "system.directory_path";
    public string Category => "System";
    public string DisplayName => "Путь к папке";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.System.DirectoryPath();
    }
}