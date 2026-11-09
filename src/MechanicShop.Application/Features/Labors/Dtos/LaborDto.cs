using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Labors.Dtos
{
    public class LaborDto
    {
        public Guid LaborId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
