using System.ComponentModel.DataAnnotations;

namespace FriendsOnWheel.Contracts.Options;

public class ConnectionStringsOptions
{
    public const string SectionName = "ConnectionStrings";

    [Required]
    public string Friendsdb { get; set; } = string.Empty;

    public string? DefaultConnection { get; set; }
}
