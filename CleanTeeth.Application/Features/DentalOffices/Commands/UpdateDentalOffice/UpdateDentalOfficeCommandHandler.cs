using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CleanTeeth.Application.Features.DentalOffices.Commands.UpdateDentalOffice
{
    public class UpdateDentalOfficeCommandHandler(IDentalOfficeRepository repository,
                                                  IUnitOfWork unitOfWork) : IRequestHandler<UpdateDentalOfficeCommand>
    {
        private readonly IDentalOfficeRepository repository = repository;
        private readonly IUnitOfWork unitOfWork = unitOfWork;
        public async Task Handle(UpdateDentalOfficeCommand request, CancellationToken cancellationToken)
        {
            DentalOffice? dentalOffice = await repository.GetById(request.Id) ?? throw new NotFoundException(); 
            dentalOffice.UpdateName(request.Name);
            try
            {
                await repository.Update(dentalOffice);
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
