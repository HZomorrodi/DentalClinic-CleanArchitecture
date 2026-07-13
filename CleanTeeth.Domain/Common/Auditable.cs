using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Domain.Common
{
    public class Auditable
    {
        public string? CreatedBy { get; set; }
        public DateTime? CreationTime { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedTime { get; set; }
    }
}
