using System.Security.Claims;

using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Identity;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;


namespace MechanicShop.Infrastructure.Identity.Policies
{
    public class LaborAssignedRequirement : IAuthorizationRequirement;

    public class LaborAssignedHandler(

        IAppDbContext _context,
        IHttpContextAccessor _httpContextAccessor)

        : AuthorizationHandler<LaborAssignedRequirement>
    {
        protected async override Task HandleRequirementAsync(AuthorizationHandlerContext context, LaborAssignedRequirement requirement)
        {
            var UserId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(UserId))
            {
                context.Fail();
                return;
            }
            // Extract WorkOrderId dynamically from the route
            var workOrderIdString = _httpContextAccessor.HttpContext?.GetRouteValue("WorkOrderId")?.ToString();

            if (!Guid.TryParse(workOrderIdString, out var workOrderId))
            {
                context.Fail();
                return;

            }

            var isAssigned = await _context.WorkOrders
                .AnyAsync(x => x.Id == workOrderId && x.LaborId == Guid.Parse(UserId));
            if (isAssigned)
            {
                context.Succeed(requirement);
                return;
            }

            if (context.User.IsInRole(nameof(Role.Manager)))
            {
                context.Succeed(requirement);
                return;
            }

            context.Fail();


        }
    }
}
