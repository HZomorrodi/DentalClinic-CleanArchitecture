using CleanTeeth.Application.Contracts.Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Notifications
{
    public interface INotifications
    {
        Task SendAppointmentConfirmation(AppointmentConfirmationDTO appointmentConfirmationDTO);
        Task SendAppointmentReminder(AppointmentReminderDTO appointmentConfirmationDTO);
    }
}
