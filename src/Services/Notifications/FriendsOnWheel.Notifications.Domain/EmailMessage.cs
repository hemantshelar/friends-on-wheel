namespace FriendsOnWheel.Notifications.Domain;

public record EmailMessage(string ToEmail, string Subject, string Body);
