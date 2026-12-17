using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.WorkOrders.Commands.CreateWorkOrder
{
    public class CreateWorkOrderCommandValidator:AbstractValidator<CreateWorkOrderCommand>
    {
        public CreateWorkOrderCommandValidator()
        {
           
            RuleFor(x=>x.VehicleId)
                .NotEmpty()
                .WithMessage("VehicleId is required");

            RuleFor(x => x.startAt)
               .GreaterThan(DateTimeOffset.UtcNow)
               .WithMessage("StartAt must be a future date and time.");

            RuleFor(x=>x.RepairTaskIds)
                .NotEmpty()
                .WithMessage("At least one repair task must be selected");


            RuleFor(x => x.LaborId)
                .Must(LaborId => LaborId is null || LaborId != Guid.Empty)
                .WithMessage("If provided, LaborId must not be empty.");
               
            RuleFor(x => x.Spot)
                .IsInEnum()
                .WithErrorCode("Invalid_Spot")
                .WithMessage("Spot must be a valid enum value . [A, B, C, D]");

        }
    }
}
