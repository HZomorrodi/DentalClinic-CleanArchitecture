using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Commands.CreatePatient
{
    public class CreatePatientCommandHandler(IPatientRepository repository,
                                                  IUnitOfWork unitOfWork) : IRequestHandler<CreatePatientCommand, Guid>
    {
        private readonly IPatientRepository repository = repository;
        private readonly IUnitOfWork unitOfWork = unitOfWork;
        public async Task<Guid> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
        {
            Patient patient = new(request.Name, new(request.Email));
            try
            {
                Patient result = await repository.Add(patient);
                await unitOfWork.Commit();
                return result.Id;
            }
            catch (Exception)
            {
                await unitOfWork.RollBack();
                throw;
            }
        }
    }
}
