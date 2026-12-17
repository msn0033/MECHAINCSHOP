using MechanicShop.Application.Features.Identity.Dtos;
using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Identity.Commands.Users.UpdateUser
{
    public record UpdateUserCommand(
     string UserId,
     string Email,
     string UserName,
     string FirstName,
     string LastName,
     string? PhoneNumber
 ) : IRequest<Result<AppUserDto>>;
}
