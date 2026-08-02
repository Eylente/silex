namespace Silex.Core.Models;

public record Argon2Options(int Iterations = 1, int MemoryKb = 8192, int Parallelism = 2);