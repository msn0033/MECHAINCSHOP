using MechanicShop.Domain.Workorders.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Scheduling.Dtos
{
    public class SpotDto
    {
        public Spot Spot { get; set; }
        public List<AvailabilitySlotDto> Slots { get; set; } = [];
    }
}
