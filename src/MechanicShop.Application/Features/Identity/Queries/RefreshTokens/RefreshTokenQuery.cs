using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Identity.Queries.RefreshTokens
{
    public record RefreshTokenQuery(string RefreshToken, string expiredAccessToken) : IRequest<Result<TokenResponse>>;
    
}
