using FriendsOnWheel.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace FriendsOnWheel.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserEntity> Users => Set<UserEntity>();

    public DbSet<EventEntity> Events => Set<EventEntity>();

    public DbSet<EventInvitationEntity> EventInvitations => Set<EventInvitationEntity>();

    public DbSet<EmailOutboxEntity> EmailOutbox => Set<EmailOutboxEntity>();

    public DbSet<AuditEntryEntity> AuditEntries => Set<AuditEntryEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
