using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Tests.Domain.ValueObjects
{
    [TestClass]
    public class TimeIntervalTests
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessException))]
        public void Constructor_StartIsAfterEnd_Throws()
        {
            _ = new TimeInterval(DateTime.Now, DateTime.Now.AddMonths(-1));
        }
        [TestMethod]
        public void Constructor_ValidTimeInterval_NoException()
        {
            _ = new TimeInterval(DateTime.Now, DateTime.Now.AddMonths(+1));
        }
    }
}
