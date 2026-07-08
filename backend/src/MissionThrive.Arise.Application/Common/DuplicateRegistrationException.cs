namespace MissionThrive.Arise.Application.Common;

public class DuplicateRegistrationException : Exception
{
    public string Field { get; }

    public DuplicateRegistrationException(string field, string message) : base(message)
    {
        Field = field;
    }
}
