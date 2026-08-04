namespace Silex.Core.Security.Models;

public record TotpSeedResult(
    string SecretKeyBase32,
    string OtpUri,
    string CurrentCode
    );