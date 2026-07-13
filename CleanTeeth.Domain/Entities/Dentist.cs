using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.Common;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Domain.Entities
{
    public class Dentist : Auditable
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public Email Email { get; private set; } = null!;
        private Dentist(){}
        
        public Dentist(string name, Email email)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new BusinessException($"The {nameof(name)} is required");
            }

            if (email is null)
            {
                throw new BusinessException($"The {nameof(email)} is required");
            }


            Name = name;
            Email = email;
            Id = Guid.CreateVersion7();
        }
    }
}
