using FriendsOnWheel.Identity.Application.Abstractions;
using FriendsOnWheel.Persistence;
using FriendsOnWheel.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace FriendsOnWheel.Identity.Infrastructure;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<UserEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<UserEntity?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _dbContext.Users.FirstOrDefaultAsync(
            x => x.Email == email,
            cancellationToken);

    public Task<UserEntity?> GetByGoogleSubjectIdAsync(
        string googleSubjectId,
        CancellationToken cancellationToken = default) =>
        _dbContext.Users.FirstOrDefaultAsync(
            x => x.GoogleSubjectId == googleSubjectId,
            cancellationToken);

    public async Task<IReadOnlyList<UserEntity>> GetByEmailsAsync(
        IEnumerable<string> emails,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmails = emails
            .Where(email => !string.IsNullOrWhiteSpace(email))
            .Select(email => email.Trim().ToLowerInvariant())
            .ToList();

        if (normalizedEmails.Count == 0)
        {
            return [];
        }

        return await _dbContext.Users
            .Where(user => normalizedEmails.Contains(user.Email.ToLower()))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(UserEntity user, CancellationToken cancellationToken = default)
    {
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(UserEntity user, CancellationToken cancellationToken = default)
    {
        _dbContext.Users.Update(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
