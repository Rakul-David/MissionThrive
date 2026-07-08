namespace MissionThrive.Arise.Application.DTOs;

public class RegistrationListItemDto
{
    public long RegistrationId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string MobileNumber { get; set; } = string.Empty;

    public string EmailAddress { get; set; } = string.Empty;

    public string Occupation { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
}
