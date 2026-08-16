namespace Silex.Core.Generation.Models;

public enum RowGenerationStatus { Success, Failed }

public record RowGenerationResult(
    int RowIndex,
    RowGenerationStatus Status,
    Dictionary<string, object?>? Values,
    string? ErrorMessage)
{
    public static RowGenerationResult Succeeded(int rowIndex, Dictionary<string, object?> values) =>
        new(rowIndex, RowGenerationStatus.Success, values, null);

    public static RowGenerationResult Failed(int rowIndex, string errorMessage) =>
        new(rowIndex, RowGenerationStatus.Failed, null, errorMessage);
}