namespace MissionThrive.Arise.Application.DTOs;

public class RegistrationResponseDto
{
    public long RegistrationId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string EmailAddress { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    public string RedirectUrl { get; set; } = string.Empty;
}
