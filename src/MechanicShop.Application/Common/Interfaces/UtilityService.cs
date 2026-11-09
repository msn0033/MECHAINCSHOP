using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Common.Interfaces
{
    public static class UtilityService
    {
        public static string? MaskEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return null;
            }
            var at = email.IndexOf('@');
            if (at <= 1)
            {
                return $"****{email.AsSpan(at)}";
            }

            return $"{email.AsSpan(0, 1)}{new string('*', at - 2)}{email.AsSpan(at - 1, 1)}{email.AsSpan(at)}";

        }
    }
}
