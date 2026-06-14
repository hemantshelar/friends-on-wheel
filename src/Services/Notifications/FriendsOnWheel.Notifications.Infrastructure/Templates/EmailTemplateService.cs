using FriendsOnWheel.Notifications.Domain;

namespace FriendsOnWheel.Notifications.Infrastructure.Templates;

public class EmailTemplateService : IEmailTemplateService
{
    private static readonly Dictionary<string, string> Templates = new(StringComparer.OrdinalIgnoreCase)
    {
        ["MembershipApproved"] =
            """
            Hi {{DisplayName}},

            Welcome to Friends on Wheel! Your membership request has been approved.

            You can now sign in and view upcoming club events.

            Ride on,
            Friends on Wheel
            """,
        ["MembershipRejected"] =
            """
            Hi {{DisplayName}},

            Thank you for your interest in Friends on Wheel. We are unable to approve your membership request at this time.

            Friends on Wheel
            """,
        ["EventInvitation"] =
            """
            Hi {{DisplayName}},

            You are invited to {{EventTitle}}.

            When: {{StartsAt}}
            Ends: {{EndsAt}}
            Where: {{EventLocation}}

            Sign in to Friends on Wheel for more details.

            Friends on Wheel
            """,
    };

    public string Render(string templateKey, IReadOnlyDictionary<string, string> placeholders)
    {
        if (!Templates.TryGetValue(templateKey, out var template))
        {
            throw new KeyNotFoundException($"Email template '{templateKey}' was not found.");
        }

        var rendered = template;
        foreach (var (key, value) in placeholders)
        {
            rendered = rendered.Replace($"{{{{{key}}}}}", value, StringComparison.Ordinal);
        }

        return rendered;
    }
}
