using FriendsOnWheel.Contracts.Enums;

namespace FriendsOnWheel.Tests;

public class ContractTests
{
    [Fact]
    public void UserStatus_HasExpectedValues()
    {
        Assert.Equal(0, (int)UserStatus.Pending);
        Assert.Equal(1, (int)UserStatus.Approved);
        Assert.Equal(2, (int)UserStatus.Blocked);
    }

    [Fact]
    public void UserRole_HasAdminAndUser()
    {
        Assert.Contains(UserRole.Admin, Enum.GetValues<UserRole>());
        Assert.Contains(UserRole.User, Enum.GetValues<UserRole>());
    }
}
