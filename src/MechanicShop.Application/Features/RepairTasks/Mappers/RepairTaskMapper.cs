using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Domain.Common;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Parts;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Mappers
{
    public static class RepairTaskMapper
    {
        public static RepairTaskDto ToDto(this RepairTask entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(entity));

            return new RepairTaskDto
            {
                RepairTaskId = entity.Id,
                EstimatedDurationInMins = entity.EstimatedDurationInMins,
                Name = entity.Name ?? string.Empty,
                LaborCost = entity.LaborCost,
                TotalCost = entity.TotalCost,
                Parts = entity.Parts.ToList().ConvertAll(ToDto)
            };

        }

        public static PartDto ToDto(this Part entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(entity));

            var dto = new PartDto
            {
                PartId = entity.Id,
                Name = entity.Name ?? string.Empty,
                Cost = entity.Cost,
                Quantity = entity.Quantity,
            };

            return dto;
        }

        public static List<PartDto> ToDtos(this IEnumerable<Part> entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(entity));

            //List<PartDto> dtos = [];
            //foreach (var part in entity)
            //{
            //    dtos.Add(part.ToDto());
            //}
            //or
            return [.. entity?.Select(x => x.ToDto()) ?? []];


        }

        public static List<RepairTaskDto> ToDtos(this IEnumerable<RepairTask> entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(entity));

            return [.. entity?.Select(x => x.ToDto()) ?? []];
        }
    }
}
