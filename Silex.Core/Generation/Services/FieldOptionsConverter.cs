using Newtonsoft.Json.Linq;

namespace Silex.Core.Generation.Services;

public static class FieldOptionsConverter
{
    public static T To<T>(IReadOnlyDictionary<string, object>? fieldOptions, T fallback) where T : class
    {
        if (fieldOptions is null || fieldOptions.Count == 0) return fallback;

        try
        {
            return JObject.FromObject(fieldOptions).ToObject<T>() ?? fallback;
        }
        catch
        {
            // Битые/несовместимые настройки в файле — откатываемся на дефолт,
            // а не роняем всю генерацию таблицы из-за одного поля.
            return fallback;
        }
    }
}