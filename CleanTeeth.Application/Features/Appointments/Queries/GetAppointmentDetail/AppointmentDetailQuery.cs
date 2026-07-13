using CleanTeeth.Application.Utilities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Queries.GetAppointmentDetail
{
    public class AppointmentDetailQuery : IRequest<AppointmentDetailDTO>
    {
        public required Guid Id { get; set; }
    }
}
