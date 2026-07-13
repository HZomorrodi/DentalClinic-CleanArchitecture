using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Tests.Domain.Entities
{
    [TestClass]
    public class DentistTests
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessException))]
        public void Constructor_NullName_Throws()
        {
            Email email = new("Felipe@gmail.com");
            _ = new Dentist(null!, email);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessException))]
        public void Constructor_NullEmail_Throws()
        {
            _ = new Dentist("Felipe", null!);
        }

        [TestMethod]
        public void Constructor_ValidDentist_NoException()
        {
            Email email = new("Felipe@gmail.com");
            _ = new Dentist("Felipe", email);
        }
    }
}
