using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Commands.RemoveRepairTask
{

    public class RemoveRepairTaskCommandValidator : AbstractValidator<RemoveRepairTaskCommand>
    {
        public RemoveRepairTaskCommandValidator()
        {
            RuleFor(x => x.RepairTaskId)
                .Empty().WithMessage("Repair task Id is required.");
        }

    }

}
