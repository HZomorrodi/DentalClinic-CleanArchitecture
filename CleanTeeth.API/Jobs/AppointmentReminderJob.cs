
using CleanTeeth.Application.Features.Appointments.Commands.CompleteAppointment;
using CleanTeeth.Application.Features.Appointments.Commands.SendAppointmentReminder;
using CleanTeeth.Application.Utilities;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;

namespace CleanTeeth.API.Jobs
{
    public class AppointmentReminderJob(IServiceScopeFactory serviceScope) : BackgroundService
    {
        private readonly IServiceScopeFactory serviceScope = serviceScope;
        private readonly TimeZoneInfo timeZoneEast = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZoneEast);
                if (now.Hour == 8)
                {
                    using var scope = serviceScope.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Send(new SendAppointmentReminderCommand());
                }
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken); 
            }
        }
    }
}
