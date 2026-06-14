using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Persistence.Entities;

namespace FriendsOnWheel.Identity.Application.Abstractions;

public interface IJwtTokenService
{
    AuthTokenResponse CreateToken(UserEntity user);
}
