using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Notifications;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Commands.CreateAppointment
{
    public class CreateAppointmentCommandHandler(IAppointmentRepository repository,
                                                 IUnitOfWork unitOfWork,
                                                 INotifications notifications) : IRequestHandler<CreateAppointmentCommand, Guid>
    {
        private readonly IAppointmentRepository repository = repository;
        private readonly IUnitOfWork unitOfWork = unitOfWork;
        private readonly INotifications notifications = notifications;

        public async Task<Guid> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
        {
            if (await repository.OverlapExists(request.DentistId, request.Start, request.End))
            {
                throw new CustomValidationException("The dentist have an appointment that overlaps");
            }
            Appointment appointment = new(request.PatientId,
                                          request.DentistId,
                                          request.DentalOfficeId,
                                          new(request.Start, request.End));
            Guid id;
            try
            {
                await repository.Add(appointment);
                await unitOfWork.Commit();
                id = appointment.Id;
            }
            catch (Exception)
            {
                await unitOfWork.RollBack();
                throw;
            }
            Appointment appointmentDb = await repository.GetById(id) ?? throw new NotFoundException();
            AppointmentConfirmationDTO appointmentConfirmationDTO = appointmentDb.ToDTO();
            await notifications.SendAppointmentConfirmation(appointmentConfirmationDTO);
            return id;
        }

        
    }
}
