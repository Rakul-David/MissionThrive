namespace MissionThrive.Arise.Application.DTOs;

public class RegistrationDetailDto
{
    public long RegistrationId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string MobileNumber { get; set; } = string.Empty;

    public string? WhatsAppNumber { get; set; }

    public string EmailAddress { get; set; } = string.Empty;

    public string Occupation { get; set; } = string.Empty;

    public string? OccupationOther { get; set; }

    public List<string> EngagementTypes { get; set; } = new();

    public string? EngagementOther { get; set; }

    public string ReferralSource { get; set; } = string.Empty;

    public string? ReferralSourceOther { get; set; }

    public string? ReferralPerson { get; set; }

    public string? ReferralPersonMobile { get; set; }

    public bool ConsentGiven { get; set; }

    public DateTime CreatedDate { get; set; }
}
