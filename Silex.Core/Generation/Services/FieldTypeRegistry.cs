using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services;

public class FieldTypeRegistry
{
    private readonly Dictionary<string, IFieldTypeProvider> _providers = new();

    public void Register(IFieldTypeProvider provider) => _providers[provider.Key] = provider;

    public IFieldTypeProvider Get(string key) =>
        _providers.TryGetValue(key, out var provider)
            ? provider
            : throw new KeyNotFoundException($"Тип поля '{key}' не зарегистрирован.");

    public IReadOnlyList<IFieldTypeProvider> GetByCategory(string category) =>
        _providers.Values.Where(p => p.Category == category).ToList();

    public IEnumerable<string> Categories => _providers.Values.Select(p => p.Category).Distinct();
}