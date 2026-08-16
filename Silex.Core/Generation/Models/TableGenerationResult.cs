namespace Silex.Core.Generation.Models;

public record TableGenerationResult(
    string TableName,
    IReadOnlyList<RowGenerationResult> Rows,
    int SuccessCount,
    int FailedCount
);