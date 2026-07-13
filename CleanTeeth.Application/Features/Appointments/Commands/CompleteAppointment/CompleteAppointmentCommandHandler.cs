using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Commands.CompleteAppointment
{
    public class CompleteAppointmentCommandHandler(IAppointmentRepository repository,
                                                   IUnitOfWork unitOfWork) : IRequestHandler<CompleteAppointmentCommand>
    {
        private readonly IAppointmentRepository repository = repository;
        private readonly IUnitOfWork unitOfWork = unitOfWork;

        public async Task Handle(CompleteAppointmentCommand request, CancellationToken cancellationToken)
        {
            Appointment appointment = await repository.GetById(request.Id) ?? throw new NotFoundException();
            appointment.Complete();
            try
            {
                await repository.Update(appointment);
                await unitOfWork.Commit();
            }
            catch (Exception)
            {
                await unitOfWork.RollBack();
                throw;
            }
        }
    }
}
