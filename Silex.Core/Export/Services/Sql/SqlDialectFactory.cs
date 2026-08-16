using Silex.Core.Export.Interfaces;

namespace Silex.Core.Export.Services.Sql;

public enum SqlDialectType
{
    PostgreSql,
    MsSql,
    MySql,
    Sqlite
}

public static class SqlDialectFactory
{
    public static ISqlDialect Create(SqlDialectType dialectType) => dialectType switch
    {
        SqlDialectType.PostgreSql => new PostgreSqlDialect(),
        SqlDialectType.MsSql => new MsSqlDialect(),
        SqlDialectType.MySql => new MySqlDialect(),
        SqlDialectType.Sqlite => new SqliteDialect(),
        _ => throw new ArgumentOutOfRangeException(nameof(dialectType), dialectType, "Неизвестный SQL-диалект.")
    };
}