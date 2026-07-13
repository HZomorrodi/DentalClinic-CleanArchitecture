using CleanTeeth.Application.Features.Appointments.Commands.SendAppointmentReminder;
using CleanTeeth.Application.Utilities;
using MediatR;

namespace CleanTeeth.API
{
    public class SendAppointmentReminderJob(IMediator mediator)
    {
        private readonly IMediator mediator = mediator;

        public async Task SendReminder()
        {
            await mediator.Send(new SendAppointmentReminderCommand());
        }
    }
}
