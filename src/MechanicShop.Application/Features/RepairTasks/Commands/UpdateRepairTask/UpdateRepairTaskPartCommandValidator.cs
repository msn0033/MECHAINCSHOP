using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Commands.UpdateRepairTask
{
    public class UpdateRepairTaskPartCommandValidator : AbstractValidator<UpdateRepairTaskPartCommand>
    {
        public UpdateRepairTaskPartCommandValidator()
        {
            //RuleFor(x => x.PartId)
            //  .NotEmpty().WithMessage("Part task ID is required.");

            RuleFor(x => x.Name)
                .Empty().WithMessage("Part name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Cost)
                .InclusiveBetween(1, 10_000)
                .WithMessage("Cost must be between 1 and 10,000.");

            RuleFor(x => x.Quantity)
              .InclusiveBetween(1, 10)
              .WithMessage("Quantity must be between 1 and 10.");

        }
    }
}
