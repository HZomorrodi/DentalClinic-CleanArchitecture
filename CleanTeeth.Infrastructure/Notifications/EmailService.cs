using CleanTeeth.Application.Contracts.Repositories.Models;
using CleanTeeth.Application.Notifications;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Infrastructure.Notifications
{
    public class EmailService(IConfiguration configuration) : INotifications
    {
        private readonly IConfiguration configuration = configuration;

        public async Task SendAppointmentConfirmation(AppointmentConfirmationDTO appointmentConfirmationDTO)
        {
            string subject = "Appointment Confirmation - Clean Teeth";
            string body = $""" 
                Dear, {appointmentConfirmationDTO.Patient},

                Your Appointment with DR. {appointmentConfirmationDTO.Dentist} has been scheduled for  {appointmentConfirmationDTO.Date.ToString("f", new CultureInfo("es-DO"))} in the office {appointmentConfirmationDTO.DentalOffice}.
                
                We will be waiting for you.

                Clean Teeth team
                """;
            await SendEmail(appointmentConfirmationDTO.PatientEmail, subject, body);
        }

        public async Task SendAppointmentReminder(AppointmentReminderDTO appointmentConfirmationDTO)
        {
            string subject = "Appointment Reminder - Clean Teeth";
            string body = $""" 
                Dear, {appointmentConfirmationDTO.Patient},

                This is a reminder for your appointment with Dr. {appointmentConfirmationDTO.Dentist} on {appointmentConfirmationDTO.Date.ToString("f", new CultureInfo("es-DO"))} in the office {appointmentConfirmationDTO.DentalOffice}.
                
                We will be waiting for you.

                Clean Teeth team
                """;
            await SendEmail(appointmentConfirmationDTO.PatientEmail, subject, body);
        }

        private async Task SendEmail(string to, string subject, string body)
        {
            string from = configuration.GetValue<string>("EMAIL_CONFIGURATIONS:EMAIL");
            string password = configuration.GetValue<string>("EMAIL_CONFIGURATIONS:PASSWORD");
            string host = configuration.GetValue<string>("EMAIL_CONFIGURATIONS:HOST");
            int port = configuration.GetValue<int>("EMAIL_CONFIGURATIONS:PORT");

            SmtpClient smtpClient = new(host, port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(from, password),
            };
            MailMessage mailMessage = new(from, to, subject, body);
            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
