using MechanicShop.Application.Features.Labors.Dtos;
using MechanicShop.Domain.Employees;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Labors.Mappers
{
    public static class LaborMapper
    {

        public static LaborDto ToDo(this Employee entity)
        {
            return new LaborDto
            {
                LaborId = entity.Id,
                Name = entity.FullName,
            };
        }


        public static List<LaborDto> ToDos(this IEnumerable<Employee> entities)
        {
            return [.. entities.Select(x => x.ToDo())];
            //or
            //return entities.Select(x => x.ToDo()).ToList();
        }
    }
}
