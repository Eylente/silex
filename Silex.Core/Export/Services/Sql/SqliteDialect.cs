using System.Globalization;
using Silex.Core.Export.Interfaces;

namespace Silex.Core.Export.Services.Sql;

public class SqliteDialect : ISqlDialect
{
    public string Name => "SQLite";
    public int MaxRowsPerInsertBatch => 500; // SQLite по умолчанию ограничивает ~999 параметров/переменных на выражение

    public string QuoteIdentifier(string identifier) => $"\"{identifier}\"";

    public string FormatLiteral(object? value) => value switch
    {
        null => "NULL",
        int or long => value.ToString()!,
        decimal or double => Convert.ToString(value, CultureInfo.InvariantCulture)!,
        bool b => b ? "1" : "0", // у SQLite нет булева типа вообще, хранится как 0/1
        DateTime dt => $"'{dt:yyyy-MM-dd HH:mm:ss}'", // SQLite хранит даты как TEXT/INTEGER/REAL по договорённости
        TimeSpan ts => $"'{ts}'",
        _ => $"'{value.ToString()!.Replace("'", "''")}'"
    };
}