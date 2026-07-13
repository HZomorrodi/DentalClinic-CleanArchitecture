using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Queries.GetAppointmentDetail
{
    public class AppointmentDetailQueryHandler(IAppointmentRepository repository) : IRequestHandler<AppointmentDetailQuery, AppointmentDetailDTO>
    {
        private readonly IAppointmentRepository repository = repository;
         
        public async Task<AppointmentDetailDTO> Handle(AppointmentDetailQuery request, CancellationToken cancellationToken)
        {
            Appointment appointment = await repository.GetById(request.Id) ?? throw new NotFoundException();
            return appointment.ToDto();
        }
    }
}
