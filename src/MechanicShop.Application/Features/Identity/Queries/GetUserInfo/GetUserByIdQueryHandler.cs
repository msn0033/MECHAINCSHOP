using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Identity.Dtos;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Identity.Queries.GetUserInfo
{
    public class GetUserByIdQueryHandler(
        ILogger<GetUserByIdQueryHandler> _logger,
        IIdentityService _identityService) 
        
        : IRequestHandler<GetUserByIdQuery, Result<AppUserDto>>
    {
        public async Task<Result<AppUserDto>> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
        {
            var getUserByIdResult = await  _identityService.GetUserByIdAsync(query.UserId);
            if(getUserByIdResult.IsError)
            {
                _logger.LogError("User with Id { UserId } { ErrorDetails }", query.UserId, getUserByIdResult.TopError);
                return getUserByIdResult.Errors;
            }

            return getUserByIdResult;
        }
    }
}
