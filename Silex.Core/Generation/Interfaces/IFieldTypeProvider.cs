using Bogus;

namespace Silex.Core.Generation.Interfaces;

public interface IFieldTypeProvider
{
    string Key { get; }
    string Category { get; }
    string DisplayName { get; }

    int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions);

    /// <param name="rowValuesSoFar">Уже сгенерированные значения текущей строки (в порядке колонок схемы) —
    /// позволяет провайдеру ссылаться на другое поле (например, пол для имени/отчества).</param>
    object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar);
}