using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Identity
{
    public static class RefreshTokenErrors
    {
        public static readonly Error IdRequired =
            Error.Validation(
                code: "RefreshToken_Id_Required",
                description: "Refresh Token Id is required."
            );

        public static readonly Error TokenRequired =
            Error.Validation(
                code: "RefreshToken_Token_Required",
                description: "Refresh Token is required."
            );
        public static readonly Error UserIdRequired =
            Error.Validation(
                code: "RefreshToken_UserId_Required",
                description: "User Id is required."
            );
        public static readonly Error ExpiresOnUtcRequired =
            Error.Validation(
                code: "RefreshToken_ExpiresOnUtc_Required",
                description: "Expires On Utc is required."
            ); 
    }
}
