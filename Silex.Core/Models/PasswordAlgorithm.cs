namespace Silex.Core.Models;

public enum PasswordAlgorithm
{
    Argon2id,
    BCrypt,
    Pbkdf2,
    Sha256Legacy
}