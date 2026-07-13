using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.Patients.Commands.DeletePatient
{
    public class DeletePatientCommandHandler(IPatientRepository repository,
                                             IUnitOfWork unitOfWork) : IRequestHandler<DeletePatientCommand>
    {
        private readonly IPatientRepository repository = repository;
        private readonly IUnitOfWork unitOfWork = unitOfWork;

        public async Task Handle(DeletePatientCommand request, CancellationToken cancellationToken)
        {
            Patient patient = await repository.GetById(request.Id) ?? throw new NotFoundException();
            try
            {
                await repository.Delete(patient);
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
