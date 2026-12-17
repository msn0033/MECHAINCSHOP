using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Identity.Commands.Users.CreateUser;
using MechanicShop.Application.Features.Identity.Commands.Users.UpdateUser;
using MechanicShop.Application.Features.Identity.Dtos;
using MechanicShop.Domain.Common.Results;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.Identity
{
    public class UserService(UserManager<AppUser> _userManager) : IUserService
    {
        public Task<Result<bool>> ActivateUserAsync(string userId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<AppUserDto>> CreateUserAsync(CreateUserCommand request, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> DeactivateUserAsync(string userId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> DeleteUserAsync(string userId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<IReadOnlyList<AppUserDto>>> GetAllUsersAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<AppUserDto>> GetUserByIdAsync(string userId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Result<AppUserDto>> UpdateUserAsync(string userId, UpdateUserCommand request, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
