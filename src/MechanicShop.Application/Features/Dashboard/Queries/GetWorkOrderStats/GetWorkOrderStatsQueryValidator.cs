using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Dashboard.Queries.GetWorkOrderStats
{
    public class GetWorkOrderStatsQueryValidator:AbstractValidator<GetWorkOrderStatsQuery>
    {
        public GetWorkOrderStatsQueryValidator()
        {
            RuleFor(r => r.Date)
                .NotEmpty()
                .WithErrorCode("Date_Is_Requride")
                .WithMessage("Date is requird.");
        }
    }
}
