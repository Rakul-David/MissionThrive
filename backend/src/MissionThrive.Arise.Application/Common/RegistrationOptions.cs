namespace MissionThrive.Arise.Application.Common;

public static class RegistrationOptions
{
    public const string Other = "Other";

    public static readonly string[] OccupationOptions =
    {
        "School Teacher / Educator",
        "College / University Faculty",
        "Pastor / Clergy",
        "Counsellor / Mental Health Professional",
        "Social / Community Worker",
        "Corporate / Business Professional",
        "Entrepreneur / Self-employed",
        "Student",
        Other
    };

    public static readonly string[] EngagementOptions =
    {
        "Youth Leader",
        "Children's Ministry Leader",
        "Church / Ministry Leader",
        "Teacher / Educator",
        "Mentor / Coach",
        "Parent / Guardian",
        "Student / Young Adult Leader",
        "Community / Social Initiative Leader",
        "Counsellor / Support Professional",
        "I am not currently engaged, but I am interested in becoming involved",
        Other
    };

    public static readonly string[] ReferralSourceOptions =
    {
        "Friend / Colleague",
        "Church / Ministry Leader",
        "Pastor",
        "Youth / Children's Ministry Network",
        "School / College / Educational Institution",
        "WhatsApp",
        "Instagram / Social Media",
        "Mission THRIVE",
        Other
    };
}
