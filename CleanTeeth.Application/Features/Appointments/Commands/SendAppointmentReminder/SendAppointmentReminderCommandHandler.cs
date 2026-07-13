using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Contracts.Repositories.Models;
using CleanTeeth.Application.Features.Appointments.Commands.CreateAppointment;
using CleanTeeth.Application.Notifications;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Commands.SendAppointmentReminder
{
    public class SendAppointmentReminderCommandHandler(IAppointmentRepository repository,
                                                       INotifications notifications) : IRequestHandler<SendAppointmentReminderCommand>
    {
        private readonly IAppointmentRepository repository = repository;
        private readonly INotifications notifications = notifications;
 

        public async Task Handle(SendAppointmentReminderCommand request, CancellationToken cancellationToken)
        {
            AppointmentsFilterDTO appointmentsFilterDTO = new()
            {
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(2),
                appointmentStatus = Domain.Enums.AppointmentStatus.Scheduled,
            };
            IEnumerable<Appointment> appointments = await repository.GetFiltered(appointmentsFilterDTO);
            foreach (Appointment appointment in appointments)
            {
                await notifications.SendAppointmentReminder(appointment.ToDTO());
            }
        }
    }
}
