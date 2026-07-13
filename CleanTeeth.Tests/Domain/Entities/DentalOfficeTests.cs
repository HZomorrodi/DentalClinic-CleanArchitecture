using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Tests.Domain.Entities
{
    [TestClass]
    public class DentalOfficeTests
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessException))]
        public void Constructor_NullName_Throws()
        {
            _ = new DentalOffice(null!);
        }
    }
}
