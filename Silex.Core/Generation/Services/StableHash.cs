namespace Silex.Core.Generation.Services;

/// <summary>
/// Детерминированный хэш строки, одинаковый между запусками процесса и машинами -
/// в отличие от string.GetHashCode(), который в .NET рандомизирован по соображениям безопасности.
/// Нужен там, где хэш участвует в воспроизводимой генерации (seed для отдельных таблиц).
/// </summary>
public static class StableHash
{
    public static int Compute(string value)
    {
        unchecked
        {
            const uint fnvOffsetBasis = 2166136261;
            const uint fnvPrime = 16777619;

            uint hash = fnvOffsetBasis;
            foreach (char c in value)
            {
                hash ^= c;
                hash *= fnvPrime;
            }

            return (int)hash;
        }
    }
}