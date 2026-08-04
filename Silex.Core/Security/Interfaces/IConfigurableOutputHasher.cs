using Silex.Core.Security.Models;

namespace Silex.Core.Security.Interfaces;

public interface IConfigurableOutputHasher : IPasswordHasher
{
    PasswordOutputFormat OutputFormat { get; set; }
}