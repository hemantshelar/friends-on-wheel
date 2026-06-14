using System.ComponentModel.DataAnnotations;

namespace FriendsOnWheel.Web.Options;

public class AgentOptions
{
    public const string SectionName = "Agent";

    [Required]
    public string BaseUrl { get; set; } = "https+http://agent";
}
