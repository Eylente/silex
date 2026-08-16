namespace Silex.Core.Generation.Services;

public class GeneratedIdPool
{
    private readonly Dictionary<(string Table, string Column), List<object>> _successfulIds = new();

    public void Register(string table, string column, object id)
    {
        var key = (table, column);
        if (!_successfulIds.TryGetValue(key, out var list))
        {
            list = [];
            _successfulIds[key] = list;
        }
        list.Add(id);
    }

    public IReadOnlyList<object> GetAvailableIds(string table, string column) =>
        _successfulIds.TryGetValue((table, column), out var list) ? list : [];
}