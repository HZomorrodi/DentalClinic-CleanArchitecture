using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Queries.GetAppointmentsList
{
    internal class AppointmentsListQueryHandler(IAppointmentRepository repository) : IRequestHandler<AppointmentsListQuery, List<AppointmentsListDTO>>
    {
        private readonly IAppointmentRepository repository = repository;

        public async Task<List<AppointmentsListDTO>> Handle(AppointmentsListQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Appointment> appointmentsList = await repository.GetFiltered(request);
            return appointmentsList.Select(a => a.ToDto()).ToList();
        }
    }
}
