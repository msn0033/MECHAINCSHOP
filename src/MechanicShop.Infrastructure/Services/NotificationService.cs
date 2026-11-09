using MechanicShop.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.Services
{
    public class NotificationService(ILogger<NotificationService> _logger)
        : INotificationService
    {
        private const string Message = "Your vehicle service is complete. You may collect it from the shop at your earliest convenience.";
        public async Task SendEmailAsync(string to, CancellationToken ct = default)
        {
            var at = to.IndexOf('@');
            var maskedEmail = at > 1
                ? to[0] + new string('*', at - 2) + to[at - 1] + to[at..]
                : "*****";
            _logger.LogInformation("[Email] To : {Email} | Message : {Message} ", maskedEmail, Message);
            await Task.CompletedTask;
        }

        public async Task SendSmsAsync(string phonenumber, CancellationToken ct = default)
        {
            var masked = phonenumber.Length >= 4
                ? new string('*', phonenumber.Length - 4) + phonenumber[^4..]
                : "*****";

            _logger.LogInformation("[Phone Number ] To : {PhoneNumber} | Message : {Message}", masked , Message);
            await Task.CompletedTask;
        }
    }
}
