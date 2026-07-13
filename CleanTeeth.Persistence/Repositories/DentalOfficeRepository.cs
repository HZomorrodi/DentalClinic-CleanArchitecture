using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Persistence.Repositories
{
    public class DentalOfficeRepository(CleanTeethDbContext context) : Repository<DentalOffice>(context) , IDentalOfficeRepository
    {

    }
}
