using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MechanicShop.Application.Common.Models
{
    public class PaginatedList<T>
    {
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalPages { get; init; }
        public int TotalCount { get; init; }
        public ReadOnlyCollection<T>? Items { get; init; }
    }
}
