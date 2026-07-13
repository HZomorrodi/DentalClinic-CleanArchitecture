using CleanTeeth.Application.Utilities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Commands.CreateAppointment
{
    public class CreateAppointmentCommand : IRequest<Guid>
    {
        public required Guid PatientId { get; set; }
        public required Guid DentistId { get; set; }
        public required Guid DentalOfficeId { get; set; }
        public required DateTime Start { get; set; }
        public required DateTime End { get; set; }
    }
}
