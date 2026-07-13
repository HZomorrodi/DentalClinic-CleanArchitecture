using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientDetail
{
    public class PatientDetailQueryHandler(IPatientRepository repository) : IRequestHandler<PatientDetailQuery, PatientDetailDTO>
    {
        private readonly IPatientRepository repository = repository;

        public async Task<PatientDetailDTO> Handle(PatientDetailQuery request, CancellationToken cancellationToken)
        {
            Patient patient = await repository.GetById(request.Id) ?? throw new NotFoundException();
            return new PatientDetailDTO
            {
                Id = patient.Id,
                Name = patient.Name,
                Email = patient.Email.Value,
            };
        }
    }
}
