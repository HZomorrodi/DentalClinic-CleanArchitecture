using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Tests.Domain.ValueObjects
{
    [TestClass]
    public class EmailTests
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessException))]
        public void Constructor_NullEmail_Throws()
        {
            _ = new Email(null!);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessException))]
        public void Constructor_EmailWithoutAt_Throws()
        {
            _ = new Email("felipe.com");
        }

        [TestMethod]
        public void Constructor_ValidEmail_NoException()
        {
            _ = new Email("felipe@gmail.com");
        }
    }
}
