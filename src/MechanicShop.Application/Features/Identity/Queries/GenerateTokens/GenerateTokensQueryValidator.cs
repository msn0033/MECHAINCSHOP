using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Identity.Queries.GenerateTokens
{
    public class GenerateTokensQueryValidator:AbstractValidator<GenerateTokensQuery>
    {
        public GenerateTokensQueryValidator()
        {
            RuleFor(x => x.Email)
                .NotNull().Empty()
                .WithErrorCode("Email_Null_Or_Empty")
                .WithMessage("Email cannot be null or empty. ");
               
            RuleFor(x => x.Password)
                .NotNull().Empty()
                .WithErrorCode("Password_Null_or_Empty")
                .WithMessage("Password Cannot be Null or Empty. ");
                
            
        }
    }
}
