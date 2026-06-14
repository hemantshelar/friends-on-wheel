using System.ComponentModel.DataAnnotations;

namespace FriendsOnWheel.Web.Options;

public class GatewayOptions
{
    public const string SectionName = "Gateway";

    [Required]
    public string BaseUrl { get; set; } = "https+http://gateway";
}
