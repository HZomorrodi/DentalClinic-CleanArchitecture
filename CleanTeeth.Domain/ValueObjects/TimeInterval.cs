using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Domain.ValueObjects
{
    public class TimeInterval
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public TimeInterval(DateTime start, DateTime end)
        {
            if (start > end)    
            {
                throw new BusinessException($"The start time cannot be after the end time of the appointment");
            }
            Start = start;
            End = end;
        }

    }
}
