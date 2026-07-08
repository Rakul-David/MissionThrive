namespace MissionThrive.Arise.Domain.Entities;

public class RegistrationEngagement
{
    public long RegistrationEngagementId { get; set; }

    public long RegistrationId { get; set; }

    public string EngagementType { get; set; } = string.Empty;

    public string? EngagementOther { get; set; }

    public Registration Registration { get; set; } = null!;
}
