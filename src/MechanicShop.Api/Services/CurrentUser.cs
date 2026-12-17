using MechanicShop.Application.Common.Interfaces;
using System.Security.Claims;

namespace MechanicShop.Api.Services
{
    public class CurrentUser(IHttpContextAccessor _httpContextAccessor) : IUser
    {
        public string? Id => _httpContextAccessor.HttpContext?
                             .User?.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
