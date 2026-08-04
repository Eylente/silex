namespace Silex.Core.Security.Models;

public enum PasswordAlgorithm
{
    Argon2id,
    BCrypt,
    Pbkdf2,
    Scrypt,
    Sha256Legacy,
    Md5Legacy,
    Sha1Legacy
}