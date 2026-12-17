using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Labors.Dtos;
using MechanicShop.Application.Features.Labors.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Employees;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Labors.Queries.GetLabors
{
    public class GetLaborsQueryHandler(IAppDbContext _context) : IRequestHandler<GetLaborsQuery, Result<List<LaborDto>>>
    {
        public async Task<Result<List<LaborDto>>> Handle(GetLaborsQuery query, CancellationToken ct)
        {
            var labors =await  _context.Employees.AsNoTracking().Where(x => x.Role == Domain.Identity.Role.Labor).ToListAsync(ct);
          
            return labors.ToDtos();
        }
    }
}
