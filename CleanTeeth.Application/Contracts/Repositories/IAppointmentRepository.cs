using CleanTeeth.Application.Contracts.Repositories.Models;
using CleanTeeth.Domain.Entities;

namespace CleanTeeth.Application.Contracts.Repositories
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<bool> OverlapExists(Guid dentistId, DateTime Start, DateTime End);
        // new Task<Appointment?> GetById(Guid id);
        Task<IEnumerable<Appointment>> GetFiltered(AppointmentsFilterDTO filter);
    }
}
