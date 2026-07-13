
using Hangfire;

namespace CleanTeeth.API
{
    public class HangfireRecurringJobService(IRecurringJobManager recurringJobManager) : IHostedService
    {
        private readonly IRecurringJobManager recurringJobManager = recurringJobManager;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            recurringJobManager.AddOrUpdate<SendAppointmentReminderJob>(
            "appointment-reminder-job",
            job => job.SendReminder(),
            "25 16 * * *"   
        );
            return Task.CompletedTask;  
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
