using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Labors.Dtos;
using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Labors.Queries.GetLabors
{
    public class GetLaborsQuery : ICachedQuery<Result<List<LaborDto>>>
    {
        public string CacheKey => $"labors";

        public string[] Tags => new[] { "labors" }; // or ["labors"];

        public TimeSpan Expiration =>TimeSpan.FromMinutes(10);
    }
}
