namespace Silex.Core.Security.Models;

/// <summary>
/// CostFactor (N) должен быть степенью двойки (например 16384 = 2^14) —
/// в PHC-строке хранится как ln = log2(N).
/// </summary>
public record ScryptOptions(int CostFactor = 16384, int BlockSize = 8, int Parallelization = 1);