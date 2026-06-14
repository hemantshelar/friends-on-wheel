using FriendsOnWheel.Contracts.Enums;

namespace FriendsOnWheel.Contracts.Dtos;

public class UpdateUserStatusRequest
{
    public UserStatus Status { get; set; }
}
