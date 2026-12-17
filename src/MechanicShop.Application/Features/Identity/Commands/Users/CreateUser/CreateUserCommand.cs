using MechanicShop.Application.Features.Identity.Dtos;
using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Identity.Commands.Users.CreateUser
{
    public record CreateUserCommand(
     string Email,
     string UserName,
     string Password,
     string FirstName,
     string LastName,
     string? PhoneNumber
 ) : IRequest<Result<AppUserDto>>;
}
