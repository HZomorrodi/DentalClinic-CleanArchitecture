using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Application.Features.DentalOffices.Commands.DeleteDentalOffice
{
    public class DeleteDentalOfficeCommandHandler(IDentalOfficeRepository repository,
                                                  IUnitOfWork unitOfWork) : IRequestHandler<DeleteDentalOfficeCommand>
    {
        private readonly IDentalOfficeRepository repository = repository;
        private readonly IUnitOfWork unitOfWork = unitOfWork;
        public async Task Handle(DeleteDentalOfficeCommand request, CancellationToken cancellationToken)
        {
            DentalOffice? dentalOffice = await repository.GetById(request.Id) ?? throw new NotFoundException();
            try
            {
                await repository.Delete(dentalOffice);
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
