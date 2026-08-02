namespace Silex.Core.Models;

public record TotpSeedResult(
    string SecretKeyBase32,
    string OtpUri,
    string CurrentCode
    );