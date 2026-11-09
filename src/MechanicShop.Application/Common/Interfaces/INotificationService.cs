using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Common.Interfaces
{
    public interface INotificationService
    {
        Task SendEmailAsync(string to, CancellationToken ct = default);
        Task SendSmsAsync(string phonenumber, CancellationToken ct = default);
    }
}
