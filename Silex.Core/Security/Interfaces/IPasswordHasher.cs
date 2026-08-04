using Silex.Core.Security.Models;

namespace Silex.Core.Security.Interfaces;

public interface IPasswordHasher
{
    PasswordAlgorithm Algorithm { get; }
    string AlgorithmName { get; }

    PasswordHashResult Hash(string password);
}