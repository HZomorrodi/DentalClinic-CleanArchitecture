using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice
{
    public class CreateDentalOfficeCommandValidation : AbstractValidator<CreateDentalOfficeCommand>
    {
        public CreateDentalOfficeCommandValidation()
        {
            RuleFor(p => p.Name).NotEmpty().WithMessage("The field {PropertyName} is required");
        }
    }
}
