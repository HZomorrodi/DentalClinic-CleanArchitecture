using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Domain.ValueObjects
{
    public record Email
    {
        public string Value { get; } = null!;
        private Email()
        {
            
        }
        public Email(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new BusinessException($"The {nameof(email)} is required");
            }

            if (!email.Contains('@'))
            {
                throw new BusinessException($"The {nameof(email)} is not valid");
            }

            Value = email;
        }
    }
}
