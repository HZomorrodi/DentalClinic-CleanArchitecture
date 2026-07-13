using CleanTeeth.Application.Contracts.Repositories.Models;
using CleanTeeth.Application.Utilities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Queries.GetAppointmentsList
{
    public class AppointmentsListQuery : AppointmentsFilterDTO, IRequest<List<AppointmentsListDTO>>
    {
    }
}
