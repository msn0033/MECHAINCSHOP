using MechanicShop.Application.Features.Identity.Dtos;
using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Common.Interfaces
{
    public interface IRoleService
    {
        Task<Result<bool>> CreateRoleAsync(
            string roleName,
            CancellationToken ct = default);

        Task<Result<bool>> UpdateRoleAsync(
            string roleId,
            string newName,
            CancellationToken ct = default);

        Task<Result<bool>> DeleteRoleAsync(
            string roleId,
            CancellationToken ct = default);

        Task<Result<IReadOnlyList<RoleDto>>> GetAllRolesAsync(
            CancellationToken ct = default);

        Task<Result<bool>> AssignRoleToUserAsync(
            string userId,
            string roleName,
            CancellationToken ct = default);

        Task<Result<bool>> RemoveRoleFromUserAsync(
            string userId,
            string roleName,
            CancellationToken ct = default);

        Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(
            string userId,
            CancellationToken ct = default);
    }
}
