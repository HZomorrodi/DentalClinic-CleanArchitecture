using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Domain.Entities
{
    public class DentalOffice : Auditable
    {

        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public DentalOffice(string name)
        {
            EnforceNameBusinessRules(name);
            Name = name;
            Id = Guid.CreateVersion7();
        }

        private static void EnforceNameBusinessRules(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new BusinessException($"The {nameof(name)} is required");
            }
        }

        public void UpdateName(string name)
        {
            EnforceNameBusinessRules(name);
            Name = name;
        }
    }
}
