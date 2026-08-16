using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.System;

public class SystemCommonFileNameProvider : IFieldTypeProvider
{
    public string Key => "system.common_file_name";
    public string Category => "System";
    public string DisplayName => "Имя файла (частое расширение: .jpg/.pdf/.docx и т.п.)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.System.CommonFileName();
    }
}