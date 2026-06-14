using FriendsOnWheel.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FriendsOnWheel.Persistence.Configurations;

public class EventInvitationEntityConfiguration : IEntityTypeConfiguration<EventInvitationEntity>
{
    public void Configure(EntityTypeBuilder<EventInvitationEntity> builder)
    {
        builder.ToTable("EventInvitations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasOne(x => x.Event)
            .WithMany(x => x.Invitations)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany(x => x.Invitations)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.EventId, x.UserId })
            .IsUnique();

        builder.HasIndex(x => x.Status);
    }
}
