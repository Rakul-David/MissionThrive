namespace MissionThrive.Arise.Application.Common;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "MissionThriveArise";

    public string Audience { get; set; } = "MissionThriveArise";

    public int ExpiryMinutes { get; set; } = 120;
}
