using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Features.Patients.Queries.GetPatientsList;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Persistence.Repositories
{
    public class PatientRepository(CleanTeethDbContext context) : Repository<Patient>(context), IPatientRepository
    {
        private readonly CleanTeethDbContext context = context;

        public async Task<IEnumerable<Patient>> GetFiltered(PatientsFilterDTO filter)
        {
            IQueryable<Patient> queryable = context.Patients;
            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                queryable = queryable.Where(f => f.Name.Contains(filter.Name));
            }
            if (!string.IsNullOrWhiteSpace(filter.Email))
            {
                queryable = queryable.Where(f => f.Email.Value.Contains(filter.Email));
            }
            return await queryable.OrderBy(x => x.Name).Paginate(filter.Page, filter.RecordsPerPage).ToListAsync();
        }
    }
}
