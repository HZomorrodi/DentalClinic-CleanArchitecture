using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Utilities.Common
{
    public class PaginatedDTO<T>
    {
        public List<T> Elements { get; set; } = [];
        public int TotalAmountOfRecords { get; set; }
    }
}
