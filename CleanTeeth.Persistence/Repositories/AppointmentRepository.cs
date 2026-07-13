using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Contracts.Repositories.Models;
using CleanTeeth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Persistence.Repositories
{
    public class AppointmentRepository(CleanTeethDbContext context) : Repository<Appointment>(context), IAppointmentRepository
    {
        private readonly CleanTeethDbContext context = context;

        public async Task<bool> OverlapExists(Guid dentistId, DateTime start, DateTime end)
        {
            return await context.Appointments.AnyAsync(a => a.DentistId == dentistId && a.Status == Domain.Enums.AppointmentStatus.Scheduled
            && start < a.TimeInterval.End && end > a.TimeInterval.Start);
        }
        public new async Task<Appointment?> GetById(Guid id)
        {
            return await context.Appointments.
                Include(x => x.Patient).
                Include(x => x.Dentist).
                Include(x => x.DentalOffice).
                SingleOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Appointment>> GetFiltered(AppointmentsFilterDTO filter)
        {
            IQueryable<Appointment> queryable = context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Dentist)
                .Include(a => a.DentalOffice)
                .AsQueryable();
            if (filter.DentalOfficeId is not null)
            {
                queryable = queryable.Where(a => a.DentalOfficeId == filter.DentalOfficeId);
            }
            if (filter.DentistId is not null)
            {
                queryable = queryable.Where(a => a.DentistId == filter.DentistId);
            }
            if (filter.PatientId is not null)
            {
                queryable = queryable.Where(a => a.PatientId == filter.PatientId);
            }
            if (filter.appointmentStatus is not null)
            {
                queryable = queryable.Where(a => a.Status == filter.appointmentStatus);
            }
            return await queryable.Where(a => a.TimeInterval.Start >= filter.StartDate
            && a.TimeInterval.End <= filter.EndDate)
                .OrderBy(a => a.TimeInterval.Start)
                .ToListAsync();
        }      
    }
}
