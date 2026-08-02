using Silex.Core.Models;

namespace Silex.Core.Interfaces;

public interface IPasswordHasher
{
    PasswordAlgorithm Algorithm { get; }
    string AlgorithmName { get; }

    PasswordHashResult Hash(string password);
}