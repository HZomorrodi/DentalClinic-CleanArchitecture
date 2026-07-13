using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Commands.CreatePatient
{
    public class CreatePatientCommandValidation : AbstractValidator<CreatePatientCommand>
    {
        public CreatePatientCommandValidation()
        {
            RuleFor(p => p.Name).NotEmpty().WithMessage("The field {PropertyName} is required");
            RuleFor(p => p.Email).NotEmpty().WithMessage("The field {PropertyName} is required")
            .EmailAddress().WithMessage("Invalid email format");
        }
    }

}
