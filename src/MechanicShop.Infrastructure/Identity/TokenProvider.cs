using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Identity;
using MechanicShop.Application.Features.Identity.Dtos;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MechanicShop.Infrastructure.Identity
{
    public class TokenProvider (IConfiguration _configuration , IAppDbContext _context) : ITokenProvider
    {
        public async Task<Result<TokenResponse>> GenerateJwtTokenAsync(AppUserDto user, CancellationToken ct = default)
        {
            var tokenResult = await CreateAsync(user);
            if (tokenResult.IsError)
                return tokenResult.Errors;

            return tokenResult.Value;
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"]!)),
                ValidateIssuer=true,
                ValidIssuer= _configuration["JwtSettings:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["JwtSettings:Audience"],
                ValidateLifetime = false, // we want to get claims from expired tokens as well
                ClockSkew = TimeSpan.Zero
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
            if(securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token");

            }

            return principal;
        }

        private async Task<Result<TokenResponse>> CreateAsync(AppUserDto user, CancellationToken ct= default)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var secret = jwtSettings["Secret"];
            var expires =DateTime.UtcNow.AddMinutes(int.TryParse(jwtSettings["TokenExpirationInMinutes"], out var expirationMinutes) ? expirationMinutes : 60);

            List<Claim> claims = [
                new (JwtRegisteredClaimNames.Sub, user.UserId),
                new (JwtRegisteredClaimNames.Email, user.Email)
            ];

            foreach (var role in user.Roles)
            {
                claims.Add(new (ClaimTypes.Role, role));
            }

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expires,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!)), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(descriptor);

            var oldRefreshToken =await  _context.RefreshTokens
                .Where(rt => rt.UserId == user.UserId)
                .ExecuteDeleteAsync(ct);

            var refreshTokenResult = RefreshToken.Create(
                Guid.NewGuid(),
                GenerateRefreshToken(),
                user.UserId,
                DateTime.UtcNow.AddDays(7));

            if (refreshTokenResult.IsError)
                return refreshTokenResult.Errors;

            var refreshToken = refreshTokenResult.Value;
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync(ct);

            return new TokenResponse
            {
                AccessToken = tokenHandler.WriteToken(securityToken),
                RefreshToken = refreshToken.Token,
                ExpiresOnUtc = expires
            };
        }

        private static string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        }


    }
}
