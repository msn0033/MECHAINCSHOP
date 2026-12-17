using MechanicShop.Application.Features.Identity.Commands.Users.CreateUser;
using MechanicShop.Application.Features.Identity.Commands.Users.UpdateUser;
using MechanicShop.Application.Features.Identity.Dtos;
using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Common.Interfaces
{
    public interface IUserService
    {
        Task<Result<AppUserDto>> CreateUserAsync(
            CreateUserCommand request,
            CancellationToken ct = default);

        Task<Result<AppUserDto>> UpdateUserAsync(
            string userId,
            UpdateUserCommand request,
            CancellationToken ct = default);

        Task<Result<bool>> DeleteUserAsync(
            string userId,
            CancellationToken ct = default);

        Task<Result<AppUserDto>> GetUserByIdAsync(
            string userId,
            CancellationToken ct = default);

        Task<Result<IReadOnlyList<AppUserDto>>> GetAllUsersAsync(
            CancellationToken ct = default);

        Task<Result<bool>> ActivateUserAsync(
            string userId,
            CancellationToken ct = default);

        Task<Result<bool>> DeactivateUserAsync(
            string userId,
            CancellationToken ct = default);
    }
}
