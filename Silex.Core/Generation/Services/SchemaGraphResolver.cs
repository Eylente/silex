using Silex.Core.Generation.Models;

namespace Silex.Core.Generation.Services;

public class CyclicSchemaException(IReadOnlyList<string> cycleTables) : Exception(
    $"Обнаружена циклическая зависимость между таблицами: {string.Join(" → ", cycleTables)}.")
{
    public IReadOnlyList<string> CycleTables { get; } = cycleTables;
}

public class SchemaGraphResolver
{
    /// <summary>Возвращает таблицы в порядке, безопасном для генерации: родители всегда раньше детей.</summary>
    public IReadOnlyList<TableSchema> ResolveGenerationOrder(IReadOnlyList<TableSchema> tables)
    {
        var byName = tables.ToDictionary(t => t.Name);
        var visited = new Dictionary<string, VisitState>();
        var result = new List<TableSchema>();

        foreach (var table in tables)
        {
            Visit(table, byName, visited, result, path: []);
        }

        return result;
    }

    private enum VisitState { InProgress, Done }

    private void Visit(
        TableSchema table,
        Dictionary<string, TableSchema> byName,
        Dictionary<string, VisitState> visited,
        List<TableSchema> result,
        List<string> path)
    {
        if (visited.TryGetValue(table.Name, out var state))
        {
            if (state == VisitState.InProgress)
            {
                throw new CyclicSchemaException([.. path, table.Name]);
            }
            return; // Done — уже обработано через другую ветку графа
        }

        visited[table.Name] = VisitState.InProgress;
        path.Add(table.Name);

        foreach (var fk in table.ForeignKeyColumns)
        {
            if (byName.TryGetValue(fk.ForeignKey!.ParentTable, out var parentTable))
            {
                Visit(parentTable, byName, visited, result, path);
            }
        }

        path.RemoveAt(path.Count - 1);
        visited[table.Name] = VisitState.Done;
        result.Add(table);
    }
}