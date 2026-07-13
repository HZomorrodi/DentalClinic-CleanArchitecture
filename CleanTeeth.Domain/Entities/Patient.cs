using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.Common;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Domain.Entities
{
    public class Patient : Auditable
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public Email Email { get; private set; } = null!;

        private Patient()
        {
                
        }
        public Patient(string name, Email email)
        {
            EnforceNameBusinessRules(name);
            EnforceEmailBusinessRules(email);
            Name = name;
            Email = email;
            Id = Guid.CreateVersion7();
        }
        public void UpdateName(string name)
        {
            EnforceNameBusinessRules(name);
            Name = name;
        }
        public void UpdateEmail(Email email)
        {
            EnforceEmailBusinessRules(email);
            Email = email;
        }
        private static void EnforceNameBusinessRules(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new BusinessException($"The {nameof(name)} is required");
            }
        }
        private static void EnforceEmailBusinessRules(Email email)
        {
            if (email is null)
            {
                throw new BusinessException($"The {nameof(email)} is required");
            }
        }

    }
}
