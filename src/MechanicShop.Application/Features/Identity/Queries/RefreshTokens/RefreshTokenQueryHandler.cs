using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace MechanicShop.Application.Features.Identity.Queries.RefreshTokens
{
    public class RefreshTokenQueryHandler(
        ITokenProvider _tokenProvider,
        IIdentityService _identityService,
        ILogger<RefreshTokenQueryHandler> _logger,
        IAppDbContext _context)
        : IRequestHandler<RefreshTokenQuery, Result<TokenResponse>>
    {
        public async Task<Result<TokenResponse>> Handle(RefreshTokenQuery query, CancellationToken ct)
        {
            var principle = _tokenProvider.GetPrincipalFromExpiredToken(query.expiredAccessToken);

            if (principle is null)
            {
                _logger.LogError("Expired Access token is not valid");
                return ApplicationErrors.ExpiredAccessTokenInvalid;
            }

            var userId = principle.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId is null)
            {
                _logger.LogError("Invalid userId claim");
                return ApplicationErrors.UserIdClaimInvalid;
            }

            var getUserResult = await _identityService.GetUserByIdAsync(userId);
            if (getUserResult.IsError)
            {
                _logger.LogError("Get user by id error occurred : {ErrorDescription}", getUserResult.TopError.Description);
                return getUserResult.Errors;
            }

            var refreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == query.RefreshToken && r.UserId == userId, ct);
            if (refreshToken is null || refreshToken.ExpiresOnUtc < DateTime.UtcNow)
            {
                _logger.LogError("Refresh token has expired");
                return ApplicationErrors.RefreshTokenExpired;
            }

            var generateTokenResult = await _tokenProvider.GenerateJwtTokenAsync(getUserResult.Value, ct);
            if (generateTokenResult.IsError)
            {
                _logger.LogError("Generate token error occurred : {ErrorDescription}", generateTokenResult.TopError.Description);

                return generateTokenResult.Errors;
            }

            return generateTokenResult.Value;
        }
    }
}
