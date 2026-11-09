using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks.Enums;
using MechanicShop.Domain.RepairTasks.Parts;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.RepairTasks
{
    public sealed class RepairTask : AuditableEntity
    {
        public string? Name { get; private set; }
        public decimal LaborCost { get; private set; }
        public RepairDurationInMinutes EstimatedDurationInMins { get; private set; }
        private readonly List<Part> _parts = [];
        public IEnumerable<Part> Parts => _parts.AsReadOnly();
        public decimal TotalCost => LaborCost + Parts.Sum(p => p.Cost * p.Quantity);
        private RepairTask()
        {

        }
        private RepairTask(Guid id, string name, decimal laborCost,
            RepairDurationInMinutes estimatedDurationInMins, List<Part> parts)
            : base(id)
        {
            Name = name;
            LaborCost = laborCost;
            EstimatedDurationInMins = estimatedDurationInMins;
            _parts = parts;

        }

        public static Result<RepairTask> Create(Guid id, string name, decimal laborCost,
            RepairDurationInMinutes estimatedDurationInMins, List<Part> parts)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                return RepairTaskErrors.NameRequired;
            }

            if(laborCost <=0 || laborCost>10000)
            {
                return RepairTaskErrors.LaborCostInvalid;
            }

            if(!Enum.IsDefined(estimatedDurationInMins))
            {
                return RepairTaskErrors.DuDurationInvalid;
            }

            return new RepairTask(id, name.Trim(), laborCost, estimatedDurationInMins, parts);
        }

        public Result<Updated> Update(string name, decimal laborCost,
            RepairDurationInMinutes estimatedDurationInMins)
        {
            if (string.IsNullOrWhiteSpace(name))
                return RepairTaskErrors.NameRequired;

            if (laborCost <= 0 || laborCost > 10000)
                return RepairTaskErrors.LaborCostInvalid;

            if (!Enum.IsDefined(estimatedDurationInMins))
                return RepairTaskErrors.DuDurationInvalid;

            Name = name.Trim();
            LaborCost = laborCost;
            EstimatedDurationInMins = estimatedDurationInMins;
            return Result.Updated;
        }

        public Result<Updated> UpsertParts(List<Part> parts)
        {
            if (parts is null)
            {
                throw new ArgumentNullException(nameof(parts));
            }

            _parts.RemoveAll(element => parts.All(x => x.Id != element.Id));
            foreach (var part in parts)
            {
                var existing = _parts.FirstOrDefault(x => x.Id == part.Id);
                if (existing is null)
                {
                    _parts.Add(part);
                }
                else
                {
                    var updatepartresult = existing.Update(existing.Name!,
                               existing.Cost, existing.Quantity);
       
                    if (updatepartresult.IsError)
                    {
                        return updatepartresult.Errors;
                    }
                }
            }
            return Result.Updated;

        }
    }
}
