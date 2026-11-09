using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Identity.Queries.GenerateTokens
{
    public class GenerateTokensQueryHandler(
        ILogger<GenerateTokensQueryHandler> _logger,
        IIdentityService _identityService,
        ITokenProvider _tokenProvider

        ) : IRequestHandler<GenerateTokensQuery, Result<TokenResponse>>
    {
        public async Task<Result<TokenResponse>> Handle(GenerateTokensQuery query, CancellationToken ct=default)
        {
            var userResponse =await _identityService.AuthenticateAsync(query.Email, query.Password);
            if (userResponse.IsError)
                return userResponse.Errors;

            var generateTokenResult = await _tokenProvider.GenerateJwtTokenAsync(userResponse.Value, ct);
            if(generateTokenResult.IsError)
            {
                _logger.LogError("Generate token error occurred : { ErrorDescription }", generateTokenResult.TopError.Description);
                return generateTokenResult.Errors;
            }

            return generateTokenResult.Value;
               
        }
    }
}
