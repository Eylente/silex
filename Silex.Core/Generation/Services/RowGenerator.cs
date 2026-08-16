using Bogus;
using Silex.Core.Generation.Models;

namespace Silex.Core.Generation.Services;

public class RowGenerator
{
    private readonly FieldTypeRegistry _registry;
    private readonly GeneratedIdPool _idPool;
    private readonly UniqueValueTracker _uniqueTracker = new();
    private readonly Faker _faker;

    public RowGenerator(FieldTypeRegistry registry, GeneratedIdPool idPool, int? seed = null)
    {
        _registry = registry;
        _idPool = idPool;
        _faker = seed.HasValue ? new Faker { Random = new Randomizer(seed.Value) } : new Faker();
    }

    public RowGenerationResult GenerateRow(int rowIndex, TableSchema table)
    {
        var values = new Dictionary<string, object?>();
        var reservedThisRow = new List<(string Field, object Value)>();

        foreach (var column in table.Columns)
        {
            bool success;
            object? value;

            if (column.ForeignKey is { } fk)
            {
                (success, value) = GenerateForeignKeyValue(column, fk, reservedThisRow);
            }
            else
            {
                success = TryGenerateProviderValue(column, reservedThisRow, values, out value);
            }

            if (!success)
            {
                RollbackReservations(reservedThisRow);
                return RowGenerationResult.Failed(
                    rowIndex, $"Поле '{column.Name}': не удалось сгенерировать значение.");
            }

            values[column.Name] = value;
        }

        return RowGenerationResult.Succeeded(rowIndex, values);
    }

    private (bool Success, object? Value) GenerateForeignKeyValue(
        ColumnSpec column, ForeignKeyRef fk, List<(string, object)> reservedThisRow)
    {
        if (fk.IsNullable && _faker.Random.Double() < fk.NullProbability)
        {
            return (true, null);
        }

        var available = _idPool.GetAvailableIds(fk.ParentTable, fk.ParentColumn);
        if (available.Count == 0)
        {
            // Пустой пул допустим только если FK nullable — иначе это должно быть
            // отловлено раньше, на уровне TableGenerator, до старта генерации строк.
            return fk.IsNullable ? (true, null) : (false, null);
        }

        int maxAttempts = column.GenerationOptions.IsUnique ? column.GenerationOptions.MaxUniquenessRetries : 1;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            object candidate = available[_faker.Random.Number(available.Count - 1)];

            if (!column.GenerationOptions.IsUnique)
            {
                return (true, candidate);
            }

            if (_uniqueTracker.TryReserve(column.Name, candidate))
            {
                reservedThisRow.Add((column.Name, candidate));
                return (true, candidate);
            }
        }

        return (false, null);
    }

    private bool TryGenerateProviderValue(
        ColumnSpec column,
        List<(string, object)> reservedThisRow,
        IReadOnlyDictionary<string, object?> rowValuesSoFar,
        out object? value)
    {
        var provider = _registry.Get(column.ProviderKey);
        int maxAttempts = column.GenerationOptions.IsUnique ? column.GenerationOptions.MaxUniquenessRetries : 1;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            object candidate = provider.Generate(_faker, column.FieldOptions, rowValuesSoFar);

            if (!column.GenerationOptions.IsUnique)
            {
                value = candidate;
                return true;
            }

            if (_uniqueTracker.TryReserve(column.Name, candidate))
            {
                reservedThisRow.Add((column.Name, candidate));
                value = candidate;
                return true;
            }
        }

        value = null;
        return false;
    }

    private void RollbackReservations(List<(string Field, object Value)> reserved)
    {
        foreach (var (field, value) in reserved)
        {
            _uniqueTracker.Release(field, value);
        }
    }
}