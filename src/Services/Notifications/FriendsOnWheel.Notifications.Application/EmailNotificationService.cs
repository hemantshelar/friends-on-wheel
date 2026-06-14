using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;
using FriendsOnWheel.Notifications.Domain;
using FriendsOnWheel.Persistence;
using FriendsOnWheel.Persistence.Entities;

namespace FriendsOnWheel.Notifications.Application;

public class EmailNotificationService : IEmailNotificationService
{
    private readonly IEmailSender _emailSender;
    private readonly IEmailTemplateService _templateService;
    private readonly AppDbContext _dbContext;

    public EmailNotificationService(
        IEmailSender emailSender,
        IEmailTemplateService templateService,
        AppDbContext dbContext)
    {
        _emailSender = emailSender;
        _templateService = templateService;
        _dbContext = dbContext;
    }

    public Task SendMembershipDecisionAsync(
        MembershipDecisionNotificationRequest request,
        CancellationToken cancellationToken = default)
    {
        var templateKey = request.Approved ? "MembershipApproved" : "MembershipRejected";
        var body = _templateService.Render(
            templateKey,
            new Dictionary<string, string>
            {
                ["DisplayName"] = request.DisplayName,
            });

        var subject = request.Approved
            ? "Your Friends on Wheel membership was approved"
            : "Your Friends on Wheel membership request was declined";

        return SendAndPersistAsync(request.ToEmail, subject, body, cancellationToken);
    }

    public Task SendEventInvitationAsync(
        EventInvitationNotificationRequest request,
        CancellationToken cancellationToken = default)
    {
        var body = _templateService.Render(
            "EventInvitation",
            new Dictionary<string, string>
            {
                ["DisplayName"] = request.DisplayName,
                ["EventTitle"] = request.EventTitle,
                ["EventLocation"] = request.EventLocation ?? "TBD",
                ["StartsAt"] = request.StartsAt.ToString("f"),
                ["EndsAt"] = request.EndsAt?.ToString("f") ?? "TBD",
            });

        var subject = $"You're invited: {request.EventTitle}";

        return SendAndPersistAsync(request.ToEmail, subject, body, cancellationToken);
    }

    public Task SendAsync(SendEmailRequest request, CancellationToken cancellationToken = default)
    {
        return SendAndPersistAsync(request.ToEmail, request.Subject, request.Body, cancellationToken);
    }

    private async Task SendAndPersistAsync(
        string toEmail,
        string subject,
        string body,
        CancellationToken cancellationToken)
    {
        var outboxEntry = new EmailOutboxEntity
        {
            Id = Guid.NewGuid(),
            ToEmail = toEmail,
            Subject = subject,
            Body = body,
            Status = EmailOutboxStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        _dbContext.EmailOutbox.Add(outboxEntry);
        await _dbContext.SaveChangesAsync(cancellationToken);

        try
        {
            await _emailSender.SendAsync(new EmailMessage(toEmail, subject, body), cancellationToken);

            outboxEntry.Status = EmailOutboxStatus.Sent;
            outboxEntry.SentAt = DateTimeOffset.UtcNow;
        }
        catch (Exception ex)
        {
            outboxEntry.Status = EmailOutboxStatus.Failed;
            outboxEntry.ErrorMessage = ex.Message;
            throw;
        }
        finally
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
