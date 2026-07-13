using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Commands.CreateAppointment
{
    public class CreateAppointmentCommandValidation : AbstractValidator<CreateAppointmentCommand>
    {
        public CreateAppointmentCommandValidation()
        {
            RuleFor(p => p.Start).LessThan(p => p.End).WithMessage("Start date must be before end date");
        }
    }
}
