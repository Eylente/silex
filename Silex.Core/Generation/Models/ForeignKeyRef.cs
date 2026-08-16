namespace Silex.Core.Generation.Models;

public record ForeignKeyRef(
    string ParentTable,
    string ParentColumn,
    bool IsNullable,
    double NullProbability = 0.1
);