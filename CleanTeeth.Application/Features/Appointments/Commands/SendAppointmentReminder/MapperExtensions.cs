using CleanTeeth.Application.Notifications;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Appointments.Commands.SendAppointmentReminder
{
    internal static class MapperExtensions
    {
        internal static AppointmentReminderDTO ToDTO(this Appointment appointment)
        {
            return new()
            {
                Id = appointment.Id,
                Patient = appointment.Patient!.Name,
                PatientEmail = appointment.Patient!.Email.Value,
                Dentist = appointment.Dentist!.Name,
                DentalOffice = appointment.DentalOffice!.Name,
                Date = appointment.TimeInterval.Start,
            };
        }
    }
}
