using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Buffers.Text;
using System.Text;
using Salary360.Application.Common;
using Salary360.Application.Interfaces.Email;
using Salary360.Infrastructure.Email;
using Salary360.Infrastructure.Enums;

namespace Salary360.Infrastructure.Identity;

public sealed class ConfirmationEmailService(
    UserManager<ApplicationUser> userManager,
    IEmailSender emailSender,
    IEmailTemplateRenderer templateRenderer,
    IMemoryCache cache,
    IOptions<ProjectSettings> projectOptions,
    IOptions<ClientSettings> clientOptions,
    IOptions<EmailSettings> emailOptions,
    ILogger<ConfirmationEmailService> logger)
{
    public async Task SendAsync(ApplicationUser user, ConfirmationEmailKind kind, CancellationToken cancellationToken = default)
    {
        if (kind == ConfirmationEmailKind.Resend && IsThrottled(user))
        {
            logger.LogInformation("Confirmation e-mail for user {UserId} skipped: resend interval has not elapsed", user.Id);
            return;
        }

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = Base64Url.EncodeToString(Encoding.UTF8.GetBytes(token));
        var link = $"{clientOptions.Value.BaseUrl.TrimEnd('/')}/confirm-email?userId={user.Id}&token={encodedToken}";

        var projectName = projectOptions.Value.Name;
        var isCreated = kind == ConfirmationEmailKind.AccountCreated;
        var values = new Dictionary<string, string>
        {
            ["ProjectName"] = projectName,
            ["UserName"] = user.DisplayName,
            ["ConfirmationLink"] = link,
            ["BodyMessage"] = isCreated
                ? "We received your registration. To activate your account, confirm your e-mail by clicking the button below."
                : "You requested a new link to confirm your e-mail. Previous links are no longer valid.",
            ["FooterMessage"] = isCreated
                ? "If you did not create this account, you can ignore this message."
                : "If you did not request this e-mail, you can ignore this message."
        };

        var subject = isCreated
            ? $"Confirm your {projectName} registration"
            : $"New confirmation link - {projectName}";

        await emailSender.SendAsync(
            user.Email!,
            subject,
            templateRenderer.Render(EmailTemplates.EmailConfirmation, values),
            cancellationToken);
        logger.LogInformation("Confirmation e-mail ({Kind}) sent for user {UserId}", kind, user.Id);
    }

    private bool IsThrottled(ApplicationUser user)
    {
        var key = $"resend-confirmation:{user.Id}";
        if (cache.TryGetValue(key, out _))
            return true;

        var interval = TimeSpan.FromSeconds(emailOptions.Value.ResendIntervalSeconds);
        if (interval > TimeSpan.Zero)
            cache.Set(key, true, interval);

        return false;
    }
}