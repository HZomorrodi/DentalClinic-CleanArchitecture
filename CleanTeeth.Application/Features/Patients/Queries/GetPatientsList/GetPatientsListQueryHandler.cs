using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Application.Utilities.Common;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientsList
{
    public class GetPatientsListQueryHandler(IPatientRepository repository) : IRequestHandler<GetPatientsListQuery, PaginatedDTO<GetPatientsListDTO>>
    {
        private readonly IPatientRepository repository = repository;

        public async Task<PaginatedDTO<GetPatientsListDTO>> Handle(GetPatientsListQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Patient> result = await repository.GetFiltered(request);
            int totalAmountOfRecords = await repository.GetTotalAmountOfRecords();
            return new PaginatedDTO<GetPatientsListDTO>()
            {
                Elements = result.Select(p => new GetPatientsListDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Email = p.Email.Value,
                }).ToList(),
                TotalAmountOfRecords = totalAmountOfRecords,
            };
        }
    }
}
