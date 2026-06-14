using FriendsOnWheel.Persistence.Entities;

namespace FriendsOnWheel.Identity.Application.Abstractions;

public interface IUserRepository
{
    Task<UserEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<UserEntity?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<UserEntity?> GetByGoogleSubjectIdAsync(string googleSubjectId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserEntity>> GetByEmailsAsync(
        IEnumerable<string> emails,
        CancellationToken cancellationToken = default);

    Task AddAsync(UserEntity user, CancellationToken cancellationToken = default);

    Task UpdateAsync(UserEntity user, CancellationToken cancellationToken = default);
}
