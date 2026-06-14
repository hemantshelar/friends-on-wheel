namespace FriendsOnWheel.Contracts.Options;

public class GovernanceOptions
{
    public const string SectionName = "Governance";

    public List<string> AdminEmails { get; set; } = [];
}
