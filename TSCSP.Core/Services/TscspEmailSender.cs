using Microsoft.AspNetCore.Identity.UI.Services;

namespace TSCSP.Core.Services
{
    public class TscspEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
            => Task.CompletedTask;

    }
}
