namespace Silex.Core.Generation.Services;

public class UniqueValueTracker
{
    private readonly Dictionary<string, HashSet<object>> _seenValuesByField = new();

    public bool TryReserve(string fieldName, object value) =>
        GetOrCreateSet(fieldName).Add(value);

    public void Release(string fieldName, object value)
    {
        if (_seenValuesByField.TryGetValue(fieldName, out var set))
        {
            set.Remove(value);
        }
    }

    private HashSet<object> GetOrCreateSet(string fieldName)
    {
        if (!_seenValuesByField.TryGetValue(fieldName, out var set))
        {
            set = new HashSet<object>();
            _seenValuesByField[fieldName] = set;
        }
        return set;
    }
}