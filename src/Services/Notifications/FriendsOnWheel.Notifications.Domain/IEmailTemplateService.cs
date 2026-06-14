namespace FriendsOnWheel.Notifications.Domain;

public interface IEmailTemplateService
{
    string Render(string templateKey, IReadOnlyDictionary<string, string> placeholders);
}
