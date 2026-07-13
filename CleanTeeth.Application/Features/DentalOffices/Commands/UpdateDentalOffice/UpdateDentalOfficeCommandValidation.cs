using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.DentalOffices.Commands.UpdateDentalOffice
{
    public class UpdateDentalOfficeCommandValidation : AbstractValidator<UpdateDentalOfficeCommand>
    {
        public UpdateDentalOfficeCommandValidation()
        {
            RuleFor(p => p.Name).NotEmpty().WithMessage("The field {PropertyName} is required");
        }
    }
 
}
