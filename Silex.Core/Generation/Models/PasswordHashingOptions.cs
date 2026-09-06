using Silex.Core.Security.Models;

namespace Silex.Core.Generation.Models;

public record PasswordHashingOptions(
    PasswordAlgorithm Algorithm,
    HasherSettings HasherSettings,
    string? IdentifierColumn = null // для файла с кредами; null → берётся PK таблицы
);