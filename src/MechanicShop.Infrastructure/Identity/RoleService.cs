using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Identity.Dtos;
using MechanicShop.Domain.Common.Results;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.Identity
{
    class RoleService(RoleManager<IdentityRole> _roleManager) : IRoleService
    {
        public Task<Result<bool>> AssignRoleToUserAsync(string userId, string roleName, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> CreateRoleAsync(string roleName, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> DeleteRoleAsync(string roleId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<IReadOnlyList<RoleDto>>> GetAllRolesAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string userId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> RemoveRoleFromUserAsync(string userId, string roleName, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> UpdateRoleAsync(string roleId, string newName, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
