using MechanicShop.Application.Features.Labors.Dtos;
using MechanicShop.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Labors.Mappers
{
    public static class LaborMapper
    {

        public static LaborDto ToDto(this Employee entity)
        {
            return new LaborDto
            {
                LaborId = entity.Id,
                Name = $"{entity.FirstName} {entity.LastName}",
            };
        }


        public static List<LaborDto> ToDtos(this IEnumerable<Employee> entities)
        {
            return [.. entities.Select(x => x.ToDto())];
            //or
            //return entities.Select(x => x.ToDto()).ToList();
        }
    }
}
