using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Commands.UpdatePatient
{
    public class UpdatePatientCommandHandler(IPatientRepository repository,
                                             IUnitOfWork unitOfWork) : IRequestHandler<UpdatePatientCommand>
    {
        private readonly IPatientRepository repository = repository;
        private readonly IUnitOfWork unitOfWork = unitOfWork;

        public async Task Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
        {
            Patient patient = await repository.GetById(request.Id) ?? throw new NotFoundException();
            patient.UpdateName(request.Name);
            patient.UpdateEmail(new Email(request.Email));
            try
            {
                await repository.Update(patient);
                await unitOfWork.Commit();
            }
            catch (Exception)
            {
                await unitOfWork.RollBack();
                throw;
            }
        }
    }
}
